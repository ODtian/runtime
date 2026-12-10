// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace System.Runtime.CompilerServices;

/// <summary>
/// Marks a generic type parameter as a compile-time constant parameter of the specified value type.
/// </summary>
[AttributeUsage(AttributeTargets.GenericParameter, AllowMultiple = false, Inherited = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class ConstGenericParameterAttribute : Attribute
{
    public ConstGenericParameterAttribute(Type valueType)
    {
        ValueType = valueType;
    }

    public Type ValueType { get; }
}

/// <summary>
/// Indicates that a generic struct is an inline array whose length is encoded by the const generic type parameter at <see cref="GenericParameterIndex"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class InlineArrayConstAttribute : Attribute
{
    public InlineArrayConstAttribute(int genericParameterIndex)
    {
        GenericParameterIndex = genericParameterIndex;
    }

    public int GenericParameterIndex { get; }
}

[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public interface IConstUInt64
{
    static abstract ulong RawValue { get; }
}

[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public interface IConstNegative
{
    static abstract ulong Magnitude { get; }
}

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IConstBool
{
    static abstract bool Value { get; }
}

[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstBoolFalse : IConstBool
{
    public static bool Value => false;
}

[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstBoolTrue : IConstBool
{
    public static bool Value => true;
}

[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHex0 : IConstUInt64 { public static ulong RawValue => 0UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHex1 : IConstUInt64 { public static ulong RawValue => 1UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHex2 : IConstUInt64 { public static ulong RawValue => 2UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHex3 : IConstUInt64 { public static ulong RawValue => 3UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHex4 : IConstUInt64 { public static ulong RawValue => 4UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHex5 : IConstUInt64 { public static ulong RawValue => 5UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHex6 : IConstUInt64 { public static ulong RawValue => 6UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHex7 : IConstUInt64 { public static ulong RawValue => 7UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHex8 : IConstUInt64 { public static ulong RawValue => 8UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHex9 : IConstUInt64 { public static ulong RawValue => 9UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHexA : IConstUInt64 { public static ulong RawValue => 10UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHexB : IConstUInt64 { public static ulong RawValue => 11UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHexC : IConstUInt64 { public static ulong RawValue => 12UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHexD : IConstUInt64 { public static ulong RawValue => 13UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHexE : IConstUInt64 { public static ulong RawValue => 14UL; }
[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstHexF : IConstUInt64 { public static ulong RawValue => 15UL; }

[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstCat<THigh, TLow> : IConstUInt64
    where THigh : struct, IConstUInt64
    where TLow : struct, IConstUInt64
{
    public static ulong RawValue => (THigh.RawValue << 4) | TLow.RawValue;
}

[CLSCompliant(false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConstNeg<TMag> : IConstNegative
    where TMag : struct, IConstUInt64
{
    public static ulong Magnitude => TMag.RawValue;
}

/// <summary>
/// Provides compile-time constant materialization from const generic carrier types.
/// </summary>
public static class ConstValue
{
    private const int MaxDecodeDepth = 32;

    /// <summary>
    /// Materializes a compile-time constant carrier type <typeparamref name="TConst"/> as a value of type <typeparamref name="T"/>.
    /// Folded to a literal constant by CoreCLR JIT, NativeAOT, and ReadyToRun.
    /// </summary>
    [Intrinsic]
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.NonSharedGeneric)]
    public static T Get<TConst, T>() where TConst : struct
    {
        Type targetType = typeof(T);
        if (targetType.IsEnum)
        {
            targetType = Enum.GetUnderlyingType(targetType);
        }

        if (targetType == typeof(bool))
        {
            if (typeof(TConst) == typeof(ConstBoolFalse))
            {
                bool v = false;
                return Unsafe.As<bool, T>(ref v);
            }
            if (typeof(TConst) == typeof(ConstBoolTrue))
            {
                bool v = true;
                return Unsafe.As<bool, T>(ref v);
            }
            throw new NotSupportedException();
        }

        if (!TryDecodeUInt64Fallback(typeof(TConst), 0, out ulong raw, out bool isNegative))
        {
            throw new NotSupportedException();
        }

        return ConvertFallback<T>(targetType, raw, isNegative);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static T ConvertFallback<T>(Type targetType, ulong raw, bool isNegative)
    {
        if (targetType == typeof(sbyte))
        {
            if (isNegative ? raw > 0x80UL : raw > 0x7FUL)
                throw new OverflowException();
            sbyte v = isNegative ? unchecked((sbyte)(0UL - raw)) : unchecked((sbyte)raw);
            return Unsafe.As<sbyte, T>(ref v);
        }
        if (targetType == typeof(byte))
        {
            if (isNegative || raw > 0xFFUL)
                throw new OverflowException();
            byte v = unchecked((byte)raw);
            return Unsafe.As<byte, T>(ref v);
        }
        if (targetType == typeof(short))
        {
            if (isNegative ? raw > 0x8000UL : raw > 0x7FFFUL)
                throw new OverflowException();
            short v = isNegative ? unchecked((short)(0UL - raw)) : unchecked((short)raw);
            return Unsafe.As<short, T>(ref v);
        }
        if (targetType == typeof(ushort))
        {
            if (isNegative || raw > 0xFFFFUL)
                throw new OverflowException();
            ushort v = unchecked((ushort)raw);
            return Unsafe.As<ushort, T>(ref v);
        }
        if (targetType == typeof(char))
        {
            if (isNegative || raw > 0xFFFFUL)
                throw new OverflowException();
            char v = unchecked((char)raw);
            return Unsafe.As<char, T>(ref v);
        }
        if (targetType == typeof(int))
        {
            if (isNegative ? raw > 0x8000_0000UL : raw > 0x7FFF_FFFFUL)
                throw new OverflowException();
            int v = isNegative ? unchecked((int)(0UL - raw)) : unchecked((int)raw);
            return Unsafe.As<int, T>(ref v);
        }
        if (targetType == typeof(uint))
        {
            if (isNegative || raw > 0xFFFF_FFFFUL)
                throw new OverflowException();
            uint v = unchecked((uint)raw);
            return Unsafe.As<uint, T>(ref v);
        }
        if (targetType == typeof(long))
        {
            if (isNegative ? raw > 0x8000_0000_0000_0000UL : raw > 0x7FFF_FFFF_FFFF_FFFFUL)
                throw new OverflowException();
            long v = isNegative ? unchecked((long)(0UL - raw)) : unchecked((long)raw);
            return Unsafe.As<long, T>(ref v);
        }
        if (targetType == typeof(ulong))
        {
            if (isNegative)
                throw new OverflowException();
            ulong v = raw;
            return Unsafe.As<ulong, T>(ref v);
        }

        throw new NotSupportedException();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool TryDecodeHexDigit(Type type, out ulong digit)
    {
        if (type == typeof(ConstHex0)) { digit = 0UL; return true; }
        if (type == typeof(ConstHex1)) { digit = 1UL; return true; }
        if (type == typeof(ConstHex2)) { digit = 2UL; return true; }
        if (type == typeof(ConstHex3)) { digit = 3UL; return true; }
        if (type == typeof(ConstHex4)) { digit = 4UL; return true; }
        if (type == typeof(ConstHex5)) { digit = 5UL; return true; }
        if (type == typeof(ConstHex6)) { digit = 6UL; return true; }
        if (type == typeof(ConstHex7)) { digit = 7UL; return true; }
        if (type == typeof(ConstHex8)) { digit = 8UL; return true; }
        if (type == typeof(ConstHex9)) { digit = 9UL; return true; }
        if (type == typeof(ConstHexA)) { digit = 10UL; return true; }
        if (type == typeof(ConstHexB)) { digit = 11UL; return true; }
        if (type == typeof(ConstHexC)) { digit = 12UL; return true; }
        if (type == typeof(ConstHexD)) { digit = 13UL; return true; }
        if (type == typeof(ConstHexE)) { digit = 14UL; return true; }
        if (type == typeof(ConstHexF)) { digit = 15UL; return true; }
        digit = 0UL;
        return false;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool TryDecodeMagnitudeFallback(Type type, int depth, out ulong value)
    {
        if (depth > MaxDecodeDepth)
        {
            value = 0UL;
            return false;
        }

        if (TryDecodeHexDigit(type, out value))
        {
            return true;
        }

        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ConstCat<,>))
        {
            Type[] args = type.GetGenericArguments();
            if (args.Length == 2 &&
                TryDecodeMagnitudeFallback(args[0], depth + 1, out ulong high) &&
                high != 0UL &&
                (high & 0xF000_0000_0000_0000UL) == 0 &&
                TryDecodeHexDigit(args[1], out ulong low))
            {
                value = (high << 4) | low;
                return true;
            }
        }

        value = 0UL;
        return false;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool TryDecodeUInt64Fallback(Type type, int depth, out ulong value, out bool isNegative)
    {
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ConstNeg<>))
        {
            Type[] args = type.GetGenericArguments();
            if (args.Length == 1 && TryDecodeMagnitudeFallback(args[0], depth + 1, out ulong mag) && mag != 0UL)
            {
                value = mag;
                isNegative = true;
                return true;
            }

            value = 0UL;
            isNegative = false;
            return false;
        }

        isNegative = false;
        return TryDecodeMagnitudeFallback(type, depth, out value);
    }
}
