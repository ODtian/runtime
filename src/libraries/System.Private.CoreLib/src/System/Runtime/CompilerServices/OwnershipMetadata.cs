// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace System.Runtime.CompilerServices;

/// <summary>
/// Marks a value type as non-copyable; values of this type must be moved or borrowed rather than implicitly copied.
/// </summary>
[AttributeUsage(AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
public sealed class NonCopyableAttribute : Attribute;

/// <summary>
/// Allows a generic type parameter to be substituted with a <see cref="NonCopyableAttribute"/> value type.
/// </summary>
[AttributeUsage(AttributeTargets.GenericParameter, AllowMultiple = false, Inherited = false)]
public sealed class AllowsNonCopyableAttribute : Attribute;

/// <summary>
/// Indicates that values of a <see cref="NonCopyableAttribute"/> struct must be explicitly disposed or moved before leaving scope.
/// </summary>
[AttributeUsage(AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
public sealed class MustDisposeAttribute : Attribute;

/// <summary>
/// Enables exclusive-borrow checking (aliasing XOR mutability) for copyable types within the annotated scope.
/// </summary>
[AttributeUsage(AttributeTargets.Struct | AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
public sealed class ExclusiveBorrowAttribute : Attribute;

/// <summary>
/// Restricts the borrow origin of a returned or output reference to the specified parameter names.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.ReturnValue | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
public sealed class BorrowFromAttribute : Attribute
{
    public BorrowFromAttribute(string parameterName)
    {
        ParameterNames = [parameterName];
    }

    public BorrowFromAttribute(params string[] parameterNames)
    {
        ParameterNames = parameterNames;
    }

    public string[] ParameterNames { get; }
}

/// <summary>
/// Provides explicit ownership transfer primitives for non-copyable and general values.
/// </summary>
public static class Ownership
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Move<[AllowsNonCopyable] T>(scoped ref T value) where T : allows ref struct
    {
        T result = value;
        value = default!;
        return result;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Swap<[AllowsNonCopyable] T>(scoped ref T a, scoped ref T b) where T : allows ref struct
    {
        T temp = a;
        a = b;
        b = temp;
    }
}
