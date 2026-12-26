// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xunit;

using Hex10 = System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHex1, System.Runtime.CompilerServices.ConstHex0>;
using Hex2A = System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHex2, System.Runtime.CompilerServices.ConstHexA>;
using Hex41 = System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHex4, System.Runtime.CompilerServices.ConstHex1>;
using Hex7F = System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHex7, System.Runtime.CompilerServices.ConstHexF>;
using Hex80 = System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHex8, System.Runtime.CompilerServices.ConstHex0>;
using HexFF = System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHexF, System.Runtime.CompilerServices.ConstHexF>;
using Hex100 = System.Runtime.CompilerServices.ConstCat<
    System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHex1, System.Runtime.CompilerServices.ConstHex0>,
    System.Runtime.CompilerServices.ConstHex0>;
using Hex7FFF = System.Runtime.CompilerServices.ConstCat<
    System.Runtime.CompilerServices.ConstCat<
        System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHex7, System.Runtime.CompilerServices.ConstHexF>,
        System.Runtime.CompilerServices.ConstHexF>,
    System.Runtime.CompilerServices.ConstHexF>;
using Hex8000 = System.Runtime.CompilerServices.ConstCat<
    System.Runtime.CompilerServices.ConstCat<
        System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHex8, System.Runtime.CompilerServices.ConstHex0>,
        System.Runtime.CompilerServices.ConstHex0>,
    System.Runtime.CompilerServices.ConstHex0>;
using HexFFFF = System.Runtime.CompilerServices.ConstCat<
    System.Runtime.CompilerServices.ConstCat<
        System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHexF, System.Runtime.CompilerServices.ConstHexF>,
        System.Runtime.CompilerServices.ConstHexF>,
    System.Runtime.CompilerServices.ConstHexF>;
using Hex7FFFFFFF = System.Runtime.CompilerServices.ConstCat<
    System.Runtime.CompilerServices.ConstCat<
        System.Runtime.CompilerServices.ConstCat<
            System.Runtime.CompilerServices.ConstCat<
                System.Runtime.CompilerServices.ConstCat<
                    System.Runtime.CompilerServices.ConstCat<
                        System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHex7, System.Runtime.CompilerServices.ConstHexF>,
                        System.Runtime.CompilerServices.ConstHexF>,
                    System.Runtime.CompilerServices.ConstHexF>,
                System.Runtime.CompilerServices.ConstHexF>,
            System.Runtime.CompilerServices.ConstHexF>,
        System.Runtime.CompilerServices.ConstHexF>,
    System.Runtime.CompilerServices.ConstHexF>;
using Hex80000000 = System.Runtime.CompilerServices.ConstCat<
    System.Runtime.CompilerServices.ConstCat<
        System.Runtime.CompilerServices.ConstCat<
            System.Runtime.CompilerServices.ConstCat<
                System.Runtime.CompilerServices.ConstCat<
                    System.Runtime.CompilerServices.ConstCat<
                        System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHex8, System.Runtime.CompilerServices.ConstHex0>,
                        System.Runtime.CompilerServices.ConstHex0>,
                    System.Runtime.CompilerServices.ConstHex0>,
                System.Runtime.CompilerServices.ConstHex0>,
            System.Runtime.CompilerServices.ConstHex0>,
        System.Runtime.CompilerServices.ConstHex0>,
    System.Runtime.CompilerServices.ConstHex0>;
using HexFFFFFFFF = System.Runtime.CompilerServices.ConstCat<
    System.Runtime.CompilerServices.ConstCat<
        System.Runtime.CompilerServices.ConstCat<
            System.Runtime.CompilerServices.ConstCat<
                System.Runtime.CompilerServices.ConstCat<
                    System.Runtime.CompilerServices.ConstCat<
                        System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHexF, System.Runtime.CompilerServices.ConstHexF>,
                        System.Runtime.CompilerServices.ConstHexF>,
                    System.Runtime.CompilerServices.ConstHexF>,
                System.Runtime.CompilerServices.ConstHexF>,
            System.Runtime.CompilerServices.ConstHexF>,
        System.Runtime.CompilerServices.ConstHexF>,
    System.Runtime.CompilerServices.ConstHexF>;
using Hex123456789ABCDEF0 = System.Runtime.CompilerServices.ConstCat<
    System.Runtime.CompilerServices.ConstCat<
        System.Runtime.CompilerServices.ConstCat<
            System.Runtime.CompilerServices.ConstCat<
                System.Runtime.CompilerServices.ConstCat<
                    System.Runtime.CompilerServices.ConstCat<
                        System.Runtime.CompilerServices.ConstCat<
                            System.Runtime.CompilerServices.ConstCat<
                                System.Runtime.CompilerServices.ConstCat<
                                    System.Runtime.CompilerServices.ConstCat<
                                        System.Runtime.CompilerServices.ConstCat<
                                            System.Runtime.CompilerServices.ConstCat<
                                                System.Runtime.CompilerServices.ConstCat<
                                                    System.Runtime.CompilerServices.ConstCat<
                                                        System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHex1, System.Runtime.CompilerServices.ConstHex2>,
                                                        System.Runtime.CompilerServices.ConstHex3>,
                                                    System.Runtime.CompilerServices.ConstHex4>,
                                                System.Runtime.CompilerServices.ConstHex5>,
                                            System.Runtime.CompilerServices.ConstHex6>,
                                        System.Runtime.CompilerServices.ConstHex7>,
                                    System.Runtime.CompilerServices.ConstHex8>,
                                System.Runtime.CompilerServices.ConstHex9>,
                            System.Runtime.CompilerServices.ConstHexA>,
                        System.Runtime.CompilerServices.ConstHexB>,
                    System.Runtime.CompilerServices.ConstHexC>,
                System.Runtime.CompilerServices.ConstHexD>,
            System.Runtime.CompilerServices.ConstHexE>,
        System.Runtime.CompilerServices.ConstHexF>,
    System.Runtime.CompilerServices.ConstHex0>;
using Hex7FFFFFFFFFFFFFFF = System.Runtime.CompilerServices.ConstCat<
    System.Runtime.CompilerServices.ConstCat<
        System.Runtime.CompilerServices.ConstCat<
            System.Runtime.CompilerServices.ConstCat<
                System.Runtime.CompilerServices.ConstCat<
                    System.Runtime.CompilerServices.ConstCat<
                        System.Runtime.CompilerServices.ConstCat<
                            System.Runtime.CompilerServices.ConstCat<
                                System.Runtime.CompilerServices.ConstCat<
                                    System.Runtime.CompilerServices.ConstCat<
                                        System.Runtime.CompilerServices.ConstCat<
                                            System.Runtime.CompilerServices.ConstCat<
                                                System.Runtime.CompilerServices.ConstCat<
                                                    System.Runtime.CompilerServices.ConstCat<
                                                        System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHex7, System.Runtime.CompilerServices.ConstHexF>,
                                                        System.Runtime.CompilerServices.ConstHexF>,
                                                    System.Runtime.CompilerServices.ConstHexF>,
                                                System.Runtime.CompilerServices.ConstHexF>,
                                            System.Runtime.CompilerServices.ConstHexF>,
                                        System.Runtime.CompilerServices.ConstHexF>,
                                    System.Runtime.CompilerServices.ConstHexF>,
                                System.Runtime.CompilerServices.ConstHexF>,
                            System.Runtime.CompilerServices.ConstHexF>,
                        System.Runtime.CompilerServices.ConstHexF>,
                    System.Runtime.CompilerServices.ConstHexF>,
                System.Runtime.CompilerServices.ConstHexF>,
            System.Runtime.CompilerServices.ConstHexF>,
        System.Runtime.CompilerServices.ConstHexF>,
    System.Runtime.CompilerServices.ConstHexF>;
using Hex8000000000000000 = System.Runtime.CompilerServices.ConstCat<
    System.Runtime.CompilerServices.ConstCat<
        System.Runtime.CompilerServices.ConstCat<
            System.Runtime.CompilerServices.ConstCat<
                System.Runtime.CompilerServices.ConstCat<
                    System.Runtime.CompilerServices.ConstCat<
                        System.Runtime.CompilerServices.ConstCat<
                            System.Runtime.CompilerServices.ConstCat<
                                System.Runtime.CompilerServices.ConstCat<
                                    System.Runtime.CompilerServices.ConstCat<
                                        System.Runtime.CompilerServices.ConstCat<
                                            System.Runtime.CompilerServices.ConstCat<
                                                System.Runtime.CompilerServices.ConstCat<
                                                    System.Runtime.CompilerServices.ConstCat<
                                                        System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHex8, System.Runtime.CompilerServices.ConstHex0>,
                                                        System.Runtime.CompilerServices.ConstHex0>,
                                                    System.Runtime.CompilerServices.ConstHex0>,
                                                System.Runtime.CompilerServices.ConstHex0>,
                                            System.Runtime.CompilerServices.ConstHex0>,
                                        System.Runtime.CompilerServices.ConstHex0>,
                                    System.Runtime.CompilerServices.ConstHex0>,
                                System.Runtime.CompilerServices.ConstHex0>,
                            System.Runtime.CompilerServices.ConstHex0>,
                        System.Runtime.CompilerServices.ConstHex0>,
                    System.Runtime.CompilerServices.ConstHex0>,
                System.Runtime.CompilerServices.ConstHex0>,
            System.Runtime.CompilerServices.ConstHex0>,
        System.Runtime.CompilerServices.ConstHex0>,
    System.Runtime.CompilerServices.ConstHex0>;
using HexFFFFFFFFFFFFFFFF = System.Runtime.CompilerServices.ConstCat<
    System.Runtime.CompilerServices.ConstCat<
        System.Runtime.CompilerServices.ConstCat<
            System.Runtime.CompilerServices.ConstCat<
                System.Runtime.CompilerServices.ConstCat<
                    System.Runtime.CompilerServices.ConstCat<
                        System.Runtime.CompilerServices.ConstCat<
                            System.Runtime.CompilerServices.ConstCat<
                                System.Runtime.CompilerServices.ConstCat<
                                    System.Runtime.CompilerServices.ConstCat<
                                        System.Runtime.CompilerServices.ConstCat<
                                            System.Runtime.CompilerServices.ConstCat<
                                                System.Runtime.CompilerServices.ConstCat<
                                                    System.Runtime.CompilerServices.ConstCat<
                                                        System.Runtime.CompilerServices.ConstCat<System.Runtime.CompilerServices.ConstHexF, System.Runtime.CompilerServices.ConstHexF>,
                                                        System.Runtime.CompilerServices.ConstHexF>,
                                                    System.Runtime.CompilerServices.ConstHexF>,
                                                System.Runtime.CompilerServices.ConstHexF>,
                                            System.Runtime.CompilerServices.ConstHexF>,
                                        System.Runtime.CompilerServices.ConstHexF>,
                                    System.Runtime.CompilerServices.ConstHexF>,
                                System.Runtime.CompilerServices.ConstHexF>,
                            System.Runtime.CompilerServices.ConstHexF>,
                        System.Runtime.CompilerServices.ConstHexF>,
                    System.Runtime.CompilerServices.ConstHexF>,
                System.Runtime.CompilerServices.ConstHexF>,
            System.Runtime.CompilerServices.ConstHexF>,
        System.Runtime.CompilerServices.ConstHexF>,
    System.Runtime.CompilerServices.ConstHexF>;

public class ConstAndPackFoundation
{
    [InlineArrayConst(1)]
    public struct FixedBuf<T, [ConstGenericParameter(typeof(int)), ExactGenericParameter] TLen>
        where TLen : struct
    {
        private T _element0;

        public Span<T> AsSpan()
            => MemoryMarshal.CreateSpan(ref _element0, ConstValue.Get<TLen, int>());
    }

    public struct TaggedNode
    {
        public string Tag;
        public int Id;
    }

    public enum SByteEnum : sbyte { Neg = -16, Min = sbyte.MinValue, Max = sbyte.MaxValue }
    public enum ByteEnum : byte { Zero = 0, Sixteen = 16, Max = byte.MaxValue }
    public enum ShortEnum : short { Neg = -256, Min = short.MinValue, Max = short.MaxValue }
    public enum UShortEnum : ushort { Sixteen = 16, Max = ushort.MaxValue }
    public enum IntEnum : int { Neg = -1, Sixteen = 16, Min = int.MinValue, Max = int.MaxValue }
    public enum UIntEnum : uint { HighBit = 0x8000_0000u, Max = uint.MaxValue }
    public enum LongEnum : long { Neg = -1L, Big = 0x123456789ABCDEF0L, Min = long.MinValue, Max = long.MaxValue }
    public enum ULongEnum : ulong { HighBit = 0x8000_0000_0000_0000UL, Max = ulong.MaxValue }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static T GetNoInline<TConst, T>() where TConst : struct
        => ConstValue.Get<TConst, T>();

    private static T GetViaReflection<TConst, T>() where TConst : struct
    {
        MethodInfo mi = typeof(ConstValue).GetMethod(nameof(ConstValue.Get))!.MakeGenericMethod(typeof(TConst), typeof(T));
        return (T)mi.Invoke(null, null)!;
    }

    private static void TestInlineArrayConst()
    {
        // Open generic definition must load cleanly without throwing.
        Type openDef = typeof(FixedBuf<,>);
        Assert.True(openDef.IsGenericTypeDefinition);
        Assert.Equal(2, openDef.GetGenericArguments().Length);

        // Exact layout sizes across value types and const lengths.
        Assert.Equal(sizeof(int) * 1, Unsafe.SizeOf<FixedBuf<int, ConstHex1>>());
        Assert.Equal(sizeof(int) * 4, Unsafe.SizeOf<FixedBuf<int, ConstHex4>>());
        Assert.Equal(sizeof(float) * 16, Unsafe.SizeOf<FixedBuf<float, Hex10>>());
        Assert.Equal(sizeof(byte) * 256, Unsafe.SizeOf<FixedBuf<byte, Hex100>>());
        Assert.Equal(IntPtr.Size * 4, Unsafe.SizeOf<FixedBuf<string, ConstHex4>>());
        Assert.Equal(IntPtr.Size * 16, Unsafe.SizeOf<FixedBuf<string, Hex10>>());

        // Span read/write on value-type inline array.
        FixedBuf<int, Hex10> intBuf = default;
        Span<int> intSpan = intBuf.AsSpan();
        Assert.Equal(16, intSpan.Length);
        for (int i = 0; i < intSpan.Length; i++)
            intSpan[i] = i * 7 + 3;
        for (int i = 0; i < intSpan.Length; i++)
            Assert.Equal(i * 7 + 3, intBuf.AsSpan()[i]);

        // GC reference tracking on reference-type elements (string).
        FixedBuf<string, Hex10> strBuf = default;
        Span<string> strSpan = strBuf.AsSpan();
        Assert.Equal(16, strSpan.Length);
        for (int i = 0; i < strSpan.Length; i++)
            strSpan[i] = string.Concat("item-", i.ToString(), "-", new string('x', i + 1));

        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
        GC.WaitForPendingFinalizers();
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);

        for (int i = 0; i < strSpan.Length; i++)
            Assert.Equal("item-" + i + "-" + new string('x', i + 1), strBuf.AsSpan()[i]);

        // Struct containing a GC reference field inside [InlineArrayConst].
        FixedBuf<TaggedNode, ConstHex4> nodeBuf = default;
        Span<TaggedNode> nodeSpan = nodeBuf.AsSpan();
        Assert.Equal(4, nodeSpan.Length);
        for (int i = 0; i < nodeSpan.Length; i++)
            nodeSpan[i] = new TaggedNode { Tag = string.Concat("node-", i.ToString()), Id = 100 + i };

        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);

        for (int i = 0; i < nodeSpan.Length; i++)
        {
            Assert.Equal("node-" + i, nodeBuf.AsSpan()[i].Tag);
            Assert.Equal(100 + i, nodeBuf.AsSpan()[i].Id);
        }

        // Invalid lengths (including non-canonical carriers) must fail type load with TypeLoadException.
        Assert.Throws<TypeLoadException>(() => RuntimeHelpers.RunClassConstructor(typeof(FixedBuf<int, ConstHex0>).TypeHandle));
        Assert.Throws<TypeLoadException>(() => RuntimeHelpers.RunClassConstructor(typeof(FixedBuf<int, ConstNeg<ConstHex4>>).TypeHandle));
        Assert.Throws<TypeLoadException>(() => RuntimeHelpers.RunClassConstructor(typeof(FixedBuf<int, int>).TypeHandle));
        Assert.Throws<TypeLoadException>(() => RuntimeHelpers.RunClassConstructor(typeof(FixedBuf<int, ConstCat<ConstHex0, ConstHex1>>).TypeHandle));
        Assert.Throws<TypeLoadException>(() => RuntimeHelpers.RunClassConstructor(typeof(FixedBuf<int, ConstCat<ConstHex0, ConstHex0>>).TypeHandle));
        Assert.Throws<TypeLoadException>(() => RuntimeHelpers.RunClassConstructor(typeof(FixedBuf<int, ConstNeg<ConstHex0>>).TypeHandle));
        Assert.Throws<TypeLoadException>(() => RuntimeHelpers.RunClassConstructor(typeof(FixedBuf<int, ConstCat<ConstCat<ConstHex0, ConstHex1>, ConstHex2>>).TypeHandle));
    }

    private static void AssertConstNotSupported<TConst, T>() where TConst : struct
    {
        Assert.Throws<NotSupportedException>(() => ConstValue.Get<TConst, T>());
        Assert.Throws<NotSupportedException>(() => GetNoInline<TConst, T>());
        TargetInvocationException tie = Assert.Throws<TargetInvocationException>(() => GetViaReflection<TConst, T>());
        Assert.IsType<NotSupportedException>(tie.InnerException);
    }

    private static void AssertConst<TConst, T>(T expected) where TConst : struct
    {
        Assert.Equal(expected, ConstValue.Get<TConst, T>());
        Assert.Equal(expected, GetNoInline<TConst, T>());
        Assert.Equal(expected, GetViaReflection<TConst, T>());
    }

    private static void TestConstValues()
    {
        // bool
        AssertConst<ConstBoolFalse, bool>(false);
        AssertConst<ConstBoolTrue, bool>(true);

        // sbyte
        AssertConst<ConstHex0, sbyte>(0);
        AssertConst<Hex7F, sbyte>(sbyte.MaxValue);
        AssertConst<ConstNeg<ConstHex1>, sbyte>(-1);
        AssertConst<ConstNeg<Hex80>, sbyte>(sbyte.MinValue);

        // byte
        AssertConst<ConstHex0, byte>(0);
        AssertConst<ConstHexF, byte>(15);
        AssertConst<Hex10, byte>(16);
        AssertConst<HexFF, byte>(byte.MaxValue);

        // short
        AssertConst<ConstHex0, short>(0);
        AssertConst<Hex7FFF, short>(short.MaxValue);
        AssertConst<ConstNeg<ConstHex1>, short>(-1);
        AssertConst<ConstNeg<Hex8000>, short>(short.MinValue);

        // ushort & char
        AssertConst<ConstHex0, ushort>(0);
        AssertConst<HexFFFF, ushort>(ushort.MaxValue);
        AssertConst<ConstHex0, char>('\0');
        AssertConst<Hex41, char>('A');
        AssertConst<HexFFFF, char>('\uFFFF');

        // int
        AssertConst<ConstHex0, int>(0);
        AssertConst<ConstHexF, int>(15);
        AssertConst<Hex10, int>(16);
        AssertConst<Hex100, int>(256);
        AssertConst<ConstNeg<ConstHex1>, int>(-1);
        AssertConst<ConstNeg<Hex10>, int>(-16);
        AssertConst<ConstNeg<Hex100>, int>(-256);
        AssertConst<Hex7FFFFFFF, int>(int.MaxValue);
        AssertConst<ConstNeg<Hex80000000>, int>(int.MinValue);

        // uint
        AssertConst<ConstHex0, uint>(0u);
        AssertConst<Hex10, uint>(16u);
        AssertConst<Hex80000000, uint>(0x8000_0000u);
        AssertConst<HexFFFFFFFF, uint>(uint.MaxValue);

        // long
        AssertConst<ConstHex0, long>(0L);
        AssertConst<ConstHex1, long>(1L);
        AssertConst<ConstNeg<ConstHex1>, long>(-1L);
        AssertConst<Hex2A, long>(42L);
        AssertConst<Hex7FFFFFFF, long>(int.MaxValue);
        AssertConst<ConstNeg<Hex80000000>, long>(int.MinValue);
        AssertConst<Hex80000000, long>(0x8000_0000L);
        AssertConst<HexFFFFFFFF, long>(0xFFFF_FFFFL);
        AssertConst<Hex123456789ABCDEF0, long>(0x123456789ABCDEF0L);
        AssertConst<Hex7FFFFFFFFFFFFFFF, long>(long.MaxValue);
        AssertConst<ConstNeg<Hex8000000000000000>, long>(long.MinValue);

        // ulong
        AssertConst<ConstHex0, ulong>(0UL);
        AssertConst<ConstHex1, ulong>(1UL);
        AssertConst<Hex80000000, ulong>(0x8000_0000UL);
        AssertConst<HexFFFFFFFF, ulong>(0xFFFF_FFFFUL);
        AssertConst<Hex8000000000000000, ulong>(0x8000_0000_0000_0000UL);
        AssertConst<HexFFFFFFFFFFFFFFFF, ulong>(ulong.MaxValue);

        // Enums across all underlying integral types
        AssertConst<ConstNeg<Hex10>, SByteEnum>(SByteEnum.Neg);
        AssertConst<ConstNeg<Hex80>, SByteEnum>(SByteEnum.Min);
        AssertConst<Hex7F, SByteEnum>(SByteEnum.Max);
        AssertConst<ConstHex0, ByteEnum>(ByteEnum.Zero);
        AssertConst<Hex10, ByteEnum>(ByteEnum.Sixteen);
        AssertConst<HexFF, ByteEnum>(ByteEnum.Max);
        AssertConst<ConstNeg<Hex100>, ShortEnum>(ShortEnum.Neg);
        AssertConst<ConstNeg<Hex8000>, ShortEnum>(ShortEnum.Min);
        AssertConst<Hex7FFF, ShortEnum>(ShortEnum.Max);
        AssertConst<Hex10, UShortEnum>(UShortEnum.Sixteen);
        AssertConst<HexFFFF, UShortEnum>(UShortEnum.Max);
        AssertConst<ConstNeg<ConstHex1>, IntEnum>(IntEnum.Neg);
        AssertConst<Hex10, IntEnum>(IntEnum.Sixteen);
        AssertConst<ConstNeg<Hex80000000>, IntEnum>(IntEnum.Min);
        AssertConst<Hex7FFFFFFF, IntEnum>(IntEnum.Max);
        AssertConst<Hex80000000, UIntEnum>(UIntEnum.HighBit);
        AssertConst<HexFFFFFFFF, UIntEnum>(UIntEnum.Max);
        AssertConst<ConstNeg<ConstHex1>, LongEnum>(LongEnum.Neg);
        AssertConst<Hex123456789ABCDEF0, LongEnum>(LongEnum.Big);
        AssertConst<ConstNeg<Hex8000000000000000>, LongEnum>(LongEnum.Min);
        AssertConst<Hex7FFFFFFFFFFFFFFF, LongEnum>(LongEnum.Max);
        AssertConst<Hex8000000000000000, ULongEnum>(ULongEnum.HighBit);
        AssertConst<HexFFFFFFFFFFFFFFFF, ULongEnum>(ULongEnum.Max);

        // Invalid / overflow / non-canonical carrier fallbacks
        AssertConstNotSupported<ConstBoolTrue, int>();
        AssertConstNotSupported<ConstHex1, bool>();
        AssertConstNotSupported<ConstCat<ConstHex0, ConstHex1>, int>();
        AssertConstNotSupported<ConstCat<ConstHex0, ConstHex0>, int>();
        AssertConstNotSupported<ConstCat<ConstCat<ConstHex0, ConstHex1>, ConstHex2>, int>();
        AssertConstNotSupported<ConstNeg<ConstHex0>, int>();
        AssertConstNotSupported<ConstNeg<ConstHex0>, sbyte>();
        AssertConstNotSupported<ConstNeg<ConstHex0>, long>();
        AssertConstNotSupported<ConstNeg<ConstHex0>, uint>();
        AssertConstNotSupported<ConstNeg<ConstCat<ConstHex0, ConstHex1>>, int>();
        Assert.Throws<OverflowException>(() => ConstValue.Get<ConstNeg<ConstHex1>, uint>());
        Assert.Throws<OverflowException>(() => ConstValue.Get<Hex100, byte>());
    }

    private static ref int DerefLocalRef(ref int target)
    {
        Ref<int> local = new Ref<int>(ref target);
        return ref Ref<int>.op_Dereference(ref local);
    }

    private static ref readonly int DerefReadOnlyLocalRef(in int target)
    {
        Ref<int> local = new Ref<int>(ref Unsafe.AsRef(in target));
        return ref Ref<int>.op_DereferenceReadOnly(in local);
    }

    private static ref readonly int DerefReadOnlyLocalReadOnlyRef(in int target)
    {
        ReadOnlyRef<int> local = new ReadOnlyRef<int>(in target);
        return ref ReadOnlyRef<int>.op_DereferenceReadOnly(in local);
    }

    private static void TestRefsAndRefValueTuples()
    {
        // Verify SpecialName metadata on op_Dereference / op_DereferenceReadOnly
        MethodInfo deref = typeof(Ref<>).GetMethod("op_Dereference")!;
        MethodInfo derefRo = typeof(Ref<>).GetMethod("op_DereferenceReadOnly")!;
        MethodInfo roDerefRo = typeof(ReadOnlyRef<>).GetMethod("op_DereferenceReadOnly")!;
        Assert.True(deref.IsSpecialName);
        Assert.True(derefRo.IsSpecialName);
        Assert.True(roDerefRo.IsSpecialName);

        // Ref<T> & ReadOnlyRef<T> with primitive, reference type, and ref struct (Span<int>)
        int a = 10;
        Ref<int> ra = new Ref<int>(ref a);
        ra.Value = 25;
        Assert.Equal(25, a);
        Ref<int>.op_Dereference(ref ra) = 42;
        Assert.Equal(42, a);
        Assert.Equal(42, Ref<int>.op_DereferenceReadOnly(in ra));

        string s = "hello";
        ReadOnlyRef<string> ros = new ReadOnlyRef<string>(in s);
        Assert.Equal("hello", ros.Value);
        Assert.Equal("hello", ReadOnlyRef<string>.op_DereferenceReadOnly(in ros));

        Span<int> spanLocal = stackalloc int[] { 1, 2, 3 };
        Ref<Span<int>> rSpan = new Ref<Span<int>>(ref spanLocal);
        rSpan.Value[1] = 99;
        Assert.Equal(99, spanLocal[1]);

        // NullableRef<T> & ReadOnlyNullableRef<T>
        NullableRef<int> nullRef = default;
        Assert.True(nullRef.IsNull);
        NullableRef<int> nonNullRef = new NullableRef<int>(ref a);
        Assert.False(nonNullRef.IsNull);
        nonNullRef.Value = 77;
        Assert.Equal(77, a);

        ReadOnlyNullableRef<string> roNull = default;
        Assert.True(roNull.IsNull);
        ReadOnlyNullableRef<string> roNonNull = new ReadOnlyNullableRef<string>(in s);
        Assert.False(roNonNull.IsNull);
        Assert.Equal("hello", roNonNull.Value);

        // RefValueTuple (including 9-element chained Rest and ref structs)
        int x1 = 1, x2 = 2, x4 = 4, x5 = 5, x6 = 6, x7 = 7, x8 = 8, x9 = 9;
        var tuple = new RefValueTuple<
            Ref<int>, ReadOnlyRef<int>, Span<int>, int, int, int, int,
            RefValueTuple<Ref<int>, int>>(
            new Ref<int>(ref x1),
            new ReadOnlyRef<int>(in x2),
            spanLocal,
            x4, x5, x6, x7,
            new RefValueTuple<Ref<int>, int>(new Ref<int>(ref x8), x9));

        tuple.Item1.Value = 101;
        tuple.Rest.Item1.Value = 808;
        Assert.Equal(101, x1);
        Assert.Equal(2, tuple.Item2.Value);
        Assert.Equal(99, tuple.Item3[1]);
        Assert.Equal(808, x8);
        Assert.Equal(9, tuple.Rest.Item2);

        // Ref-safety: scoped op_Dereference / op_DereferenceReadOnly
        int scopedTarget = 55;
        DerefLocalRef(ref scopedTarget) = 66;
        Assert.Equal(66, scopedTarget);
        Assert.Equal(66, DerefReadOnlyLocalRef(in scopedTarget));
        Assert.Equal(66, DerefReadOnlyLocalReadOnlyRef(in scopedTarget));

        // Heap-backed Ref<Span<int>> across forced compacting GC.Collect
        int[] heapArr = new int[] { 11, 22, 33, 44 };
        object[] churn = new object[256];
        for (int i = 0; i < churn.Length; i++)
            churn[i] = new byte[128 + i];
        Span<int> heapSpan = heapArr.AsSpan(1, 3);
        Ref<Span<int>> rHeapSpan = new Ref<Span<int>>(ref heapSpan);
        churn = null!;
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
        GC.WaitForPendingFinalizers();
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
        Assert.Equal(3, rHeapSpan.Value.Length);
        Assert.Equal(22, rHeapSpan.Value[0]);
        Assert.Equal(33, rHeapSpan.Value[1]);
        Assert.Equal(44, rHeapSpan.Value[2]);
        rHeapSpan.Value[1] = 333;
        Assert.Equal(333, heapArr[2]);
    }

    private struct MutateAndCollectVisitor : ITypePackVisitor
    {
        public long Sum;
        public int Count;

        public void Visit<T>(scoped ref T item) where T : allows ref struct
        {
            Count++;
            if (typeof(T) == typeof(int))
            {
                ref int v = ref Unsafe.As<T, int>(ref item);
                v *= 2;
                Sum += v;
            }
            else if (typeof(T) == typeof(long))
            {
                ref long v = ref Unsafe.As<T, long>(ref item);
                v *= 3;
                Sum += v;
            }
            else if (typeof(T) == typeof(Ref<int>))
            {
                ref int v = ref Unsafe.As<T, Ref<int>>(ref item).Value;
                v += 5;
                Sum += v;
            }
            else if (typeof(T) == typeof(Span<int>))
            {
                Span<int> sp = Unsafe.As<T, Span<int>>(ref item);
                Sum += sp[0];
            }
        }
    }

    private ref struct SpanCollectingVisitor : ITypePackVisitor
    {
        private Span<int> _dest;
        public int Count;

        public SpanCollectingVisitor(Span<int> dest)
        {
            _dest = dest;
            Count = 0;
        }

        public void Visit<T>(scoped ref T item) where T : allows ref struct
        {
            if (typeof(T) == typeof(int))
            {
                _dest[Count++] = Unsafe.As<T, int>(ref item);
            }
            else if (typeof(T) == typeof(Ref<int>))
            {
                _dest[Count++] = Unsafe.As<T, Ref<int>>(ref item).Value;
            }
            else if (typeof(T) == typeof(Span<int>))
            {
                Span<int> sp = Unsafe.As<T, Span<int>>(ref item);
                _dest[Count++] = sp.Length > 0 ? sp[0] : -1;
            }
        }
    }

    private struct ReadOnlySumVisitor : ITypePackReadOnlyVisitor
    {
        public long Sum;
        public int Count;

        public void Visit<T>(scoped in T item) where T : allows ref struct
        {
            Count++;
            if (typeof(T) == typeof(int))
                Sum += Unsafe.As<T, int>(ref Unsafe.AsRef(in item));
            else if (typeof(T) == typeof(long))
                Sum += Unsafe.As<T, long>(ref Unsafe.AsRef(in item));
            else if (typeof(T) == typeof(Ref<int>))
                Sum += Unsafe.As<T, Ref<int>>(ref Unsafe.AsRef(in item)).Value;
            else if (typeof(T) == typeof(Span<int>))
                Sum += Unsafe.As<T, Span<int>>(ref Unsafe.AsRef(in item))[0];
        }
    }

    private struct TypeVisitor : ITypePackTypeVisitor
    {
        public List<string> Names;

        public void Visit<T>() where T : allows ref struct
        {
            Names.Add(typeof(T).Name);
        }
    }

    private static void VisitOpenPack<TPack>(ref TPack pack, ref MutateAndCollectVisitor visitor)
        where TPack : ITypePack<TPack>, allows ref struct
    {
        TPack.ForEach(ref pack, ref visitor);
    }

    private static void VisitOpenPackReadOnly<TPack>(in TPack pack, ref ReadOnlySumVisitor visitor)
        where TPack : ITypePack<TPack>, allows ref struct
    {
        TPack.ForEachReadOnly(in pack, ref visitor);
    }

    private static void VisitOpenPackTypes<TPack>(ref TypeVisitor visitor)
        where TPack : ITypePack<TPack>, allows ref struct
    {
        TPack.ForEachType(ref visitor);
    }

    private static void TestTypePacks()
    {
        // Empty pack
        Assert.Equal(0, TypePackEmpty.Length);
        var empty = default(TypePackEmpty);
        var emptyMut = new MutateAndCollectVisitor();
        VisitOpenPack(ref empty, ref emptyMut);
        Assert.Equal(0, emptyMut.Count);
        var emptyRo = new ReadOnlySumVisitor();
        VisitOpenPackReadOnly(in empty, ref emptyRo);
        Assert.Equal(0, emptyRo.Count);
        var emptyTypes = new TypeVisitor { Names = new List<string>() };
        VisitOpenPackTypes<TypePackEmpty>(ref emptyTypes);
        Assert.Empty(emptyTypes.Names);

        // 10-element chunked TypePack (7 + 3)
        var pack10 = new TypePack<int, int, int, int, int, int, int, TypePack<int, int, int>>(
            1, 2, 3, 4, 5, 6, 7, new TypePack<int, int, int>(8, 9, 10));
        Assert.Equal(10, TypePack<int, int, int, int, int, int, int, TypePack<int, int, int>>.Length);

        var roSum = new ReadOnlySumVisitor();
        VisitOpenPackReadOnly(in pack10, ref roSum);
        Assert.Equal(10, roSum.Count);
        Assert.Equal(55, roSum.Sum);

        var mut = new MutateAndCollectVisitor();
        VisitOpenPack(ref pack10, ref mut);
        Assert.Equal(10, mut.Count);
        Assert.Equal(110, mut.Sum);
        Assert.Equal(2, pack10.Item1);
        Assert.Equal(20, pack10.Rest.Item3);

        // Type-only traversal (ForEachType)
        var typeNames = new List<string>();
        var tv = new TypeVisitor { Names = typeNames };
        VisitOpenPackTypes<TypePack<int, string, double>>(ref tv);
        Assert.Equal(new[] { "Int32", "String", "Double" }, typeNames);

        // RefTypePack (9-element chunked ref pack holding Ref<int> and Span<int>)
        int r1 = 10;
        int r8 = 80;
        Span<int> span = stackalloc int[] { 77 };
        var refPack = new RefTypePack<Ref<int>, Span<int>, int, int, int, int, int, RefTypePack<Ref<int>, string>>(
            new Ref<int>(ref r1), span, 3, 4, 5, 6, 7,
            new RefTypePack<Ref<int>, string>(new Ref<int>(ref r8), "end"));
        Assert.Equal(9, RefTypePack<Ref<int>, Span<int>, int, int, int, int, int, RefTypePack<Ref<int>, string>>.Length);

        var refMut = new MutateAndCollectVisitor();
        VisitOpenPack(ref refPack, ref refMut);
        Assert.Equal(9, refMut.Count);
        Assert.Equal(15, r1);
        Assert.Equal(85, r8);

        var refRo = new ReadOnlySumVisitor();
        VisitOpenPackReadOnly(in refPack, ref refRo);
        Assert.Equal(9, refRo.Count);
        // 15 (r1) + 77 (span[0]) + (6+8+10+12+14) + 85 (r8) = 227
        Assert.Equal(227, refRo.Sum);

        var refTypes = new TypeVisitor { Names = new List<string>() };
        VisitOpenPackTypes<RefTypePack<Ref<int>, Span<int>, int, int, int, int, int, RefTypePack<Ref<int>, string>>>(ref refTypes);
        Assert.Equal(9, refTypes.Names.Count);
        Assert.Equal("Ref`1", refTypes.Names[0]);
        Assert.Equal("Span`1", refTypes.Names[1]);
        Assert.Equal("Ref`1", refTypes.Names[7]);
        Assert.Equal("String", refTypes.Names[8]);

        // Ref struct visitor holding Span<int> with both TypePack and RefTypePack (scoped ref-safety)
        Span<int> typePackOut = stackalloc int[3];
        var tpVisitor = new SpanCollectingVisitor(typePackOut);
        var tp3 = new TypePack<int, int, int>(11, 22, 33);
        TypePack<int, int, int>.ForEach(ref tp3, ref tpVisitor);
        Assert.Equal(3, tpVisitor.Count);
        Assert.Equal(11, typePackOut[0]);
        Assert.Equal(22, typePackOut[1]);
        Assert.Equal(33, typePackOut[2]);

        Span<int> refPackOut = stackalloc int[3];
        var rpVisitor = new SpanCollectingVisitor(refPackOut);
        int rpVal = 44;
        Span<int> rpSpan = stackalloc int[] { 55 };
        var rp3 = new RefTypePack<Ref<int>, Span<int>, int>(new Ref<int>(ref rpVal), rpSpan, 66);
        RefTypePack<Ref<int>, Span<int>, int>.ForEach(ref rp3, ref rpVisitor);
        Assert.Equal(3, rpVisitor.Count);
        Assert.Equal(44, refPackOut[0]);
        Assert.Equal(55, refPackOut[1]);
        Assert.Equal(66, refPackOut[2]);

        // Metadata verification: [ExactGenericParameter] on all pack families
        Assert.NotNull(typeof(TypePack<>).GetGenericArguments()[0].GetCustomAttribute<ExactGenericParameterAttribute>());
        Assert.NotNull(typeof(RefTypePack<>).GetGenericArguments()[0].GetCustomAttribute<ExactGenericParameterAttribute>());
        Assert.NotNull(typeof(RefPack<>).GetGenericArguments()[0].GetCustomAttribute<ExactGenericParameterAttribute>());
        Assert.NotNull(typeof(ReadOnlyRefPack<>).GetGenericArguments()[0].GetCustomAttribute<ExactGenericParameterAttribute>());
    }

    private static void TestRefPacksAndReadOnlyRefPacks()
    {
        // ScopedRefAttribute allows both Parameter and Field (for expand-ref fields)
        AttributeUsageAttribute scopedRefUsage = typeof(ScopedRefAttribute).GetCustomAttribute<AttributeUsageAttribute>()!;
        Assert.NotNull(scopedRefUsage);
        Assert.Equal(AttributeTargets.Parameter | AttributeTargets.Field, scopedRefUsage.ValidOn);
        Assert.False(scopedRefUsage.Inherited);

        // 2-element RefPack<int, long>: in-place mutation, readonly traversal, and type traversal (T is Ti, not Ref<Ti>)
        int a = 10;
        long b = 100L;
        var rp2 = new RefPack<int, long>(new Ref<int>(ref a), new Ref<long>(ref b));
        Assert.Equal(2, RefPack<int, long>.Length);

        var mut2 = new MutateAndCollectVisitor();
        VisitOpenPack(ref rp2, ref mut2);
        Assert.Equal(2, mut2.Count);
        Assert.Equal(320L, mut2.Sum);
        Assert.Equal(20, a);
        Assert.Equal(300L, b);

        var roSum2 = new ReadOnlySumVisitor();
        VisitOpenPackReadOnly(in rp2, ref roSum2);
        Assert.Equal(2, roSum2.Count);
        Assert.Equal(320L, roSum2.Sum);

        var rp2TypeNames = new List<string>();
        var rp2TypeVisitor = new TypeVisitor { Names = rp2TypeNames };
        VisitOpenPackTypes<RefPack<int, long>>(ref rp2TypeVisitor);
        Assert.Equal(new[] { "Int32", "Int64" }, rp2TypeNames);

        // >7 elements: 9-element chunked RefPack (7 + 2, including long and ref struct Span<int>)
        int r1 = 1, r2 = 2, r3 = 3, r4 = 4, r5 = 5, r6 = 6, r7 = 7;
        long r8 = 80L;
        Span<int> r9Span = stackalloc int[] { 90 };
        var rp9 = new RefPack<int, int, int, int, int, int, int, RefPack<long, Span<int>>>(
            new Ref<int>(ref r1), new Ref<int>(ref r2), new Ref<int>(ref r3), new Ref<int>(ref r4),
            new Ref<int>(ref r5), new Ref<int>(ref r6), new Ref<int>(ref r7),
            new RefPack<long, Span<int>>(new Ref<long>(ref r8), new Ref<Span<int>>(ref r9Span)));
        Assert.Equal(9, RefPack<int, int, int, int, int, int, int, RefPack<long, Span<int>>>.Length);

        var mut9 = new MutateAndCollectVisitor();
        VisitOpenPack(ref rp9, ref mut9);
        Assert.Equal(9, mut9.Count);
        Assert.Equal(386L, mut9.Sum);
        Assert.Equal(2, r1);
        Assert.Equal(14, r7);
        Assert.Equal(240L, r8);

        var rp9RoSum = new ReadOnlySumVisitor();
        VisitOpenPackReadOnly(in rp9, ref rp9RoSum);
        Assert.Equal(9, rp9RoSum.Count);
        Assert.Equal(386L, rp9RoSum.Sum);

        var rp9Types = new TypeVisitor { Names = new List<string>() };
        VisitOpenPackTypes<RefPack<int, int, int, int, int, int, int, RefPack<long, Span<int>>>>(ref rp9Types);
        Assert.Equal(9, rp9Types.Names.Count);
        Assert.Equal("Int32", rp9Types.Names[0]);
        Assert.Equal("Int64", rp9Types.Names[7]);
        Assert.Equal("Span`1", rp9Types.Names[8]);

        // 2-element ReadOnlyRefPack<int, long>
        int c1 = 11;
        long c2 = 220L;
        var ro2 = new ReadOnlyRefPack<int, long>(new ReadOnlyRef<int>(in c1), new ReadOnlyRef<long>(in c2));
        Assert.Equal(2, ReadOnlyRefPack<int, long>.Length);

        var roPackSum2 = new ReadOnlySumVisitor();
        VisitOpenPackReadOnly(in ro2, ref roPackSum2);
        Assert.Equal(2, roPackSum2.Count);
        Assert.Equal(231L, roPackSum2.Sum);

        var ro2TypeNames = new List<string>();
        var ro2TypeVisitor = new TypeVisitor { Names = ro2TypeNames };
        VisitOpenPackTypes<ReadOnlyRefPack<int, long>>(ref ro2TypeVisitor);
        Assert.Equal(new[] { "Int32", "Int64" }, ro2TypeNames);

        // Mutable traversal of ReadOnlyRefPack throws NotSupportedException
        Assert.Throws<NotSupportedException>(() =>
        {
            int x = 1;
            long y = 2L;
            var roLocal = new ReadOnlyRefPack<int, long>(new ReadOnlyRef<int>(in x), new ReadOnlyRef<long>(in y));
            var mv = new MutateAndCollectVisitor();
            ReadOnlyRefPack<int, long>.ForEach(ref roLocal, ref mv);
        });

        // >7 elements: 9-element chunked ReadOnlyRefPack (7 + 2, including long and ref struct Span<int>)
        var ro9 = new ReadOnlyRefPack<int, int, int, int, int, int, int, ReadOnlyRefPack<long, Span<int>>>(
            new ReadOnlyRef<int>(in r1), new ReadOnlyRef<int>(in r2), new ReadOnlyRef<int>(in r3), new ReadOnlyRef<int>(in r4),
            new ReadOnlyRef<int>(in r5), new ReadOnlyRef<int>(in r6), new ReadOnlyRef<int>(in r7),
            new ReadOnlyRefPack<long, Span<int>>(new ReadOnlyRef<long>(in r8), new ReadOnlyRef<Span<int>>(in r9Span)));
        Assert.Equal(9, ReadOnlyRefPack<int, int, int, int, int, int, int, ReadOnlyRefPack<long, Span<int>>>.Length);

        var ro9Sum = new ReadOnlySumVisitor();
        VisitOpenPackReadOnly(in ro9, ref ro9Sum);
        Assert.Equal(9, ro9Sum.Count);
        Assert.Equal(386L, ro9Sum.Sum);

        var ro9Types = new TypeVisitor { Names = new List<string>() };
        VisitOpenPackTypes<ReadOnlyRefPack<int, int, int, int, int, int, int, ReadOnlyRefPack<long, Span<int>>>>(ref ro9Types);
        Assert.Equal(9, ro9Types.Names.Count);
        Assert.Equal("Int32", ro9Types.Names[0]);
        Assert.Equal("Int64", ro9Types.Names[7]);
        Assert.Equal("Span`1", ro9Types.Names[8]);

        Assert.Throws<NotSupportedException>(() =>
        {
            int z1 = 1, z2 = 2, z3 = 3, z4 = 4, z5 = 5, z6 = 6, z7 = 7;
            long z8 = 8L;
            var roChunked = new ReadOnlyRefPack<int, int, int, int, int, int, int, ReadOnlyRefPack<long>>(
                new ReadOnlyRef<int>(in z1), new ReadOnlyRef<int>(in z2), new ReadOnlyRef<int>(in z3), new ReadOnlyRef<int>(in z4),
                new ReadOnlyRef<int>(in z5), new ReadOnlyRef<int>(in z6), new ReadOnlyRef<int>(in z7),
                new ReadOnlyRefPack<long>(new ReadOnlyRef<long>(in z8)));
            var mv = new MutateAndCollectVisitor();
            ReadOnlyRefPack<int, int, int, int, int, int, int, ReadOnlyRefPack<long>>.ForEach(ref roChunked, ref mv);
        });
    }

    private sealed class PackBox<T>
    {
        public TypePack<T> P;
        public PackBox(T value) => P = new TypePack<T>(value);
    }

    private struct IdentityOrTagMapper : ITypePackMapper
    {
        public int Calls;
        public int OrdinalSum;

        public TOut Map<[ExactGenericParameter] TIn, [ExactGenericParameter] TOut>(int ordinal)
            where TIn : allows ref struct
            where TOut : allows ref struct
        {
            Calls++;
            OrdinalSum += ordinal;
            if (typeof(TOut) == typeof(int))
            {
                int val = (ordinal + 1) * 10 + (typeof(TIn) == typeof(string) ? 1 : typeof(TIn) == typeof(object) ? 2 : 3);
                return Unsafe.As<int, TOut>(ref val);
            }
            if (typeof(TOut) == typeof(string))
            {
                string s = typeof(TIn).Name + "#" + ordinal;
                return Unsafe.As<string, TOut>(ref s);
            }
            if (typeof(TOut) == typeof(object))
            {
                object o = (object)("obj:" + typeof(TIn).Name + "#" + ordinal);
                return Unsafe.As<object, TOut>(ref o);
            }
            throw new InvalidOperationException();
        }
    }

    private ref struct RefSpanMapper : ITypePackMapper
    {
        private Span<int> _backing;
        public int Calls;

        public RefSpanMapper(Span<int> backing)
        {
            _backing = backing;
            Calls = 0;
        }

        public TOut Map<[ExactGenericParameter] TIn, [ExactGenericParameter] TOut>(int ordinal)
            where TIn : allows ref struct
            where TOut : allows ref struct
        {
            Calls++;
            if (typeof(TOut) == typeof(Span<int>))
            {
                Span<int> slice = _backing.Slice(ordinal, 1);
                return Unsafe.As<Span<int>, TOut>(ref slice);
            }
            if (typeof(TOut) == typeof(int))
            {
                int v = _backing[ordinal] + ordinal;
                return Unsafe.As<int, TOut>(ref v);
            }
            throw new InvalidOperationException();
        }
    }

    private struct IndexedTypeCollector : ITypePackIndexedVisitor
    {
        public List<string> Entries;
        public void Visit<T>(int ordinal) where T : allows ref struct
            => Entries.Add(ordinal + ":" + typeof(T).Name);
    }

    private struct IndexedValueMutator : ITypePackIndexedValueVisitor
    {
        public int Sum;
        public void Visit<T>(int ordinal, scoped ref T item) where T : allows ref struct
        {
            if (typeof(T) == typeof(int))
            {
                ref int v = ref Unsafe.As<T, int>(ref item);
                v += ordinal;
                Sum += v;
            }
        }
    }

    private struct IndexedReadOnlyCollector : ITypePackIndexedReadOnlyVisitor
    {
        public int WeightedSum;
        public void Visit<T>(int ordinal, scoped in T item) where T : allows ref struct
        {
            if (typeof(T) == typeof(int))
                WeightedSum += ordinal * Unsafe.As<T, int>(ref Unsafe.AsRef(in item));
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (T elem, T mapped) SharedGenericPackHelper<T>(TypePack<T> p)
    {
        ref T r = ref TypePack<T>.ElementRef<T>(ref p, 0);
        ref readonly T ro = ref TypePack<T>.ElementReadOnlyRef<T>(in p, 0);
        Assert.True(Unsafe.AreSame(ref r, ref Unsafe.AsRef(in ro)));

        var mapper = new IdentityOrTagMapper();
        TypePack<T> selected = TypePack<T>.Select<TypePack<T>, IdentityOrTagMapper>(ref mapper, 0);
        Assert.Equal(1, mapper.Calls);
        return (r, selected.Item1);
    }

    private static void TestSharedGenericExactPackRegression()
    {
        // B1 regression: shared generic class/method holding & calling exact TypePack<T> with reference types
        var sBox = new PackBox<string>("hello");
        var oBox = new PackBox<object>(new object());
        Assert.Equal("hello", sBox.P.Item1);
        Assert.NotNull(oBox.P.Item1);

        (string sElem, string sMapped) = SharedGenericPackHelper(sBox.P);
        Assert.Equal("hello", sElem);
        Assert.Equal("String#0", sMapped);

        object marker = new object();
        (object oElem, object oMapped) = SharedGenericPackHelper(new TypePack<object>(marker));
        Assert.Same(marker, oElem);
        Assert.Equal("obj:Object#0", oMapped);

        // N4 metadata check: [ExactGenericParameter] on ElementRef / ElementReadOnlyRef
        Assert.NotNull(typeof(ITypePack<>).GetMethod(nameof(ITypePack<TypePackEmpty>.ElementRef))!.GetGenericArguments()[0].GetCustomAttribute<ExactGenericParameterAttribute>());
        Assert.NotNull(typeof(ITypePack<>).GetMethod(nameof(ITypePack<TypePackEmpty>.ElementReadOnlyRef))!.GetGenericArguments()[0].GetCustomAttribute<ExactGenericParameterAttribute>());
        Assert.NotNull(typeof(TypePack<>).GetMethod("ElementRef")!.GetGenericArguments()[0].GetCustomAttribute<ExactGenericParameterAttribute>());
        Assert.NotNull(typeof(RefTypePack<>).GetMethod("ElementRef")!.GetGenericArguments()[0].GetCustomAttribute<ExactGenericParameterAttribute>());
        Assert.NotNull(typeof(RefPack<>).GetMethod("ElementRef")!.GetGenericArguments()[0].GetCustomAttribute<ExactGenericParameterAttribute>());
        Assert.NotNull(typeof(ReadOnlyRefPack<>).GetMethod("ElementReadOnlyRef")!.GetGenericArguments()[0].GetCustomAttribute<ExactGenericParameterAttribute>());
    }

    private static void TestSelectIndexedAndElementRef()
    {
        // Select: 0, 1, 2, 7, 9 elements (TypePack)
        var mapper = new IdentityOrTagMapper();
        TypePackEmpty sel0 = TypePackEmpty.Select<TypePackEmpty, IdentityOrTagMapper>(ref mapper, 0);
        Assert.Equal(0, mapper.Calls);
        _ = sel0;

        var sel1 = TypePack<string>.Select<TypePack<int>, IdentityOrTagMapper>(ref mapper, 0);
        Assert.Equal(11, sel1.Item1);
        Assert.Equal(1, mapper.Calls);

        mapper = default;
        var sel2 = TypePack<string, object>.Select<TypePack<int, string>, IdentityOrTagMapper>(ref mapper, 5);
        Assert.Equal(61, sel2.Item1);
        Assert.Equal("Object#6", sel2.Item2);
        Assert.Equal(2, mapper.Calls);
        Assert.Equal(11, mapper.OrdinalSum);

        mapper = default;
        var sel7 = TypePack<int, int, int, int, int, int, string>.Select<TypePack<int, int, int, int, int, int, int>, IdentityOrTagMapper>(ref mapper, 0);
        Assert.Equal(13, sel7.Item1);
        Assert.Equal(71, sel7.Item7);
        Assert.Equal(7, mapper.Calls);
        Assert.Equal(21, mapper.OrdinalSum);

        mapper = default;
        var sel9 = TypePack<int, int, int, int, int, int, int, TypePack<string, object>>
            .Select<TypePack<int, int, int, int, int, int, int, TypePack<string, int>>, IdentityOrTagMapper>(ref mapper, 0);
        Assert.Equal(13, sel9.Item1);
        Assert.Equal(73, sel9.Item7);
        Assert.Equal("String#7", sel9.Rest.Item1);
        Assert.Equal(92, sel9.Rest.Item2);
        Assert.Equal(9, mapper.Calls);
        Assert.Equal(36, mapper.OrdinalSum);

        // Select into RefTypePack with ref struct Span<int> elements (including 9-element TRest)
        Span<int> backing = stackalloc int[] { 10, 20, 30, 40, 50, 60, 70, 80, 90 };
        var refMapper = new RefSpanMapper(backing);
        var refSel9 = TypePack<int, int, int, int, int, int, int, TypePack<int, int>>
            .Select<RefTypePack<Span<int>, int, int, int, int, int, int, RefTypePack<Span<int>, int>>, RefSpanMapper>(ref refMapper, 0);
        Assert.Equal(9, refMapper.Calls);
        refSel9.Item1[0] = 111;
        refSel9.Rest.Item1[0] = 888;
        Assert.Equal(111, backing[0]);
        Assert.Equal(888, backing[7]);
        Assert.Equal(21, refSel9.Item2);
        Assert.Equal(98, refSel9.Rest.Item2);

        // Indexed ForEachType / ForEach / ForEachReadOnly across >7 TRest with non-zero offset
        var idxTypes = new IndexedTypeCollector { Entries = new List<string>() };
        TypePack<int, int, int, int, int, int, int, TypePack<string, object>>.ForEachType(ref idxTypes, 10);
        Assert.Equal(9, idxTypes.Entries.Count);
        Assert.Equal("10:Int32", idxTypes.Entries[0]);
        Assert.Equal("17:String", idxTypes.Entries[7]);
        Assert.Equal("18:Object", idxTypes.Entries[8]);

        var numPack9 = new TypePack<int, int, int, int, int, int, int, TypePack<int, int>>(
            1, 1, 1, 1, 1, 1, 1, new TypePack<int, int>(1, 1));
        var idxMut = new IndexedValueMutator();
        TypePack<int, int, int, int, int, int, int, TypePack<int, int>>.ForEach(ref numPack9, ref idxMut, 2);
        Assert.Equal(3, numPack9.Item1);
        Assert.Equal(10, numPack9.Rest.Item1);
        Assert.Equal(11, numPack9.Rest.Item2);
        Assert.Equal(63, idxMut.Sum);

        var idxRo = new IndexedReadOnlyCollector();
        TypePack<int, int, int, int, int, int, int, TypePack<int, int>>.ForEachReadOnly(in numPack9, ref idxRo, 1);
        Assert.Equal(1 * 3 + 2 * 4 + 3 * 5 + 4 * 6 + 5 * 7 + 6 * 8 + 7 * 9 + 8 * 10 + 9 * 11, idxRo.WeightedSum);

        // ElementRef & ElementReadOnlyRef: duplicates, ref struct, >7 TRest, OOB/negative, mismatch, ReadOnlyRefPack
        var dup = new TypePack<int, int>(10, 20);
        TypePack<int, int>.ElementRef<int>(ref dup, 0) = 100;
        TypePack<int, int>.ElementRef<int>(ref dup, 1) = 200;
        Assert.Equal(100, dup.Item1);
        Assert.Equal(200, dup.Item2);
        Assert.Equal(200, TypePack<int, int>.ElementReadOnlyRef<int>(in dup, 1));

        Assert.Equal(11, TypePack<int, int, int, int, int, int, int, TypePack<int, int>>.ElementRef<int>(ref numPack9, 8));
        Assert.Equal(11, TypePack<int, int, int, int, int, int, int, TypePack<int, int>>.ElementReadOnlyRef<int>(in numPack9, 8));

        Span<int> s0 = stackalloc int[] { 5, 6 };
        var rpSpan = new RefTypePack<Span<int>, string>(s0, "ok");
        RefTypePack<Span<int>, string>.ElementRef<Span<int>>(ref rpSpan, 0)[1] = 66;
        Assert.Equal(66, s0[1]);
        Assert.Equal("ok", RefTypePack<Span<int>, string>.ElementReadOnlyRef<string>(in rpSpan, 1));

        Assert.Throws<ArgumentOutOfRangeException>(() => { var p = new TypePack<int>(1); _ = TypePack<int>.ElementRef<int>(ref p, -1); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { var p = new TypePack<int>(1); _ = TypePack<int>.ElementRef<int>(ref p, 1); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { var p = default(TypePackEmpty); _ = TypePackEmpty.ElementRef<int>(ref p, 0); });
        Assert.Throws<InvalidCastException>(() => { var p = new TypePack<string>("a"); _ = TypePack<string>.ElementRef<object>(ref p, 0); });
        Assert.Throws<InvalidCastException>(() => { var p = new TypePack<int>(1); _ = TypePack<int>.ElementReadOnlyRef<long>(in p, 0); });

        Assert.Throws<NotSupportedException>(() =>
        {
            int x = 7;
            var rop = new ReadOnlyRefPack<int>(new ReadOnlyRef<int>(in x));
            _ = ReadOnlyRefPack<int>.ElementRef<int>(ref rop, 0);
        });
        int yVal = 42;
        var ropOk = new ReadOnlyRefPack<int>(new ReadOnlyRef<int>(in yVal));
        Assert.Equal(42, ReadOnlyRefPack<int>.ElementReadOnlyRef<int>(in ropOk, 0));
    }

    private readonly struct SampleStructCallable : IInlineParameters
    {
        public static int Length => 2;
        public static InlineParameterInfo Get(int index) => index switch
        {
            0 => new InlineParameterInfo(RefKind.Ref),
            1 => new InlineParameterInfo(RefKind.In),
            _ => throw new ArgumentOutOfRangeException(nameof(index)),
        };
    }

    private sealed class SampleClassCallable : IInlineParameters
    {
        public static int Length => 1;
        public static InlineParameterInfo Get(int index) => index == 0
            ? new InlineParameterInfo(RefKind.RefReadOnlyParameter)
            : throw new ArgumentOutOfRangeException(nameof(index));
    }

    private readonly ref struct SampleRefStructCallable : IInlineParameters
    {
        public static int Length => 1;
        public static InlineParameterInfo Get(int index) => index == 0
            ? new InlineParameterInfo(RefKind.Out)
            : throw new ArgumentOutOfRangeException(nameof(index));
    }

    private static (int len, RefKind first) InspectParameters<TCallable>()
        where TCallable : IInlineParameters, allows ref struct
    {
        InlineParameterList<TCallable> list = default;
        return (list.Length, list[0].RefKind);
    }

    private static void TestInlineParameterMetadataContract()
    {
        // B2: InlineParameterAttribute has () and (RefKind) ctors & targets Method | Parameter
        AttributeUsageAttribute projectionUsage = typeof(InlineParameterAttribute).GetCustomAttribute<AttributeUsageAttribute>()!;
        Assert.Equal(AttributeTargets.Method | AttributeTargets.Parameter, projectionUsage.ValidOn);
        Assert.False(projectionUsage.Inherited);
        Assert.False(projectionUsage.AllowMultiple);
        ConstructorInfo[] ctors = typeof(InlineParameterAttribute).GetConstructors();
        Assert.Equal(2, ctors.Length);
        Assert.Contains(ctors, c => c.GetParameters().Length == 0);
        Assert.Contains(ctors, c => c.GetParameters() is [{ ParameterType: var pt }] && pt == typeof(RefKind));
        Assert.Null(typeof(InlineParameterAttribute).GetProperty("ParameterCount"));
        Assert.Equal(RefKind.None, new InlineParameterAttribute().RefKind);
        Assert.Equal(RefKind.In, new InlineParameterAttribute(RefKind.In).RefKind);

        var usage = typeof(InlineCallableAttribute).GetCustomAttribute<AttributeUsageAttribute>()!;
        Assert.Equal(AttributeTargets.Interface, usage.ValidOn);
        Assert.Null(typeof(InlineCallableAttribute).GetProperty("Parameters"));

        // B3: IInlineParameters & InlineParameterList<TCallable> (struct, class, ref struct)
        Assert.Equal((2, RefKind.Ref), InspectParameters<SampleStructCallable>());
        InlineParameterList<SampleStructCallable> sList = default;
        Assert.Equal(RefKind.In, sList[1].RefKind);
        Assert.Equal((1, RefKind.RefReadOnlyParameter), InspectParameters<SampleClassCallable>());
        Assert.Equal((1, RefKind.Out), InspectParameters<SampleRefStructCallable>());
    }

    private struct EmptyTag { }

    [StructLayout(LayoutKind.Explicit, Size = 8)]
    private struct LeadingPad4Int
    {
        [FieldOffset(4)] public int Value;
    }

    [StructLayout(LayoutKind.Explicit, Size = 16)]
    private struct LeadingPad8Int
    {
        [FieldOffset(8)] public int Value;
    }

    private struct EmptyThenInt
    {
        public EmptyTag Pad;
        public int Value;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static EmptyTag ReturnEmpty(EmptyTag e) => e;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeLeadingPad4(LeadingPad4Int s) => s.Value;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static LeadingPad4Int MakeLeadingPad4(int x) => new LeadingPad4Int { Value = x };

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeLeadingPad8(LeadingPad8Int s) => s.Value;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static LeadingPad8Int MakeLeadingPad8(int x) => new LeadingPad8Int { Value = x };

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeEmptyThenInt(EmptyThenInt s) => s.Value;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static EmptyThenInt MakeEmptyThenInt(int x) => new EmptyThenInt { Pad = default, Value = x };

    private static void TestJitEmptyAndLeadingPaddingStructPromotion()
    {
        EmptyTag e = ReturnEmpty(default);
        _ = e;

        for (int i = 1; i <= 5; i++)
        {
            LeadingPad4Int p4 = new LeadingPad4Int { Value = 0x12340000 + i };
            Assert.Equal(0x12340000 + i, ConsumeLeadingPad4(p4));
            Assert.Equal(0x56780000 + i, MakeLeadingPad4(0x56780000 + i).Value);

            LeadingPad8Int p8 = new LeadingPad8Int { Value = 0x22330000 + i };
            Assert.Equal(0x22330000 + i, ConsumeLeadingPad8(p8));
            Assert.Equal(0x66770000 + i, MakeLeadingPad8(0x66770000 + i).Value);

            EmptyThenInt et = new EmptyThenInt { Pad = default, Value = 0x33440000 + i };
            Assert.Equal(0x33440000 + i, ConsumeEmptyThenInt(et));
            Assert.Equal(0x77880000 + i, MakeEmptyThenInt(0x77880000 + i).Value);
        }
    }

    [Fact]
    public static void TestEntryPoint()
    {
        TestInlineArrayConst();
        TestConstValues();
        TestRefsAndRefValueTuples();
        TestTypePacks();
        TestRefPacksAndReadOnlyRefPacks();
        TestSharedGenericExactPackRegression();
        TestSelectIndexedAndElementRef();
        TestInlineParameterMetadataContract();
        TestJitEmptyAndLeadingPaddingStructPromotion();
    }
}
