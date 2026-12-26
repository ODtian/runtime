// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#ifndef __ASSOCIATEDTYPE_H__
#define __ASSOCIATEDTYPE_H__

#include "siginfo.hpp"

struct TypeProjectionCacheEntry
{
    TypeHandle receiver;
    TypeHandle descriptor;
    TypeHandle result;
    TypeProjectionCacheEntry* next;
};

struct ExactGenericParamEntry
{
    mdToken ownerToken;
    uint64_t mask;
};

struct ExactGenericParamTable
{
    uint32_t count;
    ExactGenericParamEntry entries[1];
};

class AssociatedType
{
public:
    static bool HasExactGenericParamAttr(Module* pModule);
    static bool HasAssociatedTypeBindingAttr(Module* pModule);
    static mdToken GetTypeProjectionToken(Module* pModule);

    static uint64_t GetExactGenericParamMask(Module* pModule, mdToken ownerToken);
    static bool TypeHandleInvolvesExactGenericParam(TypeHandle th);
    static bool InstantiationInvolvesExactGenericParam(Instantiation inst);
    static bool CallerMethodDefersOpenConstraintChecks(MethodDesc* pCallerForSecurity);

    static bool IsTypeProjectionToken(ModuleBase* pModule, mdToken token);
    static bool IsTypeProjectionSig(ModuleBase* pModule, PCCOR_SIGNATURE pSig, PCCOR_SIGNATURE pEndSig);
    static bool IsTypeProjectionSig(ModuleBase* pModule, SigPointer sig);

#ifndef DACCESS_COMPILE
    static TypeHandle TryResolveProjectionThrowing(
        TypeHandle receiver,
        TypeHandle descriptor,
        ClassLoadLevel level,
        ClassLoader::LoadTypesFlag fLoadTypes = ClassLoader::LoadTypes);

    static bool SignatureContainsTypeProjection(Module* pModule, SigPointer sig, bool isLocalSig);
    static bool TypeSigContainsTypeProjection(Module* pModule, PCCOR_SIGNATURE pSig, ULONG cbSig);
    static bool MethodSpecContainsTypeProjection(Module* pModule, PCCOR_SIGNATURE pMethodSpec, ULONG cbMethodSpec);
    static void NormalizeJitSignature(Module* pModule, SigPointer sig, const SigTypeContext* pTypeContext, bool isLocalSig, SigBuilder* pOut);

    static BOOL CompareTypeProjection(
        PCCOR_SIGNATURE& pProjSig,
        PCCOR_SIGNATURE pProjEnd,
        ModuleBase* pProjModule,
        const Substitution* pProjSubst,
        const AssociatedTypeMethodArgSubst* pProjMethodSubst,
        bool projIsSide1,
        PCCOR_SIGNATURE& pOtherSig,
        PCCOR_SIGNATURE pOtherEnd,
        ModuleBase* pOtherModule,
        const Substitution* pOtherSubst,
        MetaSig::CompareState* state,
        bool* pHandled);
#endif

private:
    static uint64_t GetDeclaredGenericMask(Module* pModule, mdToken ownerToken);
    static void EnsureModuleScanned(Module* pModule);
};

#endif // __ASSOCIATEDTYPE_H__
