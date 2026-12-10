// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

[StructLayout(LayoutKind.Auto)]
public ref struct RefValueTuple<[AllowsNonCopyable] T1>
    where T1 : allows ref struct
{
    public T1 Item1;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefValueTuple(T1 item1)
    {
        Item1 = item1;
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefValueTuple<[AllowsNonCopyable] T1, [AllowsNonCopyable] T2>
    where T1 : allows ref struct
    where T2 : allows ref struct
{
    public T1 Item1;
    public T2 Item2;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefValueTuple(T1 item1, T2 item2)
    {
        Item1 = item1;
        Item2 = item2;
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefValueTuple<[AllowsNonCopyable] T1, [AllowsNonCopyable] T2, [AllowsNonCopyable] T3>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
{
    public T1 Item1;
    public T2 Item2;
    public T3 Item3;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RefValueTuple(T1 item1, T2 item2, T3 item3)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefValueTuple<[AllowsNonCopyable] T1, [AllowsNonCopyable] T2, [AllowsNonCopyable] T3, [AllowsNonCopyable] T4>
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
    public RefValueTuple(T1 item1, T2 item2, T3 item3, T4 item4)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefValueTuple<[AllowsNonCopyable] T1, [AllowsNonCopyable] T2, [AllowsNonCopyable] T3, [AllowsNonCopyable] T4, [AllowsNonCopyable] T5>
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
    public RefValueTuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefValueTuple<[AllowsNonCopyable] T1, [AllowsNonCopyable] T2, [AllowsNonCopyable] T3, [AllowsNonCopyable] T4, [AllowsNonCopyable] T5, [AllowsNonCopyable] T6>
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
    public RefValueTuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefValueTuple<[AllowsNonCopyable] T1, [AllowsNonCopyable] T2, [AllowsNonCopyable] T3, [AllowsNonCopyable] T4, [AllowsNonCopyable] T5, [AllowsNonCopyable] T6, [AllowsNonCopyable] T7>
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
    public RefValueTuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7)
    {
        Item1 = item1;
        Item2 = item2;
        Item3 = item3;
        Item4 = item4;
        Item5 = item5;
        Item6 = item6;
        Item7 = item7;
    }
}

[StructLayout(LayoutKind.Auto)]
public ref struct RefValueTuple<[AllowsNonCopyable] T1, [AllowsNonCopyable] T2, [AllowsNonCopyable] T3, [AllowsNonCopyable] T4, [AllowsNonCopyable] T5, [AllowsNonCopyable] T6, [AllowsNonCopyable] T7, [AllowsNonCopyable] TRest>
    where T1 : allows ref struct
    where T2 : allows ref struct
    where T3 : allows ref struct
    where T4 : allows ref struct
    where T5 : allows ref struct
    where T6 : allows ref struct
    where T7 : allows ref struct
    where TRest : allows ref struct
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
    public RefValueTuple(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7, TRest rest)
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
}
