// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace System.Runtime.CompilerServices;

/// <summary>
/// Marks a by-reference parameter, return value, field, or property as allowing a null reference.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class NullableRefAttribute : Attribute;

/// <summary>
/// Represents a non-null mutable managed reference to a value of type <typeparamref name="T"/>.
/// </summary>
public ref struct Ref<[AllowsNonCopyable] T> where T : allows ref struct
{
    private ref byte _value;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ref(ref T value)
    {
        _value = ref Unsafe.As<T, byte>(ref value);
    }

    public readonly ref T Value
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Unsafe.As<byte, T>(ref _value);
    }

    [SpecialName]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref T op_Dereference(scoped ref Ref<T> value) => ref Unsafe.As<byte, T>(ref value._value);

    [SpecialName]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref readonly T op_DereferenceReadOnly(scoped in Ref<T> value) => ref Unsafe.As<byte, T>(ref value._value);
}

/// <summary>
/// Represents a non-null read-only managed reference to a value of type <typeparamref name="T"/>.
/// </summary>
public ref struct ReadOnlyRef<[AllowsNonCopyable] T> where T : allows ref struct
{
    private ref readonly byte _value;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyRef(ref readonly T value)
    {
        _value = ref Unsafe.As<T, byte>(ref Unsafe.AsRef(in value));
    }

    public readonly ref readonly T Value
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Unsafe.As<byte, T>(ref Unsafe.AsRef(in _value));
    }

    [SpecialName]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref readonly T op_DereferenceReadOnly(scoped in ReadOnlyRef<T> value) => ref Unsafe.As<byte, T>(ref Unsafe.AsRef(in value._value));
}

/// <summary>
/// Represents a possibly null mutable managed reference to a value of type <typeparamref name="T"/>.
/// </summary>
public ref struct NullableRef<[AllowsNonCopyable] T> where T : allows ref struct
{
    private ref byte _value;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public NullableRef(ref T value)
    {
        _value = ref Unsafe.As<T, byte>(ref value);
    }

    public readonly ref T Value
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Unsafe.As<byte, T>(ref _value);
    }

    public readonly bool IsNull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Unsafe.IsNullRef(in _value);
    }
}

/// <summary>
/// Represents a possibly null read-only managed reference to a value of type <typeparamref name="T"/>.
/// </summary>
public ref struct ReadOnlyNullableRef<[AllowsNonCopyable] T> where T : allows ref struct
{
    private ref readonly byte _value;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyNullableRef(ref readonly T value)
    {
        _value = ref Unsafe.As<T, byte>(ref Unsafe.AsRef(in value));
    }

    public readonly ref readonly T Value
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Unsafe.As<byte, T>(ref Unsafe.AsRef(in _value));
    }

    public readonly bool IsNull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Unsafe.IsNullRef(in _value);
    }
}
