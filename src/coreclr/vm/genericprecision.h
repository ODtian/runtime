// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#ifndef _GENERICPRECISION_H_
#define _GENERICPRECISION_H_

struct GenericPrecision
{
    DWORD classSlots;
    DWORD slots;
    BYTE bits[1];

    bool IsExact(DWORD slot) const { return slot < slots && (bits[slot / 8] & (1u << (slot % 8))) != 0; }
    static GenericPrecision *Lookup(Module *module, mdToken owner);
#ifndef DACCESS_COMPILE
    static GenericPrecision *Ensure(Module *module, mdToken owner);
    static BOOL SatisfiesRules(Module *module, mdToken owner, const SigTypeContext *context, TypeHandle result = TypeHandle());
#endif
};
#endif
