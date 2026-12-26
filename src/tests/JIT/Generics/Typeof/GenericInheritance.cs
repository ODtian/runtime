// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Runtime.CompilerServices;
using Xunit;

public class GenericInheritance
{
    private interface IKind
    {
        Type Kind { get; }
    }

    private class Parent<[ExactGenericParameter] T> : IKind
    {
        Type IKind.Kind => typeof(T);
    }

    private class Child<[ExactGenericParameter] T> : Parent<T> { }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Type ViaInterface(IKind item) => item.Kind;

    [Fact]
    public static void InheritedInterface()
    {
        // Neither class overrides a method. The first dispatch must not
        // initialize a vtable entry shared with a different instantiation.
        Assert.Equal(typeof(string), ViaInterface(new Child<string>()));
        Assert.Equal(typeof(object), ViaInterface(new Child<object>()));
        Assert.Equal(typeof(string), ViaInterface(new Child<string>()));
        Assert.Equal(typeof(int), ViaInterface(new Child<int>()));
    }

    private class Family<[ExactGenericParameter] T>
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual Type Kind() => typeof(T);

        public virtual int Value => 37;
    }

    private class Closed : Family<string> { }
    private class Derived<T> : Family<T> { }
    private class More<T> : Derived<T>
    {
        public override int Value => 42;
        public virtual int Number => 5;
    }
    private class Recursive : Family<Recursive> { }
    private class Recursive<T> : Family<Recursive<T>> { }
    private class Left : Family<Right> { }
    private class Right : Family<Left> { }
    private class Ancestor : Family<Descendant> { }
    private class Descendant : Ancestor { }
    private class Leaf : Recursive { }
    private class ArrayChild<T> : Family<T[]> { }
    private class Mapped<T> : Family<Tuple<T>> { }
    private class Again<T> : Family<Tuple<Again<T>>> { }
    private class Pair<T, U> : Family<U> { }
    private class Next<T, U> : Pair<U, T> { }
    private struct Wrapper<T> { }
    private class Nested<T> : Family<Wrapper<T>> { }

    private class Mixed<[ExactGenericParameter] T, U>
    {
        public virtual Type First => typeof(T);
        public virtual Type Second => typeof(U);
    }

    private class ChildOfMixed<T, U> : Mixed<T, U> { }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void CheckMixed<[ExactGenericParameter] T, U>(Mixed<T, U> item)
    {
        Assert.Equal(typeof(T), item.First);
        Assert.Equal(typeof(U), item.Second);
    }

    [Fact]
    public static void MixedSharing()
    {
        CheckMixed(new ChildOfMixed<string, string>());
        CheckMixed(new ChildOfMixed<string, object>());
        CheckMixed(new ChildOfMixed<object, string>());
    }

    [Fact]
    public static void LoadAncestorFirst()
    {
        // The signature itself must not force Descendant to load first.
        Type ancestor = typeof(GenericInheritance).GetNestedType("Ancestor", System.Reflection.BindingFlags.NonPublic)!;
        Assert.Equal("Descendant", ancestor.BaseType!.GetGenericArguments()[0].Name);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Type ViaClass<[ExactGenericParameter] T>(Family<T> item) => item.Kind();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ViaOverride(Family<string> item) => item.Value;

    [Fact]
    public static void InheritedVirtual()
    {
        Assert.Equal(typeof(string), ViaClass(new Closed()));
        Assert.Equal(typeof(object), ViaClass(new Derived<object>()));
        Assert.Equal(typeof(string), ViaClass(new Derived<string>()));
        Assert.Equal(typeof(string), ViaClass(new More<string>()));
        Assert.Equal(42, ViaOverride(new More<string>()));
        Assert.Equal(37, ViaOverride(new Closed()));
        Assert.Equal(typeof(Recursive), ViaClass(new Recursive()));
        Assert.Equal(typeof(Recursive), ViaClass(new Leaf()));
        Assert.Equal(typeof(Recursive<object>), ViaClass(new Recursive<object>()));
        Assert.Equal(typeof(Recursive<string>), ViaClass(new Recursive<string>()));
        Assert.Equal(typeof(Right), ViaClass(new Left()));
        Assert.Equal(typeof(Left), ViaClass(new Right()));
        Assert.Equal(typeof(string[]), ViaClass(new ArrayChild<string>()));
        Assert.Equal(typeof(object[]), ViaClass(new ArrayChild<object>()));
        Assert.Equal(typeof(Tuple<string>), ViaClass(new Mapped<string>()));
        Assert.Equal(typeof(Tuple<object>), ViaClass(new Mapped<object>()));
        Assert.Equal(typeof(Tuple<Again<string>>), ViaClass(new Again<string>()));
        Assert.Equal(typeof(Tuple<Again<object>>), ViaClass(new Again<object>()));
        Assert.Equal(typeof(Wrapper<string>), ViaClass(new Nested<string>()));
        Assert.Equal(typeof(Wrapper<object>), ViaClass(new Nested<object>()));
        Assert.Equal(typeof(string), ViaClass(new Next<string, object>()));
        Assert.Equal(typeof(object), ViaClass(new Next<object, object>()));
    }
}
