// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace System.Runtime.CompilerServices;

[EditorBrowsable(EditorBrowsableState.Never)]
public readonly ref struct ScopedExtensionSource
{
    private readonly ref byte _receiver;
    private readonly RuntimeTypeHandle _receiverType;

    internal ScopedExtensionSource(ref byte receiver, RuntimeTypeHandle receiverType)
    {
        _receiver = ref receiver;
        _receiverType = receiverType;
    }

    public ref T Reference<T>() where T : allows ref struct
    {
        if (!_receiverType.Equals(typeof(T).TypeHandle))
            throw new InvalidCastException();

        return ref Unsafe.As<byte, T>(ref _receiver);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T Value<T>() where T : allows ref struct
    {
        if (_receiverType.Equals(typeof(T).TypeHandle))
            return Unsafe.As<byte, T>(ref _receiver);

        return ConvertValue<T>();
    }

    private T ConvertValue<T>() where T : allows ref struct
    {
        Type? sourceType = Type.GetTypeFromHandle(_receiverType);
        if (sourceType is null || sourceType.IsByRefLike || typeof(T).IsValueType)
            throw new InvalidCastException();

        object? reference = sourceType.IsValueType
            ? RuntimeHelpers.Box(ref _receiver, _receiverType)
            : Unsafe.As<byte, object?>(ref _receiver);
        if (reference is not null && !typeof(T).IsInstanceOfType(reference))
            throw new InvalidCastException();

        return Unsafe.As<object?, T>(ref reference);
    }
}

[EditorBrowsable(EditorBrowsableState.Never)]
public ref struct ScopedExtensionReceiver<T> where T : allows ref struct
{
    private readonly ref byte _borrowed;
    private T _value;

    public ScopedExtensionReceiver(T value) => _value = value;

    internal ScopedExtensionReceiver(ref T receiver)
    {
        _borrowed = ref Unsafe.As<T, byte>(ref receiver);
        _value = default!;
    }

    [UnscopedRef]
    public ref T Receiver
    {
        get
        {
            if (Unsafe.IsNullRef(ref _borrowed))
                return ref _value;

            return ref Unsafe.As<byte, T>(ref _borrowed);
        }
    }
}

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IScopedExtensionReceiver<T> where T : allows ref struct
{
    static abstract ScopedExtensionReceiver<T> Create(ScopedExtensionSource source);
}

[EditorBrowsable(EditorBrowsableState.Never)]
public static class ScopedExtensionDispatch
{
    [Intrinsic]
    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicMethods, typeof(ScopedExtensionDispatch))]
    public static ScopedExtensionReceiver<TWitness> Bind<TReceiver, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.NonPublicMethods)] TWitness>(ref TReceiver receiver)
        where TReceiver : allows ref struct
        where TWitness : allows ref struct
    {
        if (typeof(TReceiver) == typeof(TWitness))
            return new ScopedExtensionReceiver<TWitness>(ref Unsafe.As<TReceiver, TWitness>(ref receiver));

        return Factory<TWitness>.Create(new ScopedExtensionSource(ref Unsafe.As<TReceiver, byte>(ref receiver), typeof(TReceiver).TypeHandle));
    }

    // Code generators use this body when the supplied witness is known to
    // implement the factory. The intrinsic retains Bind's signature for old callers.
    private static ScopedExtensionReceiver<TWitness> BindWithFactory<TReceiver, TWitness>(ref TReceiver receiver)
        where TReceiver : allows ref struct
        where TWitness : IScopedExtensionReceiver<TWitness>, allows ref struct
    {
        if (typeof(TReceiver) == typeof(TWitness))
            return new ScopedExtensionReceiver<TWitness>(ref Unsafe.As<TReceiver, TWitness>(ref receiver));

        return TWitness.Create(new ScopedExtensionSource(ref Unsafe.As<TReceiver, byte>(ref receiver), typeof(TReceiver).TypeHandle));
    }

    private delegate ScopedExtensionReceiver<T> CreateReceiver<T>(ScopedExtensionSource receiver) where T : allows ref struct;

    private static class Factory<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.NonPublicMethods)] T> where T : allows ref struct
    {
        internal static readonly CreateReceiver<T> Create = Resolve();

        private static CreateReceiver<T> Resolve()
        {
            MethodInfo? method = typeof(T).GetMethod("<CreateScopedExtensionReceiver>",
                BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.DeclaredOnly, binder: null, [typeof(ScopedExtensionSource)], modifiers: null);
            if (method is null)
                throw new MissingMethodException(typeof(T).FullName, "<CreateScopedExtensionReceiver>");

            return method.CreateDelegate<CreateReceiver<T>>();
        }
    }
}
