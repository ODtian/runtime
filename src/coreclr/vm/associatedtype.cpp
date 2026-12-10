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

    constexpr uint8_t kFlagScanned = 0x01;
    constexpr uint8_t kFlagHasExactGenericParamAttr = 0x02;
    constexpr uint8_t kFlagHasAssociatedTypeBindingAttr = 0x04;
    constexpr uint8_t kFlagMultipleTypeProjectionTokens = 0x08;

    static bool IsNameMatch(LPCSTR ns, LPCSTR name, LPCSTR expectedName)
    {
        LIMITED_METHOD_CONTRACT;
        return ns != nullptr && name != nullptr &&
            strcmp(ns, kCompilerServicesNs) == 0 &&
            strcmp(name, expectedName) == 0;
    }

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

    struct MetaTypeRef
    {
        Module* pModule = nullptr;
        mdTypeDef typeDef = mdTypeDefNil;
        Substitution subst;
        bool hasSubst = false;
    };

    static bool ResolveSigToMetaType(
        ModuleBase* pModule,
        SigPointer sp,
        const Substitution* pSubst,
        MetaTypeRef* pOut,
        SigBuilder* pInternalStorage,
        int depth = 0)
    {
        STANDARD_VM_CONTRACT;
        if (depth > 32 || pModule == nullptr)
            return false;

        while (true)
        {
            CorElementType peek = ELEMENT_TYPE_END;
            if (FAILED(sp.PeekElemType(&peek)))
                return false;
            if (peek != ELEMENT_TYPE_VAR || pSubst == nullptr || pSubst->GetInst().IsNull())
                break;

            IfFailThrow(sp.GetElemType(NULL));
            uint32_t index = 0;
            IfFailThrow(sp.GetData(&index));
            SigPointer inst = pSubst->GetInst();
            for (uint32_t i = 0; i < index; i++)
                IfFailThrow(inst.SkipExactlyOne());
            pModule = pSubst->GetModule();
            pSubst = pSubst->GetNext();
            sp = inst;
        }

        CorElementType et = ELEMENT_TYPE_END;
        IfFailThrow(sp.GetElemType(&et));

        if (et == ELEMENT_TYPE_CLASS || et == ELEMENT_TYPE_VALUETYPE)
        {
            mdToken tk = mdTokenNil;
            IfFailThrow(sp.GetToken(&tk));
            if (!ResolveTokenToTypeDef(pModule, tk, &pOut->pModule, &pOut->typeDef))
                return false;
            pOut->hasSubst = false;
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
                if (th.IsNull() || th.IsTypeDesc() || th.IsCanonicalSubtype())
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
            pOut->subst = Substitution(pModule, sp, pSubst);
            pOut->hasSubst = (argCount > 0);
            return true;
        }

        if (et == ELEMENT_TYPE_INTERNAL)
        {
            TypeHandle th;
            IfFailThrow(sp.GetPointer((void**)&th));
            if (th.IsNull() || th.IsTypeDesc() || th.IsCanonicalSubtype())
                return false;
            MethodTable* mt = th.AsMethodTable();
            pOut->pModule = mt->GetModule();
            pOut->typeDef = mt->GetCl();
            if (mt->HasInstantiation())
            {
                Instantiation inst = mt->GetInstantiation();
                for (DWORD i = 0; i < inst.GetNumArgs(); i++)
                {
                    pInternalStorage->AppendElementType(ELEMENT_TYPE_INTERNAL);
                    pInternalStorage->AppendPointer(inst[i].AsPtr());
                }
                DWORD cb = 0;
                PCCOR_SIGNATURE pBytes = (PCCOR_SIGNATURE)pInternalStorage->GetSignature(&cb);
                pOut->subst = Substitution(mt->GetModule(), SigPointer(pBytes, cb), nullptr);
                pOut->hasSubst = true;
            }
            else
            {
                pOut->hasSubst = false;
            }
            return true;
        }

        return false;
    }

    static bool ResolveTokenOrSpecToMetaType(
        Module* pModule,
        mdToken tk,
        const Substitution* pSubst,
        MetaTypeRef* pOut,
        SigBuilder* pInternalStorage)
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
            return ResolveSigToMetaType(pModule, SigPointer(pSig, cbSig), pSubst, pOut, pInternalStorage);
        }

        if (!ResolveTokenToTypeDef(pModule, tk, &pOut->pModule, &pOut->typeDef))
            return false;
        pOut->hasSubst = false;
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
                cmpState.MethodArgSubst2 = nullptr;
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

    if (pModule->IsSystem())
    {
        // CoreLib defines TypeProjection`2 but does not use GAT attributes on its own types.
        DWORD tdCount = pImport->GetCountWithTokenKind(mdtTypeDef);
        for (DWORD rid = 1; rid <= tdCount; rid++)
        {
            mdTypeDef td = TokenFromRid(rid, mdtTypeDef);
            LPCSTR name = nullptr;
            LPCSTR ns = nullptr;
            if (SUCCEEDED(pImport->GetNameOfTypeDef(td, &name, &ns)) && IsNameMatch(ns, name, kTypeProjectionName))
            {
                projToken = td;
                break;
            }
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
                flags |= kFlagHasExactGenericParamAttr;
            }
            else if (strcmp(name, kAssociatedTypeBindingAttrName) == 0)
            {
                flags |= kFlagHasAssociatedTypeBindingAttr;
            }
        }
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
    if (pModule == nullptr || IsNilToken(ownerToken) || !HasExactGenericParamAttr(pModule))
        return 0;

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

TypeHandle AssociatedType::TryResolveProjectionThrowing(TypeHandle receiver, TypeHandle descriptor, ClassLoadLevel level)
{
    STANDARD_VM_CONTRACT;

    if (receiver.IsNull() || receiver.IsGenericVariable() || receiver.IsCanonicalSubtype() || receiver.IsTypeDesc())
        return TypeHandle();
    if (descriptor.IsNull() || descriptor.IsTypeDesc())
        return TypeHandle();

    MethodTable* receiverMT = receiver.AsMethodTable();
    MethodTable* descMT = descriptor.AsMethodTable();

    const bool cacheable = !receiver.ContainsGenericVariables() && !descriptor.ContainsGenericVariables();
    Module* pCacheModule = nullptr;
    if (cacheable)
    {
        TypeHandle deps[2] = { receiver, descriptor };
        pCacheModule = ClassLoader::ComputeLoaderModuleForFunctionPointer(deps, 2);
        CrstHolder lock(&pCacheModule->m_InstMethodHashTableCrst);
        for (TypeProjectionCacheEntry* entry = pCacheModule->m_typeProjectionCache; entry != nullptr; entry = entry->next)
        {
            if (entry->receiver == receiver && entry->descriptor == descriptor)
            {
                ClassLoader::EnsureLoaded(entry->result, level);
                return entry->result;
            }
        }
    }

    Module* descModule = descMT->GetModule();
    mdTypeDef descDef = descMT->GetCl();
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

    if (cacheable)
    {
        LoaderAllocator* pAllocator = pCacheModule->GetLoaderAllocator();
        TypeHandle deps[3] = { receiver, descriptor, result };
        pAllocator->EnsureInstantiation(ownerMT->GetModule(), Instantiation(deps, 3));

        CrstHolder lock(&pCacheModule->m_InstMethodHashTableCrst);
        for (TypeProjectionCacheEntry* entry = pCacheModule->m_typeProjectionCache; entry != nullptr; entry = entry->next)
        {
            if (entry->receiver == receiver && entry->descriptor == descriptor)
                return entry->result;
        }
        AllocMemTracker amt;
        auto* entry = (TypeProjectionCacheEntry*)(void*)amt.Track(
            pAllocator->GetHighFrequencyHeap()->AllocMem(S_SIZE_T(sizeof(TypeProjectionCacheEntry))));
        entry->receiver = receiver;
        entry->descriptor = descriptor;
        entry->result = result;
        entry->next = pCacheModule->m_typeProjectionCache;
        pCacheModule->m_typeProjectionCache = entry;
        amt.SuppressRelease();
    }

    return result;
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

    // Resolve receiver purely in metadata (never loads MethodTables, avoiding re-entrant CRTP cycles during MethodTableBuilder).
    SigBuilder recvInternalStorage;
    MetaTypeRef recvMeta;
    if (!ResolveSigToMetaType(pProjModule, recvSp, pProjSubst, &recvMeta, &recvInternalStorage))
        return FALSE;

    // Advance caller's signature pointer past TypeProjection<receiver, descriptor>.
    *pHandled = true;
    pProjSig = sp.GetPtr();

    // Parse descriptor: ELEMENT_TYPE_GENERICINST CLASS <descToken> <N> <ifaceArgs...> <selfArg> <gatArgs...>
    CorElementType descEt = ELEMENT_TYPE_END;
    IfFailThrow(descSp.GetElemType(&descEt));
    if (descEt != ELEMENT_TYPE_GENERICINST)
        return FALSE;

    CorElementType descSub = ELEMENT_TYPE_END;
    IfFailThrow(descSp.GetElemType(&descSub));
    Module* descModule = nullptr;
    mdTypeDef descDef = mdTypeDefNil;
    if (descSub == ELEMENT_TYPE_INTERNAL)
    {
        TypeHandle descDefTH;
        IfFailThrow(descSp.GetPointer((void**)&descDefTH));
        if (descDefTH.IsNull() || descDefTH.IsTypeDesc())
            return FALSE;
        descModule = descDefTH.GetModule();
        descDef = descDefTH.GetCl();
    }
    else
    {
        mdToken tkDesc = mdTokenNil;
        IfFailThrow(descSp.GetToken(&tkDesc));
        if (!ResolveTokenToTypeDef(pProjModule, tkDesc, &descModule, &descDef))
            return FALSE;
    }

    mdTypeDef ifaceDef = mdTypeDefNil;
    IfFailThrow(descModule->GetMDImport()->GetNestedClassProps(descDef, &ifaceDef));
    DWORD ifaceArity = CountGenericParams(descModule->GetMDImport(), ifaceDef);

    uint32_t descArgCount = 0;
    IfFailThrow(descSp.GetData(&descArgCount));
    if (ifaceArity == 0 || descArgCount < ifaceArity)
        return FALSE;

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
            nonSelfArgStarts[i] = descSp.GetPtr();
            IfFailThrow(descSp.SkipExactlyOne());
            nonSelfArgEnds[i] = descSp.GetPtr();
        }
    }

    // Skip self arg (position ifaceArity - 1).
    IfFailThrow(descSp.SkipExactlyOne());

    // Capture raw GAT argument signatures (may contain open ELEMENT_TYPE_MVAR!).
    CQuickBytes gatStartStorage, gatEndStorage;
    PCCOR_SIGNATURE* gatStarts = nullptr;
    PCCOR_SIGNATURE* gatEnds = nullptr;
    if (gatArity > 0)
    {
        gatStarts = (PCCOR_SIGNATURE*)gatStartStorage.AllocThrows(gatArity * sizeof(PCCOR_SIGNATURE));
        gatEnds = (PCCOR_SIGNATURE*)gatEndStorage.AllocThrows(gatArity * sizeof(PCCOR_SIGNATURE));
        for (DWORD i = 0; i < gatArity; i++)
        {
            gatStarts[i] = descSp.GetPtr();
            IfFailThrow(descSp.SkipExactlyOne());
            gatEnds[i] = descSp.GetPtr();
        }
    }

    // Search for [AssociatedTypeBinding] purely in metadata:
    // Phase 1: Walk concrete receiver and its base classes (most-derived wins).
    // Note: keep Substitution nodes in an owned vector so chained parent pointers stay valid.
    struct ChainNode
    {
        Module* pModule;
        mdTypeDef typeDef;
        Substitution subst;
        bool hasSubst;
    };
    NewArrayHolder<ChainNode> chainNodes = new ChainNode[64];
    DWORD chainCount = 0;

    auto pushNode = [&](const MetaTypeRef& ref) -> const Substitution*
    {
        if (chainCount >= 64)
            return nullptr;
        chainNodes[chainCount].pModule = ref.pModule;
        chainNodes[chainCount].typeDef = ref.typeDef;
        chainNodes[chainCount].subst = ref.subst;
        chainNodes[chainCount].hasSubst = ref.hasSubst;
        const Substitution* pRes = ref.hasSubst ? &chainNodes[chainCount].subst : nullptr;
        chainCount++;
        return pRes;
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
                    pProjModule, pProjSubst, gatArity, state, &md))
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
            if (!ResolveTokenOrSpecToMetaType(curMod, tkExtends, curSubst, &baseMeta, &recvInternalStorage))
                break;
            curMod = baseMeta.pModule;
            curTd = baseMeta.typeDef;
            curSubst = pushNode(baseMeta);
        }
    }

    // Phase 2: BFS over implemented interfaces (closest derived interface wins first).
    if (ownerModule == nullptr)
    {
        DWORD bfsStart = 0;
        // Enqueue interfaces of all nodes currently in chainNodes (receiver + base classes).
        DWORD initialEnd = chainCount;
        if (IsTdInterface(recvFlags))
        {
            mdMethodDef md = mdMethodDefNil;
            if (FindBindingOnTypeDefMeta(
                    recvMeta.pModule, recvMeta.typeDef, pRecvSubst,
                    descModule, descDef, ifaceArity, nonSelfIfaceArity, nonSelfArgStarts, nonSelfArgEnds,
                    pProjModule, pProjSubst, gatArity, state, &md))
            {
                ownerModule = recvMeta.pModule;
                bindingMethodDef = md;
                pOwnerSubst = pRecvSubst;
            }
        }

        for (DWORD idx = bfsStart; idx < chainCount && ownerModule == nullptr; idx++)
        {
            Module* curMod = chainNodes[idx].pModule;
            mdTypeDef curTd = chainNodes[idx].typeDef;
            const Substitution* curSubst = chainNodes[idx].hasSubst ? &chainNodes[idx].subst : nullptr;

            if (idx >= initialEnd)
            {
                mdMethodDef md = mdMethodDefNil;
                if (FindBindingOnTypeDefMeta(
                        curMod, curTd, curSubst,
                        descModule, descDef, ifaceArity, nonSelfIfaceArity, nonSelfArgStarts, nonSelfArgEnds,
                        pProjModule, pProjSubst, gatArity, state, &md))
                {
                    ownerModule = curMod;
                    bindingMethodDef = md;
                    pOwnerSubst = curSubst;
                    break;
                }
            }

            IMDInternalImport* pImp = curMod->GetMDImport();
            HENUMInternalHolder hIfaces(pImp);
            hIfaces.EnumInit(mdtInterfaceImpl, curTd);
            mdInterfaceImpl ii;
            while (pImp->EnumNext(&hIfaces, &ii) && chainCount < 64)
            {
                mdToken tkIface = mdTokenNil;
                if (FAILED(pImp->GetTypeOfInterfaceImpl(ii, &tkIface)) || IsNilToken(tkIface))
                    continue;
                MetaTypeRef ifaceMeta;
                if (!ResolveTokenOrSpecToMetaType(curMod, tkIface, curSubst, &ifaceMeta, &recvInternalStorage))
                    continue;
                pushNode(ifaceMeta);
            }
        }
    }

    if (ownerModule == nullptr)
        return FALSE;

    PCCOR_SIGNATURE pRetStart = nullptr;
    PCCOR_SIGNATURE pRetEnd = nullptr;
    GetBindingReturnSignatureFromModule(ownerModule, bindingMethodDef, &pRetStart, &pRetEnd);

    AssociatedTypeMethodArgSubst methodSubst;
    methodSubst.pModule = pProjModule;
    methodSubst.pSubst = pProjSubst;
    methodSubst.pParentMethodSubst = pProjMethodSubst;
    methodSubst.count = gatArity;
    methodSubst.pArgStarts = gatStarts;
    methodSubst.pArgEnds = gatEnds;

    MetaSig::CompareState childState = *state;
    if (projIsSide1)
    {
        childState.MethodArgSubst1 = (gatArity > 0) ? &methodSubst : nullptr;
        return MetaSig::CompareElementType(
            pRetStart,
            pOtherSig,
            pRetEnd,
            pOtherEnd,
            ownerModule,
            pOtherModule,
            pOwnerSubst,
            pOtherSubst,
            &childState);
    }
    else
    {
        childState.MethodArgSubst2 = (gatArity > 0) ? &methodSubst : nullptr;
        return MetaSig::CompareElementType(
            pOtherSig,
            pRetStart,
            pOtherEnd,
            pRetEnd,
            pOtherModule,
            ownerModule,
            pOtherSubst,
            pOwnerSubst,
            &childState);
    }
}

#endif // !DACCESS_COMPILE
