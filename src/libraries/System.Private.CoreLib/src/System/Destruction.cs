// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace System
{
    /// <summary>Only the inline, reference-free value is copied when the containing object dies.</summary>
    public readonly struct Destruction<T> where T : unmanaged
    {
        public Destruction(T data) => Data = data;

        public T Data { get; }

        // The compiler emits these calls once, before user module initializers.
        // Tokens, rather than field names or host offsets, survive linking and layout changes.
        [Obsolete("Reserved for the compiler.", true)]
        public static void InitializeManual<TResource>(RuntimeFieldHandle field) where TResource : class
            => DestructionQueue<TResource>.Initialize<T>(field, null);

        [Obsolete("Reserved for the compiler.", true)]
        public static unsafe void InitializeAutomatic<TResource>(RuntimeFieldHandle field, RuntimeMethodHandle method) where TResource : class
        {
            var destroy = (MethodInfo)MethodBase.GetMethodFromHandle(method)!;
            if (!destroy.IsStatic || destroy.DeclaringType != typeof(TResource))
                throw new ArgumentException(null, nameof(method));

            var action = destroy.CreateDelegate<Action<ReadOnlySpan<T>>>();
            DestructionQueue<TResource>.Initialize<T>(field, (p, n) => action(new ReadOnlySpan<T>((void*)p, n)));
        }
    }

    /// <summary>Only an explicit call to Consume can process this type's records.</summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class ManualDestructionAttribute : Attribute
    {
        public ManualDestructionAttribute() { }

        // Reference assemblies omit private fields. Preserve their payload
        // type for callers in other assemblies without exposing the field.
        [Obsolete("Reserved for the compiler.", true)]
        public ManualDestructionAttribute(Type dataType) => DataType = dataType;

        public Type? DataType { get; }
    }

    /// <summary>Consumes a borrowed part of one destruction page before the call returns.</summary>
    [InlineCallable]
    public interface IDestructionAction<T> where T : unmanaged
    {
        void Invoke(scoped ReadOnlySpan<T> batch);
    }

    public static class DestructionQueue<TResource> where TResource : class
    {
        private static Type? s_data;
        private static int s_index;
        private static bool s_manual;
        private static int s_consuming;

        internal static void Initialize<T>(RuntimeFieldHandle handle, Action<nint, int>? destroy) where T : unmanaged
        {
            FieldInfo field = FieldInfo.GetFieldFromHandle(handle);
            Type resource = typeof(TResource);
            if (!resource.IsSealed || resource.IsAbstract || resource.IsCollectible || resource.IsGenericType ||
                resource.IsExplicitLayout || field.DeclaringType != resource || field.IsStatic ||
                field.FieldType != typeof(Destruction<T>) || RuntimeHelpers.IsReferenceOrContainsReferences<T>())
                throw new ArgumentException(null, nameof(handle));

#if NATIVEAOT
            int offset = ((Reflection.Runtime.FieldInfos.RuntimeFieldInfo)field).Offset;
#elif MONO
            throw new PlatformNotSupportedException();
#else
            int offset = RuntimeFieldHandle.GetInstanceFieldOffset((RtFieldInfo)field);
#endif
#if !MONO
            s_index = DestructionBatches.Register(resource.TypeHandle.Value, IntPtr.Size + offset, Unsafe.SizeOf<T>(), destroy);
            s_manual = destroy is null;
            Volatile.Write(ref s_data, typeof(T));
#endif
        }

        /// <summary>Number of published records ready to consume. Does not initiate collection.</summary>
        public static int Count => Volatile.Read(ref s_data) is null ? 0 : DestructionBatches.Count(s_index);

        /// <summary>Fraction of queue pages occupied, including partially consumed pages.</summary>
        public static double FillRatio => Volatile.Read(ref s_data) is null ? 0 : DestructionBatches.FillRatio(s_index);

        /// <summary>Synchronously consumes at most maxCount records on the calling thread.</summary>
        /// <remarks>
        /// A concurrent or recursive consumer returns zero. The delivered slice is retired even if
        /// the callback throws; subsequent records remain queued. No collection or finalizer is requested.
        /// </remarks>
        public static unsafe int Consume<T, TAction>(int maxCount, scoped ref TAction action)
            where T : unmanaged
            where TAction : struct, IDestructionAction<T>, allows ref struct
        {
            ArgumentOutOfRangeException.ThrowIfNegative(maxCount);
            if (Volatile.Read(ref s_data) != typeof(T) || !s_manual)
                throw new InvalidOperationException("The type must declare a manual destruction queue for this data.");
            if (maxCount == 0 || Interlocked.CompareExchange(ref s_consuming, 1, 0) != 0)
                return 0;

            try
            {
                int limit = Math.Min(maxCount, DestructionBatches.Count(s_index));
                int consumed = 0;
                while (consumed < limit)
                {
                    int length = limit - consumed;
                    byte* start = DestructionBatches.Peek(s_index, &length);
                    if (start == null)
                        break;
                    try
                    {
                        action.Invoke(new ReadOnlySpan<T>(start, length));
                    }
                    finally
                    {
                        DestructionBatches.Advance(s_index, length);
                    }
                    consumed += length;
                }
                return consumed;
            }
            finally
            {
                Volatile.Write(ref s_consuming, 0);
            }
        }
    }

    internal static unsafe partial class DestructionBatches
    {
        private static Action<nint, int>?[]? s_actions;
        private static int s_types;
        private static object? s_gate;

        internal static int Register(nint type, int offset, int width, Action<nint, int>? destroy)
        {
            lock (LazyInitializer.EnsureInitialized(ref s_gate))
            {
                int index = s_types;
                if (destroy is not null)
                {
                    var actions = s_actions;
                    if (actions == null || actions.Length <= index)
                    {
                        Array.Resize(ref actions, Math.Max(4, checked((index + 1) * 2)));
                        Volatile.Write(ref s_actions, actions);
                    }
                    Volatile.Write(ref actions[index], destroy);
                }
                if (RegisterBatch(type, index, offset, width, destroy is not null ? 1 : 0) == 0)
                {
                    if (destroy is not null)
                        Volatile.Write(ref s_actions![index], null);
                    throw new InvalidOperationException("Invalid or duplicate destruction field.");
                }
                s_types++;
                return index;
            }
        }

        // The ready list contains only automatic queues. Work is bounded per queue
        // so continuous allocation cannot starve ordinary finalizers.
        internal static void RunFinalizers()
        {
            if (Volatile.Read(ref s_actions) is null)
                return;
            const int capacity = 64;
            int* groups = stackalloc int[capacity];
            int count = TakeReady(groups, capacity);
            for (int i = 0; i < count; i++)
            {
                int group = groups[i];
                var action = Volatile.Read(ref Volatile.Read(ref s_actions)![group])!;
                try
                {
                    for (int budget = 64; budget > 0; --budget)
                    {
                        int length = int.MaxValue;
                        byte* start = Peek(group, &length);
                        if (start == null)
                            break;
                        try
                        {
                            action((nint)start, length);
                        }
                        finally
                        {
                            Advance(group, length);
                        }
                    }
                }
                finally
                {
                    Finish(group);
                }
#if !NATIVEAOT && !MONO
                Thread.CurrentThread.ResetFinalizerThread();
#endif
            }
        }


        [LibraryImport(RuntimeHelpers.QCall, EntryPoint = "SatoriRegisterBatch")]
        private static partial int RegisterBatch(nint type, int group, int offset, int width, int automatic);

        [LibraryImport(RuntimeHelpers.QCall, EntryPoint = "SatoriTakeReady")]
        private static partial int TakeReady(int* groups, int capacity);

        [LibraryImport(RuntimeHelpers.QCall, EntryPoint = "SatoriFinishBatch")]
        private static partial void Finish(int group);

        [LibraryImport(RuntimeHelpers.QCall, EntryPoint = "SatoriBatchCount")]
        [SuppressGCTransition]
        internal static partial int Count(int group);

        [LibraryImport(RuntimeHelpers.QCall, EntryPoint = "SatoriBatchFillRatio")]
        [SuppressGCTransition]
        internal static partial double FillRatio(int group);

        [LibraryImport(RuntimeHelpers.QCall, EntryPoint = "SatoriPeekBatch")]
        [SuppressGCTransition]
        internal static partial byte* Peek(int group, int* length);

        [LibraryImport(RuntimeHelpers.QCall, EntryPoint = "SatoriAdvanceBatch")]
        [SuppressGCTransition]
        internal static partial void Advance(int group, int length);
    }
}
