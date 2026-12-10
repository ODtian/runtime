// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#include "common.h"
#include "constgeneric.h"
#include "wellknownattributes.h"

#ifndef DACCESS_COMPILE

namespace
{
    constexpr uint32_t kMaxConstDecodeDepth = 32;
    constexpr const char* kCompilerServicesNs = "System.Runtime.CompilerServices";

    static bool GetCoreLibCarrierName(MethodTable* pMT, LPCSTR* pName)
    {
        CONTRACTL
        {
            NOTHROW;
            GC_NOTRIGGER;
            MODE_ANY;
        }
        CONTRACTL_END;

        if (pMT == nullptr || !pMT->IsValueType() || pMT->IsArray())
            return false;

        Module* pModule = pMT->GetModule();
        if (pModule == nullptr || !pModule->IsSystem())
            return false;

        IMDInternalImport* pImport = pModule->GetMDImport();
        if (pImport == nullptr)
            return false;

        LPCSTR szName = nullptr;
        LPCSTR szNamespace = nullptr;
        if (FAILED(pImport->GetNameOfTypeDef(pMT->GetCl(), &szName, &szNamespace)))
            return false;

        if (szName == nullptr || szNamespace == nullptr || strcmp(szNamespace, kCompilerServicesNs) != 0)
            return false;

        *pName = szName;
        return true;
    }

    static bool TryDecodeHexDigit(MethodTable* pMT, uint64_t* outDigit)
    {
        CONTRACTL
        {
            NOTHROW;
            GC_NOTRIGGER;
            MODE_ANY;
        }
        CONTRACTL_END;

        if (pMT == nullptr || pMT->HasInstantiation())
            return false;

        LPCSTR szName = nullptr;
        if (!GetCoreLibCarrierName(pMT, &szName))
            return false;

        if (strncmp(szName, "ConstHex", 8) != 0 || szName[8] == '\0' || szName[9] != '\0')
            return false;

        char ch = szName[8];
        if (ch >= '0' && ch <= '9')
        {
            *outDigit = static_cast<uint64_t>(ch - '0');
            return true;
        }
        if (ch >= 'A' && ch <= 'F')
        {
            *outDigit = static_cast<uint64_t>(10 + (ch - 'A'));
            return true;
        }

        return false;
    }

    static bool TryDecodeMagnitude(TypeHandle th, uint32_t depth, uint64_t* outValue)
    {
        CONTRACTL
        {
            NOTHROW;
            GC_NOTRIGGER;
            MODE_ANY;
        }
        CONTRACTL_END;

        if (depth > kMaxConstDecodeDepth || th.IsNull() || th.IsTypeDesc())
            return false;

        MethodTable* pMT = th.AsMethodTable();
        if (pMT == nullptr || !pMT->IsValueType())
            return false;

        if (!pMT->HasInstantiation())
        {
            return TryDecodeHexDigit(pMT, outValue);
        }

        if (pMT->GetNumGenericArgs() != 2)
            return false;

        LPCSTR szName = nullptr;
        if (!GetCoreLibCarrierName(pMT, &szName) || strcmp(szName, "ConstCat`2") != 0)
            return false;

        Instantiation inst = pMT->GetInstantiation();
        uint64_t high = 0;
        uint64_t low = 0;
        if (!TryDecodeMagnitude(inst[0], depth + 1, &high))
            return false;

        if (high == 0 || (high & 0xF000000000000000ULL) != 0)
            return false;

        TypeHandle lowType = inst[1];
        if (lowType.IsNull() || lowType.IsTypeDesc() || !TryDecodeHexDigit(lowType.AsMethodTable(), &low))
            return false;

        *outValue = (high << 4) | low;
        return true;
    }
}

bool ConstGeneric::TryDecodeUInt64(TypeHandle th, uint64_t* outValue, bool* outIsNegative)
{
    CONTRACTL
    {
        NOTHROW;
        GC_NOTRIGGER;
        MODE_ANY;
    }
    CONTRACTL_END;

    if (outValue == nullptr || outIsNegative == nullptr || th.IsNull() || th.IsTypeDesc())
        return false;

    MethodTable* pMT = th.AsMethodTable();
    if (pMT == nullptr || !pMT->IsValueType())
        return false;

    if (pMT->GetNumGenericArgs() == 1)
    {
        LPCSTR szName = nullptr;
        if (!GetCoreLibCarrierName(pMT, &szName) || strcmp(szName, "ConstNeg`1") != 0)
            return false;

        uint64_t mag = 0;
        if (!TryDecodeMagnitude(pMT->GetInstantiation()[0], 1, &mag) || mag == 0)
            return false;

        *outValue = mag;
        *outIsNegative = true;
        return true;
    }

    *outIsNegative = false;
    return TryDecodeMagnitude(th, 0, outValue);
}

bool ConstGeneric::TryDecodeBool(TypeHandle th, bool* outValue)
{
    CONTRACTL
    {
        NOTHROW;
        GC_NOTRIGGER;
        MODE_ANY;
    }
    CONTRACTL_END;

    if (outValue == nullptr || th.IsNull() || th.IsTypeDesc())
        return false;

    MethodTable* pMT = th.AsMethodTable();
    if (pMT == nullptr || pMT->HasInstantiation())
        return false;

    LPCSTR szName = nullptr;
    if (!GetCoreLibCarrierName(pMT, &szName))
        return false;

    if (strcmp(szName, "ConstBoolFalse") == 0)
    {
        *outValue = false;
        return true;
    }
    if (strcmp(szName, "ConstBoolTrue") == 0)
    {
        *outValue = true;
        return true;
    }

    return false;
}

bool ConstGeneric::TryDecodeInt32(TypeHandle th, INT32* outValue)
{
    CONTRACTL
    {
        NOTHROW;
        GC_NOTRIGGER;
        MODE_ANY;
    }
    CONTRACTL_END;

    if (outValue == nullptr)
        return false;

    uint64_t raw = 0;
    bool isNegative = false;
    if (!TryDecodeUInt64(th, &raw, &isNegative))
        return false;

    if (isNegative)
    {
        if (raw > 0x80000000ULL)
            return false;
        *outValue = static_cast<INT32>(0ULL - raw);
        return true;
    }

    if (raw > 0x7FFFFFFFULL)
        return false;
    *outValue = static_cast<INT32>(raw);
    return true;
}

bool ConstGeneric::TryGetInlineArrayConstLength(PTR_MethodTable pMT, INT32* outLength)
{
    STANDARD_VM_CONTRACT;

    if (pMT == nullptr || outLength == nullptr || !pMT->IsValueType() || pMT->ContainsGenericVariables())
        return false;

    const void* pVal = nullptr;
    ULONG cbVal = 0;
    HRESULT hr = pMT->GetCustomAttribute(
        WellKnownAttribute::InlineArrayConstAttribute,
        &pVal,
        &cbVal);

    if (hr != S_OK || pVal == nullptr || cbVal < (sizeof(INT32) + 2))
        return false;

    INT32 paramIndex = GET_UNALIGNED_VAL32(reinterpret_cast<const BYTE*>(pVal) + 2);
    if (paramIndex < 0 || static_cast<DWORD>(paramIndex) >= pMT->GetNumGenericArgs())
        return false;

    INT32 repeat = 0;
    if (!TryDecodeInt32(pMT->GetInstantiation()[paramIndex], &repeat) || repeat <= 0)
        return false;

    *outLength = repeat;
    return true;
}
#endif // !DACCESS_COMPILE
