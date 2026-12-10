// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using Internal.TypeSystem.Ecma;

namespace Internal.TypeSystem
{
    public class InstantiationContext
    {
        public readonly Instantiation TypeInstantiation;
        public readonly Instantiation MethodInstantiation;
        internal MethodDesc CallingMethod { get; }

        public InstantiationContext(Instantiation typeInstantiation, Instantiation methodInstantiation)
        {
            TypeInstantiation = typeInstantiation;
            MethodInstantiation = methodInstantiation;
        }

        internal InstantiationContext(MethodDesc method) : this(method.OwningType.Instantiation, method.Instantiation)
        {
            CallingMethod = method;
        }
    }

    public static partial class TypeSystemConstraintsHelpers
    {
        private static readonly ConditionalWeakTable<TypeDesc, StrongBox<bool>> s_associatedTypes = new();
        private static readonly ConditionalWeakTable<TypeSystemEntity, bool[]> s_evidenceSlots = new();

        // Slots are numbered in declaration order: enclosing type parameters, then method parameters.
        // In particular A : IFamily<K> requires retaining both A and K.
        public static bool[] GetEvidenceSlots(TypeSystemEntity declaration)
        {
            return s_evidenceSlots.GetValue(declaration, static owner =>
            {
                var type = owner is MethodDesc method ? method.OwningType : (TypeDesc)owner;
                var methodParameters = owner is MethodDesc m ? m.Instantiation : Instantiation.Empty;
                int typeCount = type.Instantiation.Length;
                var slots = new bool[typeCount + methodParameters.Length];
                if (owner is MethodDesc)
                    GetEvidenceSlots(type.GetTypeDefinition()).CopyTo(slots, 0);
                if (owner is MethodDesc { IsVirtual: true } dispatch && !dispatch.Signature.IsStatic &&
                    methodParameters.Length != 0 && type.HasAssociatedTypes())
                    Array.Fill(slots, true);
                var parameters = owner is MethodDesc ? methodParameters : type.Instantiation;
                foreach (var parameter in parameters)
                {
                    if (parameter is not GenericParameterDesc p)
                        continue;
                    foreach (var constraint in p.TypeConstraints)
                    {
                        if (!constraint.HasAssociatedTypes())
                            continue;
                        slots[p.Index + (p.Kind == GenericParameterKind.Method ? typeCount : 0)] = true;
                        Mark(constraint);
                    }
                }
                return slots;

                void Mark(TypeDesc argument)
                {
                    if (argument is SignatureVariable v)
                        slots[v.Index + (v.IsMethodSignatureVariable ? typeCount : 0)] = true;
                    else if (argument is ParameterizedType wrapper)
                        Mark(wrapper.ParameterType);
                    else
                        foreach (var nested in argument.Instantiation)
                            Mark(nested);
                }
            });
        }

        public static bool HasAssociatedTypes(this TypeDesc type)
        {
            return type.IsInterface && s_associatedTypes.GetValue(type.GetTypeDefinition(), static definition =>
            {
                if (declaresAssociatedType(definition))
                    return new StrongBox<bool>(true);
                foreach (var inherited in definition.RuntimeInterfaces)
                    if (declaresAssociatedType(inherited.GetTypeDefinition()))
                        return new StrongBox<bool>(true);
                return new StrongBox<bool>(false);
            }).Value;

            static bool declaresAssociatedType(TypeDesc iface)
            {
                foreach (var method in iface.GetMethods())
                {
                    if (IsAssociatedTypeDescriptor(method))
                        return true;
                }
                return false;
            }
        }

        private static bool IsAssociatedTypeDescriptor(MethodDesc method)
        {
            if (method.GetTypicalMethodDefinition() is not EcmaMethod descriptor || !method.IsVirtual ||
                (descriptor.Attributes & (MethodAttributes.Static | MethodAttributes.SpecialName)) != (MethodAttributes.Static | MethodAttributes.SpecialName) ||
                !descriptor.Name.StartsWith("<AssociatedType>"u8))
                return false;

            const string prefix = "<AssociatedType>";
            string name = descriptor.Name.ToString();
            int separator = name.IndexOf('_', prefix.Length);
            if (separator <= prefix.Length || separator == name.Length - 1 ||
                !int.TryParse(name.AsSpan(prefix.Length, separator - prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out int arity) ||
                (separator > prefix.Length + 1 && name[prefix.Length] == '0') ||
                arity > method.Signature.GenericParameterCount || method.Signature.Length != 0 || !method.Signature.ReturnType.IsVoid)
                ThrowHelper.ThrowBadImageFormatException();
            return true;
        }

        internal static TypeDesc FindAssociatedInterfaceMapping(TypeDesc witness, TypeDesc requested)
        {
            if (witness == requested)
                return requested;
            TypeDesc variant = null;
            bool ambiguous = false;
            foreach (var actual in witness.RuntimeInterfaces)
            {
                if (actual == requested)
                    return actual;
                if (actual.GetTypeDefinition() == requested.GetTypeDefinition() && actual.CanCastTo(requested))
                {
                    ambiguous |= variant != null && variant != actual;
                    variant = actual;
                }
            }
            return ambiguous ? null : variant;
        }

        internal static MethodDesc FindAssociatedBinding(TypeDesc witness, MethodDesc declaration)
        {
            var implementation = witness.ResolveInterfaceMethodToStaticVirtualMethodOnType(declaration);
            if (implementation == null)
            {
                var resolution = witness.ResolveInterfaceMethodToDefaultImplementationOnType(declaration, out implementation);
                if (resolution == DefaultInterfaceMethodResolution.None && witness == declaration.OwningType && !declaration.IsAbstract)
                    implementation = declaration;
            }
            return implementation is { IsAbstract: false } ? implementation : null;
        }

        private static bool HasCompleteAssociatedBindings(TypeDesc witness, TypeDesc requested)
        {
            var mapping = FindAssociatedInterfaceMapping(witness, requested);
            if (mapping == null || !hasBindings(mapping))
                return false;
            foreach (var parent in mapping.RuntimeInterfaces)
            {
                if (!hasBindings(parent))
                    return false;
            }
            return true;

            bool hasBindings(TypeDesc family)
            {
                foreach (var member in family.GetMethods())
                {
                    if (IsAssociatedTypeDescriptor(member) && FindAssociatedBinding(witness, member) == null)
                        return false;
                }
                return true;
            }
        }

        private static bool VerifyGenericParamConstraint(InstantiationContext genericParamContext, GenericParameterDesc genericParam,
            InstantiationContext instantiationParamContext, TypeDesc instantiationParam)
        {
            GenericConstraints constraints = genericParam.Constraints;

            // Check class constraint
            if ((constraints & GenericConstraints.ReferenceTypeConstraint) != 0)
            {
                if (!instantiationParam.IsGCPointer
                    && !CheckGenericSpecialConstraint(instantiationParam, GenericConstraints.ReferenceTypeConstraint)
                    && !IsSpecialTypeMeetingConstraint(instantiationParam, GenericConstraints.ReferenceTypeConstraint))
                    return false;
            }

            // Check default constructor constraint
            if ((constraints & GenericConstraints.DefaultConstructorConstraint) != 0)
            {
                if (!instantiationParam.HasExplicitOrImplicitDefaultConstructor()
                    && !CheckGenericSpecialConstraint(instantiationParam, GenericConstraints.DefaultConstructorConstraint)
                    && !IsSpecialTypeMeetingConstraint(instantiationParam, GenericConstraints.DefaultConstructorConstraint))
                    return false;
            }

            // Check struct constraint
            if ((constraints & GenericConstraints.NotNullableValueTypeConstraint) != 0)
            {
                if ((!instantiationParam.IsValueType || instantiationParam.IsNullable)
                    && !CheckGenericSpecialConstraint(instantiationParam, GenericConstraints.NotNullableValueTypeConstraint)
                    && !IsSpecialTypeMeetingConstraint(instantiationParam, GenericConstraints.NotNullableValueTypeConstraint))
                    return false;
            }

            // Check for ByRefLike support
            if (instantiationParam.IsByRefLike && (constraints & GenericConstraints.AllowByRefLike) == 0)
                return false;

            var instantiatedConstraints = default(ArrayBuilder<TypeDesc>);
            GetInstantiatedConstraintsRecursive(instantiationParamContext, instantiationParam, ref instantiatedConstraints);

            foreach (var constraintType in genericParam.TypeConstraints)
            {
                var instantiatedType = constraintType.InstantiateSignature(genericParamContext.TypeInstantiation, genericParamContext.MethodInstantiation);
                if (instantiatedType.HasAssociatedTypes() && !instantiationParam.ContainsSignatureVariables(treatGenericParameterLikeSignatureVariable: true))
                {
                    if (!HasCompleteAssociatedBindings(instantiationParam, instantiatedType))
                        return false;
                }
                if (CanCastConstraint(ref instantiatedConstraints, instantiatedType))
                    continue;

                if (CanCastToConstraintWithCanon(instantiationParam, instantiatedType))
                    continue;

                // CanCastTo below assumes thisType is boxed and that allows additional cases
                // to be considered castable. But int is not castable to Nullable<int> and neither are enums.
                if (instantiationParam.IsValueType && instantiatedType.IsValueType && !instantiationParam.IsEquivalentTo(instantiatedType))
                    return false;

                if (!instantiationParam.CanCastToWithCanon(instantiatedType))
                    return false;
            }

            return true;
        }

        // Used to determine whether a type parameter used to instantiate another type parameter with a specific special
        // constraint satisfies that constraint.
        private static bool CheckGenericSpecialConstraint(TypeDesc type, GenericConstraints specialConstraint)
        {
            if (!type.IsGenericParameter)
                return false;

            var genericType = (GenericParameterDesc)type;

            GenericConstraints constraints = genericType.Constraints;

            // Check if type has specialConstraint on its own
            if ((constraints & specialConstraint) != 0)
                return true;

            // Value type always has default constructor
            if (specialConstraint == GenericConstraints.DefaultConstructorConstraint && (constraints & GenericConstraints.NotNullableValueTypeConstraint) != 0)
                return true;

            // The special constraints did not match, check if there is a primary type constraint,
            // that would always satisfy the special constraint
            foreach (var constraint in genericType.TypeConstraints)
            {
                if (constraint.IsGenericParameter || constraint.IsInterface)
                    continue;

                switch (specialConstraint)
                {
                    case GenericConstraints.NotNullableValueTypeConstraint:
                        if (constraint.IsValueType && !constraint.IsNullable)
                            return true;
                        break;
                    case GenericConstraints.ReferenceTypeConstraint:
                        if (!constraint.IsValueType)
                            return true;
                        break;
                    case GenericConstraints.DefaultConstructorConstraint:
                        // As constraint is only ancestor, can only be sure whether type has public default constructor if it is a value type
                        if (constraint.IsValueType)
                            return true;
                        break;
                    default:
                        Debug.Assert(false);
                        break;
                }
            }

            // type did not satisfy special constraint in any way
            return false;
        }

        private static void GetInstantiatedConstraintsRecursive(InstantiationContext typeContext, TypeDesc type, ref ArrayBuilder<TypeDesc> instantiatedConstraints)
        {
            if (!type.IsGenericParameter || typeContext == null)
                return;

            GenericParameterDesc genericParam = (GenericParameterDesc)type;

            foreach (var constraint in genericParam.TypeConstraints)
            {
                var instantiatedType = constraint.InstantiateSignature(typeContext.TypeInstantiation, typeContext.MethodInstantiation);

                if (instantiatedType.IsGenericParameter)
                {
                    // Make sure it is save to call this method recursively
                    if (!instantiatedConstraints.Contains(instantiatedType))
                    {
                        instantiatedConstraints.Add(instantiatedType);

                        // Constraints of this constraint apply to 'genericParam' too
                        GetInstantiatedConstraintsRecursive(typeContext, instantiatedType, ref instantiatedConstraints);
                    }
                }
                else
                {
                    instantiatedConstraints.Add(instantiatedType);
                }
            }
        }

        private static bool CanCastConstraint(ref ArrayBuilder<TypeDesc> instantiatedConstraints, TypeDesc instantiatedType)
        {
            for (int i = 0; i < instantiatedConstraints.Count; ++i)
            {
                if (instantiatedConstraints[i].CanCastToWithCanon(instantiatedType))
                    return true;
            }

            return false;
        }

        public static bool CheckValidInstantiationArguments(this Instantiation instantiation)
        {
            foreach (var arg in instantiation)
            {
                if (arg.IsPointer || arg.IsByRef || arg.IsGenericParameter || arg.IsVoid)
                    return false;

                if (arg.HasInstantiation)
                {
                    if (!CheckValidInstantiationArguments(arg.Instantiation))
                        return false;
                }
            }
            return true;
        }

        public static bool CheckConstraints(this TypeDesc type, InstantiationContext context = null)
        {
            TypeDesc uninstantiatedType = type.GetTypeDefinition();

            // Non-generic types always pass constraints check
            if (uninstantiatedType == type)
                return true;

            var paramContext = new InstantiationContext(type.Instantiation, default(Instantiation));
            for (int i = 0; i < uninstantiatedType.Instantiation.Length; i++)
            {
                if (!VerifyGenericParamConstraint(paramContext, (GenericParameterDesc)uninstantiatedType.Instantiation[i], context, type.Instantiation[i]))
                    return false;
            }

            return CheckTypeRules(uninstantiatedType, paramContext, context);
        }

        public static bool CheckConstraints(this MethodDesc method, InstantiationContext context = null)
        {
            if (!method.OwningType.CheckConstraints(context))
                return false;

            // Non-generic methods always pass constraints check
            if (!method.HasInstantiation)
                return true;

            var paramContext = new InstantiationContext(method.OwningType.Instantiation, method.Instantiation);
            MethodDesc uninstantiatedMethod = method.GetMethodDefinition();
            for (int i = 0; i < uninstantiatedMethod.Instantiation.Length; i++)
            {
                if (!VerifyGenericParamConstraint(paramContext, (GenericParameterDesc)uninstantiatedMethod.Instantiation[i], context, method.Instantiation[i]))
                    return false;
            }

            return CheckTypeRules(uninstantiatedMethod.GetTypicalMethodDefinition(), paramContext, context);
        }

        internal static bool CheckTypeRules(TypeSystemEntity owner, InstantiationContext parameters,
            InstantiationContext caller = null, TypeDesc self = null, TypeDesc result = null)
        {
            List<(TypeRuleKind Kind, ushort Flags, TypeDesc Left, TypeDesc Right)> assumptions = null;
            foreach (var rule in ReadTypeRules(owner, parameters, self, result))
            {
                if (rule.Kind == TypeRuleKind.Binding || rule.Left == null)
                    continue;
                var left = rule.Left;
                var right = rule.Right;
                if (left.ContainsSignatureVariables(treatGenericParameterLikeSignatureVariable: true) ||
                    right?.ContainsSignatureVariables(treatGenericParameterLikeSignatureVariable: true) == true ||
                    left is AssociatedSignatureType || right is AssociatedSignatureType)
                {
                    assumptions ??= GetAssumptions(caller);
                    if (assumptions.Contains(rule) ||
                        rule.Kind == TypeRuleKind.Equal && assumptions.Contains((rule.Kind, rule.Flags, right, left)))
                        continue;
                    left = ApplyEqualities(left, assumptions);
                    right = ApplyEqualities(right, assumptions);
                }

                switch (rule.Kind)
                {
                    case TypeRuleKind.Equal:
                        if (left != right)
                            return false;
                        break;
                    case TypeRuleKind.Subtype:
                        if (left == right && !right.HasAssociatedTypes())
                            break;
                        if (right.HasAssociatedTypes() && !left.IsGenericParameter)
                        {
                            if (!HasCompleteAssociatedBindings(left, right))
                                return false;
                        }
                        else if (!left.CanCastTo(right))
                            return false;
                        break;
                    case TypeRuleKind.Special:
                        ushort flags = rule.Flags;
                        if ((flags & 4) != 0 && !left.IsGCPointer && !CheckGenericSpecialConstraint(left, GenericConstraints.ReferenceTypeConstraint) ||
                            (flags & (8 | 0x100)) != 0 && (!left.IsValueType || left.IsNullable) &&
                                !CheckGenericSpecialConstraint(left, GenericConstraints.NotNullableValueTypeConstraint) ||
                            (flags & 0x10) != 0 && !left.HasExplicitOrImplicitDefaultConstructor() &&
                                !CheckGenericSpecialConstraint(left, GenericConstraints.DefaultConstructorConstraint))
                            return false;
#if FEATURE_ASSOCIATED_TYPE_COMPILER
                        if ((flags & 0x100) != 0 && (left is not DefType unmanaged || unmanaged.ContainsGCPointers || left.IsByRefLike))
                            return false;
#else
                        if ((flags & 0x100) != 0 && !IsUnmanaged(left))
                            return false;
#endif
                        break;
                }
            }
            return true;
        }

        private static List<(TypeRuleKind, ushort, TypeDesc, TypeDesc)> GetAssumptions(InstantiationContext caller)
        {
            var rules = new List<(TypeRuleKind, ushort, TypeDesc, TypeDesc)>();
            if (caller?.CallingMethod is MethodDesc method)
            {
                rules.AddRange(ReadTypeRules(method.OwningType.GetTypeDefinition(), caller, null, null));
                rules.AddRange(ReadTypeRules(method.GetTypicalMethodDefinition(), caller, null, null));
            }
            return rules;
        }

        internal static TypeDesc ApplyTypeRuleEqualities(TypeDesc type, InstantiationContext caller)
            => ApplyEqualities(type, GetAssumptions(caller));

        private static TypeDesc ApplyEqualities(TypeDesc type, List<(TypeRuleKind Kind, ushort Flags, TypeDesc Left, TypeDesc Right)> rules)
        {
            if (type is not AssociatedSignatureType)
                return type;

            var pending = new Queue<TypeDesc>();
            var seen = new HashSet<TypeDesc>();
            pending.Enqueue(type);
            while (pending.TryDequeue(out var term))
            {
                if (!seen.Add(term))
                    continue;
                foreach (var rule in rules)
                {
                    if (rule.Kind != TypeRuleKind.Equal)
                        continue;
                    TypeDesc other = rule.Left == term ? rule.Right : rule.Right == term ? rule.Left : null;
                    if (other == null)
                        continue;
                    if (other is not AssociatedSignatureType)
                        return other;
                    pending.Enqueue(other);
                }
            }
            return type;
        }

#if !FEATURE_ASSOCIATED_TYPE_COMPILER
        private static bool IsUnmanaged(TypeDesc type)
        {
            if (type.IsPointer || type.IsFunctionPointer || type.IsPrimitive || type.IsEnum)
                return true;
            if (!type.IsValueType || type.IsByRefLike)
                return false;
            foreach (var field in type.GetFields())
                if (!field.IsStatic && !IsUnmanaged(field.FieldType))
                    return false;
            return true;
        }
#endif

        private static IEnumerable<(TypeRuleKind Kind, ushort Flags, TypeDesc Left, TypeDesc Right)> ReadTypeRules(
            TypeSystemEntity owner, InstantiationContext parameters, TypeDesc self, TypeDesc result)
        {
            EcmaModule module;
            EntityHandle handle;
            bool descriptor = false;
            if (owner is EcmaMethod method)
            {
                module = method.Module;
                handle = method.Handle;
                string name = method.Name.ToString();
                int separator = name.LastIndexOf('.');
                descriptor = name.AsSpan(separator + 1).StartsWith("<AssociatedType>", StringComparison.Ordinal) &&
                    (method.Attributes & (MethodAttributes.Static | MethodAttributes.SpecialName)) ==
                    (MethodAttributes.Static | MethodAttributes.SpecialName) &&
                    method.Signature.Length == 0 && method.Signature.ReturnType.IsVoid;
            }
            else if (owner is EcmaType type)
            {
                module = (EcmaModule)type.Module;
                handle = type.Handle;
            }
            else
                yield break;

            var reader = module.MetadataReader;
            int count = reader.GetTableRowCount(TableIndex.TypeRule);
            if (count == 0)
                yield break;
            int parent = CodedIndex.TypeOrMethodDef(handle);
            int first = 1, end = count + 1;
            while (first < end)
            {
                int middle = first + (end - first) / 2;
                if (CodedIndex.TypeOrMethodDef(reader.GetTypeRule(MetadataTokens.TypeRuleHandle(middle)).Parent) < parent)
                    first = middle + 1;
                else
                    end = middle;
            }

            bool seenBinding = false;
            for (int i = first; i <= count; i++)
            {
                var row = reader.GetTypeRule(MetadataTokens.TypeRuleHandle(i));
                if (row.Parent != handle)
                    break;
                bool valid = row.Kind switch
                {
                    TypeRuleKind.Binding => descriptor && !seenBinding && row.Left.IsNil && !row.Right.IsNil && row.Flags == 0,
                    TypeRuleKind.Equal => !row.Left.IsNil && !row.Right.IsNil && row.Flags == 0,
                    TypeRuleKind.Subtype => (descriptor || !row.Left.IsNil) && !row.Right.IsNil && row.Flags == 0,
                    TypeRuleKind.Special => (descriptor || !row.Left.IsNil) && row.Right.IsNil &&
                        row.Flags != 0 && (row.Flags & ~0x13c) == 0 && ((row.Flags & 4) == 0 || (row.Flags & 0x108) == 0),
                    _ => false
                };
                if (!valid)
                    throw new BadImageFormatException("Invalid type rule.");
                seenBinding |= row.Kind == TypeRuleKind.Binding;
                if (row.Kind == TypeRuleKind.Binding)
                    continue;
                yield return (row.Kind, row.Flags, row.Left.IsNil ? result : Parse(row.Left),
                    row.Right.IsNil ? null : Parse(row.Right));
            }

            TypeDesc Parse(BlobHandle blob)
            {
                var parser = new EcmaSignatureParser(module, reader.GetBlobReader(blob), NotFoundBehavior.Throw, self);
                return parser.ParseRuleOperand(parameters.TypeInstantiation, parameters.MethodInstantiation);
            }
        }
    }
}
