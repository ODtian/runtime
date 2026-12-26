// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#if TYPE_LOADER_IMPLEMENTATION
using MetadataType = Internal.TypeSystem.DefType;
#endif

namespace Internal.TypeSystem
{
    // Implements canonicalization for generic instantiations
    public partial class InstantiatedType
    {
        public override bool IsCanonicalSubtype(CanonicalFormKind policy)
        {
            foreach (TypeDesc t in Instantiation)
            {
                if (t.IsCanonicalSubtype(policy))
                {
                    return true;
                }
            }

            return false;
        }

#if !TYPE_LOADER_IMPLEMENTATION
        // Projections can depend on compiler-marked parameters. Only a
        // concrete instantiation has a binding. Runtime-determined values
        // must remain in the normal generic dictionary machinery.
        internal static Instantiation PreserveTypeArguments(Instantiation parameters, Instantiation given, Instantiation shared)
        {
            if (parameters.IsNull || parameters.Length != given.Length) return shared;
            TypeDesc[] specialized = null;
            for (int i = 0; i < given.Length; ++i)
            {
                if (shared[i] != given[i] && given[i] is MetadataType &&
                    !given[i].IsCanonicalSubtype(CanonicalFormKind.Any) &&
                    parameters[i] is GenericParameterDesc { RequiresSpecialization: true })
                {
                    specialized ??= ((System.ReadOnlySpan<TypeDesc>)shared).ToArray();
                    specialized[i] = given[i];
                }
            }
            return specialized == null ? shared : new Instantiation(specialized);
        }

#endif

        protected override TypeDesc ConvertToCanonFormImpl(CanonicalFormKind kind)
        {
            bool needsChange;
            Instantiation canonInstantiation = Context.ConvertInstantiationToCanonForm(Instantiation, kind, out needsChange);
            if (needsChange)
            {
#if !TYPE_LOADER_IMPLEMENTATION
                if (kind == CanonicalFormKind.Specific)
                    canonInstantiation = PreserveTypeArguments(_typeDef.Instantiation, Instantiation, canonInstantiation);
#endif
                MetadataType openType = (MetadataType)GetTypeDefinition();
                return Context.GetInstantiatedType(openType, canonInstantiation);
            }

            return this;
        }
    }
}
