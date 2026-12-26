// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;

using Internal.Text;
using Internal.TypeSystem;

using Debug = System.Diagnostics.Debug;

namespace Internal.IL.Stubs
{
    /// <summary>
    /// Provides method bodies for System.Runtime.CompilerServices.RuntimeHelpers intrinsics.
    /// </summary>
    public static class RuntimeHelpersIntrinsics
    {
        public static MethodDesc GetScopedExtensionDispatchBody(MethodDesc method)
        {
            var owner = (MetadataType)method.OwningType;
            if (owner.Module != method.Context.SystemModule || method.Instantiation.Length != 2)
                return null;

            Instantiation args = method.Instantiation;
            if (method.Name == "Bind"u8)
            {
                TypeDesc witness = args[1];
                if (witness == args[0] || !witness.IsValueType)
                    return null;

                TypeDesc witnessInterface = owner.Module.GetKnownType("System.Runtime.CompilerServices"u8, "IScopedExtensionWitness`1"u8)
                    .MakeInstantiatedType(witness);
                foreach (DefType iface in witness.RuntimeInterfaces)
                    if (iface == witnessInterface)
                        return owner.GetKnownMethod("BindWithWitness"u8, null).MakeInstantiatedMethod(args);

                return null;
            }

            if (method.Name == "BindValue"u8)
            {
                TypeDesc receiver = args[0];
                TypeDesc target = args[1];
                if (receiver == target || receiver.IsCanonicalSubtype(CanonicalFormKind.Any) || target.IsCanonicalSubtype(CanonicalFormKind.Any) || target.IsValueType)
                    return null;

                if (!receiver.IsValueType)
                {
                    if (receiver.CanCastTo(target))
                        return owner.GetKnownMethod("BindReferenceValue"u8, null).MakeInstantiatedMethod(args);
                }
                else if (!receiver.IsByRefLike)
                {
                    if (receiver.CanCastTo(target))
                        return owner.GetKnownMethod("BindBoxedValue"u8, null).MakeInstantiatedMethod(args);
                }
            }

            return null;
        }

        public static MethodIL EmitConstValueIL(MethodDesc method)
        {
            var owner = (MetadataType)method.OwningType;
            if (owner.Module != method.Context.SystemModule ||
                method.Name != "Get"u8 ||
                method.Instantiation.Length != 2 ||
                method.IsTypicalMethodDefinition)
            {
                return null;
            }

            TypeDesc constType = method.Instantiation[0];
            TypeDesc targetType = method.Instantiation[1];
            if (constType.IsCanonicalSubtype(CanonicalFormKind.Any) ||
                targetType.IsCanonicalSubtype(CanonicalFormKind.Any))
            {
                return null;
            }

            TypeFlags category = targetType.UnderlyingType.Category;
            bool emitI8 = false;
            int i4Val = 0;
            long i8Val = 0;

            if (category == TypeFlags.Boolean)
            {
                if (!MetadataType.TryDecodeConstBool(constType, out bool bVal))
                    return null;
                i4Val = bVal ? 1 : 0;
            }
            else
            {
                if (!MetadataType.TryDecodeConstUInt64(constType, out ulong raw, out bool isNegative))
                    return null;

                switch (category)
                {
                    case TypeFlags.SByte:
                        if (isNegative ? raw > 0x80UL : raw > 0x7FUL)
                            return null;
                        i4Val = isNegative ? unchecked((sbyte)(0UL - raw)) : unchecked((sbyte)raw);
                        break;

                    case TypeFlags.Byte:
                        if (isNegative || raw > 0xFFUL)
                            return null;
                        i4Val = unchecked((byte)raw);
                        break;

                    case TypeFlags.Int16:
                        if (isNegative ? raw > 0x8000UL : raw > 0x7FFFUL)
                            return null;
                        i4Val = isNegative ? unchecked((short)(0UL - raw)) : unchecked((short)raw);
                        break;

                    case TypeFlags.UInt16:
                    case TypeFlags.Char:
                        if (isNegative || raw > 0xFFFFUL)
                            return null;
                        i4Val = unchecked((ushort)raw);
                        break;

                    case TypeFlags.Int32:
                        if (isNegative ? raw > 0x8000_0000UL : raw > 0x7FFF_FFFFUL)
                            return null;
                        i4Val = isNegative ? unchecked((int)(0UL - raw)) : unchecked((int)raw);
                        break;

                    case TypeFlags.UInt32:
                        if (isNegative || raw > 0xFFFF_FFFFUL)
                            return null;
                        i4Val = unchecked((int)(uint)raw);
                        break;

                    case TypeFlags.Int64:
                        if (isNegative ? raw > 0x8000_0000_0000_0000UL : raw > 0x7FFF_FFFF_FFFF_FFFFUL)
                            return null;
                        emitI8 = true;
                        i8Val = isNegative ? unchecked((long)(0UL - raw)) : unchecked((long)raw);
                        break;

                    case TypeFlags.UInt64:
                        if (isNegative)
                            return null;
                        emitI8 = true;
                        i8Val = unchecked((long)raw);
                        break;

                    default:
                        return null;
                }
            }

            byte[] ilBytes;
            unchecked
            {
                if (emitI8)
                {
                    ilBytes = new byte[]
                    {
                        (byte)ILOpcode.ldc_i8,
                        (byte)i8Val,
                        (byte)(i8Val >> 8),
                        (byte)(i8Val >> 16),
                        (byte)(i8Val >> 24),
                        (byte)(i8Val >> 32),
                        (byte)(i8Val >> 40),
                        (byte)(i8Val >> 48),
                        (byte)(i8Val >> 56),
                        (byte)ILOpcode.ret,
                    };
                }
                else if (i4Val == -1)
                {
                    ilBytes = new byte[] { (byte)ILOpcode.ldc_i4_m1, (byte)ILOpcode.ret };
                }
                else if (i4Val >= 0 && i4Val <= 8)
                {
                    ilBytes = new byte[] { (byte)((int)ILOpcode.ldc_i4_0 + i4Val), (byte)ILOpcode.ret };
                }
                else if (i4Val >= sbyte.MinValue && i4Val <= sbyte.MaxValue)
                {
                    ilBytes = new byte[] { (byte)ILOpcode.ldc_i4_s, (byte)(sbyte)i4Val, (byte)ILOpcode.ret };
                }
                else
                {
                    ilBytes = new byte[]
                    {
                        (byte)ILOpcode.ldc_i4,
                        (byte)i4Val,
                        (byte)(i4Val >> 8),
                        (byte)(i4Val >> 16),
                        (byte)(i4Val >> 24),
                        (byte)ILOpcode.ret,
                    };
                }
            }

            return new ILStubMethodIL(method, ilBytes, Array.Empty<LocalVariableDefinition>(), Array.Empty<object>());
        }

        public static MethodIL EmitIL(MethodDesc method)
        {
            Debug.Assert(((MetadataType)method.OwningType).Name == "RuntimeHelpers"u8);

            // All the methods handled below are per-instantiation generic methods
            if (method.Instantiation.Length != 1 || method.IsTypicalMethodDefinition)
                return null;

            TypeDesc elementType = method.Instantiation[0];

            // Fallback to non-intrinsic implementation for universal generics
            if (elementType.IsCanonicalSubtype(CanonicalFormKind.Universal))
                return null;

            bool result;
            if (method.Name == "IsBitwiseEquatable"u8)
            {
                // Ideally we could detect automatically whether a type is trivially equatable
                // (i.e., its operator == could be implemented via memcmp). But for now we'll
                // do the simple thing and hardcode the list of types we know fulfill this contract.
                // n.b. This doesn't imply that the type's CompareTo method can be memcmp-implemented,
                // as a method like CompareTo may need to take a type's signedness into account.
                switch (elementType.UnderlyingType.Category)
                {
                    case TypeFlags.Boolean:
                    case TypeFlags.Byte:
                    case TypeFlags.SByte:
                    case TypeFlags.Char:
                    case TypeFlags.UInt16:
                    case TypeFlags.Int16:
                    case TypeFlags.UInt32:
                    case TypeFlags.Int32:
                    case TypeFlags.UInt64:
                    case TypeFlags.Int64:
                    case TypeFlags.IntPtr:
                    case TypeFlags.UIntPtr:
                        result = true;
                        break;
                    default:
                        result = false;
                        if (elementType is MetadataType mdType)
                        {
                            if (IsKnownBitwiseEquatableType(mdType))
                            {
                                result = true;
                            }
                            else if (mdType.IsValueType)
                            {
                                bool? equatable = ComparerIntrinsics.ImplementsIEquatable(mdType.GetTypeDefinition());

                                if (equatable.HasValue && !equatable.Value)
                                {
                                    // Value type that can use memcmp and that doesn't override object.Equals or implement IEquatable<T>.Equals.
                                    MethodDesc objectEquals = mdType.Context.GetWellKnownType(WellKnownType.Object).GetMethod("Equals"u8, null);
                                    result =
                                        mdType.FindVirtualFunctionTargetMethodOnObjectType(objectEquals).OwningType != mdType &&
                                        ComparerIntrinsics.CanCompareValueTypeBits(mdType, objectEquals);
                                }
                            }
                        }
                        break;
                }
            }
            else
            {
                return null;
            }

            ILOpcode opcode = result ? ILOpcode.ldc_i4_1 : ILOpcode.ldc_i4_0;

            return new ILStubMethodIL(method, new byte[] { (byte)opcode, (byte)ILOpcode.ret }, Array.Empty<LocalVariableDefinition>(), Array.Empty<object>());
        }

        private static bool IsKnownBitwiseEquatableType(MetadataType type)
        {
            if (type.Module != type.Context.SystemModule)
            {
                return false;
            }

            Utf8Span ns = type.Namespace;
            if (ns == "System"u8)
            {
                Utf8Span name = type.Name;
                return name == "Guid"u8 || name == "Int128"u8 || name == "UInt128"u8;
            }
            return ns == "System.Text"u8 && type.Name == "Rune"u8;
        }
    }
}
