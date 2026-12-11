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
}
