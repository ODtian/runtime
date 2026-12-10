// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.CompilerServices;

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IScopedExtensionWitness<TSelf> where TSelf : allows ref struct
{
    static abstract TSelf Create<TReceiver>(ref TReceiver receiver) where TReceiver : allows ref struct;
}

[EditorBrowsable(EditorBrowsableState.Never)]
public static class ScopedExtensionDispatch
{
    [Intrinsic]
    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicMethods, typeof(ScopedExtensionDispatch))]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TWitness Bind<TReceiver, TWitness>(ref TReceiver receiver, ref TWitness storage)
        where TReceiver : allows ref struct
        where TWitness : allows ref struct
    {
        if (typeof(TReceiver) == typeof(TWitness))
            return ref Unsafe.As<TReceiver, TWitness>(ref receiver);

        throw new InvalidCastException();
    }

    // Code generators use this body when the supplied witness implements IScopedExtensionWitness<TWitness>.
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    private static ref TWitness BindWithWitness<TReceiver, TWitness>(ref TReceiver receiver, ref TWitness storage)
        where TReceiver : allows ref struct
        where TWitness : IScopedExtensionWitness<TWitness>, allows ref struct
    {
        if (typeof(TReceiver) == typeof(TWitness))
            return ref Unsafe.As<TReceiver, TWitness>(ref receiver);

        storage = TWitness.Create(ref Unsafe.AsRef(in receiver));
        return ref storage;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TTarget BindReference<TReceiver, TTarget>(ref TReceiver receiver)
        where TReceiver : allows ref struct
        where TTarget : allows ref struct
    {
        if (typeof(TReceiver) == typeof(TTarget))
            return ref Unsafe.As<TReceiver, TTarget>(ref receiver);

        throw new InvalidCastException();
    }

    [Intrinsic]
    [DynamicDependency(DynamicallyAccessedMemberTypes.NonPublicMethods, typeof(ScopedExtensionDispatch))]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TTarget BindValue<TReceiver, TTarget>(ref TReceiver receiver)
        where TReceiver : allows ref struct
        where TTarget : allows ref struct
    {
        if (typeof(TReceiver) == typeof(TTarget))
            return Unsafe.As<TReceiver, TTarget>(ref receiver);

        return ConvertValue<TReceiver, TTarget>(ref receiver);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static TTarget ConvertValue<TReceiver, TTarget>(ref TReceiver receiver)
        where TReceiver : allows ref struct
        where TTarget : allows ref struct
    {
        if (typeof(TTarget).IsValueType || typeof(TReceiver).IsByRefLike)
            throw new InvalidCastException();

        object? reference = typeof(TReceiver).IsValueType
            ? RuntimeHelpers.Box(ref Unsafe.As<TReceiver, byte>(ref receiver), typeof(TReceiver).TypeHandle)
            : Unsafe.As<TReceiver, object?>(ref receiver);
        if (reference is not null && !typeof(TTarget).IsInstanceOfType(reference))
            throw new InvalidCastException();

        return Unsafe.As<object?, TTarget>(ref reference);
    }

    // Code generators use this body when TReceiver is a reference type statically assignable to TTarget.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static TTarget BindReferenceValue<TReceiver, TTarget>(ref TReceiver receiver)
        where TReceiver : allows ref struct
        where TTarget : allows ref struct
        => Unsafe.As<TReceiver, TTarget>(ref receiver);

    // Code generators use this body when TReceiver is a non-byreflike value type statically assignable to reference type TTarget.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static TTarget BindBoxedValue<TReceiver, TTarget>(ref TReceiver receiver)
    {
        object? boxed = receiver;
        return Unsafe.As<object?, TTarget>(ref boxed);
    }
}
