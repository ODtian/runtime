// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Internal.TypeSystem
{
    // Implements canonicalization for methods on instantiated types
    public partial class MethodForInstantiatedType
    {
        public override bool IsCanonicalMethod(CanonicalFormKind policy)
        {
            return OwningType.IsCanonicalSubtype(policy);
        }

        public override MethodDesc GetCanonMethodTarget(CanonicalFormKind kind)
        {
            TypeDesc canonicalizedTypeOfTargetMethod = OwningType.ConvertToCanonForm(kind);
#if !TYPE_LOADER_IMPLEMENTATION
            if (canonicalizedTypeOfTargetMethod != OwningType)
            {
                var exact = StandardCanonicalizationAlgorithm.KeepEvidenceSlots(OwningType.Instantiation,
                    canonicalizedTypeOfTargetMethod.Instantiation, GetTypicalMethodDefinition(), 0);
                canonicalizedTypeOfTargetMethod = Context.GetInstantiatedType((MetadataType)OwningType.GetTypeDefinition(), exact);
            }
#endif
            if (canonicalizedTypeOfTargetMethod == OwningType)
                return this;

            return Context.GetMethodForInstantiatedType(GetTypicalMethodDefinition(), (InstantiatedType)canonicalizedTypeOfTargetMethod);
        }
    }
}
