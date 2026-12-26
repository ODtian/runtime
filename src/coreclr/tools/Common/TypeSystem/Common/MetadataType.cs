// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
using System.Diagnostics;

using Internal.Text;

namespace Internal.TypeSystem
{
    /// <summary>
    /// Type with metadata available that is equivalent to a TypeDef record in an ECMA 335 metadata stream.
    /// A class, an interface, or a value type.
    /// </summary>
    public abstract partial class MetadataType : DefType
    {
        public abstract override Utf8Span Name { get; }

        public abstract override Utf8Span Namespace { get; }

        /// <summary>
        /// Gets metadata that controls instance layout of this type.
        /// </summary>
        public abstract ClassLayoutMetadata GetClassLayout();

        /// <summary>
        /// If true, the type layout is dictated by the explicit layout rules provided.
        /// Corresponds to the definition of explicitlayout semantic defined in the ECMA-335 specification.
        /// </summary>
        public abstract bool IsExplicitLayout { get; }

        /// <summary>
        /// If true, the order of the fields needs to be preserved. Corresponds to the definition
        /// of sequentiallayout semantic defined in the ECMA-335 specification.
        /// </summary>
        public abstract bool IsSequentialLayout { get; }

        /// <summary>
        /// If true, the type layout is dictated by extended layout rules provided by the
        /// System.Runtime.InteropServices.ExtendedLayoutAttribute.
        /// </summary>
        public abstract bool IsExtendedLayout { get; }

        /// <summary>
        /// If true, the type layout is dictated by the auto layout rules provided by the runtime.
        /// Corresponds to the definition of autolayout semantic defined in the ECMA-335 specification.
        /// </summary>
        public abstract bool IsAutoLayout { get; }

        /// <summary>
        /// If true, the type initializer of this type has a relaxed semantic. Corresponds
        /// to the definition of beforefieldinit semantic defined in the ECMA-335 specification.
        /// </summary>
        public abstract bool IsBeforeFieldInit { get; }

        /// <summary>
        /// If true, this is the special &lt;Module&gt; type that contains the definitions
        /// of global fields and methods in the module.
        /// </summary>
        public virtual bool IsModuleType
        {
            get
            {
                return Module.GetGlobalModuleType() == this;
            }
        }

        /// <summary>
        /// Gets the module that defines this type.
        /// </summary>
        public abstract ModuleDesc Module { get; }

        /// <inheritdoc />
        public abstract override MetadataType BaseType { get; }

        /// <summary>
        /// If true, the type cannot be used as a base type of any other type.
        /// </summary>
        public abstract bool IsSealed { get; }

        public bool HasDestructionField
        {
            get
            {
                if (!IsSealed || IsValueType || !Context.Target.IsWindows || Context.Target.Architecture != TargetArchitecture.X64)
                    return false;

                foreach (FieldDesc member in GetFields())
                {
                    if (!member.IsStatic && member.FieldType.GetTypeDefinition() is MetadataType marker &&
                        marker.Name == "Destruction`1"u8 && marker.Namespace == "System"u8 && marker.Module == Context.SystemModule)
                        return true;
                }
                return false;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the type is abstract and cannot be allocated.
        /// </summary>
        public abstract bool IsAbstract { get; }

        /// <summary>
        /// Returns true if the type has given custom attribute.
        /// </summary>
        public abstract bool HasCustomAttribute(string attributeNamespace, string attributeName);

        public abstract override MetadataType ContainingType { get; }

        /// <summary>
        /// Get all of the types nested in this type.
        /// </summary>
        public abstract IEnumerable<MetadataType> GetNestedTypes();

        /// <summary>
        /// Get a specific type nested in this type. Returns null if the type
        /// doesn't exist.
        /// </summary>
        public abstract MetadataType GetNestedType(Utf8Span name);

        /// <summary>
        /// Gets a value indicating whether this is an inline array type
        /// </summary>
        public bool IsInlineArray
        {
            get
            {
                return (GetTypeFlags(TypeFlags.IsInlineArray | TypeFlags.AttributeCacheComputed) & TypeFlags.IsInlineArray) != 0;
            }
        }

        public virtual bool TryGetInlineArrayConstParameterIndex(out int parameterIndex)
        {
            parameterIndex = -1;
            return false;
        }

        private const int MaxConstDecodeDepth = 32;

        private static bool TryDecodeConstHexDigit(MetadataType type, out ulong digit)
        {
            digit = 0;
            if (!type.IsValueType || type.HasInstantiation ||
                type.Module != type.Context.SystemModule ||
                type.Namespace != "System.Runtime.CompilerServices"u8)
            {
                return false;
            }

            Utf8Span name = type.Name;
            if (name.Length != 9 || !name.StartsWith("ConstHex"u8))
                return false;

            byte ch = name.AsSpan()[8];
            if (ch >= (byte)'0' && ch <= (byte)'9')
            {
                digit = (ulong)(ch - (byte)'0');
                return true;
            }
            if (ch >= (byte)'A' && ch <= (byte)'F')
            {
                digit = (ulong)(10 + (ch - (byte)'A'));
                return true;
            }

            return false;
        }

        private static bool TryDecodeConstMagnitude(TypeDesc type, int depth, out ulong value)
        {
            value = 0;
            if (depth > MaxConstDecodeDepth || type is not MetadataType mdType || !mdType.IsValueType ||
                mdType.Module != mdType.Context.SystemModule ||
                mdType.Namespace != "System.Runtime.CompilerServices"u8)
            {
                return false;
            }

            if (!mdType.HasInstantiation)
            {
                return TryDecodeConstHexDigit(mdType, out value);
            }

            if (mdType.Instantiation.Length != 2 || mdType.Name != "ConstCat`2"u8)
                return false;

            if (!TryDecodeConstMagnitude(mdType.Instantiation[0], depth + 1, out ulong high) ||
                high == 0 ||
                (high & 0xF000_0000_0000_0000UL) != 0)
            {
                return false;
            }

            if (mdType.Instantiation[1] is not MetadataType lowType || !TryDecodeConstHexDigit(lowType, out ulong low))
                return false;

            value = (high << 4) | low;
            return true;
        }

        public static bool TryDecodeConstUInt64(TypeDesc type, out ulong value, out bool isNegative)
        {
            value = 0;
            isNegative = false;
            if (type is not MetadataType mdType || !mdType.IsValueType ||
                mdType.Module != mdType.Context.SystemModule ||
                mdType.Namespace != "System.Runtime.CompilerServices"u8)
            {
                return false;
            }

            if (mdType.Instantiation.Length == 1 && mdType.Name == "ConstNeg`1"u8)
            {
                if (!TryDecodeConstMagnitude(mdType.Instantiation[0], 1, out ulong mag) || mag == 0)
                    return false;

                value = mag;
                isNegative = true;
                return true;
            }

            return TryDecodeConstMagnitude(mdType, 0, out value);
        }

        public static bool TryDecodeConstBool(TypeDesc type, out bool value)
        {
            value = false;
            if (type is not MetadataType mdType || !mdType.IsValueType || mdType.HasInstantiation ||
                mdType.Module != mdType.Context.SystemModule ||
                mdType.Namespace != "System.Runtime.CompilerServices"u8)
            {
                return false;
            }

            if (mdType.Name == "ConstBoolFalse"u8)
            {
                value = false;
                return true;
            }
            if (mdType.Name == "ConstBoolTrue"u8)
            {
                value = true;
                return true;
            }

            return false;
        }

        public static bool TryDecodeConstInt32(TypeDesc type, out int value)
        {
            value = 0;
            if (!TryDecodeConstUInt64(type, out ulong raw, out bool isNegative))
                return false;

            if (isNegative)
            {
                if (raw > 0x8000_0000UL)
                    return false;
                value = unchecked((int)(0UL - raw));
                return true;
            }

            if (raw > 0x7FFF_FFFFUL)
                return false;
            value = unchecked((int)raw);
            return true;
        }
    }

    public struct ClassLayoutMetadata
    {
        public MetadataLayoutKind Kind;
        public int InlineArrayLength;
        public int PackingSize;
        public int Size;
    }

    public enum MetadataLayoutKind
    {
        Auto,
        Sequential,
        Explicit,
        CStruct,
        CUnion
    }
}
