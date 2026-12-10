// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace Internal.TypeSystem.Ecma
{
    // Keep a projection's exact interface and argument binders while the receiver
    // is unknown. Only closed applications can contribute a concrete layout.
    internal sealed class AssociatedSignatureType : TypeDesc
    {
        private readonly record struct Key(TypeDesc Receiver, MethodDesc Member, Instantiation Arguments, bool Local);
        private static readonly ConditionalWeakTable<TypeSystemContext, Dictionary<Key, AssociatedSignatureType>> s_terms = new();
        [ThreadStatic] private static HashSet<AssociatedSignatureType> t_evaluating;
        [ThreadStatic] private static TypeDesc t_interfaceBodySelf;
        private readonly TypeSystemContext _context;
        private readonly Key _key;
        private AssociatedSignatureType(TypeSystemContext context, Key key) => (_context, _key) = (context, key);
        public override TypeSystemContext Context => _context;
        internal TypeDesc Receiver => _key.Receiver;
        internal MethodDesc Member => _key.Member;
        internal Instantiation Arguments => _key.Arguments;
        public override int GetHashCode() => _key.GetHashCode();
        public override string ToString() => _key.Member == null ? "SELF" :
            $"{_key.Receiver}.{_key.Member.Name.ToString()}<{_key.Arguments}>";
        protected override TypeFlags ComputeTypeFlags(TypeFlags mask) =>
            TypeFlags.AssociatedType | TypeFlags.AttributeCacheComputed | TypeFlags.HasGenericVarianceComputed;

        internal static AssociatedSignatureType Get(EcmaModule module, TypeDesc receiver, MethodDesc member, Instantiation arguments, bool local)
        {
            if (module == null)
                throw new BadImageFormatException();
            return Get(module.Context, receiver, member, arguments, local);
        }

        private static AssociatedSignatureType Get(TypeSystemContext context, TypeDesc receiver, MethodDesc member, Instantiation arguments, bool local)
        {
            // Once the interface is resolved, its identity is independent of the
            // module and token used to encode it. A local generic owner still
            // needs the receiver to identify that interface's exact instantiation.
            var key = new Key(receiver, member, arguments, local && member.OwningType.HasInstantiation);
            var cache = s_terms.GetOrCreateValue(context);
            lock (cache)
            {
                if (!cache.TryGetValue(key, out var term))
                    cache.Add(key, term = new AssociatedSignatureType(context, key));
                return term;
            }
        }

        public override TypeDesc InstantiateSignature(Instantiation typeInstantiation, Instantiation methodInstantiation)
        {
            if (_key.Member == null)
                return t_interfaceBodySelf ?? this;
            var receiver = _key.Receiver.InstantiateSignature(typeInstantiation, methodInstantiation);
            var owner = _key.Member.OwningType.InstantiateSignature(typeInstantiation, methodInstantiation);
            var args = new TypeDesc[_key.Arguments.Length];
            for (int i = 0; i < args.Length; i++)
                args[i] = _key.Arguments[i].InstantiateSignature(typeInstantiation, methodInstantiation);
            var member = _key.Member;
            if (owner != member.OwningType)
                member = Context.GetMethodForInstantiatedType(member.GetTypicalMethodDefinition(), (InstantiatedType)owner);
            var applied = Get(Context, receiver, member, new Instantiation(args), _key.Local);
            if (receiver.IsSignatureVariable || receiver is AssociatedSignatureType)
                return applied;
            if (receiver is GenericParameterDesc parameter)
            {
                foreach (var constraint in parameter.TypeConstraints)
                {
                    var iface = constraint.InstantiateSignature(typeInstantiation, methodInstantiation);
                    if (iface == owner || (_key.Local && iface.GetTypeDefinition() == owner.GetTypeDefinition()) ||
                        Array.IndexOf(iface.RuntimeInterfaces, owner) >= 0)
                        return applied;
                }
                throw new BadImageFormatException();
            }
            if (receiver is not MetadataType concrete)
                throw new BadImageFormatException();
            TypeDesc exact = _key.Local && concrete.IsInterface && concrete.GetTypeDefinition() == owner.GetTypeDefinition() ? concrete : null;
            if (_key.Local)
            {
                foreach (var iface in concrete.RuntimeInterfaces)
                {
                    if (iface.GetTypeDefinition() != owner.GetTypeDefinition())
                        continue;
                    if (exact != null && iface != exact)
                        throw new BadImageFormatException();
                    exact = iface;
                }
            }
            else
                exact = TypeSystemConstraintsHelpers.FindAssociatedInterfaceMapping(concrete, owner);
            if (exact == null)
                throw new BadImageFormatException();
            if (exact != owner)
                member = Context.GetMethodForInstantiatedType(member.GetTypicalMethodDefinition(), (InstantiatedType)exact);
            var path = t_evaluating ??= new();
            if (path.Count >= 128 || !path.Add(applied))
                throw new BadImageFormatException();
            try
            {
                var implementation = TypeSystemConstraintsHelpers.FindAssociatedBinding(concrete, member);
                if (implementation?.GetTypicalMethodDefinition() is not EcmaMethod body || implementation.IsAbstract)
                    throw new BadImageFormatException();
                var reader = body.Module.MetadataReader;
                TypeDesc result = null;
                for (int i = 1; i <= reader.GetTableRowCount(TableIndex.TypeRule); i++)
                {
                    var rule = reader.GetTypeRule(MetadataTokens.TypeRuleHandle(i));
                    if (rule.Parent != body.Handle || rule.Kind != TypeRuleKind.Binding)
                        continue;
                    if (result != null)
                        throw new BadImageFormatException();
                    var parser = new EcmaSignatureParser(body.Module, reader.GetBlobReader(rule.Right), NotFoundBehavior.Throw, concrete);
                    result = parser.ParseRuleOperand(implementation.OwningType.Instantiation, applied._key.Arguments);
                    if (result.IsVoid || result.IsByRef || result.IsPointer || result.IsFunctionPointer)
                        throw new BadImageFormatException();
                }
                if (result == null)
                    throw new BadImageFormatException();
                var declarationParameters = new InstantiationContext(member.OwningType.Instantiation, applied._key.Arguments);
                var implementationParameters = new InstantiationContext(implementation.OwningType.Instantiation, applied._key.Arguments);
                if (!TypeSystemConstraintsHelpers.CheckTypeRules(member.GetTypicalMethodDefinition(), declarationParameters, self: concrete, result: result) ||
                    !TypeSystemConstraintsHelpers.CheckTypeRules(body, implementationParameters, self: concrete, result: result))
                    throw new BadImageFormatException("The associated type binding does not satisfy its type rules.");
                return result;
            }
            finally { path.Remove(applied); }
        }

        // The same instantiation walk reaches SELF in locals, MethodSpecs, TypeSpecs and
        // function pointer signatures. The binding lasts only for that walk, never token lookup.
        internal readonly ref struct InterfaceBodyContext
        {
            private readonly TypeDesc _previous;

            internal InterfaceBodyContext(TypeDesc self)
            {
                _previous = t_interfaceBodySelf;
                t_interfaceBodySelf = self;
            }

            public void Dispose() => t_interfaceBodySelf = _previous;
        }

        internal bool ContainsSignatureVariables(bool includeGenericParameters)
        {
            if (_key.Member == null || _key.Receiver.ContainsSignatureVariables(includeGenericParameters))
                return true;
            if (_key.Member.OwningType is InstantiatedType owner && owner.ContainsSignatureVariables(includeGenericParameters))
                return true;
            foreach (var argument in _key.Arguments)
                if (argument.ContainsSignatureVariables(includeGenericParameters))
                    return true;
            return false;
        }

        internal TypeDesc BindSelf(TypeDesc self)
        {
            if (_key.Member == null)
                return self;
            var receiver = _key.Receiver is AssociatedSignatureType term ? term.BindSelf(self) : _key.Receiver;
            if (receiver == _key.Receiver)
                return this;
            return Get(Context, receiver, _key.Member, _key.Arguments, _key.Local).InstantiateSignature(default, default);
        }

#if FEATURE_ASSOCIATED_TYPE_COMPILER
        public override bool IsCanonicalSubtype(CanonicalFormKind policy) => false;
        protected override TypeDesc ConvertToCanonFormImpl(CanonicalFormKind kind) => this;
        public override bool IsRuntimeDeterminedSubtype => false;
        public override TypeDesc GetNonRuntimeDeterminedTypeFromRuntimeDeterminedSubtypeViaSubstitution(Instantiation types, Instantiation methods) =>
            InstantiateSignature(types, methods);
        protected internal override int ClassCode => 0x352A71C9;
        protected internal override int CompareToImpl(TypeDesc other, TypeSystemComparer comparer)
        {
            var rhs = (AssociatedSignatureType)other;
            int c = comparer.Compare(_key.Receiver, rhs._key.Receiver);
            if (c == 0) c = comparer.Compare(_key.Member, rhs._key.Member);
            if (c == 0) c = _key.Local.CompareTo(rhs._key.Local);
            if (c == 0) c = _key.Arguments.Length.CompareTo(rhs._key.Arguments.Length);
            for (int i = 0; c == 0 && i < _key.Arguments.Length; i++)
                c = comparer.Compare(_key.Arguments[i], rhs._key.Arguments[i]);
            return c;
        }
#endif
    }
}
