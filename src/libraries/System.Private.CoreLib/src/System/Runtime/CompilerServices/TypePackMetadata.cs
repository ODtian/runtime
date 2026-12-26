// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices;

/// <summary>
/// Marks a generic type parameter as a variadic type pack parameter.
/// </summary>
[AttributeUsage(AttributeTargets.GenericParameter, AllowMultiple = false, Inherited = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class TypePackParameterAttribute : Attribute;

public interface ITypePackVisitor
{
    void Visit<T>(scoped ref T item) where T : allows ref struct;
}

public interface ITypePackReadOnlyVisitor
{
    void Visit<T>(scoped in T item) where T : allows ref struct;
}

public interface ITypePackTypeVisitor
{
    void Visit<T>() where T : allows ref struct;
}

public interface ITypePackIndexedVisitor
{
    void Visit<T>(int ordinal) where T : allows ref struct;
}

public interface ITypePackIndexedValueVisitor
{
    void Visit<T>(int ordinal, scoped ref T item) where T : allows ref struct;
}

public interface ITypePackIndexedReadOnlyVisitor
{
    void Visit<T>(int ordinal, scoped in T item) where T : allows ref struct;
}

public interface ITypePackMapper
{
    TOut Map<[ExactGenericParameter] TIn, [ExactGenericParameter] TOut>(int ordinal)
        where TIn : allows ref struct
        where TOut : allows ref struct;
}

public interface ITypePack<TSelf>
    where TSelf : allows ref struct
{
    static abstract int Length { get; }

    static abstract void ForEach<TVisitor>(scoped ref TSelf pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct;

    static abstract void ForEachReadOnly<TVisitor>(scoped in TSelf pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct;

    static abstract void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct;

    static abstract void ForEach<TVisitor>(scoped ref TSelf pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct;

    static abstract void ForEachReadOnly<TVisitor>(scoped in TSelf pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct;

    static abstract void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct;

    static abstract ref TElement ElementRef<[ExactGenericParameter] TElement>(ref TSelf pack, int ordinal)
        where TElement : allows ref struct;

    static abstract ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in TSelf pack, int ordinal)
        where TElement : allows ref struct;

    static abstract TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct;

    [EditorBrowsable(EditorBrowsableState.Never)]
    static virtual TSelf SelectCreate0()
        => throw new InvalidOperationException();

    [EditorBrowsable(EditorBrowsableState.Never)]
    static virtual TSelf SelectCreate1<[ExactGenericParameter] TSource1, TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => throw new InvalidOperationException();

    [EditorBrowsable(EditorBrowsableState.Never)]
    static virtual TSelf SelectCreate2<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => throw new InvalidOperationException();

    [EditorBrowsable(EditorBrowsableState.Never)]
    static virtual TSelf SelectCreate3<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => throw new InvalidOperationException();

    [EditorBrowsable(EditorBrowsableState.Never)]
    static virtual TSelf SelectCreate4<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => throw new InvalidOperationException();

    [EditorBrowsable(EditorBrowsableState.Never)]
    static virtual TSelf SelectCreate5<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        [ExactGenericParameter] TSource5,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TSource5 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => throw new InvalidOperationException();

    [EditorBrowsable(EditorBrowsableState.Never)]
    static virtual TSelf SelectCreate6<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        [ExactGenericParameter] TSource5,
        [ExactGenericParameter] TSource6,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TSource5 : allows ref struct
        where TSource6 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => throw new InvalidOperationException();

    [EditorBrowsable(EditorBrowsableState.Never)]
    static virtual TSelf SelectCreate7<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        [ExactGenericParameter] TSource5,
        [ExactGenericParameter] TSource6,
        [ExactGenericParameter] TSource7,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TSource5 : allows ref struct
        where TSource6 : allows ref struct
        where TSource7 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => throw new InvalidOperationException();

    [EditorBrowsable(EditorBrowsableState.Never)]
    static virtual TSelf SelectCreateRest<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        [ExactGenericParameter] TSource5,
        [ExactGenericParameter] TSource6,
        [ExactGenericParameter] TSource7,
        [ExactGenericParameter] TSourceRest,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TSource5 : allows ref struct
        where TSource6 : allows ref struct
        where TSource7 : allows ref struct
        where TSourceRest : ITypePack<TSourceRest>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => throw new InvalidOperationException();
}

public readonly struct TypePackEmpty : ITypePack<TypePackEmpty>
{
    public static int Length => 0;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePackEmpty pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePackEmpty pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePackEmpty pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePackEmpty pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref TypePackEmpty pack, int ordinal)
        where TElement : allows ref struct
        => throw new ArgumentOutOfRangeException(nameof(ordinal));

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in TypePackEmpty pack, int ordinal)
        where TElement : allows ref struct
        => throw new ArgumentOutOfRangeException(nameof(ordinal));

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate0();

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TypePackEmpty SelectCreate0()
        => default;
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<[ExactGenericParameter] T1> : ITypePack<TypePack<T1>>
{
    public T1 Item1;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TypePack(T1 item1)
    {
        Item1 = item1;
    }

    public static int Length => 1;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref TypePack<T1> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in TypePack<T1> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate1<T1, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TypePack<T1> SelectCreate1<[ExactGenericParameter] TSource1, TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new TypePack<T1>(mapper.Map<TSource1, T1>(offset));
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2> : ITypePack<TypePack<T1, T2>>
{
    public T1 Item1;
    public T2 Item2;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TypePack(T1 item1, T2 item2)
    {
        Item1 = item1;
        Item2 = item2;
    }

    public static int Length => 2;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1, T2> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
        visitor.Visit(offset + 1, ref pack.Item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1, T2> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
        visitor.Visit(offset + 1, in pack.Item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref TypePack<T1, T2> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in TypePack<T1, T2> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate2<T1, T2, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TypePack<T1, T2> SelectCreate2<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new TypePack<T1, T2>(
            mapper.Map<TSource1, T1>(offset),
            mapper.Map<TSource2, T2>(offset + 1));
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3> : ITypePack<TypePack<T1, T2, T3>>
{
    public T1 Item1;
    public T2 Item2;
    public T3 Item3;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TypePack(T1 item1, T2 item2, T3 item3)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
    }

    public static int Length => 3;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1, T2, T3> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
        visitor.Visit(offset + 1, ref pack.Item2);
        visitor.Visit(offset + 2, ref pack.Item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1, T2, T3> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
        visitor.Visit(offset + 1, in pack.Item2);
        visitor.Visit(offset + 2, in pack.Item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref TypePack<T1, T2, T3> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in TypePack<T1, T2, T3> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate3<T1, T2, T3, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TypePack<T1, T2, T3> SelectCreate3<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new TypePack<T1, T2, T3>(
            mapper.Map<TSource1, T1>(offset),
            mapper.Map<TSource2, T2>(offset + 1),
            mapper.Map<TSource3, T3>(offset + 2));
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4> : ITypePack<TypePack<T1, T2, T3, T4>>
{
    public T1 Item1;
    public T2 Item2;
    public T3 Item3;
    public T4 Item4;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TypePack(T1 item1, T2 item2, T3 item3, T4 item4)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
    }

    public static int Length => 4;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
        visitor.Visit(ref pack.Item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
        visitor.Visit(in pack.Item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
        visitor.Visit(offset + 1, ref pack.Item2);
        visitor.Visit(offset + 2, ref pack.Item3);
        visitor.Visit(offset + 3, ref pack.Item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
        visitor.Visit(offset + 1, in pack.Item2);
        visitor.Visit(offset + 2, in pack.Item3);
        visitor.Visit(offset + 3, in pack.Item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref TypePack<T1, T2, T3, T4> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in TypePack<T1, T2, T3, T4> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate4<T1, T2, T3, T4, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TypePack<T1, T2, T3, T4> SelectCreate4<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new TypePack<T1, T2, T3, T4>(
            mapper.Map<TSource1, T1>(offset),
            mapper.Map<TSource2, T2>(offset + 1),
            mapper.Map<TSource3, T3>(offset + 2),
            mapper.Map<TSource4, T4>(offset + 3));
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5> : ITypePack<TypePack<T1, T2, T3, T4, T5>>
{
    public T1 Item1;
    public T2 Item2;
    public T3 Item3;
    public T4 Item4;
    public T5 Item5;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TypePack(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
    }

    public static int Length => 5;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
        visitor.Visit(ref pack.Item4);
        visitor.Visit(ref pack.Item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
        visitor.Visit(in pack.Item4);
        visitor.Visit(in pack.Item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
        visitor.Visit(offset + 1, ref pack.Item2);
        visitor.Visit(offset + 2, ref pack.Item3);
        visitor.Visit(offset + 3, ref pack.Item4);
        visitor.Visit(offset + 4, ref pack.Item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
        visitor.Visit(offset + 1, in pack.Item2);
        visitor.Visit(offset + 2, in pack.Item3);
        visitor.Visit(offset + 3, in pack.Item4);
        visitor.Visit(offset + 4, in pack.Item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref TypePack<T1, T2, T3, T4, T5> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in TypePack<T1, T2, T3, T4, T5> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4));
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref Unsafe.AsRef(in pack.Item5));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate5<T1, T2, T3, T4, T5, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TypePack<T1, T2, T3, T4, T5> SelectCreate5<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        [ExactGenericParameter] TSource5,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TSource5 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new TypePack<T1, T2, T3, T4, T5>(
            mapper.Map<TSource1, T1>(offset),
            mapper.Map<TSource2, T2>(offset + 1),
            mapper.Map<TSource3, T3>(offset + 2),
            mapper.Map<TSource4, T4>(offset + 3),
            mapper.Map<TSource5, T5>(offset + 4));
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5,
    [ExactGenericParameter] T6> : ITypePack<TypePack<T1, T2, T3, T4, T5, T6>>
{
    public T1 Item1;
    public T2 Item2;
    public T3 Item3;
    public T4 Item4;
    public T5 Item5;
    public T6 Item6;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TypePack(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
    }

    public static int Length => 6;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
        visitor.Visit(ref pack.Item4);
        visitor.Visit(ref pack.Item5);
        visitor.Visit(ref pack.Item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
        visitor.Visit(in pack.Item4);
        visitor.Visit(in pack.Item5);
        visitor.Visit(in pack.Item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
        visitor.Visit<T6>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
        visitor.Visit(offset + 1, ref pack.Item2);
        visitor.Visit(offset + 2, ref pack.Item3);
        visitor.Visit(offset + 3, ref pack.Item4);
        visitor.Visit(offset + 4, ref pack.Item5);
        visitor.Visit(offset + 5, ref pack.Item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
        visitor.Visit(offset + 1, in pack.Item2);
        visitor.Visit(offset + 2, in pack.Item3);
        visitor.Visit(offset + 3, in pack.Item4);
        visitor.Visit(offset + 4, in pack.Item5);
        visitor.Visit(offset + 5, in pack.Item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
        visitor.Visit<T6>(offset + 5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref TypePack<T1, T2, T3, T4, T5, T6> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5);
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref pack.Item6);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in TypePack<T1, T2, T3, T4, T5, T6> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4));
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref Unsafe.AsRef(in pack.Item5));
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref Unsafe.AsRef(in pack.Item6));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate6<T1, T2, T3, T4, T5, T6, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TypePack<T1, T2, T3, T4, T5, T6> SelectCreate6<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        [ExactGenericParameter] TSource5,
        [ExactGenericParameter] TSource6,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TSource5 : allows ref struct
        where TSource6 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new TypePack<T1, T2, T3, T4, T5, T6>(
            mapper.Map<TSource1, T1>(offset),
            mapper.Map<TSource2, T2>(offset + 1),
            mapper.Map<TSource3, T3>(offset + 2),
            mapper.Map<TSource4, T4>(offset + 3),
            mapper.Map<TSource5, T5>(offset + 4),
            mapper.Map<TSource6, T6>(offset + 5));
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5,
    [ExactGenericParameter] T6,
    [ExactGenericParameter] T7> : ITypePack<TypePack<T1, T2, T3, T4, T5, T6, T7>>
{
    public T1 Item1;
    public T2 Item2;
    public T3 Item3;
    public T4 Item4;
    public T5 Item5;
    public T6 Item6;
    public T7 Item7;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TypePack(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
        Item7 = item7;
    }

    public static int Length => 7;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
        visitor.Visit(ref pack.Item4);
        visitor.Visit(ref pack.Item5);
        visitor.Visit(ref pack.Item6);
        visitor.Visit(ref pack.Item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
        visitor.Visit(in pack.Item4);
        visitor.Visit(in pack.Item5);
        visitor.Visit(in pack.Item6);
        visitor.Visit(in pack.Item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
        visitor.Visit<T6>();
        visitor.Visit<T7>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
        visitor.Visit(offset + 1, ref pack.Item2);
        visitor.Visit(offset + 2, ref pack.Item3);
        visitor.Visit(offset + 3, ref pack.Item4);
        visitor.Visit(offset + 4, ref pack.Item5);
        visitor.Visit(offset + 5, ref pack.Item6);
        visitor.Visit(offset + 6, ref pack.Item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
        visitor.Visit(offset + 1, in pack.Item2);
        visitor.Visit(offset + 2, in pack.Item3);
        visitor.Visit(offset + 3, in pack.Item4);
        visitor.Visit(offset + 4, in pack.Item5);
        visitor.Visit(offset + 5, in pack.Item6);
        visitor.Visit(offset + 6, in pack.Item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
        visitor.Visit<T6>(offset + 5);
        visitor.Visit<T7>(offset + 6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref TypePack<T1, T2, T3, T4, T5, T6, T7> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5);
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref pack.Item6);
            throw new InvalidCastException();
        }
        if (ordinal == 6)
        {
            if (typeof(T7) == typeof(TElement))
                return ref Unsafe.As<T7, TElement>(ref pack.Item7);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in TypePack<T1, T2, T3, T4, T5, T6, T7> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4));
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref Unsafe.AsRef(in pack.Item5));
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref Unsafe.AsRef(in pack.Item6));
            throw new InvalidCastException();
        }
        if (ordinal == 6)
        {
            if (typeof(T7) == typeof(TElement))
                return ref Unsafe.As<T7, TElement>(ref Unsafe.AsRef(in pack.Item7));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate7<T1, T2, T3, T4, T5, T6, T7, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TypePack<T1, T2, T3, T4, T5, T6, T7> SelectCreate7<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        [ExactGenericParameter] TSource5,
        [ExactGenericParameter] TSource6,
        [ExactGenericParameter] TSource7,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TSource5 : allows ref struct
        where TSource6 : allows ref struct
        where TSource7 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new TypePack<T1, T2, T3, T4, T5, T6, T7>(
            mapper.Map<TSource1, T1>(offset),
            mapper.Map<TSource2, T2>(offset + 1),
            mapper.Map<TSource3, T3>(offset + 2),
            mapper.Map<TSource4, T4>(offset + 3),
            mapper.Map<TSource5, T5>(offset + 4),
            mapper.Map<TSource6, T6>(offset + 5),
            mapper.Map<TSource7, T7>(offset + 6));
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5,
    [ExactGenericParameter] T6,
    [ExactGenericParameter] T7,
    [ExactGenericParameter] TRest> : ITypePack<TypePack<T1, T2, T3, T4, T5, T6, T7, TRest>>
    where TRest : ITypePack<TRest>
{
    public T1 Item1;
    public T2 Item2;
    public T3 Item3;
    public T4 Item4;
    public T5 Item5;
    public T6 Item6;
    public T7 Item7;
    public TRest Rest;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TypePack(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7, TRest rest)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
        Item7 = item7;
        Rest = rest;
    }

    public static int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => 7 + TRest.Length;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
        visitor.Visit(ref pack.Item4);
        visitor.Visit(ref pack.Item5);
        visitor.Visit(ref pack.Item6);
        visitor.Visit(ref pack.Item7);
        TRest.ForEach(ref pack.Rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
        visitor.Visit(in pack.Item4);
        visitor.Visit(in pack.Item5);
        visitor.Visit(in pack.Item6);
        visitor.Visit(in pack.Item7);
        TRest.ForEachReadOnly(in pack.Rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
        visitor.Visit<T6>();
        visitor.Visit<T7>();
        TRest.ForEachType(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
        visitor.Visit(offset + 1, ref pack.Item2);
        visitor.Visit(offset + 2, ref pack.Item3);
        visitor.Visit(offset + 3, ref pack.Item4);
        visitor.Visit(offset + 4, ref pack.Item5);
        visitor.Visit(offset + 5, ref pack.Item6);
        visitor.Visit(offset + 6, ref pack.Item7);
        TRest.ForEach(ref pack.Rest, ref visitor, offset + 7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
        visitor.Visit(offset + 1, in pack.Item2);
        visitor.Visit(offset + 2, in pack.Item3);
        visitor.Visit(offset + 3, in pack.Item4);
        visitor.Visit(offset + 4, in pack.Item5);
        visitor.Visit(offset + 5, in pack.Item6);
        visitor.Visit(offset + 6, in pack.Item7);
        TRest.ForEachReadOnly(in pack.Rest, ref visitor, offset + 7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
        visitor.Visit<T6>(offset + 5);
        visitor.Visit<T7>(offset + 6);
        TRest.ForEachType(ref visitor, offset + 7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref TypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5);
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref pack.Item6);
            throw new InvalidCastException();
        }
        if (ordinal == 6)
        {
            if (typeof(T7) == typeof(TElement))
                return ref Unsafe.As<T7, TElement>(ref pack.Item7);
            throw new InvalidCastException();
        }
        if (ordinal >= 7)
            return ref TRest.ElementRef<TElement>(ref pack.Rest, ordinal - 7);
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in TypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4));
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref Unsafe.AsRef(in pack.Item5));
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref Unsafe.AsRef(in pack.Item6));
            throw new InvalidCastException();
        }
        if (ordinal == 6)
        {
            if (typeof(T7) == typeof(TElement))
                return ref Unsafe.As<T7, TElement>(ref Unsafe.AsRef(in pack.Item7));
            throw new InvalidCastException();
        }
        if (ordinal >= 7)
            return ref TRest.ElementReadOnlyRef<TElement>(in pack.Rest, ordinal - 7);
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreateRest<T1, T2, T3, T4, T5, T6, T7, TRest, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TypePack<T1, T2, T3, T4, T5, T6, T7, TRest> SelectCreateRest<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        [ExactGenericParameter] TSource5,
        [ExactGenericParameter] TSource6,
        [ExactGenericParameter] TSource7,
        [ExactGenericParameter] TSourceRest,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TSource5 : allows ref struct
        where TSource6 : allows ref struct
        where TSource7 : allows ref struct
        where TSourceRest : ITypePack<TSourceRest>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new TypePack<T1, T2, T3, T4, T5, T6, T7, TRest>(
            mapper.Map<TSource1, T1>(offset),
            mapper.Map<TSource2, T2>(offset + 1),
            mapper.Map<TSource3, T3>(offset + 2),
            mapper.Map<TSource4, T4>(offset + 3),
            mapper.Map<TSource5, T5>(offset + 4),
            mapper.Map<TSource6, T6>(offset + 5),
            mapper.Map<TSource7, T7>(offset + 6),
            TSourceRest.Select<TRest, TMapper>(ref mapper, offset + 7));
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<[ExactGenericParameter] T1> : ITypePack<RefTypePack<T1>>
    where T1 : allows ref struct
{
    public T1 Item1;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefTypePack(T1 item1)
    {
        Item1 = item1;
    }

    public static int Length => 1;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefTypePack<T1> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefTypePack<T1> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate1<T1, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static RefTypePack<T1> SelectCreate1<[ExactGenericParameter] TSource1, TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new RefTypePack<T1>(mapper.Map<TSource1, T1>(offset));
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2> : ITypePack<RefTypePack<T1, T2>>
    where T1 : allows ref struct
    where T2 : allows ref struct
{
    public T1 Item1;
    public T2 Item2;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefTypePack(T1 item1, T2 item2)
    {
        Item1 = item1;
        Item2 = item2;
    }

    public static int Length => 2;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1, T2> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
        visitor.Visit(offset + 1, ref pack.Item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1, T2> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
        visitor.Visit(offset + 1, in pack.Item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefTypePack<T1, T2> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefTypePack<T1, T2> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate2<T1, T2, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static RefTypePack<T1, T2> SelectCreate2<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new RefTypePack<T1, T2>(
            mapper.Map<TSource1, T1>(offset),
            mapper.Map<TSource2, T2>(offset + 1));
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3> : ITypePack<RefTypePack<T1, T2, T3>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
{
    public T1 Item1;
    public T2 Item2;
    public T3 Item3;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefTypePack(T1 item1, T2 item2, T3 item3)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
    }

    public static int Length => 3;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1, T2, T3> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
        visitor.Visit(offset + 1, ref pack.Item2);
        visitor.Visit(offset + 2, ref pack.Item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1, T2, T3> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
        visitor.Visit(offset + 1, in pack.Item2);
        visitor.Visit(offset + 2, in pack.Item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefTypePack<T1, T2, T3> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefTypePack<T1, T2, T3> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate3<T1, T2, T3, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static RefTypePack<T1, T2, T3> SelectCreate3<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new RefTypePack<T1, T2, T3>(
            mapper.Map<TSource1, T1>(offset),
            mapper.Map<TSource2, T2>(offset + 1),
            mapper.Map<TSource3, T3>(offset + 2));
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4> : ITypePack<RefTypePack<T1, T2, T3, T4>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
{
    public T1 Item1;
    public T2 Item2;
    public T3 Item3;
    public T4 Item4;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefTypePack(T1 item1, T2 item2, T3 item3, T4 item4)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
    }

    public static int Length => 4;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
        visitor.Visit(ref pack.Item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
        visitor.Visit(in pack.Item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
        visitor.Visit(offset + 1, ref pack.Item2);
        visitor.Visit(offset + 2, ref pack.Item3);
        visitor.Visit(offset + 3, ref pack.Item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
        visitor.Visit(offset + 1, in pack.Item2);
        visitor.Visit(offset + 2, in pack.Item3);
        visitor.Visit(offset + 3, in pack.Item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefTypePack<T1, T2, T3, T4> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefTypePack<T1, T2, T3, T4> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate4<T1, T2, T3, T4, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static RefTypePack<T1, T2, T3, T4> SelectCreate4<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new RefTypePack<T1, T2, T3, T4>(
            mapper.Map<TSource1, T1>(offset),
            mapper.Map<TSource2, T2>(offset + 1),
            mapper.Map<TSource3, T3>(offset + 2),
            mapper.Map<TSource4, T4>(offset + 3));
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5> : ITypePack<RefTypePack<T1, T2, T3, T4, T5>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
    where T5 : allows ref struct
{
    public T1 Item1;
    public T2 Item2;
    public T3 Item3;
    public T4 Item4;
    public T5 Item5;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefTypePack(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
    }

    public static int Length => 5;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
        visitor.Visit(ref pack.Item4);
        visitor.Visit(ref pack.Item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
        visitor.Visit(in pack.Item4);
        visitor.Visit(in pack.Item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
        visitor.Visit(offset + 1, ref pack.Item2);
        visitor.Visit(offset + 2, ref pack.Item3);
        visitor.Visit(offset + 3, ref pack.Item4);
        visitor.Visit(offset + 4, ref pack.Item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
        visitor.Visit(offset + 1, in pack.Item2);
        visitor.Visit(offset + 2, in pack.Item3);
        visitor.Visit(offset + 3, in pack.Item4);
        visitor.Visit(offset + 4, in pack.Item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefTypePack<T1, T2, T3, T4, T5> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefTypePack<T1, T2, T3, T4, T5> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4));
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref Unsafe.AsRef(in pack.Item5));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate5<T1, T2, T3, T4, T5, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static RefTypePack<T1, T2, T3, T4, T5> SelectCreate5<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        [ExactGenericParameter] TSource5,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TSource5 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new RefTypePack<T1, T2, T3, T4, T5>(
            mapper.Map<TSource1, T1>(offset),
            mapper.Map<TSource2, T2>(offset + 1),
            mapper.Map<TSource3, T3>(offset + 2),
            mapper.Map<TSource4, T4>(offset + 3),
            mapper.Map<TSource5, T5>(offset + 4));
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5,
    [ExactGenericParameter] T6> : ITypePack<RefTypePack<T1, T2, T3, T4, T5, T6>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
    where T5 : allows ref struct
    where T6 : allows ref struct
{
    public T1 Item1;
    public T2 Item2;
    public T3 Item3;
    public T4 Item4;
    public T5 Item5;
    public T6 Item6;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefTypePack(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
    }

    public static int Length => 6;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
        visitor.Visit(ref pack.Item4);
        visitor.Visit(ref pack.Item5);
        visitor.Visit(ref pack.Item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
        visitor.Visit(in pack.Item4);
        visitor.Visit(in pack.Item5);
        visitor.Visit(in pack.Item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
        visitor.Visit<T6>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
        visitor.Visit(offset + 1, ref pack.Item2);
        visitor.Visit(offset + 2, ref pack.Item3);
        visitor.Visit(offset + 3, ref pack.Item4);
        visitor.Visit(offset + 4, ref pack.Item5);
        visitor.Visit(offset + 5, ref pack.Item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
        visitor.Visit(offset + 1, in pack.Item2);
        visitor.Visit(offset + 2, in pack.Item3);
        visitor.Visit(offset + 3, in pack.Item4);
        visitor.Visit(offset + 4, in pack.Item5);
        visitor.Visit(offset + 5, in pack.Item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
        visitor.Visit<T6>(offset + 5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefTypePack<T1, T2, T3, T4, T5, T6> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5);
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref pack.Item6);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefTypePack<T1, T2, T3, T4, T5, T6> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4));
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref Unsafe.AsRef(in pack.Item5));
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref Unsafe.AsRef(in pack.Item6));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate6<T1, T2, T3, T4, T5, T6, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static RefTypePack<T1, T2, T3, T4, T5, T6> SelectCreate6<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        [ExactGenericParameter] TSource5,
        [ExactGenericParameter] TSource6,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TSource5 : allows ref struct
        where TSource6 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new RefTypePack<T1, T2, T3, T4, T5, T6>(
            mapper.Map<TSource1, T1>(offset),
            mapper.Map<TSource2, T2>(offset + 1),
            mapper.Map<TSource3, T3>(offset + 2),
            mapper.Map<TSource4, T4>(offset + 3),
            mapper.Map<TSource5, T5>(offset + 4),
            mapper.Map<TSource6, T6>(offset + 5));
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5,
    [ExactGenericParameter] T6,
    [ExactGenericParameter] T7> : ITypePack<RefTypePack<T1, T2, T3, T4, T5, T6, T7>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
    where T5 : allows ref struct
    where T6 : allows ref struct
    where T7 : allows ref struct
{
    public T1 Item1;
    public T2 Item2;
    public T3 Item3;
    public T4 Item4;
    public T5 Item5;
    public T6 Item6;
    public T7 Item7;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefTypePack(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
        Item7 = item7;
    }

    public static int Length => 7;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
        visitor.Visit(ref pack.Item4);
        visitor.Visit(ref pack.Item5);
        visitor.Visit(ref pack.Item6);
        visitor.Visit(ref pack.Item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
        visitor.Visit(in pack.Item4);
        visitor.Visit(in pack.Item5);
        visitor.Visit(in pack.Item6);
        visitor.Visit(in pack.Item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
        visitor.Visit<T6>();
        visitor.Visit<T7>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
        visitor.Visit(offset + 1, ref pack.Item2);
        visitor.Visit(offset + 2, ref pack.Item3);
        visitor.Visit(offset + 3, ref pack.Item4);
        visitor.Visit(offset + 4, ref pack.Item5);
        visitor.Visit(offset + 5, ref pack.Item6);
        visitor.Visit(offset + 6, ref pack.Item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
        visitor.Visit(offset + 1, in pack.Item2);
        visitor.Visit(offset + 2, in pack.Item3);
        visitor.Visit(offset + 3, in pack.Item4);
        visitor.Visit(offset + 4, in pack.Item5);
        visitor.Visit(offset + 5, in pack.Item6);
        visitor.Visit(offset + 6, in pack.Item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
        visitor.Visit<T6>(offset + 5);
        visitor.Visit<T7>(offset + 6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefTypePack<T1, T2, T3, T4, T5, T6, T7> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5);
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref pack.Item6);
            throw new InvalidCastException();
        }
        if (ordinal == 6)
        {
            if (typeof(T7) == typeof(TElement))
                return ref Unsafe.As<T7, TElement>(ref pack.Item7);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefTypePack<T1, T2, T3, T4, T5, T6, T7> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4));
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref Unsafe.AsRef(in pack.Item5));
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref Unsafe.AsRef(in pack.Item6));
            throw new InvalidCastException();
        }
        if (ordinal == 6)
        {
            if (typeof(T7) == typeof(TElement))
                return ref Unsafe.As<T7, TElement>(ref Unsafe.AsRef(in pack.Item7));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate7<T1, T2, T3, T4, T5, T6, T7, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static RefTypePack<T1, T2, T3, T4, T5, T6, T7> SelectCreate7<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        [ExactGenericParameter] TSource5,
        [ExactGenericParameter] TSource6,
        [ExactGenericParameter] TSource7,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TSource5 : allows ref struct
        where TSource6 : allows ref struct
        where TSource7 : allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new RefTypePack<T1, T2, T3, T4, T5, T6, T7>(
            mapper.Map<TSource1, T1>(offset),
            mapper.Map<TSource2, T2>(offset + 1),
            mapper.Map<TSource3, T3>(offset + 2),
            mapper.Map<TSource4, T4>(offset + 3),
            mapper.Map<TSource5, T5>(offset + 4),
            mapper.Map<TSource6, T6>(offset + 5),
            mapper.Map<TSource7, T7>(offset + 6));
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5,
    [ExactGenericParameter] T6,
    [ExactGenericParameter] T7,
    [ExactGenericParameter] TRest> : ITypePack<RefTypePack<T1, T2, T3, T4, T5, T6, T7, TRest>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
    where T5 : allows ref struct
    where T6 : allows ref struct
    where T7 : allows ref struct
    where TRest : ITypePack<TRest>, allows ref struct
{
    public T1 Item1;
    public T2 Item2;
    public T3 Item3;
    public T4 Item4;
    public T5 Item5;
    public T6 Item6;
    public T7 Item7;
    public TRest Rest;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefTypePack(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7, TRest rest)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
        Item7 = item7;
        Rest = rest;
    }

    public static int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => 7 + TRest.Length;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
        visitor.Visit(ref pack.Item4);
        visitor.Visit(ref pack.Item5);
        visitor.Visit(ref pack.Item6);
        visitor.Visit(ref pack.Item7);
        TRest.ForEach(ref pack.Rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
        visitor.Visit(in pack.Item4);
        visitor.Visit(in pack.Item5);
        visitor.Visit(in pack.Item6);
        visitor.Visit(in pack.Item7);
        TRest.ForEachReadOnly(in pack.Rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
        visitor.Visit<T6>();
        visitor.Visit<T7>();
        TRest.ForEachType(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1);
        visitor.Visit(offset + 1, ref pack.Item2);
        visitor.Visit(offset + 2, ref pack.Item3);
        visitor.Visit(offset + 3, ref pack.Item4);
        visitor.Visit(offset + 4, ref pack.Item5);
        visitor.Visit(offset + 5, ref pack.Item6);
        visitor.Visit(offset + 6, ref pack.Item7);
        TRest.ForEach(ref pack.Rest, ref visitor, offset + 7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1);
        visitor.Visit(offset + 1, in pack.Item2);
        visitor.Visit(offset + 2, in pack.Item3);
        visitor.Visit(offset + 3, in pack.Item4);
        visitor.Visit(offset + 4, in pack.Item5);
        visitor.Visit(offset + 5, in pack.Item6);
        visitor.Visit(offset + 6, in pack.Item7);
        TRest.ForEachReadOnly(in pack.Rest, ref visitor, offset + 7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
        visitor.Visit<T6>(offset + 5);
        visitor.Visit<T7>(offset + 6);
        TRest.ForEachType(ref visitor, offset + 7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefTypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5);
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref pack.Item6);
            throw new InvalidCastException();
        }
        if (ordinal == 6)
        {
            if (typeof(T7) == typeof(TElement))
                return ref Unsafe.As<T7, TElement>(ref pack.Item7);
            throw new InvalidCastException();
        }
        if (ordinal >= 7)
            return ref TRest.ElementRef<TElement>(ref pack.Rest, ordinal - 7);
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefTypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4));
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref Unsafe.AsRef(in pack.Item5));
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref Unsafe.AsRef(in pack.Item6));
            throw new InvalidCastException();
        }
        if (ordinal == 6)
        {
            if (typeof(T7) == typeof(TElement))
                return ref Unsafe.As<T7, TElement>(ref Unsafe.AsRef(in pack.Item7));
            throw new InvalidCastException();
        }
        if (ordinal >= 7)
            return ref TRest.ElementReadOnlyRef<TElement>(in pack.Rest, ordinal - 7);
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreateRest<T1, T2, T3, T4, T5, T6, T7, TRest, TMapper>(ref mapper, offset);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static RefTypePack<T1, T2, T3, T4, T5, T6, T7, TRest> SelectCreateRest<
        [ExactGenericParameter] TSource1,
        [ExactGenericParameter] TSource2,
        [ExactGenericParameter] TSource3,
        [ExactGenericParameter] TSource4,
        [ExactGenericParameter] TSource5,
        [ExactGenericParameter] TSource6,
        [ExactGenericParameter] TSource7,
        [ExactGenericParameter] TSourceRest,
        TMapper>(scoped ref TMapper mapper, int offset)
        where TSource1 : allows ref struct
        where TSource2 : allows ref struct
        where TSource3 : allows ref struct
        where TSource4 : allows ref struct
        where TSource5 : allows ref struct
        where TSource6 : allows ref struct
        where TSource7 : allows ref struct
        where TSourceRest : ITypePack<TSourceRest>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => new RefTypePack<T1, T2, T3, T4, T5, T6, T7, TRest>(
            mapper.Map<TSource1, T1>(offset),
            mapper.Map<TSource2, T2>(offset + 1),
            mapper.Map<TSource3, T3>(offset + 2),
            mapper.Map<TSource4, T4>(offset + 3),
            mapper.Map<TSource5, T5>(offset + 4),
            mapper.Map<TSource6, T6>(offset + 5),
            mapper.Map<TSource7, T7>(offset + 6),
            TSourceRest.Select<TRest, TMapper>(ref mapper, offset + 7));
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<[ExactGenericParameter] T1> : ITypePack<RefPack<T1>>
    where T1 : allows ref struct
{
    public Ref<T1> Item1;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefPack(Ref<T1> item1)
    {
        Item1 = item1;
    }

    public static int Length => 1;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefPack<T1> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefPack<T1> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate1<T1, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2> : ITypePack<RefPack<T1, T2>>
    where T1 : allows ref struct
    where T2 : allows ref struct
{
    public Ref<T1> Item1;
    public Ref<T2> Item2;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefPack(Ref<T1> item1, Ref<T2> item2)
    {
        Item1 = item1;
        Item2 = item2;
    }

    public static int Length => 2;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1.Value);
        visitor.Visit(ref pack.Item2.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1, T2> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1.Value);
        visitor.Visit(offset + 1, ref pack.Item2.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1, T2> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
        visitor.Visit(offset + 1, in pack.Item2.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefPack<T1, T2> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2.Value);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefPack<T1, T2> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2.Value);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate2<T1, T2, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3> : ITypePack<RefPack<T1, T2, T3>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
{
    public Ref<T1> Item1;
    public Ref<T2> Item2;
    public Ref<T3> Item3;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefPack(Ref<T1> item1, Ref<T2> item2, Ref<T3> item3)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
    }

    public static int Length => 3;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1.Value);
        visitor.Visit(ref pack.Item2.Value);
        visitor.Visit(ref pack.Item3.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1, T2, T3> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1.Value);
        visitor.Visit(offset + 1, ref pack.Item2.Value);
        visitor.Visit(offset + 2, ref pack.Item3.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1, T2, T3> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
        visitor.Visit(offset + 1, in pack.Item2.Value);
        visitor.Visit(offset + 2, in pack.Item3.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefPack<T1, T2, T3> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3.Value);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefPack<T1, T2, T3> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3.Value);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate3<T1, T2, T3, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4> : ITypePack<RefPack<T1, T2, T3, T4>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
{
    public Ref<T1> Item1;
    public Ref<T2> Item2;
    public Ref<T3> Item3;
    public Ref<T4> Item4;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefPack(Ref<T1> item1, Ref<T2> item2, Ref<T3> item3, Ref<T4> item4)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
    }

    public static int Length => 4;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1.Value);
        visitor.Visit(ref pack.Item2.Value);
        visitor.Visit(ref pack.Item3.Value);
        visitor.Visit(ref pack.Item4.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
        visitor.Visit(in pack.Item4.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1.Value);
        visitor.Visit(offset + 1, ref pack.Item2.Value);
        visitor.Visit(offset + 2, ref pack.Item3.Value);
        visitor.Visit(offset + 3, ref pack.Item4.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
        visitor.Visit(offset + 1, in pack.Item2.Value);
        visitor.Visit(offset + 2, in pack.Item3.Value);
        visitor.Visit(offset + 3, in pack.Item4.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefPack<T1, T2, T3, T4> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4.Value);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefPack<T1, T2, T3, T4> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4.Value);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate4<T1, T2, T3, T4, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5> : ITypePack<RefPack<T1, T2, T3, T4, T5>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
    where T5 : allows ref struct
{
    public Ref<T1> Item1;
    public Ref<T2> Item2;
    public Ref<T3> Item3;
    public Ref<T4> Item4;
    public Ref<T5> Item5;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefPack(Ref<T1> item1, Ref<T2> item2, Ref<T3> item3, Ref<T4> item4, Ref<T5> item5)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
    }

    public static int Length => 5;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1.Value);
        visitor.Visit(ref pack.Item2.Value);
        visitor.Visit(ref pack.Item3.Value);
        visitor.Visit(ref pack.Item4.Value);
        visitor.Visit(ref pack.Item5.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
        visitor.Visit(in pack.Item4.Value);
        visitor.Visit(in pack.Item5.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1.Value);
        visitor.Visit(offset + 1, ref pack.Item2.Value);
        visitor.Visit(offset + 2, ref pack.Item3.Value);
        visitor.Visit(offset + 3, ref pack.Item4.Value);
        visitor.Visit(offset + 4, ref pack.Item5.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
        visitor.Visit(offset + 1, in pack.Item2.Value);
        visitor.Visit(offset + 2, in pack.Item3.Value);
        visitor.Visit(offset + 3, in pack.Item4.Value);
        visitor.Visit(offset + 4, in pack.Item5.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefPack<T1, T2, T3, T4, T5> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5.Value);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefPack<T1, T2, T3, T4, T5> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5.Value);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate5<T1, T2, T3, T4, T5, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5,
    [ExactGenericParameter] T6> : ITypePack<RefPack<T1, T2, T3, T4, T5, T6>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
    where T5 : allows ref struct
    where T6 : allows ref struct
{
    public Ref<T1> Item1;
    public Ref<T2> Item2;
    public Ref<T3> Item3;
    public Ref<T4> Item4;
    public Ref<T5> Item5;
    public Ref<T6> Item6;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefPack(Ref<T1> item1, Ref<T2> item2, Ref<T3> item3, Ref<T4> item4, Ref<T5> item5, Ref<T6> item6)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
    }

    public static int Length => 6;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1.Value);
        visitor.Visit(ref pack.Item2.Value);
        visitor.Visit(ref pack.Item3.Value);
        visitor.Visit(ref pack.Item4.Value);
        visitor.Visit(ref pack.Item5.Value);
        visitor.Visit(ref pack.Item6.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
        visitor.Visit(in pack.Item4.Value);
        visitor.Visit(in pack.Item5.Value);
        visitor.Visit(in pack.Item6.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
        visitor.Visit<T6>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1.Value);
        visitor.Visit(offset + 1, ref pack.Item2.Value);
        visitor.Visit(offset + 2, ref pack.Item3.Value);
        visitor.Visit(offset + 3, ref pack.Item4.Value);
        visitor.Visit(offset + 4, ref pack.Item5.Value);
        visitor.Visit(offset + 5, ref pack.Item6.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
        visitor.Visit(offset + 1, in pack.Item2.Value);
        visitor.Visit(offset + 2, in pack.Item3.Value);
        visitor.Visit(offset + 3, in pack.Item4.Value);
        visitor.Visit(offset + 4, in pack.Item5.Value);
        visitor.Visit(offset + 5, in pack.Item6.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
        visitor.Visit<T6>(offset + 5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefPack<T1, T2, T3, T4, T5, T6> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref pack.Item6.Value);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefPack<T1, T2, T3, T4, T5, T6> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref pack.Item6.Value);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate6<T1, T2, T3, T4, T5, T6, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5,
    [ExactGenericParameter] T6,
    [ExactGenericParameter] T7> : ITypePack<RefPack<T1, T2, T3, T4, T5, T6, T7>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
    where T5 : allows ref struct
    where T6 : allows ref struct
    where T7 : allows ref struct
{
    public Ref<T1> Item1;
    public Ref<T2> Item2;
    public Ref<T3> Item3;
    public Ref<T4> Item4;
    public Ref<T5> Item5;
    public Ref<T6> Item6;
    public Ref<T7> Item7;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefPack(Ref<T1> item1, Ref<T2> item2, Ref<T3> item3, Ref<T4> item4, Ref<T5> item5, Ref<T6> item6, Ref<T7> item7)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
        Item7 = item7;
    }

    public static int Length => 7;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1.Value);
        visitor.Visit(ref pack.Item2.Value);
        visitor.Visit(ref pack.Item3.Value);
        visitor.Visit(ref pack.Item4.Value);
        visitor.Visit(ref pack.Item5.Value);
        visitor.Visit(ref pack.Item6.Value);
        visitor.Visit(ref pack.Item7.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
        visitor.Visit(in pack.Item4.Value);
        visitor.Visit(in pack.Item5.Value);
        visitor.Visit(in pack.Item6.Value);
        visitor.Visit(in pack.Item7.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
        visitor.Visit<T6>();
        visitor.Visit<T7>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1.Value);
        visitor.Visit(offset + 1, ref pack.Item2.Value);
        visitor.Visit(offset + 2, ref pack.Item3.Value);
        visitor.Visit(offset + 3, ref pack.Item4.Value);
        visitor.Visit(offset + 4, ref pack.Item5.Value);
        visitor.Visit(offset + 5, ref pack.Item6.Value);
        visitor.Visit(offset + 6, ref pack.Item7.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
        visitor.Visit(offset + 1, in pack.Item2.Value);
        visitor.Visit(offset + 2, in pack.Item3.Value);
        visitor.Visit(offset + 3, in pack.Item4.Value);
        visitor.Visit(offset + 4, in pack.Item5.Value);
        visitor.Visit(offset + 5, in pack.Item6.Value);
        visitor.Visit(offset + 6, in pack.Item7.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
        visitor.Visit<T6>(offset + 5);
        visitor.Visit<T7>(offset + 6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefPack<T1, T2, T3, T4, T5, T6, T7> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref pack.Item6.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 6)
        {
            if (typeof(T7) == typeof(TElement))
                return ref Unsafe.As<T7, TElement>(ref pack.Item7.Value);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefPack<T1, T2, T3, T4, T5, T6, T7> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref pack.Item6.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 6)
        {
            if (typeof(T7) == typeof(TElement))
                return ref Unsafe.As<T7, TElement>(ref pack.Item7.Value);
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate7<T1, T2, T3, T4, T5, T6, T7, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5,
    [ExactGenericParameter] T6,
    [ExactGenericParameter] T7,
    [ExactGenericParameter] TRest> : ITypePack<RefPack<T1, T2, T3, T4, T5, T6, T7, TRest>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
    where T5 : allows ref struct
    where T6 : allows ref struct
    where T7 : allows ref struct
    where TRest : ITypePack<TRest>, allows ref struct
{
    public Ref<T1> Item1;
    public Ref<T2> Item2;
    public Ref<T3> Item3;
    public Ref<T4> Item4;
    public Ref<T5> Item5;
    public Ref<T6> Item6;
    public Ref<T7> Item7;
    public TRest Rest;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefPack(Ref<T1> item1, Ref<T2> item2, Ref<T3> item3, Ref<T4> item4, Ref<T5> item5, Ref<T6> item6, Ref<T7> item7, TRest rest)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
        Item7 = item7;
        Rest = rest;
    }

    public static int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => 7 + TRest.Length;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1.Value);
        visitor.Visit(ref pack.Item2.Value);
        visitor.Visit(ref pack.Item3.Value);
        visitor.Visit(ref pack.Item4.Value);
        visitor.Visit(ref pack.Item5.Value);
        visitor.Visit(ref pack.Item6.Value);
        visitor.Visit(ref pack.Item7.Value);
        TRest.ForEach(ref pack.Rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
        visitor.Visit(in pack.Item4.Value);
        visitor.Visit(in pack.Item5.Value);
        visitor.Visit(in pack.Item6.Value);
        visitor.Visit(in pack.Item7.Value);
        TRest.ForEachReadOnly(in pack.Rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
        visitor.Visit<T6>();
        visitor.Visit<T7>();
        TRest.ForEachType(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        visitor.Visit(offset, ref pack.Item1.Value);
        visitor.Visit(offset + 1, ref pack.Item2.Value);
        visitor.Visit(offset + 2, ref pack.Item3.Value);
        visitor.Visit(offset + 3, ref pack.Item4.Value);
        visitor.Visit(offset + 4, ref pack.Item5.Value);
        visitor.Visit(offset + 5, ref pack.Item6.Value);
        visitor.Visit(offset + 6, ref pack.Item7.Value);
        TRest.ForEach(ref pack.Rest, ref visitor, offset + 7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
        visitor.Visit(offset + 1, in pack.Item2.Value);
        visitor.Visit(offset + 2, in pack.Item3.Value);
        visitor.Visit(offset + 3, in pack.Item4.Value);
        visitor.Visit(offset + 4, in pack.Item5.Value);
        visitor.Visit(offset + 5, in pack.Item6.Value);
        visitor.Visit(offset + 6, in pack.Item7.Value);
        TRest.ForEachReadOnly(in pack.Rest, ref visitor, offset + 7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
        visitor.Visit<T6>(offset + 5);
        visitor.Visit<T7>(offset + 6);
        TRest.ForEachType(ref visitor, offset + 7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref RefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref pack.Item6.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 6)
        {
            if (typeof(T7) == typeof(TElement))
                return ref Unsafe.As<T7, TElement>(ref pack.Item7.Value);
            throw new InvalidCastException();
        }
        if (ordinal >= 7)
            return ref TRest.ElementRef<TElement>(ref pack.Rest, ordinal - 7);
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in RefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref pack.Item1.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref pack.Item2.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref pack.Item3.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref pack.Item4.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref pack.Item5.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref pack.Item6.Value);
            throw new InvalidCastException();
        }
        if (ordinal == 6)
        {
            if (typeof(T7) == typeof(TElement))
                return ref Unsafe.As<T7, TElement>(ref pack.Item7.Value);
            throw new InvalidCastException();
        }
        if (ordinal >= 7)
            return ref TRest.ElementReadOnlyRef<TElement>(in pack.Rest, ordinal - 7);
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreateRest<T1, T2, T3, T4, T5, T6, T7, TRest, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<[ExactGenericParameter] T1> : ITypePack<ReadOnlyRefPack<T1>>
    where T1 : allows ref struct
{
    public ReadOnlyRef<T1> Item1;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyRefPack(ReadOnlyRef<T1> item1)
    {
        Item1 = item1;
    }

    public static int Length => 1;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref ReadOnlyRefPack<T1> pack, int ordinal)
        where TElement : allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in ReadOnlyRefPack<T1> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1.Value));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate1<T1, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2> : ITypePack<ReadOnlyRefPack<T1, T2>>
    where T1 : allows ref struct
    where T2 : allows ref struct
{
    public ReadOnlyRef<T1> Item1;
    public ReadOnlyRef<T2> Item2;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyRefPack(ReadOnlyRef<T1> item1, ReadOnlyRef<T2> item2)
    {
        Item1 = item1;
        Item2 = item2;
    }

    public static int Length => 2;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1, T2> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1, T2> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
        visitor.Visit(offset + 1, in pack.Item2.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref ReadOnlyRefPack<T1, T2> pack, int ordinal)
        where TElement : allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in ReadOnlyRefPack<T1, T2> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2.Value));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate2<T1, T2, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3> : ITypePack<ReadOnlyRefPack<T1, T2, T3>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
{
    public ReadOnlyRef<T1> Item1;
    public ReadOnlyRef<T2> Item2;
    public ReadOnlyRef<T3> Item3;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyRefPack(ReadOnlyRef<T1> item1, ReadOnlyRef<T2> item2, ReadOnlyRef<T3> item3)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
    }

    public static int Length => 3;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
        visitor.Visit(offset + 1, in pack.Item2.Value);
        visitor.Visit(offset + 2, in pack.Item3.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref ReadOnlyRefPack<T1, T2, T3> pack, int ordinal)
        where TElement : allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in ReadOnlyRefPack<T1, T2, T3> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3.Value));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate3<T1, T2, T3, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4> : ITypePack<ReadOnlyRefPack<T1, T2, T3, T4>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
{
    public ReadOnlyRef<T1> Item1;
    public ReadOnlyRef<T2> Item2;
    public ReadOnlyRef<T3> Item3;
    public ReadOnlyRef<T4> Item4;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyRefPack(ReadOnlyRef<T1> item1, ReadOnlyRef<T2> item2, ReadOnlyRef<T3> item3, ReadOnlyRef<T4> item4)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
    }

    public static int Length => 4;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
        visitor.Visit(in pack.Item4.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
        visitor.Visit(offset + 1, in pack.Item2.Value);
        visitor.Visit(offset + 2, in pack.Item3.Value);
        visitor.Visit(offset + 3, in pack.Item4.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref ReadOnlyRefPack<T1, T2, T3, T4> pack, int ordinal)
        where TElement : allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in ReadOnlyRefPack<T1, T2, T3, T4> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4.Value));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate4<T1, T2, T3, T4, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5> : ITypePack<ReadOnlyRefPack<T1, T2, T3, T4, T5>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
    where T5 : allows ref struct
{
    public ReadOnlyRef<T1> Item1;
    public ReadOnlyRef<T2> Item2;
    public ReadOnlyRef<T3> Item3;
    public ReadOnlyRef<T4> Item4;
    public ReadOnlyRef<T5> Item5;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyRefPack(ReadOnlyRef<T1> item1, ReadOnlyRef<T2> item2, ReadOnlyRef<T3> item3, ReadOnlyRef<T4> item4, ReadOnlyRef<T5> item5)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
    }

    public static int Length => 5;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
        visitor.Visit(in pack.Item4.Value);
        visitor.Visit(in pack.Item5.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
        visitor.Visit(offset + 1, in pack.Item2.Value);
        visitor.Visit(offset + 2, in pack.Item3.Value);
        visitor.Visit(offset + 3, in pack.Item4.Value);
        visitor.Visit(offset + 4, in pack.Item5.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref ReadOnlyRefPack<T1, T2, T3, T4, T5> pack, int ordinal)
        where TElement : allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in ReadOnlyRefPack<T1, T2, T3, T4, T5> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref Unsafe.AsRef(in pack.Item5.Value));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate5<T1, T2, T3, T4, T5, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5,
    [ExactGenericParameter] T6> : ITypePack<ReadOnlyRefPack<T1, T2, T3, T4, T5, T6>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
    where T5 : allows ref struct
    where T6 : allows ref struct
{
    public ReadOnlyRef<T1> Item1;
    public ReadOnlyRef<T2> Item2;
    public ReadOnlyRef<T3> Item3;
    public ReadOnlyRef<T4> Item4;
    public ReadOnlyRef<T5> Item5;
    public ReadOnlyRef<T6> Item6;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyRefPack(ReadOnlyRef<T1> item1, ReadOnlyRef<T2> item2, ReadOnlyRef<T3> item3, ReadOnlyRef<T4> item4, ReadOnlyRef<T5> item5, ReadOnlyRef<T6> item6)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
    }

    public static int Length => 6;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
        visitor.Visit(in pack.Item4.Value);
        visitor.Visit(in pack.Item5.Value);
        visitor.Visit(in pack.Item6.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
        visitor.Visit<T6>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
        visitor.Visit(offset + 1, in pack.Item2.Value);
        visitor.Visit(offset + 2, in pack.Item3.Value);
        visitor.Visit(offset + 3, in pack.Item4.Value);
        visitor.Visit(offset + 4, in pack.Item5.Value);
        visitor.Visit(offset + 5, in pack.Item6.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
        visitor.Visit<T6>(offset + 5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6> pack, int ordinal)
        where TElement : allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref Unsafe.AsRef(in pack.Item5.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref Unsafe.AsRef(in pack.Item6.Value));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate6<T1, T2, T3, T4, T5, T6, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5,
    [ExactGenericParameter] T6,
    [ExactGenericParameter] T7> : ITypePack<ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
    where T5 : allows ref struct
    where T6 : allows ref struct
    where T7 : allows ref struct
{
    public ReadOnlyRef<T1> Item1;
    public ReadOnlyRef<T2> Item2;
    public ReadOnlyRef<T3> Item3;
    public ReadOnlyRef<T4> Item4;
    public ReadOnlyRef<T5> Item5;
    public ReadOnlyRef<T6> Item6;
    public ReadOnlyRef<T7> Item7;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyRefPack(ReadOnlyRef<T1> item1, ReadOnlyRef<T2> item2, ReadOnlyRef<T3> item3, ReadOnlyRef<T4> item4, ReadOnlyRef<T5> item5, ReadOnlyRef<T6> item6, ReadOnlyRef<T7> item7)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
        Item7 = item7;
    }

    public static int Length => 7;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
        visitor.Visit(in pack.Item4.Value);
        visitor.Visit(in pack.Item5.Value);
        visitor.Visit(in pack.Item6.Value);
        visitor.Visit(in pack.Item7.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
        visitor.Visit<T6>();
        visitor.Visit<T7>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
        visitor.Visit(offset + 1, in pack.Item2.Value);
        visitor.Visit(offset + 2, in pack.Item3.Value);
        visitor.Visit(offset + 3, in pack.Item4.Value);
        visitor.Visit(offset + 4, in pack.Item5.Value);
        visitor.Visit(offset + 5, in pack.Item6.Value);
        visitor.Visit(offset + 6, in pack.Item7.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
        visitor.Visit<T6>(offset + 5);
        visitor.Visit<T7>(offset + 6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7> pack, int ordinal)
        where TElement : allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref Unsafe.AsRef(in pack.Item5.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref Unsafe.AsRef(in pack.Item6.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 6)
        {
            if (typeof(T7) == typeof(TElement))
                return ref Unsafe.As<T7, TElement>(ref Unsafe.AsRef(in pack.Item7.Value));
            throw new InvalidCastException();
        }
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreate7<T1, T2, T3, T4, T5, T6, T7, TMapper>(ref mapper, offset);
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<
    [ExactGenericParameter] T1,
    [ExactGenericParameter] T2,
    [ExactGenericParameter] T3,
    [ExactGenericParameter] T4,
    [ExactGenericParameter] T5,
    [ExactGenericParameter] T6,
    [ExactGenericParameter] T7,
    [ExactGenericParameter] TRest> : ITypePack<ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7, TRest>>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
    where T5 : allows ref struct
    where T6 : allows ref struct
    where T7 : allows ref struct
    where TRest : ITypePack<TRest>, allows ref struct
{
    public ReadOnlyRef<T1> Item1;
    public ReadOnlyRef<T2> Item2;
    public ReadOnlyRef<T3> Item3;
    public ReadOnlyRef<T4> Item4;
    public ReadOnlyRef<T5> Item5;
    public ReadOnlyRef<T6> Item6;
    public ReadOnlyRef<T7> Item7;
    public TRest Rest;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyRefPack(ReadOnlyRef<T1> item1, ReadOnlyRef<T2> item2, ReadOnlyRef<T3> item3, ReadOnlyRef<T4> item4, ReadOnlyRef<T5> item5, ReadOnlyRef<T6> item6, ReadOnlyRef<T7> item7, TRest rest)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
        Item7 = item7;
        Rest = rest;
    }

    public static int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => 7 + TRest.Length;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
        visitor.Visit(in pack.Item4.Value);
        visitor.Visit(in pack.Item5.Value);
        visitor.Visit(in pack.Item6.Value);
        visitor.Visit(in pack.Item7.Value);
        TRest.ForEachReadOnly(in pack.Rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
        visitor.Visit<T6>();
        visitor.Visit<T7>();
        TRest.ForEachType(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedValueVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(offset, in pack.Item1.Value);
        visitor.Visit(offset + 1, in pack.Item2.Value);
        visitor.Visit(offset + 2, in pack.Item3.Value);
        visitor.Visit(offset + 3, in pack.Item4.Value);
        visitor.Visit(offset + 4, in pack.Item5.Value);
        visitor.Visit(offset + 5, in pack.Item6.Value);
        visitor.Visit(offset + 6, in pack.Item7.Value);
        TRest.ForEachReadOnly(in pack.Rest, ref visitor, offset + 7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<TVisitor>(scoped ref TVisitor visitor, int offset)
        where TVisitor : ITypePackIndexedVisitor, allows ref struct
    {
        visitor.Visit<T1>(offset);
        visitor.Visit<T2>(offset + 1);
        visitor.Visit<T3>(offset + 2);
        visitor.Visit<T4>(offset + 3);
        visitor.Visit<T5>(offset + 4);
        visitor.Visit<T6>(offset + 5);
        visitor.Visit<T7>(offset + 6);
        TRest.ForEachType(ref visitor, offset + 7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref TElement ElementRef<[ExactGenericParameter] TElement>(ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, int ordinal)
        where TElement : allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static ref readonly TElement ElementReadOnlyRef<[ExactGenericParameter] TElement>(in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, int ordinal)
        where TElement : allows ref struct
    {
        if (ordinal == 0)
        {
            if (typeof(T1) == typeof(TElement))
                return ref Unsafe.As<T1, TElement>(ref Unsafe.AsRef(in pack.Item1.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 1)
        {
            if (typeof(T2) == typeof(TElement))
                return ref Unsafe.As<T2, TElement>(ref Unsafe.AsRef(in pack.Item2.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 2)
        {
            if (typeof(T3) == typeof(TElement))
                return ref Unsafe.As<T3, TElement>(ref Unsafe.AsRef(in pack.Item3.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 3)
        {
            if (typeof(T4) == typeof(TElement))
                return ref Unsafe.As<T4, TElement>(ref Unsafe.AsRef(in pack.Item4.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 4)
        {
            if (typeof(T5) == typeof(TElement))
                return ref Unsafe.As<T5, TElement>(ref Unsafe.AsRef(in pack.Item5.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 5)
        {
            if (typeof(T6) == typeof(TElement))
                return ref Unsafe.As<T6, TElement>(ref Unsafe.AsRef(in pack.Item6.Value));
            throw new InvalidCastException();
        }
        if (ordinal == 6)
        {
            if (typeof(T7) == typeof(TElement))
                return ref Unsafe.As<T7, TElement>(ref Unsafe.AsRef(in pack.Item7.Value));
            throw new InvalidCastException();
        }
        if (ordinal >= 7)
            return ref TRest.ElementReadOnlyRef<TElement>(in pack.Rest, ordinal - 7);
        throw new ArgumentOutOfRangeException(nameof(ordinal));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static TResult Select<TResult, TMapper>(scoped ref TMapper mapper, int offset)
        where TResult : ITypePack<TResult>, allows ref struct
        where TMapper : ITypePackMapper, allows ref struct
        => TResult.SelectCreateRest<T1, T2, T3, T4, T5, T6, T7, TRest, TMapper>(ref mapper, offset);
}
