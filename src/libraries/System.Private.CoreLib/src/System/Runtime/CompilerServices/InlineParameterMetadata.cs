// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace System.Runtime.CompilerServices;

/// <summary>
/// Denotes the by-reference passing mode of a parameter in an inline-callable signature.
/// </summary>
public enum RefKind : byte
{
    None = 0,
    Ref = 1,
    Out = 2,
    In = 3,
    RefReadOnlyParameter = 4,
}

/// <summary>
/// Marks a static parameter-projection accessor on an inline-callable type, or allows a single-task call-site parameter to bind a zero-parameter callback.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
public sealed class InlineParameterAttribute : Attribute
{
    public InlineParameterAttribute() => RefKind = RefKind.None;

    public InlineParameterAttribute(RefKind refKind) => RefKind = refKind;

    public RefKind RefKind { get; }
}

/// <summary>
/// Describes a single parameter of a closed inline-callable type without reflection allocations.
/// </summary>
public readonly struct InlineParameterInfo
{
    public InlineParameterInfo(RefKind refKind) => RefKind = refKind;

    public RefKind RefKind { get; }
}

/// <summary>
/// Provides zero-allocation compile-time parameter metadata for closed and open generic inline-callable types.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public interface IInlineParameters
{
    static abstract int Length { get; }
    static abstract InlineParameterInfo Get(int index);
}

/// <summary>
/// Zero-sized view over the parameter metadata of an <see cref="IInlineParameters"/> callable type.
/// </summary>
public readonly struct InlineParameterList<TCallable>
    where TCallable : IInlineParameters, allows ref struct
{
    public int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
        get => TCallable.Length;
    }

    public InlineParameterInfo this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
        get => TCallable.Get(index);
    }
}
