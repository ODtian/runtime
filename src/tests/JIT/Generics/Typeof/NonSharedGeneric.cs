// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Xunit;

public class NonSharedGeneric
{
    [MethodImpl(MethodImplOptions.NonSharedGeneric | MethodImplOptions.NoInlining)]
    public static Type Selected<T>() => typeof(T);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Type FromSharedCaller<T>() => Selected<T>();

    public interface ICodec<T>
    {
        static abstract int Encode(T value);
    }

    public sealed class TextCodec : ICodec<string>
    {
        public static int Encode(string value) => value.Length;
    }

    [MethodImpl(MethodImplOptions.NonSharedGeneric | MethodImplOptions.NoInlining)]
    private static int Encode<T, TCodec>(T value) where TCodec : ICodec<T> => TCodec.Encode(value);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int EncodeFromSharedCaller<T, TCodec>(T value) where TCodec : ICodec<T> => Encode<T, TCodec>(value);

    private class Counter<T>
    {
        private static int s_count;

        [MethodImpl(MethodImplOptions.NonSharedGeneric | MethodImplOptions.NoInlining)]
        public static int Increment<U>() => typeof(T) == typeof(U) ? ++s_count : -s_count;

        [MethodImpl(MethodImplOptions.NonSharedGeneric | MethodImplOptions.NoInlining)]
        public static Type TypeOfOwner() => typeof(T);
    }

    [Fact]
    public static void TestEntryPoint()
    {
        Assert.Equal(typeof(string), Selected<string>());
        Assert.Equal(typeof(object), Selected<object>());
        Assert.Equal(typeof(int), Selected<int>());
        Assert.Equal(typeof(string), FromSharedCaller<string>());
        Assert.Equal(typeof(object), FromSharedCaller<object>());
        Assert.Equal(4, Encode<string, TextCodec>("text"));
        Assert.Equal(5, EncodeFromSharedCaller<string, TextCodec>("other"));

        var definition = typeof(NonSharedGeneric).GetMethod(nameof(Selected));
        var constructed = definition!.MakeGenericMethod(typeof(Exception));
        Assert.Equal(typeof(Exception), constructed.Invoke(null, null));
        Assert.True((definition.MethodImplementationFlags & MethodImplAttributes.NonSharedGeneric) != 0);

        Assert.Equal(1, Counter<string>.Increment<string>());
        Assert.Equal(1, Counter<object>.Increment<object>());
        Assert.Equal(2, Counter<string>.Increment<string>());
        Assert.Equal(-2, Counter<string>.Increment<object>());
        Assert.Equal(typeof(string), Counter<string>.TypeOfOwner());
        Assert.Equal(typeof(object), Counter<object>.TypeOfOwner());
    }
}
