// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#include "common.h"
#include "genericprecision.h"
#include "clsload.hpp"

struct GenericPrecisionDirectory
{
    ULONG capacity;
    GenericPrecision *rows[1];
};

GenericPrecision *GenericPrecision::Lookup(Module *module, mdToken owner)
{
    LIMITED_METHOD_CONTRACT;
#ifdef DACCESS_COMPILE
    return nullptr;
#else
    auto table = TypeFromToken(owner) == mdtTypeDef ? VolatileLoad(&module->m_typePrecision) : VolatileLoad(&module->m_methodPrecision);
    RID rid = RidFromToken(owner);
    return table && rid < table->capacity ? VolatileLoad(&table->rows[rid]) : nullptr;
#endif
}

#ifndef DACCESS_COMPILE
namespace
{
    struct PrecisionNode
    {
        Module *module;
        mdToken owner;
        uint32_t classCount;
        SArray<BYTE> exact;
        GenericPrecision *cached;

    };

    struct SlotEdge
    {
        PrecisionNode *from;
        uint32_t fromSlot;
        PrecisionNode *to;
        uint32_t toSlot;
    };

    struct Definition
    {
        Module *module = nullptr;
        mdTypeDef token = mdTypeDefNil;
    };

    uint32_t GenericCount(Module *module, mdToken owner)
    {
        HENUMInternalHolder parameters(module->GetMDImport());
        parameters.EnumInit(mdtGenericParam, owner);
        return parameters.EnumGetCount();
    }

    Definition ResolveDefinition(Module *module, mdToken token)
    {
        Definition result;
        if (TypeFromToken(token) == mdtTypeDef)
            return { module, token };
        if (TypeFromToken(token) != mdtTypeRef ||
            !ClassLoader::ResolveTokenToTypeDefThrowing(module, token, &result.module, &result.token))
            ThrowHR(COR_E_TYPELOAD);
        return result;
    }

    class PrecisionGraph
    {
        SArray<PrecisionNode *> m_nodes;
        SArray<SlotEdge> m_edges;
        // An interface can be reached by several paths through the base-interface graph.
        SArray<Definition> m_interfacesInProgress;

        static void AddSlot(SArray<uint32_t> &set, uint32_t slot)
        {
            for (uint32_t i = 0; i < set.GetCount(); i++)
                if (set[i] == slot)
                    return;
            set.Append(slot);
        }

        bool HasAssociatedTypes(Definition def)
        {
            if (!def.module)
                return false;
            IMDInternalImport *import = def.module->GetMDImport();
            DWORD flags;
            IfFailThrow(import->GetTypeDefProps(def.token, &flags, nullptr));
            if (!IsTdInterface(flags))
                return false;
            for (uint32_t i = 0; i < m_interfacesInProgress.GetCount(); i++)
                if (m_interfacesInProgress[i].module == def.module && m_interfacesInProgress[i].token == def.token)
                    ThrowHR(COR_E_TYPELOAD);
            m_interfacesInProgress.Append(def);
            HENUMInternalHolder methods(import);
            methods.EnumInit(mdtMethodDef, def.token);
            mdToken token;
            bool result = false;
            while (import->EnumNext(&methods, &token))
            {
                IfFailThrow(import->GetMethodDefProps(token, &flags));
                if (!IsMdVirtual(flags) || !IsMdStatic(flags) || !IsMdSpecialName(flags))
                    continue;
                LPCSTR name;
                IfFailThrow(import->GetNameOfMethodDef(token, &name));
                if (strncmp(name, "<AssociatedType>", 16) == 0)
                {
                    result = true;
                    break;
                }
            }
            HENUMInternalHolder bases(import);
            bases.EnumInit(mdtInterfaceImpl, def.token);
            while (!result && import->EnumNext(&bases, &token))
            {
                mdToken parent;
                IfFailThrow(import->GetTypeOfInterfaceImpl(token, &parent));
                result = HasAssociatedTypes(Head(def.module, parent));
            }
            m_interfacesInProgress.SetCount(m_interfacesInProgress.GetCount() - 1);
            return result;
        }

        static Definition Head(Module *module, mdToken type)
        {
            if (TypeFromToken(type) != mdtTypeSpec)
                return ResolveDefinition(module, type);
            PCCOR_SIGNATURE bytes;
            ULONG length;
            IfFailThrow(module->GetMDImport()->GetTypeSpecFromToken(type, &bytes, &length));
            SigParser sig(bytes, length);
            CorElementType et;
            IfFailThrow(sig.GetElemType(&et));
            if (et == ELEMENT_TYPE_GENERICINST)
                IfFailThrow(sig.GetElemType(&et));
            if (et != ELEMENT_TYPE_CLASS && et != ELEMENT_TYPE_VALUETYPE)
                return {};
            IfFailThrow(sig.GetToken(&type));
            return ResolveDefinition(module, type);
        }

        void ReadType(PrecisionNode *node, SigParser &sig, SArray<uint32_t> &leaves, unsigned depth)
        {
            if (depth > 256)
                ThrowHR(COR_E_BADIMAGEFORMAT);
            SigParser start(sig);
            CorElementType et;
            IfFailThrow(sig.GetElemType(&et));
            uint32_t i;
            if (et == ELEMENT_TYPE_VAR || et == ELEMENT_TYPE_MVAR)
            {
                IfFailThrow(sig.GetData(&i));
                if (et == ELEMENT_TYPE_MVAR)
                    i += node->classCount;
                if (i >= node->exact.GetCount())
                    ThrowHR(COR_E_BADIMAGEFORMAT);
                AddSlot(leaves, i);
                return;
            }
            if (et == ELEMENT_TYPE_GENERICINST)
            {
                mdToken token;
                IfFailThrow(sig.GetElemType(&et));
                IfFailThrow(sig.GetToken(&token));
                uint32_t count;
                IfFailThrow(sig.GetData(&count));
                PrecisionNode *destination = nullptr;
                for (i = 0; i < count; i++)
                {
                    SArray<uint32_t> argument;
                    ReadType(node, sig, argument, depth + 1);
                    if (argument.GetCount() && !destination)
                    {
                        Definition def = ResolveDefinition(node->module, token);
                        destination = GetNode(def.module, def.token);
                    }
                    for (uint32_t j = 0; j < argument.GetCount(); j++)
                    {
                        if (i >= destination->exact.GetCount())
                            ThrowHR(COR_E_BADIMAGEFORMAT);
                        m_edges.Append({ destination, i, node, argument[j] });
                        AddSlot(leaves, argument[j]);
                    }
                }
                return;
            }
            if (et == ELEMENT_TYPE_PROJ)
            {
                SArray<uint32_t> evidence;
                ReadType(node, sig, evidence, depth + 1);
                uint32_t member, count;
                IfFailThrow(sig.GetData(&member));
                IfFailThrow(sig.GetData(&count));
                if (member & 1)
                {
                    mdToken parent;
                    IfFailThrow(node->module->GetMDImport()->GetParentToken(TokenFromRid(member >> 1, mdtMemberRef), &parent));
                    ReadTypeSpec(node, parent, evidence, depth + 1);
                }
                for (i = 0; i < evidence.GetCount(); i++)
                {
                    node->exact[evidence[i]] = 1;
                    AddSlot(leaves, evidence[i]);
                }
                for (i = 0; i < count; i++)
                    ReadType(node, sig, leaves, depth + 1);
                return;
            }
            if (et == ELEMENT_TYPE_FNPTR)
            {
                ReadMethod(node, sig, leaves, depth + 1);
                return;
            }
            if (et == ELEMENT_TYPE_BYREF || et == ELEMENT_TYPE_PTR || et == ELEMENT_TYPE_SZARRAY ||
                et == ELEMENT_TYPE_ARRAY || et == ELEMENT_TYPE_PINNED)
                ReadType(node, sig, leaves, depth + 1);
            if (et == ELEMENT_TYPE_CLASS || et == ELEMENT_TYPE_VALUETYPE)
            {
                mdToken token;
                IfFailThrow(sig.GetToken(&token));
                ReadTypeSpec(node, token, leaves, depth + 1);
            }
            // Includes the shape bytes of an MD array.
            IfFailThrow(start.SkipExactlyOne());
            sig = start;
        }

        void ReadTypeSpec(PrecisionNode *node, mdToken token, SArray<uint32_t> &leaves, unsigned depth)
        {
            if (TypeFromToken(token) == mdtTypeSpec)
            {
                PCCOR_SIGNATURE bytes;
                ULONG length;
                IfFailThrow(node->module->GetMDImport()->GetTypeSpecFromToken(token, &bytes, &length));
                SigParser sig(bytes, length);
                ReadType(node, sig, leaves, depth);
            }
        }

        void ReadMethod(PrecisionNode *node, SigParser &sig, SArray<uint32_t> &leaves, unsigned depth)
        {
            uint32_t count;
            IfFailThrow(sig.SkipMethodHeaderSignature(&count, false));
            ReadType(node, sig, leaves, depth);
            for (uint32_t i = 0; i < count; i++)
                ReadType(node, sig, leaves, depth);
        }

        void Scan(PrecisionNode *node)
        {
            if (node->cached || !node->exact.GetCount())
                return;
            IMDInternalImport *import = node->module->GetMDImport();
            bool method = TypeFromToken(node->owner) == mdtMethodDef;
            mdToken token;
            SArray<uint32_t> ignored;
            if (method)
            {
                ULONG length;
                PCCOR_SIGNATURE bytes;
                IfFailThrow(import->GetSigOfMethodDef(node->owner, &length, &bytes));
                SigParser sig(bytes, length);
                ReadMethod(node, sig, ignored, 0);
                mdToken parent;
                IfFailThrow(import->GetParentToken(node->owner, &parent));
                auto cls = GetNode(node->module, parent);
                for (uint32_t i = 0; i < node->classCount; i++)
                    m_edges.Append({cls, i, node, i});
            }
            else
            {
                mdToken parent;
                IfFailThrow(import->GetTypeDefProps(node->owner, nullptr, &parent));
                ReadTypeSpec(node, parent, ignored, 0);
                HENUMInternalHolder interfaces(import);
                interfaces.EnumInit(mdtInterfaceImpl, node->owner);
                while (import->EnumNext(&interfaces, &token))
                {
                    IfFailThrow(import->GetTypeOfInterfaceImpl(token, &parent));
                    ReadTypeSpec(node, parent, ignored, 0);
                }
                HENUMInternalHolder fields(import);
                fields.EnumInit(mdtFieldDef, node->owner);
                while (import->EnumNext(&fields, &token))
                {
                    ULONG length;
                    PCCOR_SIGNATURE bytes;
                    IfFailThrow(import->GetSigOfFieldDef(token, &length, &bytes));
                    SigParser sig(bytes, length);
                    IfFailThrow(sig.GetByte(nullptr));
                    ReadType(node, sig, ignored, 0);
                }
            }
            HENUMInternalHolder parameters(import);
            parameters.EnumInit(mdtGenericParam, node->owner);
            mdGenericParam param;
            while (import->EnumNext(&parameters, &param))
            {
                ULONG index;
                IfFailThrow(import->GetGenericParamProps(param, &index, nullptr, nullptr, nullptr, nullptr));
                if (method)
                    index += node->classCount;
                if (index >= node->exact.GetCount())
                    ThrowHR(COR_E_BADIMAGEFORMAT);
                HENUMInternalHolder constraints(import);
                constraints.EnumInit(mdtGenericParamConstraint, param);
                while (import->EnumNext(&constraints, &token))
                {
                    mdToken constraint;
                    IfFailThrow(import->GetGenericParamConstraintProps(token, nullptr, &constraint));
                    SArray<uint32_t> inputs;
                    ReadTypeSpec(node, constraint, inputs, 0);
                    if (HasAssociatedTypes(Head(node->module, constraint)))
                    {
                        node->exact[static_cast<COUNT_T>(index)] = 1;
                        for (uint32_t i = 0; i < inputs.GetCount(); i++)
                            node->exact[inputs[i]] = 1;
                    }
                }
            }
            HENUMInternalHolder rules(import);
            rules.EnumInit(mdtTypeRule, node->owner);
            while (import->EnumNext(&rules, &token))
            {
                MDTypeRule rule;
                IfFailThrow(import->GetTypeRuleProps(token, &rule));
                SArray<uint32_t> left, right;
                if (rule.cbLeft)
                {
                    SigParser sig(rule.left, rule.cbLeft);
                    ReadType(node, sig, left, 0);
                }
                if (rule.cbRight)
                {
                    SigParser sig(rule.right, rule.cbRight);
                    ReadType(node, sig, right, 0);
                }
                if (rule.kind == trEqual)
                    for (uint32_t i = 0; i < left.GetCount(); i++)
                        for (uint32_t j = 0; j < right.GetCount(); j++)
                        {
                            m_edges.Append({node, left[i], node, right[j]});
                            m_edges.Append({node, right[j], node, left[i]});
                        }
            }
        }

        void Publish(PrecisionNode *node)
        {
            if (node->cached)
                return;
            Module *module = node->module;
            auto heap = module->GetLoaderAllocator()->GetLowFrequencyHeap();
            CrstHolder lock(&module->m_InstMethodHashTableCrst);
            auto &table = TypeFromToken(node->owner) == mdtTypeDef ? module->m_typePrecision : module->m_methodPrecision;
            RID rid = RidFromToken(node->owner);
            if (!table || rid >= table->capacity)
            {
                ULONG count = module->GetMDImport()->GetCountWithTokenKind(TypeFromToken(node->owner));
                // The import API omits the global <Module> TypeDef in its public count.
                ULONG capacity = count + (TypeFromToken(node->owner) == mdtTypeDef ? 2 : 1);
                if (rid >= capacity)
                    ThrowHR(COR_E_BADIMAGEFORMAT);
                auto allocated = static_cast<GenericPrecisionDirectory *>(static_cast<void *>(heap->AllocMem(
                    S_SIZE_T(sizeof(GenericPrecisionDirectory)) + S_SIZE_T(sizeof(GenericPrecision *)) * S_SIZE_T(capacity - 1))));
                allocated->capacity = capacity;
                if (table)
                    memcpy(allocated->rows, table->rows, sizeof(GenericPrecision *) * table->capacity);
                VolatileStore(&table, allocated);
            }
            auto &slot = table->rows[rid];
            if (!slot)
            {
                uint32_t n = node->exact.GetCount();
                auto mask = static_cast<GenericPrecision *>(static_cast<void *>(heap->AllocMem(S_SIZE_T(sizeof(GenericPrecision)) + S_SIZE_T((n + 7) / 8))));
                mask->classSlots = node->classCount;
                mask->slots = n;
                for (uint32_t i = 0; i < n; i++)
                    if (node->exact[i])
                        mask->bits[i / 8] |= static_cast<BYTE>(1u << (i % 8));
                VolatileStore(&slot, mask);
            }
            node->cached = slot;
        }

    public:
        ~PrecisionGraph()
        {
            for (uint32_t i = 0; i < m_nodes.GetCount(); i++)
                delete m_nodes[i];
        }

        PrecisionNode *GetNode(Module *module, mdToken owner)
        {
            for (uint32_t i = 0; i < m_nodes.GetCount(); i++)
                if (m_nodes[i]->module == module && m_nodes[i]->owner == owner)
                    return m_nodes[i];
            NewHolder<PrecisionNode> node(new PrecisionNode);
            node->module = module;
            node->owner = owner;
            node->cached = GenericPrecision::Lookup(module, owner);
            bool method = TypeFromToken(owner) == mdtMethodDef;
            mdToken cls = owner;
            if (method)
                IfFailThrow(module->GetMDImport()->GetParentToken(owner, &cls));
            node->classCount = GenericCount(module, cls);
            uint32_t n = node->classCount + (method ? GenericCount(module, owner) : 0);
            node->exact.SetCount(n);
            for (uint32_t i = 0; i < n; i++)
                node->exact[i] = node->cached && node->cached->IsExact(i);
            m_nodes.Append(node.GetValue());
            return node.Extract();
        }

        GenericPrecision *Compute(Module *module, mdToken owner)
        {
            auto root = GetNode(module, owner);
            for (uint32_t i = 0; i < m_nodes.GetCount(); i++)
                Scan(m_nodes[i]);
            bool changed;
            do
            {
                changed = false;
                for (uint32_t i = 0; i < m_edges.GetCount(); i++)
                {
                    auto &edge = m_edges[i];
                    if (edge.from->exact[edge.fromSlot] && !edge.to->exact[edge.toSlot])
                    {
                        edge.to->exact[edge.toSlot] = 1;
                        changed = true;
                    }
                }
            } while (changed);
            for (uint32_t i = 0; i < m_nodes.GetCount(); i++)
                Publish(m_nodes[i]);
            return root->cached;
        }
    };
}

GenericPrecision *GenericPrecision::Ensure(Module *module, mdToken owner)
{
    STANDARD_VM_CONTRACT;
    if (auto result = Lookup(module, owner))
        return result;
    PrecisionGraph graph;
    return graph.Compute(module, owner);
}

BOOL GenericPrecision::SatisfiesRules(Module *module, mdToken owner, const SigTypeContext *context, TypeHandle result)
{
    STANDARD_VM_CONTRACT;
    IMDInternalImport *import = module->GetMDImport();
    if (import->GetCountWithTokenKind(mdtTypeRule) == 0)
        return TRUE;
    HENUMInternalHolder rules(import);
    rules.EnumInit(mdtTypeRule, owner);
    mdToken token;
    while (import->EnumNext(&rules, &token))
    {
        MDTypeRule rule;
        IfFailThrow(import->GetTypeRuleProps(token, &rule));
        if (rule.kind == trBinding)
            continue;
        auto read = [&](PCCOR_SIGNATURE bytes, ULONG length) -> TypeHandle
        {
            SigPointer sig(bytes, length);
            SigPointer end(sig);
            IfFailThrow(end.SkipExactlyOne());
            if (end.GetPtr() != bytes + length)
                ThrowHR(COR_E_BADIMAGEFORMAT);
            return sig.GetTypeHandleThrowing(module, context, ClassLoader::LoadTypes, CLASS_DEPENDENCIES_LOADED);
        };
        TypeHandle left = rule.cbLeft ? read(rule.left, rule.cbLeft) : result;
        if (left.IsNull())
            continue; // A descriptor's result is checked when its binding is evaluated.
        if (rule.kind == trSpecial)
        {
            if ((rule.flags & 4) && !CorTypeInfo::IsObjRef_NoThrow(left.GetSignatureCorElementType())) return FALSE;
            if ((rule.flags & (8 | 0x100)) && (!left.IsValueType() || left.AsMethodTable()->IsNullable())) return FALSE;
            if ((rule.flags & 0x100) && (left.AsMethodTable()->ContainsGCPointers() || left.IsByRefLike())) return FALSE;
            if ((rule.flags & 0x10) && (left.IsTypeDesc() || !left.AsMethodTable()->HasExplicitOrImplicitPublicDefaultConstructor())) return FALSE;
        }
        else
        {
            TypeHandle right = read(rule.right, rule.cbRight);
            if (rule.kind == trEqual)
            {
                if (left != right) return FALSE;
            }
            else if (right.IsInterface() && right.AsMethodTable()->HasAssociatedTypes())
            {
                if (left.IsTypeDesc() ||
                    !left.AsMethodTable()->HasCompleteAssociatedTypeBindings(right.AsMethodTable(), CLASS_DEPENDENCIES_LOADED))
                    return FALSE;
            }
            else if (!left.CanCastTo(right))
                return FALSE;
        }
    }
    return TRUE;
}
#endif
