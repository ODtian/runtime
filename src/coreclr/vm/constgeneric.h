// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#ifndef __CONSTGENERIC_H__
#define __CONSTGENERIC_H__

#include "typehandle.h"

class ConstGeneric
{
public:
#ifndef DACCESS_COMPILE
    static bool TryDecodeUInt64(TypeHandle th, uint64_t* outValue, bool* outIsNegative);
    static bool TryDecodeBool(TypeHandle th, bool* outValue);
    static bool TryDecodeInt32(TypeHandle th, INT32* outValue);
    static bool TryGetInlineArrayConstLength(PTR_MethodTable pMT, INT32* outLength);
#endif
};

#endif // __CONSTGENERIC_H__
