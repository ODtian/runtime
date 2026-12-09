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

    private class Counter<T>
    {
        private static int s_count;

        [MethodImpl(MethodImplOptions.NonSharedGeneric | MethodImplOptions.NoInlining)]
        public static int Increment<U>() => typeof(T) == typeof(U) ? ++s_count : -s_count;
    }

    [Fact]
    public static void TestEntryPoint()
    {
        Assert.Equal(typeof(string), Selected<string>());
        Assert.Equal(typeof(object), Selected<object>());
        Assert.Equal(typeof(int), Selected<int>());
        Assert.Equal(typeof(string), FromSharedCaller<string>());
        Assert.Equal(typeof(object), FromSharedCaller<object>());

        var definition = typeof(NonSharedGeneric).GetMethod(nameof(Selected));
        var constructed = definition!.MakeGenericMethod(typeof(Exception));
        Assert.Equal(typeof(Exception), constructed.Invoke(null, null));
        Assert.True((definition.MethodImplementationFlags & MethodImplAttributes.NonSharedGeneric) != 0);

        Assert.Equal(1, Counter<string>.Increment<string>());
        Assert.Equal(1, Counter<object>.Increment<object>());
        Assert.Equal(2, Counter<string>.Increment<string>());
        Assert.Equal(-2, Counter<string>.Increment<object>());
    }
}
