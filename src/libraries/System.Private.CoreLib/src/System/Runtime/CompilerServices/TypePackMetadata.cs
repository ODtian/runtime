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
    void Visit<[AllowsNonCopyable] T>(scoped ref T item) where T : allows ref struct;
}

public interface ITypePackReadOnlyVisitor
{
    void Visit<[AllowsNonCopyable] T>(scoped in T item) where T : allows ref struct;
}

public interface ITypePackWitnessVisitor
{
    void Visit<[AllowsNonCopyable] T, [ExactGenericParameter, AllowsNonCopyable] TWitness>(scoped ref T item)
        where T : allows ref struct
        where TWitness : allows ref struct;
}

public interface ITypePackReadOnlyWitnessVisitor
{
    void Visit<[AllowsNonCopyable] T, [ExactGenericParameter, AllowsNonCopyable] TWitness>(scoped in T item)
        where T : allows ref struct
        where TWitness : allows ref struct;
}

public interface ITypePackTypeVisitor
{
    void Visit<[AllowsNonCopyable] T>() where T : allows ref struct;
}

public interface ITypePackTypeWitnessVisitor
{
    void Visit<[AllowsNonCopyable] T, [ExactGenericParameter, AllowsNonCopyable] TWitness>()
        where T : allows ref struct
        where TWitness : allows ref struct;
}

/// <summary>
/// Provides statically devirtualized shape-matched zip dispatch between a data type pack and a parallel witness type pack.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public interface ITypePackWitness
{
    static virtual void Zip0() => throw new InvalidOperationException();

    static virtual void Zip1<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [AllowsNonCopyable] TVisitor>(
        scoped ref T1 item1, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void Zip2<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [AllowsNonCopyable] TVisitor>(
        scoped ref T1 item1, scoped ref T2 item2, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void Zip3<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [AllowsNonCopyable] TVisitor>(
        scoped ref T1 item1, scoped ref T2 item2, scoped ref T3 item3, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void Zip4<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [AllowsNonCopyable] TVisitor>(
        scoped ref T1 item1, scoped ref T2 item2, scoped ref T3 item3, scoped ref T4 item4, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void Zip5<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [ExactGenericParameter, AllowsNonCopyable] T5,
        [AllowsNonCopyable] TVisitor>(
        scoped ref T1 item1, scoped ref T2 item2, scoped ref T3 item3, scoped ref T4 item4, scoped ref T5 item5, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where T5 : allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void Zip6<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [ExactGenericParameter, AllowsNonCopyable] T5,
        [ExactGenericParameter, AllowsNonCopyable] T6,
        [AllowsNonCopyable] TVisitor>(
        scoped ref T1 item1, scoped ref T2 item2, scoped ref T3 item3, scoped ref T4 item4, scoped ref T5 item5, scoped ref T6 item6, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where T5 : allows ref struct
        where T6 : allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void Zip7<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [ExactGenericParameter, AllowsNonCopyable] T5,
        [ExactGenericParameter, AllowsNonCopyable] T6,
        [ExactGenericParameter, AllowsNonCopyable] T7,
        [AllowsNonCopyable] TVisitor>(
        scoped ref T1 item1, scoped ref T2 item2, scoped ref T3 item3, scoped ref T4 item4, scoped ref T5 item5, scoped ref T6 item6, scoped ref T7 item7, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where T5 : allows ref struct
        where T6 : allows ref struct
        where T7 : allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipRest<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [ExactGenericParameter, AllowsNonCopyable] T5,
        [ExactGenericParameter, AllowsNonCopyable] T6,
        [ExactGenericParameter, AllowsNonCopyable] T7,
        [ExactGenericParameter, AllowsNonCopyable] TRest,
        [AllowsNonCopyable] TVisitor>(
        scoped ref T1 item1, scoped ref T2 item2, scoped ref T3 item3, scoped ref T4 item4, scoped ref T5 item5, scoped ref T6 item6, scoped ref T7 item7, scoped ref TRest rest, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where T5 : allows ref struct
        where T6 : allows ref struct
        where T7 : allows ref struct
        where TRest : ITypePack<TRest>, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipReadOnly1<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [AllowsNonCopyable] TVisitor>(
        scoped in T1 item1, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipReadOnly2<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [AllowsNonCopyable] TVisitor>(
        scoped in T1 item1, scoped in T2 item2, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipReadOnly3<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [AllowsNonCopyable] TVisitor>(
        scoped in T1 item1, scoped in T2 item2, scoped in T3 item3, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipReadOnly4<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [AllowsNonCopyable] TVisitor>(
        scoped in T1 item1, scoped in T2 item2, scoped in T3 item3, scoped in T4 item4, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipReadOnly5<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [ExactGenericParameter, AllowsNonCopyable] T5,
        [AllowsNonCopyable] TVisitor>(
        scoped in T1 item1, scoped in T2 item2, scoped in T3 item3, scoped in T4 item4, scoped in T5 item5, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where T5 : allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipReadOnly6<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [ExactGenericParameter, AllowsNonCopyable] T5,
        [ExactGenericParameter, AllowsNonCopyable] T6,
        [AllowsNonCopyable] TVisitor>(
        scoped in T1 item1, scoped in T2 item2, scoped in T3 item3, scoped in T4 item4, scoped in T5 item5, scoped in T6 item6, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where T5 : allows ref struct
        where T6 : allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipReadOnly7<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [ExactGenericParameter, AllowsNonCopyable] T5,
        [ExactGenericParameter, AllowsNonCopyable] T6,
        [ExactGenericParameter, AllowsNonCopyable] T7,
        [AllowsNonCopyable] TVisitor>(
        scoped in T1 item1, scoped in T2 item2, scoped in T3 item3, scoped in T4 item4, scoped in T5 item5, scoped in T6 item6, scoped in T7 item7, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where T5 : allows ref struct
        where T6 : allows ref struct
        where T7 : allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipReadOnlyRest<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [ExactGenericParameter, AllowsNonCopyable] T5,
        [ExactGenericParameter, AllowsNonCopyable] T6,
        [ExactGenericParameter, AllowsNonCopyable] T7,
        [ExactGenericParameter, AllowsNonCopyable] TRest,
        [AllowsNonCopyable] TVisitor>(
        scoped in T1 item1, scoped in T2 item2, scoped in T3 item3, scoped in T4 item4, scoped in T5 item5, scoped in T6 item6, scoped in T7 item7, scoped in TRest rest, scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where T5 : allows ref struct
        where T6 : allows ref struct
        where T7 : allows ref struct
        where TRest : ITypePack<TRest>, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipType1<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipType2<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipType3<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipType4<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipType5<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [ExactGenericParameter, AllowsNonCopyable] T5,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where T5 : allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipType6<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [ExactGenericParameter, AllowsNonCopyable] T5,
        [ExactGenericParameter, AllowsNonCopyable] T6,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where T5 : allows ref struct
        where T6 : allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipType7<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [ExactGenericParameter, AllowsNonCopyable] T5,
        [ExactGenericParameter, AllowsNonCopyable] T6,
        [ExactGenericParameter, AllowsNonCopyable] T7,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where T5 : allows ref struct
        where T6 : allows ref struct
        where T7 : allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();

    static virtual void ZipTypeRest<
        [ExactGenericParameter, AllowsNonCopyable] T1,
        [ExactGenericParameter, AllowsNonCopyable] T2,
        [ExactGenericParameter, AllowsNonCopyable] T3,
        [ExactGenericParameter, AllowsNonCopyable] T4,
        [ExactGenericParameter, AllowsNonCopyable] T5,
        [ExactGenericParameter, AllowsNonCopyable] T6,
        [ExactGenericParameter, AllowsNonCopyable] T7,
        [ExactGenericParameter, AllowsNonCopyable] TRest,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
        where T1 : allows ref struct
        where T2 : allows ref struct
        where T3 : allows ref struct
        where T4 : allows ref struct
        where T5 : allows ref struct
        where T6 : allows ref struct
        where T7 : allows ref struct
        where TRest : ITypePack<TRest>, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
        => throw new InvalidOperationException();
}

public interface ITypePack<[AllowsNonCopyable] TSelf> : ITypePackWitness
    where TSelf : allows ref struct
{
    static abstract int Length { get; }

    static abstract void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref TSelf pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct;

    static abstract void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in TSelf pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct;

    static abstract void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TSelf pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct;

    static abstract void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in TSelf pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct;

    static abstract void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct;

    static abstract void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct;
}

public readonly struct TypePackEmpty : ITypePack<TypePackEmpty>
{
    public static int Length => 0;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref TypePackEmpty pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in TypePackEmpty pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TypePackEmpty pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip0();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in TypePackEmpty pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip0();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip0();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static void ITypePackWitness.Zip0()
    {
    }
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<[ExactGenericParameter, AllowsNonCopyable] T1> : ITypePack<TypePack<T1>>
{
    public T1 Item1;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TypePack(T1 item1)
    {
        Item1 = item1;
    }

    public static int Length => 1;

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in TypePack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip1(ref pack.Item1, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in TypePack<T1> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly1(in pack.Item1, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType1<T1, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip1<[ExactGenericParameter, AllowsNonCopyable] U1, [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly1<[ExactGenericParameter, AllowsNonCopyable] U1, [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType1<[ExactGenericParameter, AllowsNonCopyable] U1, [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
    }
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2> : ITypePack<TypePack<T1, T2>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in TypePack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1, T2> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip2(ref pack.Item1, ref pack.Item2, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in TypePack<T1, T2> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly2(in pack.Item1, in pack.Item2, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType2<T1, T2, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip2<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly2<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType2<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
    }
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3> : ITypePack<TypePack<T1, T2, T3>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in TypePack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip3(ref pack.Item1, ref pack.Item2, ref pack.Item3, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in TypePack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly3(in pack.Item1, in pack.Item2, in pack.Item3, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType3<T1, T2, T3, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip3<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly3<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType3<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
    }
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4> : ITypePack<TypePack<T1, T2, T3, T4>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
        visitor.Visit(ref pack.Item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in TypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
        visitor.Visit(in pack.Item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip4(ref pack.Item1, ref pack.Item2, ref pack.Item3, ref pack.Item4, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in TypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly4(in pack.Item1, in pack.Item2, in pack.Item3, in pack.Item4, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType4<T1, T2, T3, T4, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip4<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly4<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType4<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
    }
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5> : ITypePack<TypePack<T1, T2, T3, T4, T5>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
        visitor.Visit(ref pack.Item4);
        visitor.Visit(ref pack.Item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
        visitor.Visit(in pack.Item4);
        visitor.Visit(in pack.Item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip5(ref pack.Item1, ref pack.Item2, ref pack.Item3, ref pack.Item4, ref pack.Item5, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly5(in pack.Item1, in pack.Item2, in pack.Item3, in pack.Item4, in pack.Item5, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType5<T1, T2, T3, T4, T5, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip5<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly5<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType5<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
    }
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5,
    [ExactGenericParameter, AllowsNonCopyable] T6> : ITypePack<TypePack<T1, T2, T3, T4, T5, T6>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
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
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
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
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip6(ref pack.Item1, ref pack.Item2, ref pack.Item3, ref pack.Item4, ref pack.Item5, ref pack.Item6, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly6(in pack.Item1, in pack.Item2, in pack.Item3, in pack.Item4, in pack.Item5, in pack.Item6, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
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
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType6<T1, T2, T3, T4, T5, T6, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip6<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref U6 item6, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
        visitor.Visit<U6, T6>(ref item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly6<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped in U6 item6, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
        visitor.Visit<U6, T6>(in item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType6<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
        visitor.Visit<U6, T6>();
    }
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5,
    [ExactGenericParameter, AllowsNonCopyable] T6,
    [ExactGenericParameter, AllowsNonCopyable] T7> : ITypePack<TypePack<T1, T2, T3, T4, T5, T6, T7>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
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
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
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
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip7(ref pack.Item1, ref pack.Item2, ref pack.Item3, ref pack.Item4, ref pack.Item5, ref pack.Item6, ref pack.Item7, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly7(in pack.Item1, in pack.Item2, in pack.Item3, in pack.Item4, in pack.Item5, in pack.Item6, in pack.Item7, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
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
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType7<T1, T2, T3, T4, T5, T6, T7, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip7<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref U6 item6, scoped ref U7 item7, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
        visitor.Visit<U6, T6>(ref item6);
        visitor.Visit<U7, T7>(ref item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly7<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped in U6 item6, scoped in U7 item7, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
        visitor.Visit<U6, T6>(in item6);
        visitor.Visit<U7, T7>(in item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType7<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
        visitor.Visit<U6, T6>();
        visitor.Visit<U7, T7>();
    }
}

[StructLayout(LayoutKind.Auto)]
public struct TypePack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5,
    [ExactGenericParameter, AllowsNonCopyable] T6,
    [ExactGenericParameter, AllowsNonCopyable] T7,
    [ExactGenericParameter, AllowsNonCopyable] TRest> : ITypePack<TypePack<T1, T2, T3, T4, T5, T6, T7, TRest>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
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
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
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
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipRest(ref pack.Item1, ref pack.Item2, ref pack.Item3, ref pack.Item4, ref pack.Item5, ref pack.Item6, ref pack.Item7, ref pack.Rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in TypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnlyRest(in pack.Item1, in pack.Item2, in pack.Item3, in pack.Item4, in pack.Item5, in pack.Item6, in pack.Item7, in pack.Rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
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
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipTypeRest<T1, T2, T3, T4, T5, T6, T7, TRest, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipRest<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [ExactGenericParameter, AllowsNonCopyable] URest,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref U6 item6, scoped ref U7 item7, scoped ref URest rest, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
        visitor.Visit<U6, T6>(ref item6);
        visitor.Visit<U7, T7>(ref item7);
        URest.ForEachWithWitness<TRest, TVisitor>(ref rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnlyRest<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [ExactGenericParameter, AllowsNonCopyable] URest,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped in U6 item6, scoped in U7 item7, scoped in URest rest, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
        visitor.Visit<U6, T6>(in item6);
        visitor.Visit<U7, T7>(in item7);
        URest.ForEachReadOnlyWithWitness<TRest, TVisitor>(in rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipTypeRest<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [ExactGenericParameter, AllowsNonCopyable] URest,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
        visitor.Visit<U6, T6>();
        visitor.Visit<U7, T7>();
        URest.ForEachTypeWithWitness<TRest, TVisitor>(ref visitor);
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<[ExactGenericParameter, AllowsNonCopyable] T1> : ITypePack<RefTypePack<T1>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip1(ref pack.Item1, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly1(in pack.Item1, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType1<T1, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip1<[ExactGenericParameter, AllowsNonCopyable] U1, [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly1<[ExactGenericParameter, AllowsNonCopyable] U1, [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType1<[ExactGenericParameter, AllowsNonCopyable] U1, [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2> : ITypePack<RefTypePack<T1, T2>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1, T2> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip2(ref pack.Item1, ref pack.Item2, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1, T2> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly2(in pack.Item1, in pack.Item2, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType2<T1, T2, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip2<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly2<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType2<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3> : ITypePack<RefTypePack<T1, T2, T3>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip3(ref pack.Item1, ref pack.Item2, ref pack.Item3, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly3(in pack.Item1, in pack.Item2, in pack.Item3, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType3<T1, T2, T3, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip3<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly3<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType3<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4> : ITypePack<RefTypePack<T1, T2, T3, T4>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
        visitor.Visit(ref pack.Item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
        visitor.Visit(in pack.Item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip4(ref pack.Item1, ref pack.Item2, ref pack.Item3, ref pack.Item4, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly4(in pack.Item1, in pack.Item2, in pack.Item3, in pack.Item4, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType4<T1, T2, T3, T4, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip4<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly4<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType4<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5> : ITypePack<RefTypePack<T1, T2, T3, T4, T5>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1);
        visitor.Visit(ref pack.Item2);
        visitor.Visit(ref pack.Item3);
        visitor.Visit(ref pack.Item4);
        visitor.Visit(ref pack.Item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1);
        visitor.Visit(in pack.Item2);
        visitor.Visit(in pack.Item3);
        visitor.Visit(in pack.Item4);
        visitor.Visit(in pack.Item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip5(ref pack.Item1, ref pack.Item2, ref pack.Item3, ref pack.Item4, ref pack.Item5, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly5(in pack.Item1, in pack.Item2, in pack.Item3, in pack.Item4, in pack.Item5, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType5<T1, T2, T3, T4, T5, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip5<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly5<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType5<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5,
    [ExactGenericParameter, AllowsNonCopyable] T6> : ITypePack<RefTypePack<T1, T2, T3, T4, T5, T6>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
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
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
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
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip6(ref pack.Item1, ref pack.Item2, ref pack.Item3, ref pack.Item4, ref pack.Item5, ref pack.Item6, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly6(in pack.Item1, in pack.Item2, in pack.Item3, in pack.Item4, in pack.Item5, in pack.Item6, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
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
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType6<T1, T2, T3, T4, T5, T6, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip6<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref U6 item6, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
        visitor.Visit<U6, T6>(ref item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly6<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped in U6 item6, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
        visitor.Visit<U6, T6>(in item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType6<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
        visitor.Visit<U6, T6>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5,
    [ExactGenericParameter, AllowsNonCopyable] T6,
    [ExactGenericParameter, AllowsNonCopyable] T7> : ITypePack<RefTypePack<T1, T2, T3, T4, T5, T6, T7>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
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
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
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
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip7(ref pack.Item1, ref pack.Item2, ref pack.Item3, ref pack.Item4, ref pack.Item5, ref pack.Item6, ref pack.Item7, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly7(in pack.Item1, in pack.Item2, in pack.Item3, in pack.Item4, in pack.Item5, in pack.Item6, in pack.Item7, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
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
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType7<T1, T2, T3, T4, T5, T6, T7, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip7<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref U6 item6, scoped ref U7 item7, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
        visitor.Visit<U6, T6>(ref item6);
        visitor.Visit<U7, T7>(ref item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly7<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped in U6 item6, scoped in U7 item7, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
        visitor.Visit<U6, T6>(in item6);
        visitor.Visit<U7, T7>(in item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType7<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
        visitor.Visit<U6, T6>();
        visitor.Visit<U7, T7>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefTypePack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5,
    [ExactGenericParameter, AllowsNonCopyable] T6,
    [ExactGenericParameter, AllowsNonCopyable] T7,
    [ExactGenericParameter, AllowsNonCopyable] TRest> : ITypePack<RefTypePack<T1, T2, T3, T4, T5, T6, T7, TRest>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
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
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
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
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefTypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipRest(ref pack.Item1, ref pack.Item2, ref pack.Item3, ref pack.Item4, ref pack.Item5, ref pack.Item6, ref pack.Item7, ref pack.Rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefTypePack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnlyRest(in pack.Item1, in pack.Item2, in pack.Item3, in pack.Item4, in pack.Item5, in pack.Item6, in pack.Item7, in pack.Rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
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
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipTypeRest<T1, T2, T3, T4, T5, T6, T7, TRest, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipRest<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [ExactGenericParameter, AllowsNonCopyable] URest,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref U6 item6, scoped ref U7 item7, scoped ref URest rest, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
        visitor.Visit<U6, T6>(ref item6);
        visitor.Visit<U7, T7>(ref item7);
        URest.ForEachWithWitness<TRest, TVisitor>(ref rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnlyRest<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [ExactGenericParameter, AllowsNonCopyable] URest,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped in U6 item6, scoped in U7 item7, scoped in URest rest, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
        visitor.Visit<U6, T6>(in item6);
        visitor.Visit<U7, T7>(in item7);
        URest.ForEachReadOnlyWithWitness<TRest, TVisitor>(in rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipTypeRest<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [ExactGenericParameter, AllowsNonCopyable] URest,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
        visitor.Visit<U6, T6>();
        visitor.Visit<U7, T7>();
        URest.ForEachTypeWithWitness<TRest, TVisitor>(ref visitor);
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<[ExactGenericParameter, AllowsNonCopyable] T1> : ITypePack<RefPack<T1>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefPack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip1(ref pack.Item1.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefPack<T1> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly1(in pack.Item1.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType1<T1, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip1<[ExactGenericParameter, AllowsNonCopyable] U1, [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly1<[ExactGenericParameter, AllowsNonCopyable] U1, [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType1<[ExactGenericParameter, AllowsNonCopyable] U1, [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2> : ITypePack<RefPack<T1, T2>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1.Value);
        visitor.Visit(ref pack.Item2.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefPack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1, T2> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip2(ref pack.Item1.Value, ref pack.Item2.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefPack<T1, T2> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly2(in pack.Item1.Value, in pack.Item2.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType2<T1, T2, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip2<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly2<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType2<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3> : ITypePack<RefPack<T1, T2, T3>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1.Value);
        visitor.Visit(ref pack.Item2.Value);
        visitor.Visit(ref pack.Item3.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefPack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip3(ref pack.Item1.Value, ref pack.Item2.Value, ref pack.Item3.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefPack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly3(in pack.Item1.Value, in pack.Item2.Value, in pack.Item3.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType3<T1, T2, T3, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip3<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly3<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType3<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4> : ITypePack<RefPack<T1, T2, T3, T4>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1.Value);
        visitor.Visit(ref pack.Item2.Value);
        visitor.Visit(ref pack.Item3.Value);
        visitor.Visit(ref pack.Item4.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
        visitor.Visit(in pack.Item4.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip4(ref pack.Item1.Value, ref pack.Item2.Value, ref pack.Item3.Value, ref pack.Item4.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly4(in pack.Item1.Value, in pack.Item2.Value, in pack.Item3.Value, in pack.Item4.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType4<T1, T2, T3, T4, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip4<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly4<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType4<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5> : ITypePack<RefPack<T1, T2, T3, T4, T5>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        visitor.Visit(ref pack.Item1.Value);
        visitor.Visit(ref pack.Item2.Value);
        visitor.Visit(ref pack.Item3.Value);
        visitor.Visit(ref pack.Item4.Value);
        visitor.Visit(ref pack.Item5.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
        visitor.Visit(in pack.Item4.Value);
        visitor.Visit(in pack.Item5.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip5(ref pack.Item1.Value, ref pack.Item2.Value, ref pack.Item3.Value, ref pack.Item4.Value, ref pack.Item5.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly5(in pack.Item1.Value, in pack.Item2.Value, in pack.Item3.Value, in pack.Item4.Value, in pack.Item5.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType5<T1, T2, T3, T4, T5, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip5<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly5<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType5<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5,
    [ExactGenericParameter, AllowsNonCopyable] T6> : ITypePack<RefPack<T1, T2, T3, T4, T5, T6>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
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
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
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
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip6(ref pack.Item1.Value, ref pack.Item2.Value, ref pack.Item3.Value, ref pack.Item4.Value, ref pack.Item5.Value, ref pack.Item6.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly6(in pack.Item1.Value, in pack.Item2.Value, in pack.Item3.Value, in pack.Item4.Value, in pack.Item5.Value, in pack.Item6.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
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
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType6<T1, T2, T3, T4, T5, T6, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip6<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref U6 item6, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
        visitor.Visit<U6, T6>(ref item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly6<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped in U6 item6, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
        visitor.Visit<U6, T6>(in item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType6<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
        visitor.Visit<U6, T6>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5,
    [ExactGenericParameter, AllowsNonCopyable] T6,
    [ExactGenericParameter, AllowsNonCopyable] T7> : ITypePack<RefPack<T1, T2, T3, T4, T5, T6, T7>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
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
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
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
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.Zip7(ref pack.Item1.Value, ref pack.Item2.Value, ref pack.Item3.Value, ref pack.Item4.Value, ref pack.Item5.Value, ref pack.Item6.Value, ref pack.Item7.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly7(in pack.Item1.Value, in pack.Item2.Value, in pack.Item3.Value, in pack.Item4.Value, in pack.Item5.Value, in pack.Item6.Value, in pack.Item7.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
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
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType7<T1, T2, T3, T4, T5, T6, T7, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip7<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref U6 item6, scoped ref U7 item7, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
        visitor.Visit<U6, T6>(ref item6);
        visitor.Visit<U7, T7>(ref item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly7<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped in U6 item6, scoped in U7 item7, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
        visitor.Visit<U6, T6>(in item6);
        visitor.Visit<U7, T7>(in item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType7<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
        visitor.Visit<U6, T6>();
        visitor.Visit<U7, T7>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefPack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5,
    [ExactGenericParameter, AllowsNonCopyable] T6,
    [ExactGenericParameter, AllowsNonCopyable] T7,
    [ExactGenericParameter, AllowsNonCopyable] TRest> : ITypePack<RefPack<T1, T2, T3, T4, T5, T6, T7, TRest>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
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
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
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
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref RefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipRest(ref pack.Item1.Value, ref pack.Item2.Value, ref pack.Item3.Value, ref pack.Item4.Value, ref pack.Item5.Value, ref pack.Item6.Value, ref pack.Item7.Value, ref pack.Rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in RefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnlyRest(in pack.Item1.Value, in pack.Item2.Value, in pack.Item3.Value, in pack.Item4.Value, in pack.Item5.Value, in pack.Item6.Value, in pack.Item7.Value, in pack.Rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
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
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipTypeRest<T1, T2, T3, T4, T5, T6, T7, TRest, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipRest<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [ExactGenericParameter, AllowsNonCopyable] URest,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref U6 item6, scoped ref U7 item7, scoped ref URest rest, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
        visitor.Visit<U6, T6>(ref item6);
        visitor.Visit<U7, T7>(ref item7);
        URest.ForEachWithWitness<TRest, TVisitor>(ref rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnlyRest<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [ExactGenericParameter, AllowsNonCopyable] URest,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped in U6 item6, scoped in U7 item7, scoped in URest rest, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
        visitor.Visit<U6, T6>(in item6);
        visitor.Visit<U7, T7>(in item7);
        URest.ForEachReadOnlyWithWitness<TRest, TVisitor>(in rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipTypeRest<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [ExactGenericParameter, AllowsNonCopyable] URest,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
        visitor.Visit<U6, T6>();
        visitor.Visit<U7, T7>();
        URest.ForEachTypeWithWitness<TRest, TVisitor>(ref visitor);
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<[ExactGenericParameter, AllowsNonCopyable] T1> : ITypePack<ReadOnlyRefPack<T1>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly1(in pack.Item1.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType1<T1, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip1<[ExactGenericParameter, AllowsNonCopyable] U1, [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly1<[ExactGenericParameter, AllowsNonCopyable] U1, [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType1<[ExactGenericParameter, AllowsNonCopyable] U1, [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2> : ITypePack<ReadOnlyRefPack<T1, T2>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1, T2> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1, T2> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1, T2> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly2(in pack.Item1.Value, in pack.Item2.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType2<T1, T2, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip2<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly2<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType2<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3> : ITypePack<ReadOnlyRefPack<T1, T2, T3>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly3(in pack.Item1.Value, in pack.Item2.Value, in pack.Item3.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType3<T1, T2, T3, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip3<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly3<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType3<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4> : ITypePack<ReadOnlyRefPack<T1, T2, T3, T4>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
        visitor.Visit(in pack.Item4.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly4(in pack.Item1.Value, in pack.Item2.Value, in pack.Item3.Value, in pack.Item4.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType4<T1, T2, T3, T4, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip4<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly4<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType4<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5> : ITypePack<ReadOnlyRefPack<T1, T2, T3, T4, T5>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackReadOnlyVisitor, allows ref struct
    {
        visitor.Visit(in pack.Item1.Value);
        visitor.Visit(in pack.Item2.Value);
        visitor.Visit(in pack.Item3.Value);
        visitor.Visit(in pack.Item4.Value);
        visitor.Visit(in pack.Item5.Value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly5(in pack.Item1.Value, in pack.Item2.Value, in pack.Item3.Value, in pack.Item4.Value, in pack.Item5.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TVisitor : ITypePackTypeVisitor, allows ref struct
    {
        visitor.Visit<T1>();
        visitor.Visit<T2>();
        visitor.Visit<T3>();
        visitor.Visit<T4>();
        visitor.Visit<T5>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType5<T1, T2, T3, T4, T5, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip5<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly5<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType5<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5,
    [ExactGenericParameter, AllowsNonCopyable] T6> : ITypePack<ReadOnlyRefPack<T1, T2, T3, T4, T5, T6>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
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
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly6(in pack.Item1.Value, in pack.Item2.Value, in pack.Item3.Value, in pack.Item4.Value, in pack.Item5.Value, in pack.Item6.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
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
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType6<T1, T2, T3, T4, T5, T6, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip6<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref U6 item6, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
        visitor.Visit<U6, T6>(ref item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly6<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped in U6 item6, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
        visitor.Visit<U6, T6>(in item6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType6<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
        visitor.Visit<U6, T6>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5,
    [ExactGenericParameter, AllowsNonCopyable] T6,
    [ExactGenericParameter, AllowsNonCopyable] T7> : ITypePack<ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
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
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnly7(in pack.Item1.Value, in pack.Item2.Value, in pack.Item3.Value, in pack.Item4.Value, in pack.Item5.Value, in pack.Item6.Value, in pack.Item7.Value, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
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
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipType7<T1, T2, T3, T4, T5, T6, T7, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.Zip7<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref U6 item6, scoped ref U7 item7, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
        visitor.Visit<U6, T6>(ref item6);
        visitor.Visit<U7, T7>(ref item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnly7<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped in U6 item6, scoped in U7 item7, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
        visitor.Visit<U6, T6>(in item6);
        visitor.Visit<U7, T7>(in item7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipType7<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
        visitor.Visit<U6, T6>();
        visitor.Visit<U7, T7>();
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct ReadOnlyRefPack<
    [ExactGenericParameter, AllowsNonCopyable] T1,
    [ExactGenericParameter, AllowsNonCopyable] T2,
    [ExactGenericParameter, AllowsNonCopyable] T3,
    [ExactGenericParameter, AllowsNonCopyable] T4,
    [ExactGenericParameter, AllowsNonCopyable] T5,
    [ExactGenericParameter, AllowsNonCopyable] T6,
    [ExactGenericParameter, AllowsNonCopyable] T7,
    [ExactGenericParameter, AllowsNonCopyable] TRest> : ITypePack<ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7, TRest>>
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
    public static void ForEach<[AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TVisitor : ITypePackVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnly<[AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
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
    public static void ForEachWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackWitnessVisitor, allows ref struct
    {
        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachReadOnlyWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped in ReadOnlyRefPack<T1, T2, T3, T4, T5, T6, T7, TRest> pack, scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackReadOnlyWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipReadOnlyRest(in pack.Item1.Value, in pack.Item2.Value, in pack.Item3.Value, in pack.Item4.Value, in pack.Item5.Value, in pack.Item6.Value, in pack.Item7.Value, in pack.Rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static void ForEachType<[AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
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
    public static void ForEachTypeWithWitness<[ExactGenericParameter, AllowsNonCopyable] TWitnessPack, [AllowsNonCopyable] TVisitor>(scoped ref TVisitor visitor)
        where TWitnessPack : ITypePackWitness, allows ref struct
        where TVisitor : ITypePackTypeWitnessVisitor, allows ref struct
    {
        TWitnessPack.ZipTypeRest<T1, T2, T3, T4, T5, T6, T7, TRest, TVisitor>(ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipRest<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [ExactGenericParameter, AllowsNonCopyable] URest,
        [AllowsNonCopyable] TVisitor>(
        scoped ref U1 item1, scoped ref U2 item2, scoped ref U3 item3, scoped ref U4 item4, scoped ref U5 item5, scoped ref U6 item6, scoped ref U7 item7, scoped ref URest rest, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(ref item1);
        visitor.Visit<U2, T2>(ref item2);
        visitor.Visit<U3, T3>(ref item3);
        visitor.Visit<U4, T4>(ref item4);
        visitor.Visit<U5, T5>(ref item5);
        visitor.Visit<U6, T6>(ref item6);
        visitor.Visit<U7, T7>(ref item7);
        URest.ForEachWithWitness<TRest, TVisitor>(ref rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipReadOnlyRest<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [ExactGenericParameter, AllowsNonCopyable] URest,
        [AllowsNonCopyable] TVisitor>(
        scoped in U1 item1, scoped in U2 item2, scoped in U3 item3, scoped in U4 item4, scoped in U5 item5, scoped in U6 item6, scoped in U7 item7, scoped in URest rest, scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>(in item1);
        visitor.Visit<U2, T2>(in item2);
        visitor.Visit<U3, T3>(in item3);
        visitor.Visit<U4, T4>(in item4);
        visitor.Visit<U5, T5>(in item5);
        visitor.Visit<U6, T6>(in item6);
        visitor.Visit<U7, T7>(in item7);
        URest.ForEachReadOnlyWithWitness<TRest, TVisitor>(in rest, ref visitor);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    static void ITypePackWitness.ZipTypeRest<
        [ExactGenericParameter, AllowsNonCopyable] U1,
        [ExactGenericParameter, AllowsNonCopyable] U2,
        [ExactGenericParameter, AllowsNonCopyable] U3,
        [ExactGenericParameter, AllowsNonCopyable] U4,
        [ExactGenericParameter, AllowsNonCopyable] U5,
        [ExactGenericParameter, AllowsNonCopyable] U6,
        [ExactGenericParameter, AllowsNonCopyable] U7,
        [ExactGenericParameter, AllowsNonCopyable] URest,
        [AllowsNonCopyable] TVisitor>(
        scoped ref TVisitor visitor)
    {
        visitor.Visit<U1, T1>();
        visitor.Visit<U2, T2>();
        visitor.Visit<U3, T3>();
        visitor.Visit<U4, T4>();
        visitor.Visit<U5, T5>();
        visitor.Visit<U6, T6>();
        visitor.Visit<U7, T7>();
        URest.ForEachTypeWithWitness<TRest, TVisitor>(ref visitor);
    }
}
