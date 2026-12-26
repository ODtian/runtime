// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#include "common.h"
#include "associatedtype.h"
#include "ceeload.h"
#include "clsload.hpp"
#include "sigbuilder.h"

namespace
{
    constexpr const char* kCompilerServicesNs = "System.Runtime.CompilerServices";
    constexpr const char* kTypeProjectionName = "TypeProjection`2";
    constexpr const char* kExactGenericParamAttrName = "ExactGenericParameterAttribute";
    constexpr const char* kExactGenericParamAttrFullName = "System.Runtime.CompilerServices.ExactGenericParameterAttribute";
    constexpr const char* kAssociatedTypeBindingAttrName = "AssociatedTypeBindingAttribute";
    constexpr const char* kAssociatedTypeBindingAttrFullName = "System.Runtime.CompilerServices.AssociatedTypeBindingAttribute";
    constexpr const char* kIsByRefLikeAttrFullName = "System.Runtime.CompilerServices.IsByRefLikeAttribute";
    constexpr DWORD kMaxPackDepth = 64;

    constexpr uint8_t kFlagScanned = 0x01;
    constexpr uint8_t kFlagHasExactGenericParamAttr = 0x02;
    constexpr uint8_t kFlagHasAssociatedTypeBindingAttr = 0x04;
    constexpr uint8_t kFlagMultipleTypeProjectionTokens = 0x08;
    constexpr uint8_t kFlagExactGenericParamUncached = 0x10;

    static bool IsNameMatch(LPCSTR ns, LPCSTR name, LPCSTR expectedName)
    {
        LIMITED_METHOD_CONTRACT;
        return ns != nullptr && name != nullptr &&
            strcmp(ns, kCompilerServicesNs) == 0 &&
            strcmp(name, expectedName) == 0;
    }

#ifndef DACCESS_COMPILE
    static bool ContainsToken(const mdToken* tokens, DWORD count, mdToken token)
    {
        LIMITED_METHOD_CONTRACT;
        for (DWORD i = 0; i < count; i++)
        {
            if (tokens[i] == token)
                return true;
        }
        return false;
    }

    static void SiftDownExactGenericParamEntries(ExactGenericParamEntry* entries, uint32_t start, uint32_t end)
    {
        LIMITED_METHOD_CONTRACT;
        uint32_t root = start;
        while (root * 2 + 1 < end)
        {
            uint32_t child = root * 2 + 1;
            if (child + 1 < end && entries[child].ownerToken < entries[child + 1].ownerToken)
                child++;
            if (entries[root].ownerToken < entries[child].ownerToken)
            {
                ExactGenericParamEntry tmp = entries[root];
                entries[root] = entries[child];
                entries[child] = tmp;
                root = child;
            }
            else
            {
                return;
            }
        }
    }

    static void SortExactGenericParamEntries(ExactGenericParamEntry* entries, uint32_t count)
    {
        LIMITED_METHOD_CONTRACT;
        if (count < 2)
            return;

        for (uint32_t start = count / 2; start > 0; start--)
        {
            SiftDownExactGenericParamEntries(entries, start - 1, count);
        }

        for (uint32_t end = count - 1; end > 0; end--)
        {
            ExactGenericParamEntry tmp = entries[end];
            entries[end] = entries[0];
            entries[0] = tmp;
            SiftDownExactGenericParamEntries(entries, 0, end);
        }
    }

    static void CollectTypeDefCtors(
        IMDInternalImport* pImport,
        mdTypeDef td,
        mdToken* outTokens,
        DWORD maxTokens,
        DWORD* pCount,
        bool* pOverflow)
    {
        CONTRACTL
        {
            NOTHROW;
            GC_NOTRIGGER;
            FORBID_FAULT;
            MODE_ANY;
        }
        CONTRACTL_END;

        HENUMInternal hEnum;
        if (FAILED(pImport->EnumInit(mdtMethodDef, td, &hEnum)))
            return;

        mdMethodDef md = mdMethodDefNil;
        while (pImport->EnumNext(&hEnum, &md))
        {
            LPCSTR methodName = nullptr;
            if (SUCCEEDED(pImport->GetNameOfMethodDef(md, &methodName)) &&
                methodName != nullptr &&
                strcmp(methodName, COR_CTOR_METHOD_NAME) == 0)
            {
                if (*pCount < maxTokens)
                {
                    outTokens[(*pCount)++] = md;
                }
                else
                {
                    *pOverflow = true;
                }
            }
        }
        pImport->EnumClose(&hEnum);
    }
#endif // !DACCESS_COMPILE

#ifndef DACCESS_COMPILE
    struct ProjectionEvalFrame
    {
        MethodTable* receiver;
        MethodTable* descriptor;
        ProjectionEvalFrame* prev;
        DWORD depth;

        ProjectionEvalFrame(MethodTable* r, MethodTable* d)
            : receiver(r), descriptor(d), prev(t_top), depth(t_top ? t_top->depth + 1 : 1)
        {
            if (depth > 64)
                ThrowHR(COR_E_TYPELOAD);
            for (ProjectionEvalFrame* cur = prev; cur != nullptr; cur = cur->prev)
            {
                if (cur->receiver == receiver && cur->descriptor == descriptor)
                    ThrowHR(COR_E_TYPELOAD);
            }
            t_top = this;
        }

        ~ProjectionEvalFrame()
        {
            t_top = prev;
        }

        static thread_local ProjectionEvalFrame* t_top;
    };

    thread_local ProjectionEvalFrame* ProjectionEvalFrame::t_top = nullptr;

    struct CompareProjectionDepthGuard
    {
        DWORD prevDepth;
        bool overflowed;

        CompareProjectionDepthGuard()
            : prevDepth(t_depth), overflowed(t_depth >= kMaxPackDepth)
        {
            if (!overflowed)
                t_depth++;
        }

        ~CompareProjectionDepthGuard()
        {
            t_depth = prevDepth;
        }

        static thread_local DWORD t_depth;
    };

    thread_local DWORD CompareProjectionDepthGuard::t_depth = 0;

    enum class CoreLibPackKind : uint8_t
    {
        None,
        Empty,
        TypePack,
        RefTypePack,
        RefPack,
        ReadOnlyRefPack,
    };

    static bool TryParsePackTypeDef(Module* pModule, mdTypeDef td, CoreLibPackKind* pKind, DWORD* pArity)
    {
        CONTRACTL
        {
            NOTHROW;
            GC_NOTRIGGER;
            FORBID_FAULT;
            MODE_ANY;
        }
        CONTRACTL_END;

        if (pModule == nullptr || !pModule->IsSystem() || IsNilToken(td))
            return false;

        IMDInternalImport* pImport = pModule->GetMDImport();
        if (pImport == nullptr)
            return false;

        LPCSTR name = nullptr;
        LPCSTR ns = nullptr;
        if (FAILED(pImport->GetNameOfTypeDef(td, &name, &ns)) || name == nullptr || ns == nullptr)
            return false;
        if (strcmp(ns, kCompilerServicesNs) != 0)
            return false;

        if (strcmp(name, "TypePackEmpty") == 0)
        {
            *pKind = CoreLibPackKind::Empty;
            *pArity = 0;
            return true;
        }

        auto matchAritySuffix = [](LPCSTR pSuffix, DWORD* pOutArity) -> bool
        {
            if (pSuffix[0] >= '1' && pSuffix[0] <= '8' && pSuffix[1] == '\0')
            {
                *pOutArity = (DWORD)(pSuffix[0] - '0');
                return true;
            }
            return false;
        };

        if (strncmp(name, "TypePack`", 9) == 0 && matchAritySuffix(name + 9, pArity))
        {
            *pKind = CoreLibPackKind::TypePack;
            return true;
        }
        if (strncmp(name, "RefTypePack`", 12) == 0 && matchAritySuffix(name + 12, pArity))
        {
            *pKind = CoreLibPackKind::RefTypePack;
            return true;
        }
        if (strncmp(name, "RefPack`", 8) == 0 && matchAritySuffix(name + 8, pArity))
        {
            *pKind = CoreLibPackKind::RefPack;
            return true;
        }
        if (strncmp(name, "ReadOnlyRefPack`", 16) == 0 && matchAritySuffix(name + 16, pArity))
        {
            *pKind = CoreLibPackKind::ReadOnlyRefPack;
            return true;
        }

        return false;
    }

    struct CoreLibPackTokens
    {
        mdTypeDef typePackEmpty;
        mdTypeDef typePack[9];     // indices 1..8
        mdTypeDef refTypePack[9];  // indices 1..8
    };

    static CoreLibPackTokens s_coreLibPackTokens = {};
    static Volatile<bool> s_coreLibPackTokensInitialized = false;

    static const CoreLibPackTokens& GetCoreLibPackTokens()
    {
        STANDARD_VM_CONTRACT;

        if (!s_coreLibPackTokensInitialized.Load())
        {
            Module* pCoreLib = CoreLibBinder::GetModule();
            if (pCoreLib == nullptr)
                ThrowHR(COR_E_TYPELOAD);

            CrstHolder lock(&pCoreLib->m_InstMethodHashTableCrst);
            if (!s_coreLibPackTokensInitialized.Load())
            {
                IMDInternalImport* pImport = pCoreLib->GetMDImport();
                if (pImport == nullptr)
                    ThrowHR(COR_E_TYPELOAD);

                CoreLibPackTokens tokens = {};
                if (FAILED(pImport->FindTypeDef(kCompilerServicesNs, "TypePackEmpty", mdTokenNil, &tokens.typePackEmpty)))
                    ThrowHR(COR_E_TYPELOAD);

                char typePackName[] = "TypePack`0";
                char refTypePackName[] = "RefTypePack`0";
                for (DWORD arity = 1; arity <= 8; arity++)
                {
                    typePackName[9] = (char)('0' + arity);
                    if (FAILED(pImport->FindTypeDef(kCompilerServicesNs, typePackName, mdTokenNil, &tokens.typePack[arity])))
                        ThrowHR(COR_E_TYPELOAD);

                    refTypePackName[12] = (char)('0' + arity);
                    if (FAILED(pImport->FindTypeDef(kCompilerServicesNs, refTypePackName, mdTokenNil, &tokens.refTypePack[arity])))
                        ThrowHR(COR_E_TYPELOAD);
                }

                s_coreLibPackTokens = tokens;
                s_coreLibPackTokensInitialized.Store(true);
            }
        }
        return s_coreLibPackTokens;
    }

    static bool FindPackMapMethodOnDescriptor(
        Module* descModule,
        mdTypeDef descDef,
        mdMethodDef* pMethodDef,
        DWORD* pMethodArity)
    {
        CONTRACTL
        {
            NOTHROW;
            GC_NOTRIGGER;
            FORBID_FAULT;
            MODE_ANY;
        }
        CONTRACTL_END;

        if (descModule == nullptr || IsNilToken(descDef) || !AssociatedType::HasAssociatedTypeBindingAttr(descModule))
            return false;

        IMDInternalImport* pImport = descModule->GetMDImport();
        if (pImport == nullptr)
            return false;

        HENUMInternal hEnum;
        if (FAILED(pImport->EnumInit(mdtMethodDef, descDef, &hEnum)))
            return false;

        mdMethodDef md = mdMethodDefNil;
        while (pImport->EnumNext(&hEnum, &md))
        {
            DWORD dwAttrs = 0;
            if (FAILED(pImport->GetMethodDefProps(md, &dwAttrs)) || !IsMdStatic(dwAttrs))
                continue;

            if (pImport->GetCustomAttributeByName(md, kAssociatedTypeBindingAttrFullName, NULL, NULL) != S_OK)
                continue;

            PCCOR_SIGNATURE pSig = nullptr;
            ULONG cbSig = 0;
            if (FAILED(pImport->GetSigOfMethodDef(md, &cbSig, &pSig)) || pSig == nullptr || cbSig == 0)
                continue;

            SigPointer sp(pSig, cbSig);
            uint32_t callConv = 0;
            if (FAILED(sp.GetCallingConvInfo(&callConv)))
                continue;

            if ((callConv & IMAGE_CEE_CS_CALLCONV_HASTHIS) != 0)
                continue;
            if ((callConv & IMAGE_CEE_CS_CALLCONV_GENERIC) == 0)
                continue;

            uint32_t methodArity = 0;
            if (FAILED(sp.GetData(&methodArity)) || methodArity == 0)
                continue;

            uint32_t paramCount = 0;
            if (FAILED(sp.GetData(&paramCount)) || paramCount != 0)
                continue;

            *pMethodDef = md;
            *pMethodArity = methodArity;
            pImport->EnumClose(&hEnum);
            return true;
        }

        pImport->EnumClose(&hEnum);
        return false;
    }

    static bool TryFlattenPackTypeHandle(TypeHandle packTH, SArray<TypeHandle>& outElems, DWORD depth = 0)
    {
        STANDARD_VM_CONTRACT;

        if (depth > kMaxPackDepth)
            ThrowHR(COR_E_BADIMAGEFORMAT);

        if (packTH.IsNull() || packTH.IsTypeDesc())
            return false;

        MethodTable* mt = packTH.AsMethodTable();
        CoreLibPackKind kind = CoreLibPackKind::None;
        DWORD arity = 0;
        if (!TryParsePackTypeDef(mt->GetModule(), mt->GetCl(), &kind, &arity))
            return false;

        if (mt->GetNumGenericArgs() != arity)
            return false;

        if (kind == CoreLibPackKind::Empty)
            return true;

        Instantiation inst = mt->GetInstantiation();
        if (arity <= 7)
        {
            for (DWORD i = 0; i < arity; i++)
                outElems.Append(inst[i]);
            return true;
        }

        for (DWORD i = 0; i < 7; i++)
            outElems.Append(inst[i]);

        return TryFlattenPackTypeHandle(inst[7], outElems, depth + 1);
    }

    static TypeHandle BuildPackedResult(SArray<TypeHandle>& results, bool anyRefLike, ClassLoadLevel level)
    {
        STANDARD_VM_CONTRACT;

        const CoreLibPackTokens& packTokens = GetCoreLibPackTokens();
        Module* pCoreLib = CoreLibBinder::GetModule();

        COUNT_T count = results.GetCount();
        if (count == 0)
        {
            return ClassLoader::LoadTypeDefThrowing(
                pCoreLib,
                packTokens.typePackEmpty,
                ClassLoader::ThrowIfNotFound,
                ClassLoader::FailIfUninstDefOrRef,
                tdNoTypes,
                level);
        }

        const mdTypeDef* packDefs = anyRefLike ? packTokens.refTypePack : packTokens.typePack;
        COUNT_T numFullPrefixChunks = (count - 1) / 7;
        COUNT_T tailOffset = numFullPrefixChunks * 7;
        COUNT_T tailLen = count - tailOffset;

        TypeHandle current = ClassLoader::LoadGenericInstantiationThrowing(
            pCoreLib,
            packDefs[tailLen],
            Instantiation(results.GetElements() + tailOffset, tailLen),
            ClassLoader::LoadTypes,
            level);

        for (COUNT_T chunk = numFullPrefixChunks; chunk > 0; chunk--)
        {
            COUNT_T offset = (chunk - 1) * 7;
            TypeHandle chunkArgs[8];
            for (COUNT_T j = 0; j < 7; j++)
                chunkArgs[j] = results[offset + j];
            chunkArgs[7] = current;

            current = ClassLoader::LoadGenericInstantiationThrowing(
                pCoreLib,
                packDefs[8],
                Instantiation(chunkArgs, 8),
                ClassLoader::LoadTypes,
                level);
        }

        return current;
    }

    static TypeHandle CacheProjectionResult(
        Module* pCacheModule,
        Module* pDefiningModule,
        TypeHandle receiver,
        TypeHandle descriptor,
        TypeHandle result,
        ClassLoadLevel level)
    {
        STANDARD_VM_CONTRACT;

        LoaderAllocator* pAllocator = pCacheModule->GetLoaderAllocator();
        if (result.IsNull())
        {
            TypeHandle deps[2] = { receiver, descriptor };
            pAllocator->EnsureInstantiation(pDefiningModule, Instantiation(deps, 2));
        }
        else
        {
            TypeHandle deps[3] = { receiver, descriptor, result };
            pAllocator->EnsureInstantiation(pDefiningModule, Instantiation(deps, 3));
        }

        bool found = false;
        TypeHandle cached;
        {
            CrstHolder lock(&pCacheModule->m_InstMethodHashTableCrst);
            for (TypeProjectionCacheEntry* entry = pCacheModule->m_typeProjectionCache; entry != nullptr; entry = entry->next)
            {
                if (entry->receiver == receiver && entry->descriptor == descriptor)
                {
                    found = true;
                    cached = entry->result;
                    break;
                }
            }
            if (!found)
            {
                AllocMemTracker amt;
                auto* entry = (TypeProjectionCacheEntry*)(void*)amt.Track(
                    pAllocator->GetHighFrequencyHeap()->AllocMem(S_SIZE_T(sizeof(TypeProjectionCacheEntry))));
                entry->receiver = receiver;
                entry->descriptor = descriptor;
                entry->result = result;
                entry->next = pCacheModule->m_typeProjectionCache;
                VolatileStore(&pCacheModule->m_typeProjectionCache, entry);
                amt.SuppressRelease();
                return result;
            }
        }
        if (!cached.IsNull())
            ClassLoader::EnsureLoaded(cached, level);
        return cached;
    }

    static DWORD CountGenericParams(IMDInternalImport* pImport, mdToken owner)
    {
        CONTRACTL
        {
            THROWS;
            GC_NOTRIGGER;
            MODE_ANY;
        }
        CONTRACTL_END;

        HENUMInternalHolder hEnum(pImport);
        hEnum.EnumInit(mdtGenericParam, owner);
        return pImport->EnumGetCount(&hEnum);
    }

    static bool FindBindingOnType(
        MethodTable* candidateMT,
        Module* descModule,
        mdTypeDef descDef,
        DWORD ifaceArity,
        DWORD nonSelfIfaceArity,
        const TypeHandle* nonSelfIfaceArgs,
        DWORD gatArity,
        ClassLoadLevel level,
        mdMethodDef* pMethodDef)
    {
        STANDARD_VM_CONTRACT;

        Module* candidateModule = candidateMT->GetModule();
        if (!AssociatedType::HasAssociatedTypeBindingAttr(candidateModule))
            return false;

        IMDInternalImport* pImport = candidateModule->GetMDImport();
        HENUMInternalHolder hEnum(pImport);
        hEnum.EnumInit(mdtMethodDef, candidateMT->GetCl());

        SigTypeContext classCtx(candidateMT->GetInstantiation(), Instantiation());
        mdMethodDef md;
        while (pImport->EnumNext(&hEnum, &md))
        {
            DWORD dwAttrs = 0;
            if (FAILED(pImport->GetMethodDefProps(md, &dwAttrs)) || !IsMdStatic(dwAttrs))
                continue;

            if (pImport->GetCustomAttributeByName(md, kAssociatedTypeBindingAttrFullName, NULL, NULL) != S_OK)
                continue;

            PCCOR_SIGNATURE pSig = nullptr;
            ULONG cbSig = 0;
            if (FAILED(pImport->GetSigOfMethodDef(md, &cbSig, &pSig)) || pSig == nullptr || cbSig == 0)
                continue;

            SigPointer sp(pSig, cbSig);
            uint32_t callConv = 0;
            if (FAILED(sp.GetCallingConvInfo(&callConv)))
                continue;

            uint32_t methodArity = 0;
            if ((callConv & IMAGE_CEE_CS_CALLCONV_GENERIC) != 0)
            {
                if (FAILED(sp.GetData(&methodArity)))
                    continue;
            }
            if (methodArity != gatArity)
                continue;

            uint32_t paramCount = 0;
            if (FAILED(sp.GetData(&paramCount)) || paramCount != 1)
                continue;

            // Skip return type to reach parameter 0 (descriptor marker).
            if (FAILED(sp.SkipExactlyOne()))
                continue;

            CorElementType elemType = ELEMENT_TYPE_END;
            if (FAILED(sp.GetElemType(&elemType)) || elemType != ELEMENT_TYPE_GENERICINST)
                continue;

            CorElementType subType = ELEMENT_TYPE_END;
            if (FAILED(sp.GetElemType(&subType)) || (subType != ELEMENT_TYPE_CLASS && subType != ELEMENT_TYPE_VALUETYPE))
                continue;

            mdToken tkParamDesc = mdTokenNil;
            if (FAILED(sp.GetToken(&tkParamDesc)))
                continue;

            TypeHandle paramDescDef = ClassLoader::LoadTypeDefOrRefThrowing(
                candidateModule,
                tkParamDesc,
                ClassLoader::ThrowIfNotFound,
                ClassLoader::PermitUninstDefOrRef,
                tdNoTypes,
                level < CLASS_LOAD_APPROXPARENTS ? level : CLASS_LOAD_APPROXPARENTS);

            if (paramDescDef.IsNull() || paramDescDef.GetModule() != descModule || paramDescDef.GetCl() != descDef)
                continue;

            uint32_t paramArgCount = 0;
            if (FAILED(sp.GetData(&paramArgCount)) || paramArgCount != ifaceArity + gatArity)
                continue;

            bool ifaceArgsMatch = true;
            for (DWORD i = 0; i < nonSelfIfaceArity; i++)
            {
                TypeHandle paramArg = sp.GetTypeHandleThrowing(
                    candidateModule,
                    &classCtx,
                    ClassLoader::LoadTypes,
                    level);
                if (paramArg != nonSelfIfaceArgs[i])
                {
                    ifaceArgsMatch = false;
                    break;
                }
                IfFailThrow(sp.SkipExactlyOne());
            }

            if (ifaceArgsMatch)
            {
                *pMethodDef = md;
                return true;
            }
        }

        return false;
    }

    static bool FindBindingMethod(
        MethodTable* receiverMT,
        Module* descModule,
        mdTypeDef descDef,
        DWORD ifaceArity,
        DWORD nonSelfIfaceArity,
        const TypeHandle* nonSelfIfaceArgs,
        DWORD gatArity,
        ClassLoadLevel level,
        MethodTable** ppOwnerMT,
        mdMethodDef* pBindingMethodDef)
    {
        STANDARD_VM_CONTRACT;

        // Phase 1: Search receiver and its concrete base classes (most-derived wins).
        if (!receiverMT->IsInterface())
        {
            for (MethodTable* cur = receiverMT;
                 cur != nullptr && cur != g_pObjectClass && cur != g_pValueTypeClass;
                 cur = cur->GetParentMethodTable())
            {
                mdMethodDef md = mdMethodDefNil;
                if (FindBindingOnType(cur, descModule, descDef, ifaceArity, nonSelfIfaceArity, nonSelfIfaceArgs, gatArity, level, &md))
                {
                    *ppOwnerMT = cur;
                    *pBindingMethodDef = md;
                    return true;
                }
            }
        }

        // Phase 2: Search interfaces (derived interface overrides and interface virtual defaults).
        struct Candidate
        {
            MethodTable* ifaceMT;
            mdMethodDef methodDef;
        };
        SArray<Candidate> candidates;

        auto considerInterface = [&](MethodTable* ifaceMT)
        {
            if (ifaceMT == nullptr)
                return;
            mdMethodDef md = mdMethodDefNil;
            if (FindBindingOnType(ifaceMT, descModule, descDef, ifaceArity, nonSelfIfaceArity, nonSelfIfaceArgs, gatArity, level, &md))
            {
                for (COUNT_T i = 0; i < candidates.GetCount(); i++)
                {
                    if (candidates[i].ifaceMT == ifaceMT && candidates[i].methodDef == md)
                        return;
                }
                candidates.Append({ ifaceMT, md });
            }
        };

        if (receiverMT->IsInterface())
            considerInterface(receiverMT);

        MethodTable::InterfaceMapIterator it = receiverMT->IterateInterfaceMap();
        while (it.Next())
        {
            MethodTable* ifaceMT = it.GetInterface(receiverMT, level);
            considerInterface(ifaceMT);
        }

        if (candidates.GetCount() == 0)
            return false;

        if (candidates.GetCount() == 1)
        {
            *ppOwnerMT = candidates[0].ifaceMT;
            *pBindingMethodDef = candidates[0].methodDef;
            return true;
        }

        // Pick unique most-specific interface (implements all other matching interfaces).
        COUNT_T winner = (COUNT_T)-1;
        for (COUNT_T i = 0; i < candidates.GetCount(); i++)
        {
            bool dominatesAll = true;
            for (COUNT_T j = 0; j < candidates.GetCount(); j++)
            {
                if (i == j)
                    continue;
                if (!candidates[i].ifaceMT->ImplementsInterface(candidates[j].ifaceMT))
                {
                    dominatesAll = false;
                    break;
                }
            }
            if (dominatesAll)
            {
                if (winner != (COUNT_T)-1)
                    ThrowHR(COR_E_TYPELOAD);
                winner = i;
            }
        }

        if (winner == (COUNT_T)-1)
            ThrowHR(COR_E_TYPELOAD);

        *ppOwnerMT = candidates[winner].ifaceMT;
        *pBindingMethodDef = candidates[winner].methodDef;
        return true;
    }

    static bool ResolveTokenToTypeDef(ModuleBase* pModuleBase, mdToken tk, Module** ppOutModule, mdTypeDef* pOutTypeDef)
    {
        STANDARD_VM_CONTRACT;

        if (pModuleBase == nullptr || IsNilToken(tk))
            return false;

        if (TypeFromToken(tk) == mdtTypeDef)
        {
            if (!pModuleBase->IsFullModule())
                return false;
            *ppOutModule = static_cast<Module*>(pModuleBase);
            *pOutTypeDef = tk;
            return true;
        }

        if (TypeFromToken(tk) == mdtTypeRef)
        {
            Module* pFoundModule = nullptr;
            mdToken foundTd = mdTokenNil;
            if (!ClassLoader::ResolveTokenToTypeDefThrowing(pModuleBase, tk, &pFoundModule, &foundTd))
                return false;
            if (pFoundModule == nullptr || TypeFromToken(foundTd) != mdtTypeDef)
                return false;
            *ppOutModule = pFoundModule;
            *pOutTypeDef = foundTd;
            return true;
        }

        return false;
    }

    static bool IsObjectOrValueType(Module* pModule, mdTypeDef td)
    {
        LIMITED_METHOD_CONTRACT;
        if (pModule == nullptr || !pModule->IsSystem())
            return false;
        LPCSTR name = nullptr;
        LPCSTR ns = nullptr;
        if (FAILED(pModule->GetMDImport()->GetNameOfTypeDef(td, &name, &ns)) || ns == nullptr || name == nullptr)
            return false;
        return strcmp(ns, "System") == 0 && (strcmp(name, "Object") == 0 || strcmp(name, "ValueType") == 0);
    }

    static bool IsCoreLibTypeProjectionDef(Module* pModule, mdTypeDef td)
    {
        CONTRACTL
        {
            NOTHROW;
            GC_NOTRIGGER;
            FORBID_FAULT;
            MODE_ANY;
        }
        CONTRACTL_END;
        return pModule != nullptr && pModule->IsSystem() && !IsNilToken(td) &&
               td == AssociatedType::GetTypeProjectionToken(pModule);
    }

    static bool IsTypeProjectionTypeHandle(TypeHandle th)
    {
        CONTRACTL
        {
            NOTHROW;
            GC_NOTRIGGER;
            FORBID_FAULT;
            MODE_ANY;
        }
        CONTRACTL_END;
        if (th.IsNull() || th.IsTypeDesc())
            return false;
        return IsCoreLibTypeProjectionDef(th.GetModule(), th.GetCl());
    }

    static bool TypeHandleContainsTypeProjection(TypeHandle th, DWORD depth = 0)
    {
        CONTRACTL
        {
            NOTHROW;
            GC_NOTRIGGER;
            FORBID_FAULT;
            MODE_ANY;
        }
        CONTRACTL_END;
        if (th.IsNull())
            return false;
        if (depth > kMaxPackDepth)
            return true;
        if (IsTypeProjectionTypeHandle(th))
            return true;
        if (th.HasTypeParam())
            return TypeHandleContainsTypeProjection(th.GetTypeParam(), depth + 1);
        if (th.IsTypeDesc())
        {
            if (th.IsFnPtrType())
            {
                FnPtrTypeDesc* fnPtr = th.AsFnPtrType();
                const DWORD count = fnPtr->GetNumArgs() + 1;
                PTR_TypeHandle types = fnPtr->GetRetAndArgTypesPointer();
                for (DWORD i = 0; i < count; i++)
                {
                    if (TypeHandleContainsTypeProjection(types[i], depth + 1))
                        return true;
                }
            }
            return false;
        }
        MethodTable* mt = th.AsMethodTable();
        if (mt->HasInstantiation())
        {
            Instantiation inst = mt->GetInstantiation();
            for (DWORD i = 0; i < inst.GetNumArgs(); i++)
            {
                if (TypeHandleContainsTypeProjection(inst[i], depth + 1))
                    return true;
            }
        }
        return false;
    }

    struct MetaArena
    {
        SArray<BYTE*> buffers;
        SArray<Substitution*> substs;
        SArray<AssociatedTypeMethodArgSubst*> methodSubsts;
        SArray<PCCOR_SIGNATURE*> sigPtrArrays;
        SArray<ModuleBase**> modPtrArrays;
        SArray<const Substitution**> substPtrArrays;
        SArray<const AssociatedTypeMethodArgSubst**> methodSubstPtrArrays;

        ~MetaArena()
        {
            for (COUNT_T i = 0; i < buffers.GetCount(); i++)
                delete[] buffers[i];
            for (COUNT_T i = 0; i < substs.GetCount(); i++)
                delete substs[i];
            for (COUNT_T i = 0; i < methodSubsts.GetCount(); i++)
                delete methodSubsts[i];
            for (COUNT_T i = 0; i < sigPtrArrays.GetCount(); i++)
                delete[] sigPtrArrays[i];
            for (COUNT_T i = 0; i < modPtrArrays.GetCount(); i++)
                delete[] modPtrArrays[i];
            for (COUNT_T i = 0; i < substPtrArrays.GetCount(); i++)
                delete[] substPtrArrays[i];
            for (COUNT_T i = 0; i < methodSubstPtrArrays.GetCount(); i++)
                delete[] methodSubstPtrArrays[i];
        }

        BYTE* AllocBytes(SIZE_T size)
        {
            NewArrayHolder<BYTE> p(new BYTE[size]);
            buffers.Append(p.GetValue());
            return p.Extract();
        }

        const Substitution* AllocSubst(
            ModuleBase* pMod,
            SigPointer inst,
            const Substitution* pNext,
            const AssociatedTypeMethodArgSubst* pMethodArgSubst = nullptr)
        {
            NewHolder<Substitution> s(new Substitution(pMod, inst, pNext, pMethodArgSubst));
            substs.Append(s.GetValue());
            return s.Extract();
        }

        AssociatedTypeMethodArgSubst* AllocMethodSubst()
        {
            NewHolder<AssociatedTypeMethodArgSubst> m(new AssociatedTypeMethodArgSubst());
            methodSubsts.Append(m.GetValue());
            return m.Extract();
        }

        PCCOR_SIGNATURE* AllocSigPtrs(DWORD count)
        {
            NewArrayHolder<PCCOR_SIGNATURE> p(new PCCOR_SIGNATURE[count]);
            sigPtrArrays.Append(p.GetValue());
            return p.Extract();
        }

        ModuleBase** AllocModPtrs(DWORD count)
        {
            NewArrayHolder<ModuleBase*> p(new ModuleBase*[count]);
            modPtrArrays.Append(p.GetValue());
            return p.Extract();
        }

        const Substitution** AllocSubstPtrs(DWORD count)
        {
            NewArrayHolder<const Substitution*> p(new const Substitution*[count]);
            substPtrArrays.Append(p.GetValue());
            return p.Extract();
        }

        const AssociatedTypeMethodArgSubst** AllocMethodSubstPtrs(DWORD count)
        {
            NewArrayHolder<const AssociatedTypeMethodArgSubst*> p(new const AssociatedTypeMethodArgSubst*[count]);
            methodSubstPtrArrays.Append(p.GetValue());
            return p.Extract();
        }
    };

    struct MetaSigSlice
    {
        PCCOR_SIGNATURE pStart = nullptr;
        PCCOR_SIGNATURE pEnd = nullptr;
        ModuleBase* pModule = nullptr;
        const Substitution* pSubst = nullptr;
        const AssociatedTypeMethodArgSubst* pMethodSubst = nullptr;
    };

    struct MetaTypeRef
    {
        Module* pModule = nullptr;
        mdTypeDef typeDef = mdTypeDefNil;
        Substitution subst;
        bool hasSubst = false;
        uint32_t argCount = 0;
    };

    static bool ResolveSigToMetaType(
        ModuleBase* pModule,
        SigPointer sp,
        const Substitution* pSubst,
        const AssociatedTypeMethodArgSubst* pMethodSubst,
        MetaTypeRef* pOut,
        MetaArena& arena,
        int depth = 0)
    {
        STANDARD_VM_CONTRACT;
        if (depth > 32 || pModule == nullptr)
            return false;

        int substSteps = 0;
        while (substSteps++ < 64 && pModule != nullptr)
        {
            CorElementType peek = ELEMENT_TYPE_END;
            if (FAILED(sp.PeekElemType(&peek)))
                return false;
            if (peek == ELEMENT_TYPE_VAR && pSubst != nullptr && !pSubst->GetInst().IsNull())
            {
                IfFailThrow(sp.GetElemType(NULL));
                uint32_t index = 0;
                IfFailThrow(sp.GetData(&index));
                SigPointer inst = pSubst->GetInst();
                for (uint32_t i = 0; i < index; i++)
                    IfFailThrow(inst.SkipExactlyOne());
                pModule = pSubst->GetModule();
                pMethodSubst = pSubst->GetMethodArgSubst();
                pSubst = pSubst->GetNext();
                sp = inst;
                continue;
            }
            if (peek == ELEMENT_TYPE_MVAR && pMethodSubst != nullptr)
            {
                IfFailThrow(sp.GetElemType(NULL));
                uint32_t index = 0;
                IfFailThrow(sp.GetData(&index));
                if (index >= pMethodSubst->count)
                    return false;
                PCCOR_SIGNATURE pArgStart = pMethodSubst->pArgStarts[index];
                PCCOR_SIGNATURE pArgEnd = pMethodSubst->pArgEnds[index];
                pModule = pMethodSubst->pArgModules != nullptr ? pMethodSubst->pArgModules[index] : pMethodSubst->pModule;
                pSubst = pMethodSubst->pArgSubsts != nullptr ? pMethodSubst->pArgSubsts[index] : pMethodSubst->pSubst;
                pMethodSubst = pMethodSubst->pArgParentMethodSubsts != nullptr ? pMethodSubst->pArgParentMethodSubsts[index] : pMethodSubst->pParentMethodSubst;
                sp = SigPointer(pArgStart, (DWORD)(pArgEnd - pArgStart));
                continue;
            }
            break;
        }

        if (pModule == nullptr)
            return false;

        CorElementType et = ELEMENT_TYPE_END;
        IfFailThrow(sp.GetElemType(&et));

        if (et == ELEMENT_TYPE_CLASS || et == ELEMENT_TYPE_VALUETYPE)
        {
            mdToken tk = mdTokenNil;
            IfFailThrow(sp.GetToken(&tk));
            if (!ResolveTokenToTypeDef(pModule, tk, &pOut->pModule, &pOut->typeDef))
                return false;
            pOut->subst = Substitution();
            pOut->hasSubst = false;
            pOut->argCount = 0;
            return true;
        }

        if (et == ELEMENT_TYPE_GENERICINST)
        {
            CorElementType sub = ELEMENT_TYPE_END;
            IfFailThrow(sp.GetElemType(&sub));
            if (sub == ELEMENT_TYPE_INTERNAL)
            {
                TypeHandle th;
                IfFailThrow(sp.GetPointer((void**)&th));
                if (th.IsNull() || th.IsTypeDesc() || th.IsArray() || th.AsMethodTable() == g_pCanonMethodTableClass)
                    return false;
                pOut->pModule = th.GetModule();
                pOut->typeDef = th.GetCl();
            }
            else if (sub == ELEMENT_TYPE_CLASS || sub == ELEMENT_TYPE_VALUETYPE)
            {
                mdToken tk = mdTokenNil;
                IfFailThrow(sp.GetToken(&tk));
                if (!ResolveTokenToTypeDef(pModule, tk, &pOut->pModule, &pOut->typeDef))
                    return false;
            }
            else
            {
                return false;
            }

            uint32_t argCount = 0;
            IfFailThrow(sp.GetData(&argCount));
            pOut->subst = Substitution(pModule, sp, pSubst, pMethodSubst);
            pOut->hasSubst = (argCount > 0);
            pOut->argCount = argCount;
            return true;
        }

        if (et == ELEMENT_TYPE_INTERNAL)
        {
            TypeHandle th;
            IfFailThrow(sp.GetPointer((void**)&th));
            if (th.IsNull() || th.IsTypeDesc() || th.IsArray() || th.AsMethodTable() == g_pCanonMethodTableClass)
                return false;
            MethodTable* mt = th.AsMethodTable();
            pOut->pModule = mt->GetModule();
            pOut->typeDef = mt->GetCl();
            if (mt->HasInstantiation())
            {
                Instantiation inst = mt->GetInstantiation();
                SigBuilder localBuilder;
                for (DWORD i = 0; i < inst.GetNumArgs(); i++)
                {
                    localBuilder.AppendElementType(ELEMENT_TYPE_INTERNAL);
                    localBuilder.AppendPointer(inst[i].AsPtr());
                }
                DWORD cb = 0;
                const void* pSrc = localBuilder.GetSignature(&cb);
                BYTE* pCopy = arena.AllocBytes(cb);
                memcpy(pCopy, pSrc, cb);
                pOut->subst = Substitution(mt->GetModule(), SigPointer(pCopy, cb), nullptr, nullptr);
                pOut->hasSubst = true;
                pOut->argCount = inst.GetNumArgs();
            }
            else
            {
                pOut->subst = Substitution();
                pOut->hasSubst = false;
                pOut->argCount = 0;
            }
            return true;
        }

        return false;
    }

    static bool ResolveTokenOrSpecToMetaType(
        Module* pModule,
        mdToken tk,
        const Substitution* pSubst,
        const AssociatedTypeMethodArgSubst* pMethodSubst,
        MetaTypeRef* pOut,
        MetaArena& arena)
    {
        STANDARD_VM_CONTRACT;
        if (IsNilToken(tk) || pModule == nullptr)
            return false;

        if (TypeFromToken(tk) == mdtTypeSpec)
        {
            PCCOR_SIGNATURE pSig = nullptr;
            ULONG cbSig = 0;
            if (FAILED(pModule->GetMDImport()->GetTypeSpecFromToken(tk, &pSig, &cbSig)) || pSig == nullptr || cbSig == 0)
                return false;
            return ResolveSigToMetaType(pModule, SigPointer(pSig, cbSig), pSubst, pMethodSubst, pOut, arena);
        }

        if (!ResolveTokenToTypeDef(pModule, tk, &pOut->pModule, &pOut->typeDef))
            return false;
        pOut->subst = Substitution();
        pOut->hasSubst = false;
        pOut->argCount = 0;
        return true;
    }

    static bool IsMetaSigByRefLike(const MetaSigSlice& slice, bool* pIsKnown);
    static bool GetBindingReturnSignatureFromModule(
        Module* ownerModule,
        mdMethodDef bindingMethodDef,
        PCCOR_SIGNATURE* ppRetStart,
        PCCOR_SIGNATURE* ppRetEnd);
    static bool TryEvaluateGatMetaProjection(
        ModuleBase* pProjModule,
        SigPointer recvSp,
        const MetaTypeRef& descMeta,
        const Substitution* pProjSubst,
        const AssociatedTypeMethodArgSubst* pProjMethodSubst,
        MetaSig::CompareState* state,
        MetaArena& arena,
        MetaSigSlice* pOutSlice);
    static bool TryFlattenMetaPack(
        ModuleBase* pModule,
        SigPointer sp,
        const Substitution* pSubst,
        const AssociatedTypeMethodArgSubst* pMethodSubst,
        MetaSig::CompareState* state,
        MetaArena& arena,
        SArray<MetaSigSlice>& outElems,
        bool outputPackOnly,
        CoreLibPackKind* pUniformOutputKind,
        DWORD depth = 0,
        bool isRestTail = false);

    static bool TryFlattenPackMapArgs(
        ModuleBase* pProjModule,
        SigPointer recvSp,
        const Substitution* pProjSubst,
        const AssociatedTypeMethodArgSubst* pProjMethodSubst,
        DWORD packMapArity,
        MetaSig::CompareState* state,
        MetaArena& arena,
        SArray<MetaSigSlice>* packs)
    {
        STANDARD_VM_CONTRACT;

        if (packMapArity == 1)
        {
            return TryFlattenMetaPack(
                pProjModule, recvSp, pProjSubst, pProjMethodSubst,
                state, arena, packs[0], false, nullptr);
        }

        SArray<MetaSigSlice> outerPacks;
        if (!TryFlattenMetaPack(
                pProjModule, recvSp, pProjSubst, pProjMethodSubst,
                state, arena, outerPacks, false, nullptr))
        {
            return false;
        }
        if (outerPacks.GetCount() != packMapArity)
            return false;
        for (COUNT_T k = 0; k < packMapArity; k++)
        {
            SigPointer innerSp(outerPacks[k].pStart, (DWORD)(outerPacks[k].pEnd - outerPacks[k].pStart));
            if (!TryFlattenMetaPack(
                    outerPacks[k].pModule, innerSp, outerPacks[k].pSubst, outerPacks[k].pMethodSubst,
                    state, arena, packs[k], false, nullptr))
            {
                return false;
            }
        }
        COUNT_T expectedLen = packs[0].GetCount();
        for (DWORD k = 1; k < packMapArity; k++)
        {
            if (packs[k].GetCount() != expectedLen)
                return false;
        }
        return true;
    }

    static bool TryFlattenMetaPack(
        ModuleBase* pModule,
        SigPointer sp,
        const Substitution* pSubst,
        const AssociatedTypeMethodArgSubst* pMethodSubst,
        MetaSig::CompareState* state,
        MetaArena& arena,
        SArray<MetaSigSlice>& outElems,
        bool outputPackOnly,
        CoreLibPackKind* pUniformOutputKind,
        DWORD depth,
        bool isRestTail)
    {
        STANDARD_VM_CONTRACT;

        if (depth > kMaxPackDepth)
            return false;

        MetaTypeRef ref;
        if (!ResolveSigToMetaType(pModule, sp, pSubst, pMethodSubst, &ref, arena))
            return false;

        // Support nested PackMap (`..Outer<..Inner<Ts>>`) and GAT-returning-pack (`..Map<T.Pack>`)
        // purely in metadata without loading MethodTables.
        if (IsCoreLibTypeProjectionDef(ref.pModule, ref.typeDef) && ref.argCount == 2)
        {
            CompareProjectionDepthGuard depthGuard;
            if (depthGuard.overflowed)
                return false;

            SigPointer argSp = ref.subst.GetInst();
            ModuleBase* pArgMod = ref.subst.GetModule();
            const Substitution* pArgSubst = ref.subst.GetNext();
            const AssociatedTypeMethodArgSubst* pArgMethodSubst = ref.subst.GetMethodArgSubst();

            SigPointer innerRecvSp = argSp;
            if (FAILED(argSp.SkipExactlyOne()))
                return false;
            SigPointer innerDescSp = argSp;

            MetaTypeRef innerDescMeta;
            if (!ResolveSigToMetaType(pArgMod, innerDescSp, pArgSubst, pArgMethodSubst, &innerDescMeta, arena))
                return false;

            mdMethodDef mdInnerPackMap = mdMethodDefNil;
            DWORD innerPackMapArity = 0;
            if (FindPackMapMethodOnDescriptor(innerDescMeta.pModule, innerDescMeta.typeDef, &mdInnerPackMap, &innerPackMapArity))
            {
                NewArrayHolder<SArray<MetaSigSlice>> innerPacks(new SArray<MetaSigSlice>[innerPackMapArity]);
                if (!TryFlattenPackMapArgs(
                        pArgMod, innerRecvSp, pArgSubst, pArgMethodSubst,
                        innerPackMapArity, state, arena, innerPacks.GetValue()))
                {
                    return false;
                }

                COUNT_T innerElemCount = innerPacks[0].GetCount();
                if (innerElemCount == 0)
                {
                    if (outputPackOnly)
                    {
                        if (isRestTail)
                            return false;
                        *pUniformOutputKind = CoreLibPackKind::Empty;
                    }
                    return true;
                }

                const Substitution* pInnerDescSubst = innerDescMeta.hasSubst
                    ? arena.AllocSubst(
                        innerDescMeta.subst.GetModule(),
                        innerDescMeta.subst.GetInst(),
                        innerDescMeta.subst.GetNext(),
                        innerDescMeta.subst.GetMethodArgSubst())
                    : nullptr;

                PCCOR_SIGNATURE pInnerRetStart = nullptr;
                PCCOR_SIGNATURE pInnerRetEnd = nullptr;
                GetBindingReturnSignatureFromModule(innerDescMeta.pModule, mdInnerPackMap, &pInnerRetStart, &pInnerRetEnd);

                COUNT_T startOutIdx = outElems.GetCount();
                for (COUNT_T i = 0; i < innerElemCount; i++)
                {
                    PCCOR_SIGNATURE* argStarts = arena.AllocSigPtrs(innerPackMapArity);
                    PCCOR_SIGNATURE* argEnds = arena.AllocSigPtrs(innerPackMapArity);
                    ModuleBase** argMods = arena.AllocModPtrs(innerPackMapArity);
                    const Substitution** argSubsts = arena.AllocSubstPtrs(innerPackMapArity);
                    const AssociatedTypeMethodArgSubst** argMethodSubsts = arena.AllocMethodSubstPtrs(innerPackMapArity);

                    for (DWORD k = 0; k < innerPackMapArity; k++)
                    {
                        argStarts[k] = innerPacks[k][i].pStart;
                        argEnds[k] = innerPacks[k][i].pEnd;
                        argMods[k] = innerPacks[k][i].pModule;
                        argSubsts[k] = innerPacks[k][i].pSubst;
                        argMethodSubsts[k] = innerPacks[k][i].pMethodSubst;
                    }

                    AssociatedTypeMethodArgSubst* pElemMethodSubst = arena.AllocMethodSubst();
                    pElemMethodSubst->pModule = pArgMod;
                    pElemMethodSubst->pSubst = pArgSubst;
                    pElemMethodSubst->pParentMethodSubst = pArgMethodSubst;
                    pElemMethodSubst->count = innerPackMapArity;
                    pElemMethodSubst->pArgStarts = argStarts;
                    pElemMethodSubst->pArgEnds = argEnds;
                    pElemMethodSubst->pArgModules = argMods;
                    pElemMethodSubst->pArgSubsts = argSubsts;
                    pElemMethodSubst->pArgParentMethodSubsts = argMethodSubsts;

                    outElems.Append({ pInnerRetStart, pInnerRetEnd, innerDescMeta.pModule, pInnerDescSubst, pElemMethodSubst });
                }

                if (outputPackOnly)
                {
                    bool anyRefLike = false;
                    bool allKnown = true;
                    for (COUNT_T i = startOutIdx; i < outElems.GetCount(); i++)
                    {
                        bool elemKnown = false;
                        if (IsMetaSigByRefLike(outElems[i], &elemKnown))
                            anyRefLike = true;
                        if (!elemKnown)
                            allKnown = false;
                    }
                    if (!anyRefLike && !allKnown)
                        return false;
                    CoreLibPackKind effectiveKind = anyRefLike ? CoreLibPackKind::RefTypePack : CoreLibPackKind::TypePack;
                    if (!isRestTail)
                        *pUniformOutputKind = effectiveKind;
                    else if (*pUniformOutputKind != effectiveKind)
                        return false;
                }

                return true;
            }

            MetaSigSlice gatSlice;
            if (!TryEvaluateGatMetaProjection(pArgMod, innerRecvSp, innerDescMeta, pArgSubst, pArgMethodSubst, state, arena, &gatSlice))
                return false;

            return TryFlattenMetaPack(
                gatSlice.pModule,
                SigPointer(gatSlice.pStart, (DWORD)(gatSlice.pEnd - gatSlice.pStart)),
                gatSlice.pSubst,
                gatSlice.pMethodSubst,
                state,
                arena,
                outElems,
                outputPackOnly,
                pUniformOutputKind,
                depth + 1,
                isRestTail);
        }

        CoreLibPackKind kind = CoreLibPackKind::None;
        DWORD arity = 0;
        if (!TryParsePackTypeDef(ref.pModule, ref.typeDef, &kind, &arity))
            return false;

        if (ref.argCount != arity)
            return false;

        if (outputPackOnly)
        {
            if (kind == CoreLibPackKind::Empty)
            {
                if (isRestTail)
                    return false;
                *pUniformOutputKind = CoreLibPackKind::Empty;
                return true;
            }
            if (kind != CoreLibPackKind::TypePack && kind != CoreLibPackKind::RefTypePack)
                return false;
            if (!isRestTail)
                *pUniformOutputKind = kind;
            else if (*pUniformOutputKind != kind)
                return false;
        }

        if (kind == CoreLibPackKind::Empty)
            return true;

        SigPointer argSp = ref.subst.GetInst();
        ModuleBase* pArgMod = ref.subst.GetModule();
        const Substitution* pArgSubst = ref.subst.GetNext();
        const AssociatedTypeMethodArgSubst* pArgMethodSubst = ref.subst.GetMethodArgSubst();

        DWORD elemCount = (arity == 8) ? 7 : arity;
        for (DWORD i = 0; i < elemCount; i++)
        {
            PCCOR_SIGNATURE pStart = argSp.GetPtr();
            IfFailThrow(argSp.SkipExactlyOne());
            PCCOR_SIGNATURE pEnd = argSp.GetPtr();
            outElems.Append({ pStart, pEnd, pArgMod, pArgSubst, pArgMethodSubst });
        }

        if (arity == 8)
        {
            return TryFlattenMetaPack(
                pArgMod, argSp, pArgSubst, pArgMethodSubst,
                state, arena, outElems, outputPackOnly, pUniformOutputKind, depth + 1, true);
        }

        return true;
    }

    static bool IsMetaSigByRefLike(const MetaSigSlice& slice, bool* pIsKnown)
    {
        STANDARD_VM_CONTRACT;
        *pIsKnown = true;

        ModuleBase* pMod = slice.pModule;
        const Substitution* pSubst = slice.pSubst;
        const AssociatedTypeMethodArgSubst* pMethodSubst = slice.pMethodSubst;
        SigPointer sp(slice.pStart, (DWORD)(slice.pEnd - slice.pStart));

        int steps = 0;
        while (steps++ < 64 && pMod != nullptr)
        {
            CorElementType peek = ELEMENT_TYPE_END;
            if (FAILED(sp.PeekElemType(&peek)))
            {
                *pIsKnown = false;
                return false;
            }
            if (peek == ELEMENT_TYPE_VAR && pSubst != nullptr && !pSubst->GetInst().IsNull())
            {
                IfFailThrow(sp.GetElemType(NULL));
                uint32_t index = 0;
                IfFailThrow(sp.GetData(&index));
                SigPointer inst = pSubst->GetInst();
                for (uint32_t i = 0; i < index; i++)
                    IfFailThrow(inst.SkipExactlyOne());
                pMod = pSubst->GetModule();
                pMethodSubst = pSubst->GetMethodArgSubst();
                pSubst = pSubst->GetNext();
                sp = inst;
                continue;
            }
            if (peek == ELEMENT_TYPE_MVAR && pMethodSubst != nullptr)
            {
                IfFailThrow(sp.GetElemType(NULL));
                uint32_t index = 0;
                IfFailThrow(sp.GetData(&index));
                if (index >= pMethodSubst->count)
                {
                    *pIsKnown = false;
                    return false;
                }
                PCCOR_SIGNATURE pStart = pMethodSubst->pArgStarts[index];
                PCCOR_SIGNATURE pEnd = pMethodSubst->pArgEnds[index];
                pMod = pMethodSubst->pArgModules != nullptr ? pMethodSubst->pArgModules[index] : pMethodSubst->pModule;
                pSubst = pMethodSubst->pArgSubsts != nullptr ? pMethodSubst->pArgSubsts[index] : pMethodSubst->pSubst;
                pMethodSubst = pMethodSubst->pArgParentMethodSubsts != nullptr ? pMethodSubst->pArgParentMethodSubsts[index] : pMethodSubst->pParentMethodSubst;
                sp = SigPointer(pStart, (DWORD)(pEnd - pStart));
                continue;
            }
            break;
        }

        if (pMod == nullptr)
        {
            *pIsKnown = false;
            return false;
        }

        SigPointer startSp = sp;
        CorElementType et = ELEMENT_TYPE_END;
        if (FAILED(sp.GetElemType(&et)))
        {
            *pIsKnown = false;
            return false;
        }

        if (et == ELEMENT_TYPE_TYPEDBYREF)
            return true;

        if (et == ELEMENT_TYPE_VAR || et == ELEMENT_TYPE_MVAR)
        {
            *pIsKnown = false;
            return false;
        }

        if (et == ELEMENT_TYPE_INTERNAL)
        {
            TypeHandle th;
            if (FAILED(sp.GetPointer((void**)&th)) || th.IsNull() || th.IsGenericVariable() || IsTypeProjectionTypeHandle(th))
            {
                *pIsKnown = false;
                return false;
            }
            return th.IsByRefLike() != FALSE;
        }

        if (et == ELEMENT_TYPE_VALUETYPE)
        {
            mdToken tk = mdTokenNil;
            if (FAILED(sp.GetToken(&tk)))
            {
                *pIsKnown = false;
                return false;
            }
            Module* targetMod = nullptr;
            mdTypeDef targetTd = mdTypeDefNil;
            if (!ResolveTokenToTypeDef(pMod, tk, &targetMod, &targetTd))
            {
                *pIsKnown = false;
                return false;
            }
            return targetMod->GetMDImport()->GetCustomAttributeByName(targetTd, kIsByRefLikeAttrFullName, NULL, NULL) == S_OK;
        }

        if (et == ELEMENT_TYPE_GENERICINST)
        {
            if (AssociatedType::IsTypeProjectionSig(pMod, startSp))
            {
                *pIsKnown = false;
                return false;
            }
            CorElementType sub = ELEMENT_TYPE_END;
            if (FAILED(sp.GetElemType(&sub)))
            {
                *pIsKnown = false;
                return false;
            }
            if (sub == ELEMENT_TYPE_INTERNAL)
            {
                TypeHandle th;
                if (FAILED(sp.GetPointer((void**)&th)) || th.IsNull())
                {
                    *pIsKnown = false;
                    return false;
                }
                return th.IsByRefLike() != FALSE;
            }
            if (sub == ELEMENT_TYPE_VALUETYPE)
            {
                mdToken tk = mdTokenNil;
                if (FAILED(sp.GetToken(&tk)))
                {
                    *pIsKnown = false;
                    return false;
                }
                Module* targetMod = nullptr;
                mdTypeDef targetTd = mdTypeDefNil;
                if (!ResolveTokenToTypeDef(pMod, tk, &targetMod, &targetTd))
                {
                    *pIsKnown = false;
                    return false;
                }
                return targetMod->GetMDImport()->GetCustomAttributeByName(targetTd, kIsByRefLikeAttrFullName, NULL, NULL) == S_OK;
            }
            return false;
        }

        return false;
    }

    struct PackMapMetaEval
    {
        Module* descModule = nullptr;
        const Substitution* pDescSubst = nullptr;
        mdMethodDef mdProject = mdMethodDefNil;
        DWORD methodArity = 0;
        COUNT_T elemCount = 0;
        PCCOR_SIGNATURE pAfterSig = nullptr;
        NewArrayHolder<SArray<MetaSigSlice>> packs;
    };

    static bool TryParsePackMapMetaProjection(
        ModuleBase* pProjModuleBase,
        PCCOR_SIGNATURE pProjSig,
        PCCOR_SIGNATURE pProjEnd,
        const Substitution* pProjSubst,
        const AssociatedTypeMethodArgSubst* pProjMethodSubst,
        MetaSig::CompareState* state,
        MetaArena& arena,
        PackMapMetaEval* pOut)
    {
        STANDARD_VM_CONTRACT;

        if (pProjModuleBase == nullptr || !pProjModuleBase->IsFullModule())
            return false;

        Module* pProjModule = static_cast<Module*>(pProjModuleBase);
        SigPointer sp(pProjSig, (DWORD)(pProjEnd - pProjSig));

        CorElementType et = ELEMENT_TYPE_END;
        if (FAILED(sp.GetElemType(&et)) || et != ELEMENT_TYPE_GENERICINST)
            return false;

        CorElementType sub = ELEMENT_TYPE_END;
        if (FAILED(sp.GetElemType(&sub)))
            return false;
        if (sub == ELEMENT_TYPE_INTERNAL)
        {
            if (FAILED(sp.GetPointer(NULL)))
                return false;
        }
        else if (FAILED(sp.GetToken(NULL)))
        {
            return false;
        }

        uint32_t projArgCount = 0;
        if (FAILED(sp.GetData(&projArgCount)) || projArgCount != 2)
            return false;

        SigPointer recvSp = sp;
        if (FAILED(sp.SkipExactlyOne()))
            return false;
        SigPointer descSp = sp;
        if (FAILED(sp.SkipExactlyOne()))
            return false;

        MetaTypeRef descMeta;
        if (!ResolveSigToMetaType(pProjModule, descSp, pProjSubst, pProjMethodSubst, &descMeta, arena))
            return false;

        mdMethodDef mdProject = mdMethodDefNil;
        DWORD methodArity = 0;
        if (!FindPackMapMethodOnDescriptor(descMeta.pModule, descMeta.typeDef, &mdProject, &methodArity))
            return false;

        NewArrayHolder<SArray<MetaSigSlice>> packs(new SArray<MetaSigSlice>[methodArity]);
        if (!TryFlattenPackMapArgs(pProjModule, recvSp, pProjSubst, pProjMethodSubst, methodArity, state, arena, packs.GetValue()))
            return false;

        pOut->descModule = descMeta.pModule;
        pOut->pDescSubst = descMeta.hasSubst
            ? arena.AllocSubst(
                descMeta.subst.GetModule(),
                descMeta.subst.GetInst(),
                descMeta.subst.GetNext(),
                descMeta.subst.GetMethodArgSubst())
            : nullptr;
        pOut->mdProject = mdProject;
        pOut->methodArity = methodArity;
        pOut->elemCount = packs[0].GetCount();
        pOut->pAfterSig = sp.GetPtr();
        pOut->packs = packs.Extract();
        return true;
    }

    static bool FindBindingOnTypeDefMeta(
        Module* candidateModule,
        mdTypeDef candidateTypeDef,
        const Substitution* candidateSubst,
        Module* descModule,
        mdTypeDef descDef,
        DWORD ifaceArity,
        DWORD nonSelfIfaceArity,
        PCCOR_SIGNATURE* nonSelfArgStarts,
        PCCOR_SIGNATURE* nonSelfArgEnds,
        ModuleBase* pProjModule,
        const Substitution* pProjSubst,
        const AssociatedTypeMethodArgSubst* pProjMethodSubst,
        DWORD gatArity,
        MetaSig::CompareState* state,
        mdMethodDef* pMethodDef)
    {
        STANDARD_VM_CONTRACT;

        if (candidateModule == nullptr || !AssociatedType::HasAssociatedTypeBindingAttr(candidateModule))
            return false;

        IMDInternalImport* pImport = candidateModule->GetMDImport();
        HENUMInternalHolder hEnum(pImport);
        hEnum.EnumInit(mdtMethodDef, candidateTypeDef);

        mdMethodDef md;
        while (pImport->EnumNext(&hEnum, &md))
        {
            DWORD dwAttrs = 0;
            if (FAILED(pImport->GetMethodDefProps(md, &dwAttrs)) || !IsMdStatic(dwAttrs))
                continue;

            if (pImport->GetCustomAttributeByName(md, kAssociatedTypeBindingAttrFullName, NULL, NULL) != S_OK)
                continue;

            PCCOR_SIGNATURE pSig = nullptr;
            ULONG cbSig = 0;
            if (FAILED(pImport->GetSigOfMethodDef(md, &cbSig, &pSig)) || pSig == nullptr || cbSig == 0)
                continue;

            SigPointer sp(pSig, cbSig);
            uint32_t callConv = 0;
            if (FAILED(sp.GetCallingConvInfo(&callConv)))
                continue;

            uint32_t methodArity = 0;
            if ((callConv & IMAGE_CEE_CS_CALLCONV_GENERIC) != 0)
            {
                if (FAILED(sp.GetData(&methodArity)))
                    continue;
            }
            if (methodArity != gatArity)
                continue;

            uint32_t paramCount = 0;
            if (FAILED(sp.GetData(&paramCount)) || paramCount != 1)
                continue;

            if (FAILED(sp.SkipExactlyOne()))
                continue;

            CorElementType elemType = ELEMENT_TYPE_END;
            if (FAILED(sp.GetElemType(&elemType)) || elemType != ELEMENT_TYPE_GENERICINST)
                continue;

            CorElementType subType = ELEMENT_TYPE_END;
            if (FAILED(sp.GetElemType(&subType)) || (subType != ELEMENT_TYPE_CLASS && subType != ELEMENT_TYPE_VALUETYPE))
                continue;

            mdToken tkParamDesc = mdTokenNil;
            if (FAILED(sp.GetToken(&tkParamDesc)))
                continue;

            Module* paramDescModule = nullptr;
            mdTypeDef paramDescDef = mdTypeDefNil;
            if (!ResolveTokenToTypeDef(candidateModule, tkParamDesc, &paramDescModule, &paramDescDef))
                continue;

            if (paramDescModule != descModule || paramDescDef != descDef)
                continue;

            uint32_t paramArgCount = 0;
            if (FAILED(sp.GetData(&paramArgCount)) || paramArgCount != ifaceArity + gatArity)
                continue;

            bool ifaceArgsMatch = true;
            for (DWORD i = 0; i < nonSelfIfaceArity; i++)
            {
                PCCOR_SIGNATURE pArgStart = sp.GetPtr();
                IfFailThrow(sp.SkipExactlyOne());
                PCCOR_SIGNATURE pArgEnd = sp.GetPtr();
                PCCOR_SIGNATURE pExpectedStart = nonSelfArgStarts[i];
                PCCOR_SIGNATURE pExpectedEnd = nonSelfArgEnds[i];
                MetaSig::CompareState cmpState = *state;
                cmpState.MethodArgSubst1 = nullptr;
                cmpState.MethodArgSubst2 = pProjMethodSubst;
                if (!MetaSig::CompareElementType(
                        pArgStart,
                        pExpectedStart,
                        pArgEnd,
                        pExpectedEnd,
                        candidateModule,
                        pProjModule,
                        candidateSubst,
                        pProjSubst,
                        &cmpState))
                {
                    ifaceArgsMatch = false;
                    break;
                }
            }

            if (ifaceArgsMatch)
            {
                *pMethodDef = md;
                return true;
            }
        }

        return false;
    }

    static bool GetBindingReturnSignatureFromModule(
        Module* ownerModule,
        mdMethodDef bindingMethodDef,
        PCCOR_SIGNATURE* ppRetStart,
        PCCOR_SIGNATURE* ppRetEnd)
    {
        CONTRACTL
        {
            THROWS;
            GC_NOTRIGGER;
            MODE_ANY;
        }
        CONTRACTL_END;

        PCCOR_SIGNATURE pSig = nullptr;
        ULONG cbSig = 0;
        IfFailThrow(ownerModule->GetMDImport()->GetSigOfMethodDef(bindingMethodDef, &cbSig, &pSig));
        SigPointer sp(pSig, cbSig);

        uint32_t callConv = 0;
        IfFailThrow(sp.GetCallingConvInfo(&callConv));
        if ((callConv & IMAGE_CEE_CS_CALLCONV_GENERIC) != 0)
        {
            uint32_t arity = 0;
            IfFailThrow(sp.GetData(&arity));
        }
        uint32_t paramCount = 0;
        IfFailThrow(sp.GetData(&paramCount));

        *ppRetStart = sp.GetPtr();
        IfFailThrow(sp.SkipExactlyOne());
        *ppRetEnd = sp.GetPtr();
        return true;
    }

    static bool TryEvaluateGatMetaProjection(
        ModuleBase* pProjModule,
        SigPointer recvSp,
        const MetaTypeRef& descMeta,
        const Substitution* pProjSubst,
        const AssociatedTypeMethodArgSubst* pProjMethodSubst,
        MetaSig::CompareState* state,
        MetaArena& arena,
        MetaSigSlice* pOutSlice)
    {
        STANDARD_VM_CONTRACT;

        CompareProjectionDepthGuard depthGuard;
        if (depthGuard.overflowed)
            return false;

        if (!descMeta.hasSubst)
            return false;

        Module* descModule = descMeta.pModule;
        mdTypeDef descDef = descMeta.typeDef;
        mdTypeDef ifaceDef = mdTypeDefNil;
        if (FAILED(descModule->GetMDImport()->GetNestedClassProps(descDef, &ifaceDef)))
            return false;

        DWORD ifaceArity = CountGenericParams(descModule->GetMDImport(), ifaceDef);
        uint32_t descArgCount = descMeta.argCount;
        if (ifaceArity == 0 || descArgCount < ifaceArity)
            return false;

        MetaTypeRef recvMeta;
        if (!ResolveSigToMetaType(pProjModule, recvSp, pProjSubst, pProjMethodSubst, &recvMeta, arena))
            return false;

        // Support chained GAT receivers (e.g., S.Inner.Leaf or ..Wrapper<Ts>.Inner.Row) purely in metadata.
        int recvChainSteps = 0;
        while (IsCoreLibTypeProjectionDef(recvMeta.pModule, recvMeta.typeDef) && recvMeta.argCount == 2 && recvChainSteps++ < 16)
        {
            SigPointer innerArgSp = recvMeta.subst.GetInst();
            ModuleBase* pInnerMod = recvMeta.subst.GetModule();
            const Substitution* pInnerSubst = recvMeta.subst.GetNext();
            const AssociatedTypeMethodArgSubst* pInnerMethodSubst = recvMeta.subst.GetMethodArgSubst();

            SigPointer innerRecvSp = innerArgSp;
            if (FAILED(innerArgSp.SkipExactlyOne()))
                return false;
            SigPointer innerDescSp = innerArgSp;

            MetaTypeRef innerDescMeta;
            if (!ResolveSigToMetaType(pInnerMod, innerDescSp, pInnerSubst, pInnerMethodSubst, &innerDescMeta, arena))
                return false;

            MetaSigSlice innerSlice;
            if (!TryEvaluateGatMetaProjection(pInnerMod, innerRecvSp, innerDescMeta, pInnerSubst, pInnerMethodSubst, state, arena, &innerSlice))
                return false;

            if (!ResolveSigToMetaType(
                    innerSlice.pModule,
                    SigPointer(innerSlice.pStart, (DWORD)(innerSlice.pEnd - innerSlice.pStart)),
                    innerSlice.pSubst,
                    innerSlice.pMethodSubst,
                    &recvMeta,
                    arena))
            {
                return false;
            }
        }
        if (IsCoreLibTypeProjectionDef(recvMeta.pModule, recvMeta.typeDef))
            return false;

        SigPointer descArgSp = descMeta.subst.GetInst();
        ModuleBase* pDescArgModule = descMeta.subst.GetModule();
        const Substitution* pDescArgSubst = descMeta.subst.GetNext();
        const AssociatedTypeMethodArgSubst* pDescArgMethodSubst = descMeta.subst.GetMethodArgSubst();

        DWORD nonSelfIfaceArity = ifaceArity - 1;
        DWORD gatArity = descArgCount - ifaceArity;

        CQuickBytes nonSelfStartStorage, nonSelfEndStorage;
        PCCOR_SIGNATURE* nonSelfArgStarts = nullptr;
        PCCOR_SIGNATURE* nonSelfArgEnds = nullptr;
        if (nonSelfIfaceArity > 0)
        {
            nonSelfArgStarts = (PCCOR_SIGNATURE*)nonSelfStartStorage.AllocThrows(nonSelfIfaceArity * sizeof(PCCOR_SIGNATURE));
            nonSelfArgEnds = (PCCOR_SIGNATURE*)nonSelfEndStorage.AllocThrows(nonSelfIfaceArity * sizeof(PCCOR_SIGNATURE));
            for (DWORD i = 0; i < nonSelfIfaceArity; i++)
            {
                nonSelfArgStarts[i] = descArgSp.GetPtr();
                IfFailThrow(descArgSp.SkipExactlyOne());
                nonSelfArgEnds[i] = descArgSp.GetPtr();
            }
        }

        // Skip self arg (position ifaceArity - 1).
        IfFailThrow(descArgSp.SkipExactlyOne());

        // Capture raw GAT argument signatures (may contain open ELEMENT_TYPE_MVAR!).
        PCCOR_SIGNATURE* gatStarts = nullptr;
        PCCOR_SIGNATURE* gatEnds = nullptr;
        if (gatArity > 0)
        {
            gatStarts = arena.AllocSigPtrs(gatArity);
            gatEnds = arena.AllocSigPtrs(gatArity);
            for (DWORD i = 0; i < gatArity; i++)
            {
                gatStarts[i] = descArgSp.GetPtr();
                IfFailThrow(descArgSp.SkipExactlyOne());
                gatEnds[i] = descArgSp.GetPtr();
            }
        }

        struct ChainNode
        {
            Module* pModule;
            mdTypeDef typeDef;
            const Substitution* pSubst;
            uint32_t argCount;
        };
        NewArrayHolder<ChainNode> chainNodes = new ChainNode[64];
        DWORD chainCount = 0;

        auto pushNode = [&](const MetaTypeRef& ref) -> const Substitution*
        {
            if (chainCount >= 64)
                return nullptr;
            const Substitution* pRes = ref.hasSubst
                ? arena.AllocSubst(
                    ref.subst.GetModule(),
                    ref.subst.GetInst(),
                    ref.subst.GetNext(),
                    ref.subst.GetMethodArgSubst())
                : nullptr;
            chainNodes[chainCount].pModule = ref.pModule;
            chainNodes[chainCount].typeDef = ref.typeDef;
            chainNodes[chainCount].pSubst = pRes;
            chainNodes[chainCount].argCount = ref.argCount;
            chainCount++;
            return pRes;
        };

        auto metaTypesEqual = [&](
            Module* modA, mdTypeDef tdA, const Substitution* substA, uint32_t arityA,
            Module* modB, mdTypeDef tdB, const Substitution* substB, uint32_t arityB) -> bool
        {
            if (modA != modB || tdA != tdB || arityA != arityB)
                return false;
            if (arityA == 0)
                return true;
            if (substA == nullptr || substB == nullptr)
                return substA == substB;

            SigPointer spA = substA->GetInst();
            SigPointer spB = substB->GetInst();
            MetaSig::CompareState cmpState = *state;
            cmpState.MethodArgSubst1 = substA->GetMethodArgSubst();
            cmpState.MethodArgSubst2 = substB->GetMethodArgSubst();

            for (uint32_t i = 0; i < arityA; i++)
            {
                PCCOR_SIGNATURE pStartA = spA.GetPtr();
                if (FAILED(spA.SkipExactlyOne()))
                    return false;
                PCCOR_SIGNATURE pEndA = spA.GetPtr();

                PCCOR_SIGNATURE pStartB = spB.GetPtr();
                if (FAILED(spB.SkipExactlyOne()))
                    return false;
                PCCOR_SIGNATURE pEndB = spB.GetPtr();

                if (!MetaSig::CompareElementType(
                        pStartA, pStartB, pEndA, pEndB,
                        substA->GetModule(), substB->GetModule(),
                        substA->GetNext(), substB->GetNext(),
                        &cmpState))
                {
                    return false;
                }
            }
            return true;
        };

        Module* ownerModule = nullptr;
        mdMethodDef bindingMethodDef = mdMethodDefNil;
        const Substitution* pOwnerSubst = nullptr;

        DWORD recvFlags = 0;
        IfFailThrow(recvMeta.pModule->GetMDImport()->GetTypeDefProps(recvMeta.typeDef, &recvFlags, NULL));
        const Substitution* pRecvSubst = pushNode(recvMeta);

        if (!IsTdInterface(recvFlags))
        {
            Module* curMod = recvMeta.pModule;
            mdTypeDef curTd = recvMeta.typeDef;
            const Substitution* curSubst = pRecvSubst;
            for (int depth = 0; depth < 32 && curMod != nullptr && !IsObjectOrValueType(curMod, curTd); depth++)
            {
                mdMethodDef md = mdMethodDefNil;
                if (FindBindingOnTypeDefMeta(
                        curMod, curTd, curSubst,
                        descModule, descDef, ifaceArity, nonSelfIfaceArity, nonSelfArgStarts, nonSelfArgEnds,
                        pDescArgModule, pDescArgSubst, pDescArgMethodSubst, gatArity, state, &md))
                {
                    ownerModule = curMod;
                    bindingMethodDef = md;
                    pOwnerSubst = curSubst;
                    break;
                }

                mdToken tkExtends = mdTokenNil;
                if (FAILED(curMod->GetMDImport()->GetTypeDefProps(curTd, NULL, &tkExtends)) || IsNilToken(tkExtends))
                    break;
                MetaTypeRef baseMeta;
                if (!ResolveTokenOrSpecToMetaType(curMod, tkExtends, curSubst, nullptr, &baseMeta, arena))
                    break;
                curMod = baseMeta.pModule;
                curTd = baseMeta.typeDef;
                curSubst = pushNode(baseMeta);
            }
        }

        // Phase 2: Deduplicated BFS over implemented interfaces, picking unique most-derived
        // interface override (matching runtime FindBindingMethod dominance semantics).
        if (ownerModule == nullptr)
        {
            DWORD bfsStart = 0;
            DWORD initialEnd = chainCount;
            if (IsTdInterface(recvFlags))
            {
                mdMethodDef md = mdMethodDefNil;
                if (FindBindingOnTypeDefMeta(
                        recvMeta.pModule, recvMeta.typeDef, pRecvSubst,
                        descModule, descDef, ifaceArity, nonSelfIfaceArity, nonSelfArgStarts, nonSelfArgEnds,
                        pDescArgModule, pDescArgSubst, pDescArgMethodSubst, gatArity, state, &md))
                {
                    ownerModule = recvMeta.pModule;
                    bindingMethodDef = md;
                    pOwnerSubst = pRecvSubst;
                }
            }

            if (ownerModule == nullptr)
            {
                struct IfaceCandidate
                {
                    DWORD nodeIdx;
                    mdMethodDef methodDef;
                };
                uint64_t edges[64] = {};
                IfaceCandidate candidates[64];
                DWORD candidateCount = 0;
                DWORD dedupStart = IsTdInterface(recvFlags) ? 0 : initialEnd;

                for (DWORD idx = bfsStart; idx < chainCount; idx++)
                {
                    Module* curMod = chainNodes[idx].pModule;
                    mdTypeDef curTd = chainNodes[idx].typeDef;
                    const Substitution* curSubst = chainNodes[idx].pSubst;

                    if (idx >= initialEnd)
                    {
                        mdMethodDef md = mdMethodDefNil;
                        if (FindBindingOnTypeDefMeta(
                                curMod, curTd, curSubst,
                                descModule, descDef, ifaceArity, nonSelfIfaceArity, nonSelfArgStarts, nonSelfArgEnds,
                                pDescArgModule, pDescArgSubst, pDescArgMethodSubst, gatArity, state, &md))
                        {
                            if (candidateCount < 64)
                            {
                                candidates[candidateCount].nodeIdx = idx;
                                candidates[candidateCount].methodDef = md;
                                candidateCount++;
                            }
                        }
                    }

                    IMDInternalImport* pImp = curMod->GetMDImport();
                    HENUMInternalHolder hIfaces(pImp);
                    hIfaces.EnumInit(mdtInterfaceImpl, curTd);
                    mdInterfaceImpl ii;
                    while (pImp->EnumNext(&hIfaces, &ii))
                    {
                        mdToken tkIface = mdTokenNil;
                        if (FAILED(pImp->GetTypeOfInterfaceImpl(ii, &tkIface)) || IsNilToken(tkIface))
                            continue;
                        MetaTypeRef ifaceMeta;
                        if (!ResolveTokenOrSpecToMetaType(curMod, tkIface, curSubst, nullptr, &ifaceMeta, arena))
                            continue;

                        const Substitution* pIfaceSubst = ifaceMeta.hasSubst ? &ifaceMeta.subst : nullptr;
                        DWORD existingIdx = (DWORD)-1;
                        for (DWORD k = dedupStart; k < chainCount; k++)
                        {
                            if (metaTypesEqual(
                                    chainNodes[k].pModule, chainNodes[k].typeDef, chainNodes[k].pSubst, chainNodes[k].argCount,
                                    ifaceMeta.pModule, ifaceMeta.typeDef, pIfaceSubst, ifaceMeta.argCount))
                            {
                                existingIdx = k;
                                break;
                            }
                        }

                        if (existingIdx != (DWORD)-1)
                        {
                            edges[idx] |= (uint64_t(1) << existingIdx);
                        }
                        else if (chainCount < 64)
                        {
                            DWORD newIdx = chainCount;
                            pushNode(ifaceMeta);
                            edges[idx] |= (uint64_t(1) << newIdx);
                        }
                    }
                }

                if (candidateCount == 1)
                {
                    DWORD winNode = candidates[0].nodeIdx;
                    ownerModule = chainNodes[winNode].pModule;
                    bindingMethodDef = candidates[0].methodDef;
                    pOwnerSubst = chainNodes[winNode].pSubst;
                }
                else if (candidateCount > 1)
                {
                    uint64_t reach[64];
                    for (DWORD i = 0; i < chainCount; i++)
                        reach[i] = edges[i];
                    for (DWORD k = initialEnd; k < chainCount; k++)
                    {
                        uint64_t kBit = uint64_t(1) << k;
                        for (DWORD i = initialEnd; i < chainCount; i++)
                        {
                            if ((reach[i] & kBit) != 0)
                                reach[i] |= reach[k];
                        }
                    }

                    DWORD winner = (DWORD)-1;
                    for (DWORD i = 0; i < candidateCount; i++)
                    {
                        DWORD nodeI = candidates[i].nodeIdx;
                        bool dominatesAll = true;
                        for (DWORD j = 0; j < candidateCount; j++)
                        {
                            if (i == j)
                                continue;
                            DWORD nodeJ = candidates[j].nodeIdx;
                            if ((reach[nodeI] & (uint64_t(1) << nodeJ)) == 0)
                            {
                                dominatesAll = false;
                                break;
                            }
                        }
                        if (dominatesAll)
                        {
                            if (winner != (DWORD)-1)
                            {
                                winner = (DWORD)-1;
                                break;
                            }
                            winner = i;
                        }
                    }

                    if (winner != (DWORD)-1)
                    {
                        DWORD winNode = candidates[winner].nodeIdx;
                        ownerModule = chainNodes[winNode].pModule;
                        bindingMethodDef = candidates[winner].methodDef;
                        pOwnerSubst = chainNodes[winNode].pSubst;
                    }
                }
            }
        }

        if (ownerModule == nullptr)
            return false;

        PCCOR_SIGNATURE pRetStart = nullptr;
        PCCOR_SIGNATURE pRetEnd = nullptr;
        GetBindingReturnSignatureFromModule(ownerModule, bindingMethodDef, &pRetStart, &pRetEnd);

        const AssociatedTypeMethodArgSubst* pOutMethodSubst = nullptr;
        if (gatArity > 0)
        {
            AssociatedTypeMethodArgSubst* pMethodSubst = arena.AllocMethodSubst();
            pMethodSubst->pModule = pDescArgModule;
            pMethodSubst->pSubst = pDescArgSubst;
            pMethodSubst->pParentMethodSubst = pDescArgMethodSubst;
            pMethodSubst->count = gatArity;
            pMethodSubst->pArgStarts = gatStarts;
            pMethodSubst->pArgEnds = gatEnds;
            pOutMethodSubst = pMethodSubst;
        }

        pOutSlice->pStart = pRetStart;
        pOutSlice->pEnd = pRetEnd;
        pOutSlice->pModule = ownerModule;
        pOutSlice->pSubst = pOwnerSubst;
        pOutSlice->pMethodSubst = pOutMethodSubst;
        return true;
    }

    static bool GetBindingReturnSignature(
        MethodTable* ownerMT,
        mdMethodDef bindingMethodDef,
        PCCOR_SIGNATURE* ppRetStart,
        PCCOR_SIGNATURE* ppRetEnd)
    {
        WRAPPER_NO_CONTRACT;
        return GetBindingReturnSignatureFromModule(ownerMT->GetModule(), bindingMethodDef, ppRetStart, ppRetEnd);
    }

    static bool TypeSigContainsProjection(Module* pModule, SigPointer& sig)
    {
        CONTRACTL
        {
            THROWS;
            GC_NOTRIGGER;
            MODE_ANY;
        }
        CONTRACTL_END;

        SigPointer start = sig;
        CorElementType etype = ELEMENT_TYPE_END;
        IfFailThrow(sig.GetElemType(&etype));

        switch (etype)
        {
            case ELEMENT_TYPE_VOID:
            case ELEMENT_TYPE_BOOLEAN:
            case ELEMENT_TYPE_CHAR:
            case ELEMENT_TYPE_I1:
            case ELEMENT_TYPE_U1:
            case ELEMENT_TYPE_I2:
            case ELEMENT_TYPE_U2:
            case ELEMENT_TYPE_I4:
            case ELEMENT_TYPE_U4:
            case ELEMENT_TYPE_I8:
            case ELEMENT_TYPE_U8:
            case ELEMENT_TYPE_R4:
            case ELEMENT_TYPE_R8:
            case ELEMENT_TYPE_STRING:
            case ELEMENT_TYPE_I:
            case ELEMENT_TYPE_U:
            case ELEMENT_TYPE_OBJECT:
            case ELEMENT_TYPE_TYPEDBYREF:
                return false;

            case ELEMENT_TYPE_CLASS:
            case ELEMENT_TYPE_VALUETYPE:
                IfFailThrow(sig.GetToken(NULL));
                return false;

            case ELEMENT_TYPE_VAR:
            case ELEMENT_TYPE_MVAR:
                IfFailThrow(sig.GetData(NULL));
                return false;

            case ELEMENT_TYPE_INTERNAL:
                IfFailThrow(sig.GetPointer(NULL));
                return false;

            case ELEMENT_TYPE_BYREF:
            case ELEMENT_TYPE_PTR:
            case ELEMENT_TYPE_PINNED:
            case ELEMENT_TYPE_SZARRAY:
                return TypeSigContainsProjection(pModule, sig);

            case ELEMENT_TYPE_ARRAY:
            {
                bool found = TypeSigContainsProjection(pModule, sig);
                uint32_t rank = 0;
                IfFailThrow(sig.GetData(&rank));
                if (rank != 0)
                {
                    uint32_t nsizes = 0;
                    IfFailThrow(sig.GetData(&nsizes));
                    while (nsizes--) IfFailThrow(sig.GetData(NULL));
                    uint32_t nlbounds = 0;
                    IfFailThrow(sig.GetData(&nlbounds));
                    while (nlbounds--) IfFailThrow(sig.GetData(NULL));
                }
                return found;
            }

            case ELEMENT_TYPE_FNPTR:
            {
                uint32_t callConv = 0;
                IfFailThrow(sig.GetCallingConvInfo(&callConv));
                if ((callConv & IMAGE_CEE_CS_CALLCONV_GENERIC) != 0)
                    IfFailThrow(sig.GetData(NULL));
                uint32_t cArgs = 0;
                IfFailThrow(sig.GetData(&cArgs));
                bool found = TypeSigContainsProjection(pModule, sig);
                for (uint32_t i = 0; i < cArgs; i++)
                {
                    if (TypeSigContainsProjection(pModule, sig))
                        found = true;
                }
                return found;
            }

            case ELEMENT_TYPE_GENERICINST:
            {
                if (AssociatedType::IsTypeProjectionSig(pModule, start))
                {
                    sig = start;
                    IfFailThrow(sig.SkipExactlyOne());
                    return true;
                }
                CorElementType sub = ELEMENT_TYPE_END;
                IfFailThrow(sig.GetElemType(&sub));
                if (sub == ELEMENT_TYPE_INTERNAL)
                    IfFailThrow(sig.GetPointer(NULL));
                else
                    IfFailThrow(sig.GetToken(NULL));
                uint32_t argCnt = 0;
                IfFailThrow(sig.GetData(&argCnt));
                bool found = false;
                for (uint32_t i = 0; i < argCnt; i++)
                {
                    if (TypeSigContainsProjection(pModule, sig))
                        found = true;
                }
                return found;
            }

            default:
                sig = start;
                IfFailThrow(sig.SkipExactlyOne());
                return false;
        }
    }

    static void NormalizeOneType(Module* pModule, SigPointer& sig, const SigTypeContext* pTypeContext, SigBuilder* pOut)
    {
        STANDARD_VM_CONTRACT;

        SigPointer check = sig;
        if (!TypeSigContainsProjection(pModule, check))
        {
            PCCOR_SIGNATURE pStart = sig.GetPtr();
            PCCOR_SIGNATURE pEnd = check.GetPtr();
            pOut->AppendBlob((const PVOID)pStart, (DWORD)(pEnd - pStart));
            sig = check;
            return;
        }

        // Preserve leading custom modifiers and prefixes.
        while (true)
        {
            BYTE b = 0;
            IfFailThrow(sig.PeekByte(&b));
            CorElementType et = (CorElementType)b;
            if (et == ELEMENT_TYPE_CMOD_REQD || et == ELEMENT_TYPE_CMOD_OPT)
            {
                PCCOR_SIGNATURE pStart = sig.GetPtr();
                IfFailThrow(sig.GetByte(NULL));
                IfFailThrow(sig.GetToken(NULL));
                pOut->AppendBlob((const PVOID)pStart, (DWORD)(sig.GetPtr() - pStart));
                continue;
            }
            if (et == ELEMENT_TYPE_CMOD_INTERNAL)
            {
                PCCOR_SIGNATURE pStart = sig.GetPtr();
                IfFailThrow(sig.GetByte(NULL));
                IfFailThrow(sig.GetByte(NULL));
                IfFailThrow(sig.GetPointer(NULL));
                pOut->AppendBlob((const PVOID)pStart, (DWORD)(sig.GetPtr() - pStart));
                continue;
            }
            if (et == ELEMENT_TYPE_SENTINEL)
            {
                IfFailThrow(sig.GetByte(NULL));
                pOut->AppendByte(b);
                continue;
            }
            break;
        }

        SigPointer elemStart = sig;
        BYTE elemByte = 0;
        IfFailThrow(sig.GetByte(&elemByte));
        CorElementType etype = (CorElementType)elemByte;

        switch (etype)
        {
            case ELEMENT_TYPE_BYREF:
            case ELEMENT_TYPE_PTR:
            case ELEMENT_TYPE_PINNED:
            case ELEMENT_TYPE_SZARRAY:
                pOut->AppendElementType(etype);
                NormalizeOneType(pModule, sig, pTypeContext, pOut);
                break;

            case ELEMENT_TYPE_ARRAY:
            {
                pOut->AppendElementType(etype);
                NormalizeOneType(pModule, sig, pTypeContext, pOut);
                PCCOR_SIGNATURE pRestStart = sig.GetPtr();
                uint32_t rank = 0;
                IfFailThrow(sig.GetData(&rank));
                if (rank != 0)
                {
                    uint32_t nsizes = 0;
                    IfFailThrow(sig.GetData(&nsizes));
                    while (nsizes--) IfFailThrow(sig.GetData(NULL));
                    uint32_t nlbounds = 0;
                    IfFailThrow(sig.GetData(&nlbounds));
                    while (nlbounds--) IfFailThrow(sig.GetData(NULL));
                }
                pOut->AppendBlob((const PVOID)pRestStart, (DWORD)(sig.GetPtr() - pRestStart));
                break;
            }

            case ELEMENT_TYPE_FNPTR:
            {
                pOut->AppendElementType(etype);
                uint32_t callConv = 0;
                IfFailThrow(sig.GetCallingConvInfo(&callConv));
                pOut->AppendByte((BYTE)callConv);
                if ((callConv & IMAGE_CEE_CS_CALLCONV_GENERIC) != 0)
                {
                    uint32_t arity = 0;
                    IfFailThrow(sig.GetData(&arity));
                    pOut->AppendData(arity);
                }
                uint32_t cArgs = 0;
                IfFailThrow(sig.GetData(&cArgs));
                pOut->AppendData(cArgs);
                for (uint32_t i = 0; i < cArgs + 1; i++)
                    NormalizeOneType(pModule, sig, pTypeContext, pOut);
                break;
            }

            case ELEMENT_TYPE_GENERICINST:
            {
                if (AssociatedType::IsTypeProjectionSig(pModule, elemStart))
                {
                    TypeHandle resolved = elemStart.GetTypeHandleThrowing(pModule, pTypeContext);
                    sig = elemStart;
                    IfFailThrow(sig.SkipExactlyOne());
                    pOut->AppendElementType(ELEMENT_TYPE_INTERNAL);
                    pOut->AppendPointer(resolved.AsPtr());
                    break;
                }

                pOut->AppendElementType(ELEMENT_TYPE_GENERICINST);
                PCCOR_SIGNATURE pDefStart = sig.GetPtr();
                CorElementType sub = ELEMENT_TYPE_END;
                IfFailThrow(sig.GetElemType(&sub));
                if (sub == ELEMENT_TYPE_INTERNAL)
                    IfFailThrow(sig.GetPointer(NULL));
                else
                    IfFailThrow(sig.GetToken(NULL));
                pOut->AppendBlob((const PVOID)pDefStart, (DWORD)(sig.GetPtr() - pDefStart));

                uint32_t argCnt = 0;
                IfFailThrow(sig.GetData(&argCnt));
                pOut->AppendData(argCnt);
                for (uint32_t i = 0; i < argCnt; i++)
                    NormalizeOneType(pModule, sig, pTypeContext, pOut);
                break;
            }

            default:
                sig = elemStart;
                IfFailThrow(sig.SkipExactlyOne());
                pOut->AppendBlob((const PVOID)elemStart.GetPtr(), (DWORD)(sig.GetPtr() - elemStart.GetPtr()));
                break;
        }
    }
#endif // !DACCESS_COMPILE
}

void AssociatedType::EnsureModuleScanned(Module* pModule)
{
    CONTRACTL
    {
        NOTHROW;
        GC_NOTRIGGER;
        FORBID_FAULT;
        MODE_ANY;
    }
    CONTRACTL_END;

#ifndef DACCESS_COMPILE
    if (pModule == nullptr)
        return;

    if ((VolatileLoad(&pModule->m_associatedTypeFlags) & kFlagScanned) != 0)
        return;

    if (pModule->IsReflectionEmit())
        return;

    IMDInternalImport* pImport = pModule->GetMDImport();
    if (pImport == nullptr)
    {
        VolatileStore(&pModule->m_associatedTypeFlags, kFlagScanned);
        return;
    }

    mdToken projToken = mdTokenNil;
    uint8_t flags = kFlagScanned;

    constexpr DWORD kMaxAttrTypeTokens = 8;
    constexpr DWORD kMaxAttrCtorTokens = 16;
    mdToken exactAttrTypeTokens[kMaxAttrTypeTokens];
    DWORD exactAttrTypeCount = 0;
    mdToken exactAttrCtorTokens[kMaxAttrCtorTokens];
    DWORD exactAttrCtorCount = 0;
    mdToken bindingAttrCtorTokens[kMaxAttrCtorTokens];
    DWORD bindingAttrCtorCount = 0;
    bool exactAttrOverflow = false;
    bool bindingAttrOverflow = false;

    if (pModule->IsSystem())
    {
        // CoreLib defines TypeProjection`2, ExactGenericParameterAttribute, and
        // AssociatedTypeBindingAttribute as TypeDefs. Only mark attribute presence
        // when actual CustomAttribute rows apply them.
        DWORD tdCount = pImport->GetCountWithTokenKind(mdtTypeDef);
        for (DWORD rid = 1; rid <= tdCount; rid++)
        {
            mdTypeDef td = TokenFromRid(rid, mdtTypeDef);
            LPCSTR name = nullptr;
            LPCSTR ns = nullptr;
            if (FAILED(pImport->GetNameOfTypeDef(td, &name, &ns)))
                continue;
            if (ns == nullptr || name == nullptr || strcmp(ns, kCompilerServicesNs) != 0)
                continue;

            if (strcmp(name, kTypeProjectionName) == 0)
            {
                projToken = td;
            }
            else if (strcmp(name, kExactGenericParamAttrName) == 0)
            {
                CollectTypeDefCtors(
                    pImport, td, exactAttrCtorTokens, kMaxAttrCtorTokens, &exactAttrCtorCount, &exactAttrOverflow);
            }
            else if (strcmp(name, kAssociatedTypeBindingAttrName) == 0)
            {
                CollectTypeDefCtors(
                    pImport, td, bindingAttrCtorTokens, kMaxAttrCtorTokens, &bindingAttrCtorCount, &bindingAttrOverflow);
            }
        }

        if (bindingAttrOverflow)
        {
            flags |= kFlagHasAssociatedTypeBindingAttr;
        }
        if (exactAttrOverflow)
        {
            flags |= kFlagHasExactGenericParamAttr | kFlagExactGenericParamUncached;
        }
    }
    else
    {
        DWORD trCount = pImport->GetCountWithTokenKind(mdtTypeRef);
        for (DWORD rid = 1; rid <= trCount; rid++)
        {
            mdTypeRef tr = TokenFromRid(rid, mdtTypeRef);
            LPCSTR ns = nullptr;
            LPCSTR name = nullptr;
            if (FAILED(pImport->GetNameOfTypeRef(tr, &ns, &name)))
                continue;
            if (ns == nullptr || name == nullptr || strcmp(ns, kCompilerServicesNs) != 0)
                continue;

            if (strcmp(name, kTypeProjectionName) == 0)
            {
                if (projToken == mdTokenNil)
                    projToken = tr;
                else
                    flags |= kFlagMultipleTypeProjectionTokens;
            }
            else if (strcmp(name, kExactGenericParamAttrName) == 0)
            {
                if (exactAttrTypeCount < kMaxAttrTypeTokens)
                    exactAttrTypeTokens[exactAttrTypeCount++] = tr;
                else
                    exactAttrOverflow = true;
            }
            else if (strcmp(name, kAssociatedTypeBindingAttrName) == 0)
            {
                flags |= kFlagHasAssociatedTypeBindingAttr;
            }
        }

        if (exactAttrOverflow)
        {
            flags |= kFlagHasExactGenericParamAttr | kFlagExactGenericParamUncached;
        }
        else if (exactAttrTypeCount > 0)
        {
            DWORD mrCount = pImport->GetCountWithTokenKind(mdtMemberRef);
            for (DWORD rid = 1; rid <= mrCount; rid++)
            {
                mdMemberRef mr = TokenFromRid(rid, mdtMemberRef);
                mdToken parent = mdTokenNil;
                if (FAILED(pImport->GetParentToken(mr, &parent)))
                    continue;
                if (!ContainsToken(exactAttrTypeTokens, exactAttrTypeCount, parent))
                    continue;

                if (exactAttrCtorCount < kMaxAttrCtorTokens)
                {
                    exactAttrCtorTokens[exactAttrCtorCount++] = mr;
                }
                else
                {
                    exactAttrOverflow = true;
                    flags |= kFlagHasExactGenericParamAttr | kFlagExactGenericParamUncached;
                    break;
                }
            }
        }
    }

    const bool scanExactAttrs = !exactAttrOverflow && exactAttrCtorCount > 0;
    const bool scanBindingAttrs = !bindingAttrOverflow && bindingAttrCtorCount > 0;
    if (scanExactAttrs || scanBindingAttrs)
    {
        constexpr uint32_t kStackCapacity = 64;
        ExactGenericParamEntry stackEntries[kStackCapacity];
        ExactGenericParamEntry* entries = stackEntries;
        uint32_t entryCount = 0;
        uint32_t entryCapacity = kStackCapacity;
        bool allocFailed = false;

        DWORD caCount = pImport->GetCountWithTokenKind(mdtCustomAttribute);
        for (DWORD rid = 1; rid <= caCount; rid++)
        {
            mdCustomAttribute ca = TokenFromRid(rid, mdtCustomAttribute);
            mdToken tkType = mdTokenNil;
            if (FAILED(pImport->GetCustomAttributeProps(ca, &tkType)))
                continue;

            if (scanBindingAttrs && ContainsToken(bindingAttrCtorTokens, bindingAttrCtorCount, tkType))
            {
                flags |= kFlagHasAssociatedTypeBindingAttr;
                continue;
            }

            if (scanExactAttrs && !allocFailed && ContainsToken(exactAttrCtorTokens, exactAttrCtorCount, tkType))
            {
                mdToken tkParent = mdTokenNil;
                if (FAILED(pImport->GetParentToken(ca, &tkParent)) || TypeFromToken(tkParent) != mdtGenericParam)
                    continue;

                ULONG seq = 0;
                mdToken tkOwner = mdTokenNil;
                if (FAILED(pImport->GetGenericParamProps(tkParent, &seq, NULL, &tkOwner, NULL, NULL)) ||
                    IsNilToken(tkOwner) || seq >= 64)
                {
                    continue;
                }

                uint64_t bit = uint64_t(1) << seq;
                if (entryCount > 0 && entries[entryCount - 1].ownerToken == tkOwner)
                {
                    entries[entryCount - 1].mask |= bit;
                    continue;
                }

                if (entryCount == entryCapacity)
                {
                    FAULT_NOT_FATAL();
                    uint32_t newCap = entryCapacity * 2;
                    ExactGenericParamEntry* newBuf = new (nothrow) ExactGenericParamEntry[newCap];
                    if (newBuf == nullptr)
                    {
                        allocFailed = true;
                        flags |= kFlagHasExactGenericParamAttr | kFlagExactGenericParamUncached;
                        continue;
                    }
                    memcpy(newBuf, entries, sizeof(ExactGenericParamEntry) * entryCount);
                    if (entries != stackEntries)
                        delete[] entries;
                    entries = newBuf;
                    entryCapacity = newCap;
                }

                entries[entryCount].ownerToken = tkOwner;
                entries[entryCount].mask = bit;
                entryCount++;
            }
        }

        if (scanExactAttrs && !allocFailed && entryCount > 0)
        {
            SortExactGenericParamEntries(entries, entryCount);

            uint32_t uniqueCount = 1;
            for (uint32_t i = 1; i < entryCount; i++)
            {
                if (entries[i].ownerToken == entries[uniqueCount - 1].ownerToken)
                {
                    entries[uniqueCount - 1].mask |= entries[i].mask;
                }
                else
                {
                    entries[uniqueCount++] = entries[i];
                }
            }

            FAULT_NOT_FATAL();
            SIZE_T cbTable = offsetof(ExactGenericParamTable, entries) + sizeof(ExactGenericParamEntry) * uniqueCount;
            BYTE* pMem = new (nothrow) BYTE[cbTable];
            if (pMem != nullptr)
            {
                ExactGenericParamTable* pTable = reinterpret_cast<ExactGenericParamTable*>(pMem);
                pTable->count = uniqueCount;
                memcpy(pTable->entries, entries, sizeof(ExactGenericParamEntry) * uniqueCount);
                if (InterlockedCompareExchangeT<ExactGenericParamTable*>(
                        &pModule->m_exactGenericParamCache, pTable, nullptr) != nullptr)
                {
                    delete[] pMem;
                }
                flags |= kFlagHasExactGenericParamAttr;
            }
            else
            {
                flags |= kFlagHasExactGenericParamAttr | kFlagExactGenericParamUncached;
            }
        }

        if (entries != stackEntries)
            delete[] entries;
    }

    VolatileStore(&pModule->m_typeProjectionToken, projToken);
    VolatileStore(&pModule->m_associatedTypeFlags, flags);
#endif
}

bool AssociatedType::HasExactGenericParamAttr(Module* pModule)
{
    LIMITED_METHOD_CONTRACT;
#ifdef DACCESS_COMPILE
    return false;
#else
    if (pModule == nullptr)
        return false;
    if (pModule->IsReflectionEmit())
        return true;
    EnsureModuleScanned(pModule);
    return (VolatileLoad(&pModule->m_associatedTypeFlags) & kFlagHasExactGenericParamAttr) != 0;
#endif
}

bool AssociatedType::HasAssociatedTypeBindingAttr(Module* pModule)
{
    LIMITED_METHOD_CONTRACT;
#ifdef DACCESS_COMPILE
    return false;
#else
    if (pModule == nullptr)
        return false;
    if (pModule->IsReflectionEmit())
        return true;
    EnsureModuleScanned(pModule);
    return (VolatileLoad(&pModule->m_associatedTypeFlags) & kFlagHasAssociatedTypeBindingAttr) != 0;
#endif
}

mdToken AssociatedType::GetTypeProjectionToken(Module* pModule)
{
    LIMITED_METHOD_CONTRACT;
#ifdef DACCESS_COMPILE
    return mdTokenNil;
#else
    if (pModule == nullptr)
        return mdTokenNil;
    if (pModule->IsReflectionEmit())
        return mdTokenNil;
    EnsureModuleScanned(pModule);
    return VolatileLoad(&pModule->m_typeProjectionToken);
#endif
}

uint64_t AssociatedType::GetExactGenericParamMask(Module* pModule, mdToken ownerToken)
{
    WRAPPER_NO_CONTRACT;
    uint64_t mask = GetDeclaredGenericMask(pModule, ownerToken);
#ifndef DACCESS_COMPILE
    if (pModule != nullptr && !IsNilToken(ownerToken) && TypeFromToken(ownerToken) == mdtTypeDef)
    {
        TypeHandle definition = pModule->LookupTypeDef(ownerToken);
        if (!definition.IsNull())
            mask |= definition.AsMethodTable()->GetClass()->GetInheritedGenericMask();
    }
#endif
    return mask;
}

uint64_t AssociatedType::GetDeclaredGenericMask(Module* pModule, mdToken ownerToken)
{
    CONTRACTL
    {
        NOTHROW;
        GC_NOTRIGGER;
        FORBID_FAULT;
        MODE_ANY;
    }
    CONTRACTL_END;

#ifdef DACCESS_COMPILE
    return 0;
#else
    if (pModule == nullptr || IsNilToken(ownerToken))
        return 0;

    if (!pModule->IsReflectionEmit())
    {
        EnsureModuleScanned(pModule);
        uint8_t flags = VolatileLoad(&pModule->m_associatedTypeFlags);
        if ((flags & kFlagHasExactGenericParamAttr) == 0)
            return 0;

        ExactGenericParamTable* pTable = VolatileLoad(&pModule->m_exactGenericParamCache);
        if (pTable != nullptr)
        {
            uint32_t lo = 0;
            uint32_t hi = pTable->count;
            while (lo < hi)
            {
                uint32_t mid = lo + ((hi - lo) >> 1);
                mdToken cur = pTable->entries[mid].ownerToken;
                if (cur == ownerToken)
                    return pTable->entries[mid].mask;
                if (cur < ownerToken)
                    lo = mid + 1;
                else
                    hi = mid;
            }
            return 0;
        }

        if ((flags & kFlagExactGenericParamUncached) == 0)
            return 0;
    }

    IMDInternalImport* pImport = pModule->GetMDImport();
    if (pImport == nullptr)
        return 0;

    HENUMInternal hEnum;
    if (FAILED(pImport->EnumInit(mdtGenericParam, ownerToken, &hEnum)))
        return 0;

    uint64_t mask = 0;
    mdGenericParam gp = mdGenericParamNil;
    while (pImport->EnumNext(&hEnum, &gp))
    {
        if (pImport->GetCustomAttributeByName(gp, kExactGenericParamAttrFullName, NULL, NULL) == S_OK)
        {
            ULONG seq = 0;
            if (SUCCEEDED(pImport->GetGenericParamProps(gp, &seq, NULL, NULL, NULL, NULL)) && seq < 64)
            {
                mask |= (uint64_t(1) << seq);
            }
        }
    }
    pImport->EnumClose(&hEnum);
    return mask;
#endif
}

#ifndef DACCESS_COMPILE
static bool TypeHandleInvolvesExactGenericParamWorker(TypeHandle th, DWORD depth)
{
    CONTRACTL
    {
        NOTHROW;
        GC_NOTRIGGER;
        FORBID_FAULT;
        MODE_ANY;
    }
    CONTRACTL_END;

    if (th.IsNull() || !th.IsCanonicalSubtype())
        return false;

    if (depth > kMaxPackDepth)
        return true;

    if (th.HasTypeParam())
        return TypeHandleInvolvesExactGenericParamWorker(th.GetTypeParam(), depth + 1);

    if (th.IsTypeDesc())
    {
        if (th.IsFnPtrType())
        {
            FnPtrTypeDesc* fnPtr = th.AsFnPtrType();
            const DWORD count = fnPtr->GetNumArgs() + 1;
            PTR_TypeHandle types = fnPtr->GetRetAndArgTypesPointer();
            for (DWORD i = 0; i < count; i++)
            {
                if (TypeHandleInvolvesExactGenericParamWorker(types[i], depth + 1))
                    return true;
            }
        }
        return false;
    }

    MethodTable* pMT = th.AsMethodTable();
    if (pMT == g_pCanonMethodTableClass)
        return false;

    if (pMT->HasInstantiation())
    {
        if (AssociatedType::GetExactGenericParamMask(pMT->GetModule(), pMT->GetCl()) != 0)
            return true;

        Instantiation inst = pMT->GetInstantiation();
        for (DWORD i = 0; i < inst.GetNumArgs(); i++)
        {
            if (TypeHandleInvolvesExactGenericParamWorker(inst[i], depth + 1))
                return true;
        }
    }

    return false;
}
#endif

bool AssociatedType::TypeHandleInvolvesExactGenericParam(TypeHandle th)
{
    CONTRACTL
    {
        NOTHROW;
        GC_NOTRIGGER;
        FORBID_FAULT;
        MODE_ANY;
    }
    CONTRACTL_END;

#ifdef DACCESS_COMPILE
    return false;
#else
    return TypeHandleInvolvesExactGenericParamWorker(th, 0);
#endif
}

bool AssociatedType::InstantiationInvolvesExactGenericParam(Instantiation inst)
{
    CONTRACTL
    {
        NOTHROW;
        GC_NOTRIGGER;
        FORBID_FAULT;
        MODE_ANY;
    }
    CONTRACTL_END;

#ifdef DACCESS_COMPILE
    return false;
#else
    for (DWORD i = 0; i < inst.GetNumArgs(); i++)
    {
        if (TypeHandleInvolvesExactGenericParam(inst[i]))
            return true;
    }
    return false;
#endif
}

bool AssociatedType::CallerMethodDefersOpenConstraintChecks(MethodDesc* pCallerForSecurity)
{
    CONTRACTL
    {
        NOTHROW;
        GC_NOTRIGGER;
        FORBID_FAULT;
        MODE_ANY;
    }
    CONTRACTL_END;

#ifdef DACCESS_COMPILE
    return false;
#else
    if (pCallerForSecurity == nullptr)
        return false;

    if (pCallerForSecurity->HasMethodInstantiation() &&
        !pCallerForSecurity->IsNoMetadata() &&
        GetExactGenericParamMask(pCallerForSecurity->GetModule(), pCallerForSecurity->GetMemberDef()) != 0)
    {
        return true;
    }

    MethodTable* pMT = pCallerForSecurity->GetMethodTable();
    if (pMT != nullptr)
    {
        if (pCallerForSecurity->HasClassInstantiation() &&
            GetExactGenericParamMask(pMT->GetModule(), pMT->GetCl()) != 0)
        {
            return true;
        }

        if (pCallerForSecurity->HasMethodInstantiation() && pMT->GetNumInterfaces() > 0)
        {
            MethodTable::InterfaceMapIterator it = pMT->IterateInterfaceMap();
            while (it.Next())
            {
                MethodTable* pIface = it.GetInterfaceApprox();
                if (pIface == nullptr || !pIface->GetModule()->IsSystem())
                    continue;

                IMDInternalImport* pImport = pIface->GetModule()->GetMDImport();
                LPCSTR name = nullptr;
                LPCSTR ns = nullptr;
                if (pImport != nullptr &&
                    SUCCEEDED(pImport->GetNameOfTypeDef(pIface->GetCl(), &name, &ns)) &&
                    ns != nullptr && name != nullptr &&
                    strcmp(ns, kCompilerServicesNs) == 0 &&
                    (strcmp(name, "ITypePackIndexedVisitor") == 0 ||
                     strcmp(name, "ITypePackMapper") == 0 ||
                     strcmp(name, "ITypePackTypeVisitor") == 0 ||
                     strcmp(name, "ITypePackVisitor") == 0 ||
                     strcmp(name, "ITypePackReadOnlyVisitor") == 0 ||
                     strcmp(name, "ITypePackIndexedValueVisitor") == 0 ||
                     strcmp(name, "ITypePackIndexedReadOnlyVisitor") == 0))
                {
                    return true;
                }
            }
        }
    }

    return false;
#endif
}

bool AssociatedType::IsTypeProjectionToken(ModuleBase* pModuleBase, mdToken token)
{
    CONTRACTL
    {
        NOTHROW;
        GC_NOTRIGGER;
        FORBID_FAULT;
        MODE_ANY;
    }
    CONTRACTL_END;

#ifdef DACCESS_COMPILE
    return false;
#else
    if (pModuleBase == nullptr || IsNilToken(token) || pModuleBase->IsFullModule() == FALSE)
        return false;

    Module* pModule = static_cast<Module*>(pModuleBase);
    if (!pModule->IsReflectionEmit())
    {
        EnsureModuleScanned(pModule);
        mdToken cached = VolatileLoad(&pModule->m_typeProjectionToken);
        if (cached == mdTokenNil)
            return false;
        if (token == cached)
            return true;
        if ((VolatileLoad(&pModule->m_associatedTypeFlags) & kFlagMultipleTypeProjectionTokens) == 0)
            return false;
    }

    IMDInternalImport* pImport = pModule->GetMDImport();
    if (pImport == nullptr)
        return false;

    LPCSTR ns = nullptr;
    LPCSTR name = nullptr;
    if (TypeFromToken(token) == mdtTypeRef)
    {
        if (SUCCEEDED(pImport->GetNameOfTypeRef(token, &ns, &name)))
            return IsNameMatch(ns, name, kTypeProjectionName);
    }
    else if (TypeFromToken(token) == mdtTypeDef)
    {
        if (SUCCEEDED(pImport->GetNameOfTypeDef(token, &name, &ns)))
            return IsNameMatch(ns, name, kTypeProjectionName);
    }
    return false;
#endif
}

bool AssociatedType::IsTypeProjectionSig(ModuleBase* pModule, PCCOR_SIGNATURE pSig, PCCOR_SIGNATURE pEndSig)
{
    CONTRACTL
    {
        NOTHROW;
        GC_NOTRIGGER;
        FORBID_FAULT;
        MODE_ANY;
    }
    CONTRACTL_END;

#ifdef DACCESS_COMPILE
    return false;
#else
    if (pModule == nullptr || pSig == nullptr || pSig >= pEndSig)
        return false;
    if (pModule->IsFullModule())
    {
        Module* m = static_cast<Module*>(pModule);
        if (!m->IsReflectionEmit() && GetTypeProjectionToken(m) == mdTokenNil)
            return false;
    }
    SigPointer sp(pSig, (DWORD)(pEndSig - pSig));
    return IsTypeProjectionSig(pModule, sp);
#endif
}

bool AssociatedType::IsTypeProjectionSig(ModuleBase* pModule, SigPointer sig)
{
    CONTRACTL
    {
        NOTHROW;
        GC_NOTRIGGER;
        FORBID_FAULT;
        MODE_ANY;
    }
    CONTRACTL_END;

#ifdef DACCESS_COMPILE
    return false;
#else
    if (pModule == nullptr)
        return false;
    if (pModule->IsFullModule())
    {
        Module* m = static_cast<Module*>(pModule);
        if (!m->IsReflectionEmit() && GetTypeProjectionToken(m) == mdTokenNil)
            return false;
    }

    CorElementType et = ELEMENT_TYPE_END;
    if (FAILED(sig.GetElemType(&et)) || et != ELEMENT_TYPE_GENERICINST)
        return false;

    CorElementType sub = ELEMENT_TYPE_END;
    if (FAILED(sig.GetElemType(&sub)))
        return false;

    if (sub == ELEMENT_TYPE_INTERNAL)
    {
        TypeHandle th;
        if (FAILED(sig.GetPointer((void**)&th)) || th.IsNull() || th.IsTypeDesc())
            return false;
        Module* m = th.GetModule();
        return m != nullptr && m->IsSystem() && th.GetCl() == GetTypeProjectionToken(m);
    }

    if (sub != ELEMENT_TYPE_VALUETYPE && sub != ELEMENT_TYPE_CLASS)
        return false;

    mdToken tk = mdTokenNil;
    if (FAILED(sig.GetToken(&tk)))
        return false;

    return IsTypeProjectionToken(pModule, tk);
#endif
}

#ifndef DACCESS_COMPILE

TypeHandle AssociatedType::TryResolveProjectionThrowing(
    TypeHandle receiver,
    TypeHandle descriptor,
    ClassLoadLevel level,
    ClassLoader::LoadTypesFlag fLoadTypes)
{
    CONTRACTL
    {
        if (FORBIDGC_LOADER_USE_ENABLED()) NOTHROW; else THROWS;
        if (FORBIDGC_LOADER_USE_ENABLED()) GC_NOTRIGGER; else GC_TRIGGERS;
        if (FORBIDGC_LOADER_USE_ENABLED()) { FORBID_FAULT; } else { INJECT_FAULT(COMPlusThrowOM()); }
        MODE_ANY;
    }
    CONTRACTL_END;

    if (receiver.IsNull() || receiver.IsGenericVariable() || receiver.IsTypeDesc())
        return TypeHandle();
    if (descriptor.IsNull() || descriptor.IsGenericVariable() || descriptor.IsTypeDesc())
        return TypeHandle();

    MethodTable* receiverMT = receiver.AsMethodTable();
    MethodTable* descMT = descriptor.AsMethodTable();
    if (descMT == g_pCanonMethodTableClass)
        return TypeHandle();

    const bool cacheable = !receiver.ContainsGenericVariables() && !descriptor.ContainsGenericVariables();
    Module* pCacheModule = nullptr;
    if (cacheable)
    {
        TypeHandle deps[2] = { receiver, descriptor };
        pCacheModule = ClassLoader::ComputeLoaderModuleForFunctionPointer(deps, 2);
        for (TypeProjectionCacheEntry* entry = VolatileLoad(&pCacheModule->m_typeProjectionCache);
             entry != nullptr;
             entry = entry->next)
        {
            if (entry->receiver == receiver && entry->descriptor == descriptor)
            {
                if (entry->result.IsNull())
                    return TypeHandle();
                if (fLoadTypes == ClassLoader::LoadTypes && !IsGCThread() && !IsStackWalkerThread()
#ifdef _DEBUG_IMPL
                    && !FORBIDGC_LOADER_USE_ENABLED()
#endif
                    )
                {
                    ClassLoader::EnsureLoaded(entry->result, level);
                }
                else if (entry->result.GetLoadLevel() < level)
                {
                    return TypeHandle();
                }
                return entry->result;
            }
        }
    }

    if (fLoadTypes != ClassLoader::LoadTypes || IsGCThread() || IsStackWalkerThread())
        return TypeHandle();
#ifdef _DEBUG_IMPL
    if (FORBIDGC_LOADER_USE_ENABLED())
        return TypeHandle();
#endif

    if (receiver.IsCanonicalSubtype())
        return TypeHandle();

    Module* descModule = descMT->GetModule();
    mdTypeDef descDef = descMT->GetCl();

    // Check for PackMap descriptor: directly declares a static 0-parameter generic [AssociatedTypeBinding] method (M >= 1).
    mdMethodDef mdPackMap = mdMethodDefNil;
    DWORD packMapArity = 0;
    if (FindPackMapMethodOnDescriptor(descModule, descDef, &mdPackMap, &packMapArity))
    {
        if (receiver.ContainsGenericVariables() ||
            descriptor.ContainsGenericVariables())
        {
            return TypeHandle();
        }

        ProjectionEvalFrame guard(receiverMT, descMT);

        NewArrayHolder<SArray<TypeHandle>> packs(new SArray<TypeHandle>[packMapArity]);
        if (packMapArity == 1)
        {
            if (!TryFlattenPackTypeHandle(receiver, packs[0]))
                ThrowHR(COR_E_BADIMAGEFORMAT);
        }
        else
        {
            SArray<TypeHandle> outerPacks;
            if (!TryFlattenPackTypeHandle(receiver, outerPacks) || outerPacks.GetCount() != packMapArity)
                ThrowHR(COR_E_BADIMAGEFORMAT);

            for (COUNT_T k = 0; k < packMapArity; k++)
            {
                TypeHandle pk = outerPacks[k];
                if (pk.IsNull() || pk.IsGenericVariable() || pk.IsTypeDesc() || pk.IsCanonicalSubtype())
                    return TypeHandle();
                if (!TryFlattenPackTypeHandle(pk, packs[k]))
                    ThrowHR(COR_E_BADIMAGEFORMAT);
            }

            COUNT_T expectedLen = packs[0].GetCount();
            for (DWORD k = 1; k < packMapArity; k++)
            {
                if (packs[k].GetCount() != expectedLen)
                    ThrowHR(COR_E_BADIMAGEFORMAT);
            }
        }

        COUNT_T elemCount = packs[0].GetCount();
        SArray<TypeHandle> results;
        bool anyRefLike = false;

        if (elemCount > 0)
        {
            PCCOR_SIGNATURE pRetStart = nullptr;
            PCCOR_SIGNATURE pRetEnd = nullptr;
            GetBindingReturnSignatureFromModule(descModule, mdPackMap, &pRetStart, &pRetEnd);

            results.Preallocate(elemCount);
            CQuickBytes elemArgsBuf;
            TypeHandle* elemArgs = (TypeHandle*)elemArgsBuf.AllocThrows(packMapArity * sizeof(TypeHandle));

            for (COUNT_T i = 0; i < elemCount; i++)
            {
                for (DWORD k = 0; k < packMapArity; k++)
                    elemArgs[k] = packs[k][i];

                SigPointer retSig(pRetStart, (DWORD)(pRetEnd - pRetStart));
                SigTypeContext evalCtx(descMT->GetInstantiation(), Instantiation(elemArgs, packMapArity));
                TypeHandle elemResult = retSig.GetTypeHandleThrowing(descModule, &evalCtx, ClassLoader::LoadTypes, level);

                if (elemResult.IsNull() || elemResult.IsByRef() || elemResult.IsPointer() || elemResult.IsFnPtrType() ||
                    elemResult.GetSignatureCorElementType() == ELEMENT_TYPE_VOID)
                {
                    ThrowHR(COR_E_BADIMAGEFORMAT);
                }

                if (TypeHandleContainsTypeProjection(elemResult))
                {
                    if (cacheable)
                        CacheProjectionResult(pCacheModule, descModule, receiver, descriptor, TypeHandle(), level);
                    return TypeHandle();
                }

                if (elemResult.IsByRefLike())
                    anyRefLike = true;

                results.Append(elemResult);
            }
        }

        TypeHandle result = BuildPackedResult(results, anyRefLike, level);
        if (cacheable)
            return CacheProjectionResult(pCacheModule, descModule, receiver, descriptor, result, level);
        return result;
    }

    mdTypeDef ifaceDef = mdTypeDefNil;
    IfFailThrow(descModule->GetMDImport()->GetNestedClassProps(descDef, &ifaceDef));

    DWORD ifaceArity = CountGenericParams(descModule->GetMDImport(), ifaceDef);
    Instantiation descInst = descMT->GetInstantiation();
    if (ifaceArity == 0 || descInst.GetNumArgs() < ifaceArity)
        ThrowHR(COR_E_BADIMAGEFORMAT);

    DWORD nonSelfIfaceArity = ifaceArity - 1;
    DWORD gatArity = descInst.GetNumArgs() - ifaceArity;
    const TypeHandle* nonSelfIfaceArgs = descInst.GetRawArgs();
    Instantiation gatArgs(descInst.GetRawArgs() + ifaceArity, gatArity);

    ProjectionEvalFrame guard(receiverMT, descMT);

    MethodTable* ownerMT = nullptr;
    mdMethodDef bindingMethodDef = mdMethodDefNil;
    if (!FindBindingMethod(receiverMT, descModule, descDef, ifaceArity, nonSelfIfaceArity, nonSelfIfaceArgs, gatArity, level, &ownerMT, &bindingMethodDef))
        ThrowHR(COR_E_TYPELOAD);

    PCCOR_SIGNATURE pRetStart = nullptr;
    PCCOR_SIGNATURE pRetEnd = nullptr;
    GetBindingReturnSignature(ownerMT, bindingMethodDef, &pRetStart, &pRetEnd);

    SigPointer retSig(pRetStart, (DWORD)(pRetEnd - pRetStart));
    SigTypeContext evalCtx(ownerMT->GetInstantiation(), gatArgs);
    TypeHandle result = retSig.GetTypeHandleThrowing(ownerMT->GetModule(), &evalCtx, ClassLoader::LoadTypes, level);

    if (result.IsNull() || result.IsByRef() || result.IsPointer() || result.IsFnPtrType() ||
        result.GetSignatureCorElementType() == ELEMENT_TYPE_VOID)
        ThrowHR(COR_E_BADIMAGEFORMAT);

    if (TypeHandleContainsTypeProjection(result))
    {
        if (cacheable)
            CacheProjectionResult(pCacheModule, ownerMT->GetModule(), receiver, descriptor, TypeHandle(), level);
        return TypeHandle();
    }

    if (cacheable)
        return CacheProjectionResult(pCacheModule, ownerMT->GetModule(), receiver, descriptor, result, level);

    return result;
}

bool AssociatedType::TypeSigContainsTypeProjection(Module* pModule, PCCOR_SIGNATURE pSig, ULONG cbSig)
{
    CONTRACTL
    {
        THROWS;
        GC_NOTRIGGER;
        MODE_ANY;
    }
    CONTRACTL_END;

    if (pModule == nullptr || pSig == nullptr || cbSig == 0 ||
        (!pModule->IsReflectionEmit() && GetTypeProjectionToken(pModule) == mdTokenNil))
    {
        return false;
    }

    SigPointer sig(pSig, cbSig);
    return TypeSigContainsProjection(pModule, sig);
}

bool AssociatedType::MethodSpecContainsTypeProjection(Module* pModule, PCCOR_SIGNATURE pMethodSpec, ULONG cbMethodSpec)
{
    CONTRACTL
    {
        THROWS;
        GC_NOTRIGGER;
        MODE_ANY;
    }
    CONTRACTL_END;

    if (pModule == nullptr || pMethodSpec == nullptr || cbMethodSpec == 0 ||
        (!pModule->IsReflectionEmit() && GetTypeProjectionToken(pModule) == mdTokenNil))
    {
        return false;
    }

    SigPointer sig(pMethodSpec, cbMethodSpec);
    BYTE etype = 0;
    if (FAILED(sig.GetByte(&etype)) || etype != (BYTE)IMAGE_CEE_CS_CALLCONV_GENERICINST)
        return false;

    uint32_t argCount = 0;
    if (FAILED(sig.GetData(&argCount)))
        return false;

    for (uint32_t i = 0; i < argCount; i++)
    {
        if (TypeSigContainsProjection(pModule, sig))
            return true;
    }
    return false;
}

bool AssociatedType::SignatureContainsTypeProjection(Module* pModule, SigPointer sig, bool isLocalSig)
{
    CONTRACTL
    {
        THROWS;
        GC_NOTRIGGER;
        MODE_ANY;
    }
    CONTRACTL_END;

    if (pModule == nullptr || (!pModule->IsReflectionEmit() && GetTypeProjectionToken(pModule) == mdTokenNil))
        return false;

    uint32_t callConv = 0;
    IfFailThrow(sig.GetCallingConvInfo(&callConv));
    uint32_t count = 0;
    if (isLocalSig)
    {
        if (callConv != IMAGE_CEE_CS_CALLCONV_LOCAL_SIG)
            return false;
        IfFailThrow(sig.GetData(&count));
    }
    else
    {
        if ((callConv & IMAGE_CEE_CS_CALLCONV_GENERIC) != 0)
            IfFailThrow(sig.GetData(NULL));
        IfFailThrow(sig.GetData(&count));
        count++; // include return type
    }

    for (uint32_t i = 0; i < count; i++)
    {
        if (TypeSigContainsProjection(pModule, sig))
            return true;
    }
    return false;
}

void AssociatedType::NormalizeJitSignature(Module* pModule, SigPointer sig, const SigTypeContext* pTypeContext, bool isLocalSig, SigBuilder* pOut)
{
    STANDARD_VM_CONTRACT;

    uint32_t callConv = 0;
    IfFailThrow(sig.GetCallingConvInfo(&callConv));
    pOut->AppendByte((BYTE)callConv);

    uint32_t count = 0;
    if (isLocalSig)
    {
        IfFailThrow(sig.GetData(&count));
        pOut->AppendData(count);
    }
    else
    {
        if ((callConv & IMAGE_CEE_CS_CALLCONV_GENERIC) != 0)
        {
            uint32_t arity = 0;
            IfFailThrow(sig.GetData(&arity));
            pOut->AppendData(arity);
        }
        IfFailThrow(sig.GetData(&count));
        pOut->AppendData(count);
        count++; // return type + params
    }

    for (uint32_t i = 0; i < count; i++)
        NormalizeOneType(pModule, sig, pTypeContext, pOut);
}

BOOL AssociatedType::CompareTypeProjection(
    PCCOR_SIGNATURE& pProjSig,
    PCCOR_SIGNATURE pProjEnd,
    ModuleBase* pProjModuleBase,
    const Substitution* pProjSubst,
    const AssociatedTypeMethodArgSubst* pProjMethodSubst,
    bool projIsSide1,
    PCCOR_SIGNATURE& pOtherSig,
    PCCOR_SIGNATURE pOtherEnd,
    ModuleBase* pOtherModule,
    const Substitution* pOtherSubst,
    MetaSig::CompareState* state,
    bool* pHandled)
{
    STANDARD_VM_CONTRACT;
    *pHandled = false;

    if (pProjModuleBase == nullptr || !pProjModuleBase->IsFullModule())
        return FALSE;

    CompareProjectionDepthGuard depthGuard;
    if (depthGuard.overflowed)
        return FALSE;

    Module* pProjModule = static_cast<Module*>(pProjModuleBase);
    SigPointer sp(pProjSig, (DWORD)(pProjEnd - pProjSig));

    CorElementType et = ELEMENT_TYPE_END;
    IfFailThrow(sp.GetElemType(&et));
    if (et != ELEMENT_TYPE_GENERICINST)
        return FALSE;

    CorElementType sub = ELEMENT_TYPE_END;
    IfFailThrow(sp.GetElemType(&sub));
    if (sub == ELEMENT_TYPE_INTERNAL)
        IfFailThrow(sp.GetPointer(NULL));
    else
        IfFailThrow(sp.GetToken(NULL));

    uint32_t projArgCount = 0;
    IfFailThrow(sp.GetData(&projArgCount));
    if (projArgCount != 2)
        return FALSE;

    // Parse receiver signature (arg 0 of TypeProjection).
    SigPointer recvSp = sp;
    IfFailThrow(sp.SkipExactlyOne());

    // Parse descriptor signature (arg 1 of TypeProjection).
    SigPointer descSp = sp;
    IfFailThrow(sp.SkipExactlyOne());

    MetaArena arena;

    // Resolve descriptor first (supports both non-generic <PackMap> and generic <PackMap><TOuter...> / GAT descriptors).
    MetaTypeRef descMeta;
    if (!ResolveSigToMetaType(pProjModule, descSp, pProjSubst, pProjMethodSubst, &descMeta, arena))
        return FALSE;

    // PackMap descriptor path: directly declares a static 0-parameter generic [AssociatedTypeBinding] method (M >= 1).
    mdMethodDef mdPackMap = mdMethodDefNil;
    DWORD packMapArity = 0;
    if (FindPackMapMethodOnDescriptor(descMeta.pModule, descMeta.typeDef, &mdPackMap, &packMapArity))
    {
        NewArrayHolder<SArray<MetaSigSlice>> packs(new SArray<MetaSigSlice>[packMapArity]);
        if (!TryFlattenPackMapArgs(pProjModule, recvSp, pProjSubst, pProjMethodSubst, packMapArity, state, arena, packs.GetValue()))
            return FALSE;

        const COUNT_T elemCount = packs[0].GetCount();
        const Substitution* pDescSubst = descMeta.hasSubst
            ? arena.AllocSubst(
                descMeta.subst.GetModule(),
                descMeta.subst.GetInst(),
                descMeta.subst.GetNext(),
                descMeta.subst.GetMethodArgSubst())
            : nullptr;
        const AssociatedTypeMethodArgSubst* pOtherMethodSubst = projIsSide1 ? state->MethodArgSubst2 : state->MethodArgSubst1;

        // If the other side is also a TypeProjection:
        // - When projIsSide1, defer so side 2 gets a chance to expand (e.g. a GAT returning a pack, or another PackMap).
        // - When !projIsSide1, compare concrete PackMap against concrete PackMap element-by-element.
        if (pOtherSig < pOtherEnd && *pOtherSig == ELEMENT_TYPE_GENERICINST &&
            AssociatedType::IsTypeProjectionSig(pOtherModule, pOtherSig, pOtherEnd))
        {
            if (projIsSide1)
                return FALSE;

            PackMapMetaEval otherEval;
            if (!TryParsePackMapMetaProjection(pOtherModule, pOtherSig, pOtherEnd, pOtherSubst, pOtherMethodSubst, state, arena, &otherEval))
                return FALSE;

            *pHandled = true;
            pProjSig = sp.GetPtr();
            pOtherSig = otherEval.pAfterSig;

            if (elemCount != otherEval.elemCount)
                return FALSE;
            if (elemCount == 0)
                return TRUE;

            PCCOR_SIGNATURE pRetStart1 = nullptr, pRetEnd1 = nullptr;
            PCCOR_SIGNATURE pRetStart2 = nullptr, pRetEnd2 = nullptr;
            GetBindingReturnSignatureFromModule(otherEval.descModule, otherEval.mdProject, &pRetStart1, &pRetEnd1);
            GetBindingReturnSignatureFromModule(descMeta.pModule, mdPackMap, &pRetStart2, &pRetEnd2);

            CQuickBytes starts1Buf, ends1Buf, mods1Buf, substs1Buf, msubsts1Buf;
            auto* starts1 = (PCCOR_SIGNATURE*)starts1Buf.AllocThrows(otherEval.methodArity * sizeof(PCCOR_SIGNATURE));
            auto* ends1 = (PCCOR_SIGNATURE*)ends1Buf.AllocThrows(otherEval.methodArity * sizeof(PCCOR_SIGNATURE));
            auto* mods1 = (ModuleBase**)mods1Buf.AllocThrows(otherEval.methodArity * sizeof(ModuleBase*));
            auto* substs1 = (const Substitution**)substs1Buf.AllocThrows(otherEval.methodArity * sizeof(const Substitution*));
            auto* msubsts1 = (const AssociatedTypeMethodArgSubst**)msubsts1Buf.AllocThrows(otherEval.methodArity * sizeof(const AssociatedTypeMethodArgSubst*));

            CQuickBytes starts2Buf, ends2Buf, mods2Buf, substs2Buf, msubsts2Buf;
            auto* starts2 = (PCCOR_SIGNATURE*)starts2Buf.AllocThrows(packMapArity * sizeof(PCCOR_SIGNATURE));
            auto* ends2 = (PCCOR_SIGNATURE*)ends2Buf.AllocThrows(packMapArity * sizeof(PCCOR_SIGNATURE));
            auto* mods2 = (ModuleBase**)mods2Buf.AllocThrows(packMapArity * sizeof(ModuleBase*));
            auto* substs2 = (const Substitution**)substs2Buf.AllocThrows(packMapArity * sizeof(const Substitution*));
            auto* msubsts2 = (const AssociatedTypeMethodArgSubst**)msubsts2Buf.AllocThrows(packMapArity * sizeof(const AssociatedTypeMethodArgSubst*));

            for (COUNT_T i = 0; i < elemCount; i++)
            {
                for (DWORD k = 0; k < otherEval.methodArity; k++)
                {
                    starts1[k] = otherEval.packs[k][i].pStart;
                    ends1[k] = otherEval.packs[k][i].pEnd;
                    mods1[k] = otherEval.packs[k][i].pModule;
                    substs1[k] = otherEval.packs[k][i].pSubst;
                    msubsts1[k] = otherEval.packs[k][i].pMethodSubst;
                }
                for (DWORD k = 0; k < packMapArity; k++)
                {
                    starts2[k] = packs[k][i].pStart;
                    ends2[k] = packs[k][i].pEnd;
                    mods2[k] = packs[k][i].pModule;
                    substs2[k] = packs[k][i].pSubst;
                    msubsts2[k] = packs[k][i].pMethodSubst;
                }

                AssociatedTypeMethodArgSubst mSubst1;
                mSubst1.pModule = pOtherModule;
                mSubst1.pSubst = pOtherSubst;
                mSubst1.pParentMethodSubst = pOtherMethodSubst;
                mSubst1.count = otherEval.methodArity;
                mSubst1.pArgStarts = starts1;
                mSubst1.pArgEnds = ends1;
                mSubst1.pArgModules = mods1;
                mSubst1.pArgSubsts = substs1;
                mSubst1.pArgParentMethodSubsts = msubsts1;

                AssociatedTypeMethodArgSubst mSubst2;
                mSubst2.pModule = pProjModule;
                mSubst2.pSubst = pProjSubst;
                mSubst2.pParentMethodSubst = pProjMethodSubst;
                mSubst2.count = packMapArity;
                mSubst2.pArgStarts = starts2;
                mSubst2.pArgEnds = ends2;
                mSubst2.pArgModules = mods2;
                mSubst2.pArgSubsts = substs2;
                mSubst2.pArgParentMethodSubsts = msubsts2;

                MetaSig::CompareState childState = *state;
                childState.MethodArgSubst1 = &mSubst1;
                childState.MethodArgSubst2 = &mSubst2;

                PCCOR_SIGNATURE pS1 = pRetStart1;
                PCCOR_SIGNATURE pS2 = pRetStart2;
                if (!MetaSig::CompareElementType(
                        pS1, pS2, pRetEnd1, pRetEnd2,
                        otherEval.descModule, descMeta.pModule,
                        otherEval.pDescSubst, pDescSubst,
                        &childState))
                {
                    return FALSE;
                }
            }
            return TRUE;
        }

        // Compare PackMap output against concrete non-TypeProjection signature on pOtherSig.
        SigPointer otherSp(pOtherSig, (DWORD)(pOtherEnd - pOtherSig));
        SigPointer otherSkip = otherSp;
        IfFailThrow(otherSkip.SkipExactlyOne());

        *pHandled = true;
        pProjSig = sp.GetPtr();
        pOtherSig = otherSkip.GetPtr();

        SArray<MetaSigSlice> otherElems;
        CoreLibPackKind otherPackKind = CoreLibPackKind::None;
        if (!TryFlattenMetaPack(pOtherModule, otherSp, pOtherSubst, pOtherMethodSubst, state, arena, otherElems, true, &otherPackKind))
            return FALSE;

        if (otherElems.GetCount() != elemCount)
            return FALSE;

        if (elemCount == 0)
            return otherPackKind == CoreLibPackKind::Empty ? TRUE : FALSE;

        PCCOR_SIGNATURE pRetStart = nullptr;
        PCCOR_SIGNATURE pRetEnd = nullptr;
        GetBindingReturnSignatureFromModule(descMeta.pModule, mdPackMap, &pRetStart, &pRetEnd);

        CQuickBytes startsBuf, endsBuf, modsBuf, substsBuf, msubstsBuf;
        auto* argStarts = (PCCOR_SIGNATURE*)startsBuf.AllocThrows(packMapArity * sizeof(PCCOR_SIGNATURE));
        auto* argEnds = (PCCOR_SIGNATURE*)endsBuf.AllocThrows(packMapArity * sizeof(PCCOR_SIGNATURE));
        auto* argMods = (ModuleBase**)modsBuf.AllocThrows(packMapArity * sizeof(ModuleBase*));
        auto* argSubsts = (const Substitution**)substsBuf.AllocThrows(packMapArity * sizeof(const Substitution*));
        auto* argMethodSubsts = (const AssociatedTypeMethodArgSubst**)msubstsBuf.AllocThrows(packMapArity * sizeof(const AssociatedTypeMethodArgSubst*));

        bool anyRefLike = false;
        bool allKnownRefLike = true;

        for (COUNT_T i = 0; i < elemCount; i++)
        {
            for (DWORD k = 0; k < packMapArity; k++)
            {
                argStarts[k] = packs[k][i].pStart;
                argEnds[k] = packs[k][i].pEnd;
                argMods[k] = packs[k][i].pModule;
                argSubsts[k] = packs[k][i].pSubst;
                argMethodSubsts[k] = packs[k][i].pMethodSubst;
            }

            AssociatedTypeMethodArgSubst methodSubst;
            methodSubst.pModule = pProjModule;
            methodSubst.pSubst = pProjSubst;
            methodSubst.pParentMethodSubst = pProjMethodSubst;
            methodSubst.count = packMapArity;
            methodSubst.pArgStarts = argStarts;
            methodSubst.pArgEnds = argEnds;
            methodSubst.pArgModules = argMods;
            methodSubst.pArgSubsts = argSubsts;
            methodSubst.pArgParentMethodSubsts = argMethodSubsts;

            MetaSig::CompareState childState = *state;
            PCCOR_SIGNATURE pFormulaSig = pRetStart;
            PCCOR_SIGNATURE pOtherElemSig = otherElems[i].pStart;
            BOOL matched = FALSE;
            if (projIsSide1)
            {
                childState.MethodArgSubst1 = &methodSubst;
                childState.MethodArgSubst2 = otherElems[i].pMethodSubst;
                matched = MetaSig::CompareElementType(
                    pFormulaSig,
                    pOtherElemSig,
                    pRetEnd,
                    otherElems[i].pEnd,
                    descMeta.pModule,
                    otherElems[i].pModule,
                    pDescSubst,
                    otherElems[i].pSubst,
                    &childState);
            }
            else
            {
                childState.MethodArgSubst1 = otherElems[i].pMethodSubst;
                childState.MethodArgSubst2 = &methodSubst;
                matched = MetaSig::CompareElementType(
                    pOtherElemSig,
                    pFormulaSig,
                    otherElems[i].pEnd,
                    pRetEnd,
                    otherElems[i].pModule,
                    descMeta.pModule,
                    otherElems[i].pSubst,
                    pDescSubst,
                    &childState);
            }

            if (!matched)
                return FALSE;

            bool elemKnown = false;
            if (IsMetaSigByRefLike(otherElems[i], &elemKnown))
                anyRefLike = true;
            if (!elemKnown)
                allKnownRefLike = false;
        }

        if (anyRefLike)
            return otherPackKind == CoreLibPackKind::RefTypePack ? TRUE : FALSE;
        if (allKnownRefLike)
            return otherPackKind == CoreLibPackKind::TypePack ? TRUE : FALSE;

        return TRUE;
    }

    // Standard GAT path: resolve purely in metadata (never loads MethodTables, avoiding re-entrant CRTP cycles during MethodTableBuilder).
    // Only mark *pHandled / advance pProjSig once a concrete binding is found so abstract GAT self-comparisons fall back to structural comparison.
    MetaSigSlice gatSlice;
    if (!TryEvaluateGatMetaProjection(pProjModule, recvSp, descMeta, pProjSubst, pProjMethodSubst, state, arena, &gatSlice))
        return FALSE;

    *pHandled = true;
    pProjSig = sp.GetPtr();

    MetaSig::CompareState childState = *state;
    PCCOR_SIGNATURE pRetSig = gatSlice.pStart;
    if (projIsSide1)
    {
        childState.MethodArgSubst1 = gatSlice.pMethodSubst;
        return MetaSig::CompareElementType(
            pRetSig,
            pOtherSig,
            gatSlice.pEnd,
            pOtherEnd,
            gatSlice.pModule,
            pOtherModule,
            gatSlice.pSubst,
            pOtherSubst,
            &childState);
    }
    else
    {
        childState.MethodArgSubst2 = gatSlice.pMethodSubst;
        return MetaSig::CompareElementType(
            pOtherSig,
            pRetSig,
            pOtherEnd,
            gatSlice.pEnd,
            pOtherModule,
            gatSlice.pModule,
            pOtherSubst,
            gatSlice.pSubst,
            &childState);
    }
}

#endif // !DACCESS_COMPILE
