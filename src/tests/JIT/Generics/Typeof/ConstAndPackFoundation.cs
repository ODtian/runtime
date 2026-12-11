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

    private static Span<int> MoveLocalSpan(int[] backing)
    {
        Span<int> localSpan = backing;
        return Ownership.Move(ref localSpan);
    }

    private static void SwapLocalWithParamRefSpan(int[] localBacking, ref Span<int> paramRefSpan)
    {
        Span<int> localSpan = localBacking;
        Ownership.Swap(ref localSpan, ref paramRefSpan);
        if (!localSpan.IsEmpty)
            localSpan[0] += 1000;
    }

    private static void TestRefsAndRefValueTuplesAndOwnership()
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

        // Ownership.Move and Ownership.Swap (value type, reference type, ref struct)
        int m = 123;
        int moved = Ownership.Move(ref m);
        Assert.Equal(123, moved);
        Assert.Equal(0, m);

        string strA = "alpha";
        string strB = "beta";
        Ownership.Swap(ref strA, ref strB);
        Assert.Equal("beta", strA);
        Assert.Equal("alpha", strB);

        Span<int> sp1 = stackalloc int[] { 10, 20 };
        Span<int> sp2 = stackalloc int[] { 30, 40, 50 };
        Ownership.Swap(ref sp1, ref sp2);
        Assert.Equal(3, sp1.Length);
        Assert.Equal(30, sp1[0]);
        Assert.Equal(2, sp2.Length);
        Assert.Equal(10, sp2[0]);

        Span<int> movedSpan = Ownership.Move(ref sp1);
        Assert.Equal(3, movedSpan.Length);
        Assert.True(sp1.IsEmpty);

        // B3 ref-safety: scoped op_Dereference / op_DereferenceReadOnly / Ownership.Move / Ownership.Swap
        int scopedTarget = 55;
        DerefLocalRef(ref scopedTarget) = 66;
        Assert.Equal(66, scopedTarget);
        Assert.Equal(66, DerefReadOnlyLocalRef(in scopedTarget));
        Assert.Equal(66, DerefReadOnlyLocalReadOnlyRef(in scopedTarget));

        int[] moveBacking = new int[] { 7, 8, 9 };
        Span<int> returnedSpan = MoveLocalSpan(moveBacking);
        Assert.Equal(3, returnedSpan.Length);
        Assert.Equal(8, returnedSpan[1]);

        int[] origArr = new int[] { 5, 6 };
        int[] swapArr = new int[] { 70, 80, 90 };
        Span<int> paramSpan = origArr;
        SwapLocalWithParamRefSpan(swapArr, ref paramSpan);
        Assert.Equal(3, paramSpan.Length);
        Assert.Equal(70, paramSpan[0]);
        Assert.Equal(1005, origArr[0]);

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

    private interface IWitness
    {
        static abstract int Tag { get; }
    }

    private readonly struct W1 : IWitness { public static int Tag => 1; }
    private readonly struct W2 : IWitness { public static int Tag => 2; }
    private readonly struct W3 : IWitness { public static int Tag => 3; }
    private readonly struct W4 : IWitness { public static int Tag => 4; }
    private readonly struct W5 : IWitness { public static int Tag => 5; }
    private readonly struct W6 : IWitness { public static int Tag => 6; }
    private readonly struct W7 : IWitness { public static int Tag => 7; }
    private readonly struct W8 : IWitness { public static int Tag => 8; }
    private readonly struct W9 : IWitness { public static int Tag => 9; }
    private readonly struct W10 : IWitness { public static int Tag => 10; }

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

    private ref struct SpanWitnessVisitor : ITypePackWitnessVisitor
    {
        private Span<int> _dest;
        public int Count;

        public SpanWitnessVisitor(Span<int> dest)
        {
            _dest = dest;
            Count = 0;
        }

        public void Visit<T, TWitness>(scoped ref T item)
            where T : allows ref struct
            where TWitness : allows ref struct
        {
            int tag = int.Parse(typeof(TWitness).Name.Substring(1));
            int val = typeof(T) == typeof(int)
                ? Unsafe.As<T, int>(ref item)
                : typeof(T) == typeof(Ref<int>)
                    ? Unsafe.As<T, Ref<int>>(ref item).Value
                    : typeof(T) == typeof(Span<int>)
                        ? Unsafe.As<T, Span<int>>(ref item)[0]
                        : 0;
            _dest[Count++] = tag * 100 + val;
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
            else if (typeof(T) == typeof(Span<int>))
                Sum += Unsafe.As<T, Span<int>>(ref Unsafe.AsRef(in item))[0];
        }
    }

    private struct WitnessZipVisitor : ITypePackWitnessVisitor
    {
        public List<string> Log;

        public void Visit<T, TWitness>(scoped ref T item)
            where T : allows ref struct
            where TWitness : allows ref struct
        {
            string val = typeof(T) == typeof(int)
                ? Unsafe.As<T, int>(ref item).ToString()
                : typeof(T) == typeof(long)
                    ? Unsafe.As<T, long>(ref item).ToString()
                    : typeof(T) == typeof(string)
                        ? Unsafe.As<T, string>(ref item)
                        : typeof(T) == typeof(Ref<int>)
                            ? Unsafe.As<T, Ref<int>>(ref item).Value.ToString()
                            : typeof(T).Name;
            Log.Add($"{typeof(TWitness).Name}:{val}");
        }
    }

    private struct MutateWithWitnessVisitor : ITypePackWitnessVisitor
    {
        public List<string> Log;

        public void Visit<T, TWitness>(scoped ref T item)
            where T : allows ref struct
            where TWitness : allows ref struct
        {
            int tag = int.Parse(typeof(TWitness).Name.Substring(1));
            if (typeof(T) == typeof(int))
            {
                ref int v = ref Unsafe.As<T, int>(ref item);
                v += tag * 10;
                Log.Add($"{typeof(TWitness).Name}:Int32={v}");
            }
            else if (typeof(T) == typeof(long))
            {
                ref long v = ref Unsafe.As<T, long>(ref item);
                v += tag * 100L;
                Log.Add($"{typeof(TWitness).Name}:Int64={v}");
            }
            else if (typeof(T) == typeof(Span<int>))
            {
                Span<int> sp = Unsafe.As<T, Span<int>>(ref item);
                sp[0] += tag;
                Log.Add($"{typeof(TWitness).Name}:Span={sp[0]}");
            }
        }
    }

    private struct ReadOnlyWitnessZipVisitor : ITypePackReadOnlyWitnessVisitor
    {
        public long WeightedSum;
        public int Count;

        public void Visit<T, TWitness>(scoped in T item)
            where T : allows ref struct
            where TWitness : allows ref struct
        {
            Count++;
            int weight = int.Parse(typeof(TWitness).Name.Substring(1));
            if (typeof(T) == typeof(int))
                WeightedSum += weight * (long)Unsafe.As<T, int>(ref Unsafe.AsRef(in item));
            else if (typeof(T) == typeof(long))
                WeightedSum += weight * Unsafe.As<T, long>(ref Unsafe.AsRef(in item));
            else if (typeof(T) == typeof(Span<int>))
                WeightedSum += weight * (long)Unsafe.As<T, Span<int>>(ref Unsafe.AsRef(in item))[0];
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

    private struct TypeWitnessVisitor : ITypePackTypeWitnessVisitor
    {
        public List<string> Pairs;

        public void Visit<T, TWitness>()
            where T : allows ref struct
            where TWitness : allows ref struct
        {
            Pairs.Add($"{typeof(T).Name}/{typeof(TWitness).Name}");
        }
    }

    private static void VisitOpenPack<TPack, TWitnessPack>(ref TPack pack, List<string> log)
        where TPack : ITypePack<TPack>, allows ref struct
        where TWitnessPack : ITypePackWitness, allows ref struct
    {
        var v = new WitnessZipVisitor { Log = log };
        TPack.ForEachWithWitness<TWitnessPack, WitnessZipVisitor>(ref pack, ref v);
    }

    private static void TestTypePacks()
    {
        // Empty pack
        Assert.Equal(0, TypePackEmpty.Length);
        var empty = default(TypePackEmpty);
        var emptyLog = new List<string>();
        VisitOpenPack<TypePackEmpty, TypePackEmpty>(ref empty, emptyLog);
        Assert.Empty(emptyLog);

        // 10-element chunked TypePack (7 + 3)
        var pack10 = new TypePack<int, int, int, int, int, int, int, TypePack<int, int, int>>(
            1, 2, 3, 4, 5, 6, 7, new TypePack<int, int, int>(8, 9, 10));
        Assert.Equal(10, TypePack<int, int, int, int, int, int, int, TypePack<int, int, int>>.Length);

        var roSum = new ReadOnlySumVisitor();
        TypePack<int, int, int, int, int, int, int, TypePack<int, int, int>>.ForEachReadOnly(in pack10, ref roSum);
        Assert.Equal(55, roSum.Sum);

        var mut = new MutateAndCollectVisitor();
        TypePack<int, int, int, int, int, int, int, TypePack<int, int, int>>.ForEach(ref pack10, ref mut);
        Assert.Equal(10, mut.Count);
        Assert.Equal(110, mut.Sum);
        Assert.Equal(2, pack10.Item1);
        Assert.Equal(20, pack10.Rest.Item3);

        // 10-element parallel witness zip via open-generic ITypePack<TPack>.ForEachWithWitness
        var zipLog = new List<string>();
        VisitOpenPack<
            TypePack<int, int, int, int, int, int, int, TypePack<int, int, int>>,
            TypePack<W1, W2, W3, W4, W5, W6, W7, TypePack<W8, W9, W10>>>(ref pack10, zipLog);
        Assert.Equal(10, zipLog.Count);
        for (int i = 0; i < 10; i++)
            Assert.Equal($"W{i + 1}:{(i + 1) * 2}", zipLog[i]);

        // ReadOnlyWithWitness on 10-element pack
        var roW = new ReadOnlyWitnessZipVisitor();
        TypePack<int, int, int, int, int, int, int, TypePack<int, int, int>>.ForEachReadOnlyWithWitness<
            TypePack<W1, W2, W3, W4, W5, W6, W7, TypePack<W8, W9, W10>>,
            ReadOnlyWitnessZipVisitor>(in pack10, ref roW);
        // sum(i * 2i for i=1..10) = 2 * 385 = 770
        Assert.Equal(770, roW.WeightedSum);

        // Type-only traversal (ForEachType & ForEachTypeWithWitness)
        var typeNames = new List<string>();
        var tv = new TypeVisitor { Names = typeNames };
        TypePack<int, string, double>.ForEachType(ref tv);
        Assert.Equal(new[] { "Int32", "String", "Double" }, typeNames);

        var typePairs = new List<string>();
        var twv = new TypeWitnessVisitor { Pairs = typePairs };
        TypePack<int, string, double>.ForEachTypeWithWitness<TypePack<W1, W2, W3>, TypeWitnessVisitor>(ref twv);
        Assert.Equal(new[] { "Int32/W1", "String/W2", "Double/W3" }, typePairs);

        // RefTypePack (9-element chunked ref pack holding Ref<int> and Span<int>, zipped with non-ref TypePack witness!)
        int r1 = 10;
        int r8 = 80;
        Span<int> span = stackalloc int[] { 77 };
        var refPack = new RefTypePack<Ref<int>, Span<int>, int, int, int, int, int, RefTypePack<Ref<int>, string>>(
            new Ref<int>(ref r1), span, 3, 4, 5, 6, 7,
            new RefTypePack<Ref<int>, string>(new Ref<int>(ref r8), "end"));
        Assert.Equal(9, RefTypePack<Ref<int>, Span<int>, int, int, int, int, int, RefTypePack<Ref<int>, string>>.Length);

        var refMut = new MutateAndCollectVisitor();
        RefTypePack<Ref<int>, Span<int>, int, int, int, int, int, RefTypePack<Ref<int>, string>>.ForEach(ref refPack, ref refMut);
        Assert.Equal(9, refMut.Count);
        Assert.Equal(15, r1);
        Assert.Equal(85, r8);

        var refZipLog = new List<string>();
        VisitOpenPack<
            RefTypePack<Ref<int>, Span<int>, int, int, int, int, int, RefTypePack<Ref<int>, string>>,
            TypePack<W1, W2, W3, W4, W5, W6, W7, TypePack<W8, W9>>>(ref refPack, refZipLog);
        Assert.Equal(9, refZipLog.Count);
        Assert.Equal("W1:15", refZipLog[0]);
        Assert.Equal("W2:Span`1", refZipLog[1]);
        Assert.Equal("W8:85", refZipLog[7]);
        Assert.Equal("W9:end", refZipLog[8]);

        // Ref struct visitor holding Span<int> with both TypePack and RefTypePack (B3 scoped ref-safety)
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

        Span<int> witnessOut = stackalloc int[3];
        var rwVisitor = new SpanWitnessVisitor(witnessOut);
        RefTypePack<Ref<int>, Span<int>, int>.ForEachWithWitness<TypePack<W1, W2, W3>, SpanWitnessVisitor>(ref rp3, ref rwVisitor);
        Assert.Equal(3, rwVisitor.Count);
        Assert.Equal(144, witnessOut[0]);
        Assert.Equal(255, witnessOut[1]);
        Assert.Equal(366, witnessOut[2]);

        // B4 metadata verification: [AllowsNonCopyable] on TWitness and TWitnessPack
        Assert.NotNull(typeof(ITypePackWitnessVisitor).GetMethod("Visit")!.GetGenericArguments()[1].GetCustomAttribute<AllowsNonCopyableAttribute>());
        Assert.NotNull(typeof(ITypePackReadOnlyWitnessVisitor).GetMethod("Visit")!.GetGenericArguments()[1].GetCustomAttribute<AllowsNonCopyableAttribute>());
        Assert.NotNull(typeof(ITypePackTypeWitnessVisitor).GetMethod("Visit")!.GetGenericArguments()[1].GetCustomAttribute<AllowsNonCopyableAttribute>());
        Assert.NotNull(typeof(ITypePack<>).GetMethod("ForEachWithWitness")!.GetGenericArguments()[0].GetCustomAttribute<AllowsNonCopyableAttribute>());
        Assert.NotNull(typeof(ITypePack<>).GetMethod("ForEachReadOnlyWithWitness")!.GetGenericArguments()[0].GetCustomAttribute<AllowsNonCopyableAttribute>());
        Assert.NotNull(typeof(ITypePack<>).GetMethod("ForEachTypeWithWitness")!.GetGenericArguments()[0].GetCustomAttribute<AllowsNonCopyableAttribute>());
        Assert.NotNull(typeof(TypePack<>).GetMethod("ForEachWithWitness")!.GetGenericArguments()[0].GetCustomAttribute<AllowsNonCopyableAttribute>());
        Assert.NotNull(typeof(RefTypePack<>).GetMethod("ForEachWithWitness")!.GetGenericArguments()[0].GetCustomAttribute<AllowsNonCopyableAttribute>());
        Assert.NotNull(typeof(RefPack<>).GetGenericArguments()[0].GetCustomAttribute<ExactGenericParameterAttribute>());
        Assert.NotNull(typeof(RefPack<>).GetGenericArguments()[0].GetCustomAttribute<AllowsNonCopyableAttribute>());
        Assert.NotNull(typeof(RefPack<>).GetMethod("ForEachWithWitness")!.GetGenericArguments()[0].GetCustomAttribute<AllowsNonCopyableAttribute>());
        Assert.NotNull(typeof(ReadOnlyRefPack<>).GetGenericArguments()[0].GetCustomAttribute<ExactGenericParameterAttribute>());
        Assert.NotNull(typeof(ReadOnlyRefPack<>).GetGenericArguments()[0].GetCustomAttribute<AllowsNonCopyableAttribute>());
        Assert.NotNull(typeof(ReadOnlyRefPack<>).GetMethod("ForEachReadOnlyWithWitness")!.GetGenericArguments()[0].GetCustomAttribute<AllowsNonCopyableAttribute>());

        // Shape mismatch throws InvalidOperationException
        Assert.Throws<InvalidOperationException>(() =>
        {
            var p2 = new TypePack<int, int>(1, 2);
            var badLog = new List<string>();
            VisitOpenPack<TypePack<int, int>, TypePack<W1>>(ref p2, badLog);
        });
        Assert.Throws<InvalidOperationException>(() =>
        {
            var p0 = default(TypePackEmpty);
            var badLog = new List<string>();
            VisitOpenPack<TypePackEmpty, TypePack<W1>>(ref p0, badLog);
        });
    }

    private static void TestRefPacksAndReadOnlyRefPacks()
    {
        // ScopedRefAttribute allows both Parameter and Field (for expand-ref fields)
        AttributeUsageAttribute scopedRefUsage = typeof(ScopedRefAttribute).GetCustomAttribute<AttributeUsageAttribute>()!;
        Assert.NotNull(scopedRefUsage);
        Assert.Equal(AttributeTargets.Parameter | AttributeTargets.Field, scopedRefUsage.ValidOn);
        Assert.False(scopedRefUsage.Inherited);

        // 2-element RefPack<int, long>: in-place mutation, readonly traversal, and witness zipping (T is Ti, not Ref<Ti>)
        int a = 10;
        long b = 100L;
        var rp2 = new RefPack<int, long>(new Ref<int>(ref a), new Ref<long>(ref b));
        Assert.Equal(2, RefPack<int, long>.Length);

        var mut2 = new MutateAndCollectVisitor();
        RefPack<int, long>.ForEach(ref rp2, ref mut2);
        Assert.Equal(2, mut2.Count);
        Assert.Equal(320L, mut2.Sum);
        Assert.Equal(20, a);
        Assert.Equal(300L, b);

        var roSum2 = new ReadOnlySumVisitor();
        RefPack<int, long>.ForEachReadOnly(in rp2, ref roSum2);
        Assert.Equal(2, roSum2.Count);
        Assert.Equal(320L, roSum2.Sum);

        var mutWitness2 = new MutateWithWitnessVisitor { Log = new List<string>() };
        RefPack<int, long>.ForEachWithWitness<TypePack<W1, W2>, MutateWithWitnessVisitor>(ref rp2, ref mutWitness2);
        Assert.Equal(30, a);
        Assert.Equal(500L, b);
        Assert.Equal(new[] { "W1:Int32=30", "W2:Int64=500" }, mutWitness2.Log);

        var roWitness2 = new ReadOnlyWitnessZipVisitor();
        RefPack<int, long>.ForEachReadOnlyWithWitness<TypePack<W1, W2>, ReadOnlyWitnessZipVisitor>(in rp2, ref roWitness2);
        Assert.Equal(2, roWitness2.Count);
        Assert.Equal(1030L, roWitness2.WeightedSum);

        var rp2TypeNames = new List<string>();
        var rp2TypeVisitor = new TypeVisitor { Names = rp2TypeNames };
        RefPack<int, long>.ForEachType(ref rp2TypeVisitor);
        Assert.Equal(new[] { "Int32", "Int64" }, rp2TypeNames);

        var rp2TypePairs = new List<string>();
        var rp2TypeWitnessVisitor = new TypeWitnessVisitor { Pairs = rp2TypePairs };
        RefPack<int, long>.ForEachTypeWithWitness<TypePack<W1, W2>, TypeWitnessVisitor>(ref rp2TypeWitnessVisitor);
        Assert.Equal(new[] { "Int32/W1", "Int64/W2" }, rp2TypePairs);

        // RefPack used as witness pack
        var tpAsData = new TypePack<int, long>(5, 6L);
        var mutFromRefPackWitness = new MutateWithWitnessVisitor { Log = new List<string>() };
        TypePack<int, long>.ForEachWithWitness<RefPack<W1, W2>, MutateWithWitnessVisitor>(ref tpAsData, ref mutFromRefPackWitness);
        Assert.Equal(15, tpAsData.Item1);
        Assert.Equal(206L, tpAsData.Item2);
        Assert.Equal(new[] { "W1:Int32=15", "W2:Int64=206" }, mutFromRefPackWitness.Log);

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
        RefPack<int, int, int, int, int, int, int, RefPack<long, Span<int>>>.ForEach(ref rp9, ref mut9);
        Assert.Equal(9, mut9.Count);
        Assert.Equal(386L, mut9.Sum);
        Assert.Equal(2, r1);
        Assert.Equal(14, r7);
        Assert.Equal(240L, r8);

        var mutWitness9 = new MutateWithWitnessVisitor { Log = new List<string>() };
        RefPack<int, int, int, int, int, int, int, RefPack<long, Span<int>>>.ForEachWithWitness<
            TypePack<W1, W2, W3, W4, W5, W6, W7, TypePack<W8, W9>>,
            MutateWithWitnessVisitor>(ref rp9, ref mutWitness9);
        Assert.Equal(12, r1);
        Assert.Equal(84, r7);
        Assert.Equal(1040L, r8);
        Assert.Equal(99, r9Span[0]);
        Assert.Equal(9, mutWitness9.Log.Count);
        Assert.Equal("W1:Int32=12", mutWitness9.Log[0]);
        Assert.Equal("W7:Int32=84", mutWitness9.Log[6]);
        Assert.Equal("W8:Int64=1040", mutWitness9.Log[7]);
        Assert.Equal("W9:Span=99", mutWitness9.Log[8]);

        var rp9OpenLog = new List<string>();
        VisitOpenPack<
            RefPack<int, int, int, int, int, int, int, RefPack<long, Span<int>>>,
            TypePack<W1, W2, W3, W4, W5, W6, W7, TypePack<W8, W9>>>(ref rp9, rp9OpenLog);
        Assert.Equal(9, rp9OpenLog.Count);
        Assert.Equal("W1:12", rp9OpenLog[0]);
        Assert.Equal("W8:1040", rp9OpenLog[7]);
        Assert.Equal("W9:Span`1", rp9OpenLog[8]);

        var rp9RoSum = new ReadOnlySumVisitor();
        RefPack<int, int, int, int, int, int, int, RefPack<long, Span<int>>>.ForEachReadOnly(in rp9, ref rp9RoSum);
        Assert.Equal(9, rp9RoSum.Count);
        Assert.Equal(1475L, rp9RoSum.Sum);

        var rp9RoWitness = new ReadOnlyWitnessZipVisitor();
        RefPack<int, int, int, int, int, int, int, RefPack<long, Span<int>>>.ForEachReadOnlyWithWitness<
            TypePack<W1, W2, W3, W4, W5, W6, W7, TypePack<W8, W9>>,
            ReadOnlyWitnessZipVisitor>(in rp9, ref rp9RoWitness);
        Assert.Equal(9, rp9RoWitness.Count);
        Assert.Equal(10891L, rp9RoWitness.WeightedSum);

        // 2-element ReadOnlyRefPack<int, long>
        int c1 = 11;
        long c2 = 220L;
        var ro2 = new ReadOnlyRefPack<int, long>(new ReadOnlyRef<int>(in c1), new ReadOnlyRef<long>(in c2));
        Assert.Equal(2, ReadOnlyRefPack<int, long>.Length);

        var roPackSum2 = new ReadOnlySumVisitor();
        ReadOnlyRefPack<int, long>.ForEachReadOnly(in ro2, ref roPackSum2);
        Assert.Equal(2, roPackSum2.Count);
        Assert.Equal(231L, roPackSum2.Sum);

        var roPackWitness2 = new ReadOnlyWitnessZipVisitor();
        ReadOnlyRefPack<int, long>.ForEachReadOnlyWithWitness<TypePack<W1, W2>, ReadOnlyWitnessZipVisitor>(in ro2, ref roPackWitness2);
        Assert.Equal(2, roPackWitness2.Count);
        Assert.Equal(451L, roPackWitness2.WeightedSum);

        var ro2TypeNames = new List<string>();
        var ro2TypeVisitor = new TypeVisitor { Names = ro2TypeNames };
        ReadOnlyRefPack<int, long>.ForEachType(ref ro2TypeVisitor);
        Assert.Equal(new[] { "Int32", "Int64" }, ro2TypeNames);

        var ro2TypePairs = new List<string>();
        var ro2TypeWitnessVisitor = new TypeWitnessVisitor { Pairs = ro2TypePairs };
        ReadOnlyRefPack<int, long>.ForEachTypeWithWitness<TypePack<W1, W2>, TypeWitnessVisitor>(ref ro2TypeWitnessVisitor);
        Assert.Equal(new[] { "Int32/W1", "Int64/W2" }, ro2TypePairs);

        // ReadOnlyRefPack used as witness pack
        var tpRoWitness = new ReadOnlyWitnessZipVisitor();
        TypePack<int, long>.ForEachReadOnlyWithWitness<ReadOnlyRefPack<W1, W2>, ReadOnlyWitnessZipVisitor>(in tpAsData, ref tpRoWitness);
        Assert.Equal(2, tpRoWitness.Count);
        Assert.Equal(15L + 2L * 206L, tpRoWitness.WeightedSum);

        // Mutable traversal of ReadOnlyRefPack throws NotSupportedException
        Assert.Throws<NotSupportedException>(() =>
        {
            int x = 1;
            long y = 2L;
            var roLocal = new ReadOnlyRefPack<int, long>(new ReadOnlyRef<int>(in x), new ReadOnlyRef<long>(in y));
            var mv = new MutateAndCollectVisitor();
            ReadOnlyRefPack<int, long>.ForEach(ref roLocal, ref mv);
        });
        Assert.Throws<NotSupportedException>(() =>
        {
            int x = 1;
            long y = 2L;
            var roLocal = new ReadOnlyRefPack<int, long>(new ReadOnlyRef<int>(in x), new ReadOnlyRef<long>(in y));
            var mwv = new MutateWithWitnessVisitor { Log = new List<string>() };
            ReadOnlyRefPack<int, long>.ForEachWithWitness<TypePack<W1, W2>, MutateWithWitnessVisitor>(ref roLocal, ref mwv);
        });

        // >7 elements: 9-element chunked ReadOnlyRefPack (7 + 2, including long and ref struct Span<int>)
        var ro9 = new ReadOnlyRefPack<int, int, int, int, int, int, int, ReadOnlyRefPack<long, Span<int>>>(
            new ReadOnlyRef<int>(in r1), new ReadOnlyRef<int>(in r2), new ReadOnlyRef<int>(in r3), new ReadOnlyRef<int>(in r4),
            new ReadOnlyRef<int>(in r5), new ReadOnlyRef<int>(in r6), new ReadOnlyRef<int>(in r7),
            new ReadOnlyRefPack<long, Span<int>>(new ReadOnlyRef<long>(in r8), new ReadOnlyRef<Span<int>>(in r9Span)));
        Assert.Equal(9, ReadOnlyRefPack<int, int, int, int, int, int, int, ReadOnlyRefPack<long, Span<int>>>.Length);

        var ro9Sum = new ReadOnlySumVisitor();
        ReadOnlyRefPack<int, int, int, int, int, int, int, ReadOnlyRefPack<long, Span<int>>>.ForEachReadOnly(in ro9, ref ro9Sum);
        Assert.Equal(9, ro9Sum.Count);
        Assert.Equal(1475L, ro9Sum.Sum);

        var ro9Witness = new ReadOnlyWitnessZipVisitor();
        ReadOnlyRefPack<int, int, int, int, int, int, int, ReadOnlyRefPack<long, Span<int>>>.ForEachReadOnlyWithWitness<
            TypePack<W1, W2, W3, W4, W5, W6, W7, TypePack<W8, W9>>,
            ReadOnlyWitnessZipVisitor>(in ro9, ref ro9Witness);
        Assert.Equal(9, ro9Witness.Count);
        Assert.Equal(10891L, ro9Witness.WeightedSum);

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

        // Shape mismatch on RefPack and ReadOnlyRefPack throws InvalidOperationException
        Assert.Throws<InvalidOperationException>(() =>
        {
            int x = 1;
            long y = 2L;
            var rpLocal = new RefPack<int, long>(new Ref<int>(ref x), new Ref<long>(ref y));
            var badLog = new List<string>();
            VisitOpenPack<RefPack<int, long>, TypePack<W1>>(ref rpLocal, badLog);
        });
        Assert.Throws<InvalidOperationException>(() =>
        {
            int x = 1;
            long y = 2L;
            var roLocal = new ReadOnlyRefPack<int, long>(new ReadOnlyRef<int>(in x), new ReadOnlyRef<long>(in y));
            var v = new ReadOnlyWitnessZipVisitor();
            ReadOnlyRefPack<int, long>.ForEachReadOnlyWithWitness<TypePack<W1>, ReadOnlyWitnessZipVisitor>(in roLocal, ref v);
        });
    }

    [Fact]
    public static void TestEntryPoint()
    {
        TestInlineArrayConst();
        TestConstValues();
        TestRefsAndRefValueTuplesAndOwnership();
        TestTypePacks();
        TestRefPacksAndReadOnlyRefPacks();
    }
}
