// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace System.Reflection.Metadata
{
    public enum TypeRuleKind : ushort
    {
        Binding = 1,
        Equal = 2,
        Subtype = 3,
        Special = 4,
    }

    public readonly struct TypeRule
    {
        private readonly MetadataReader _reader;
        private readonly TypeRuleHandle _handle;

        internal TypeRule(MetadataReader reader, TypeRuleHandle handle)
        {
            _reader = reader;
            _handle = handle;
        }

        public EntityHandle Parent => _reader.TypeRuleTable.GetParent(_handle.RowId);
        public TypeRuleKind Kind => _reader.TypeRuleTable.GetKind(_handle.RowId);
        public ushort Flags => _reader.TypeRuleTable.GetFlags(_handle.RowId);
        public BlobHandle Left => _reader.TypeRuleTable.GetLeft(_handle.RowId);
        public BlobHandle Right => _reader.TypeRuleTable.GetRight(_handle.RowId);
        public CustomAttributeHandleCollection GetCustomAttributes() => new CustomAttributeHandleCollection(_reader, _handle);
    }
}
