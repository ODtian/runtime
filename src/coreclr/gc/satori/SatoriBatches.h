// Licensed under the MIT license.
#pragma once

class SatoriRegion;
class SatoriObject;
class SatoriHeap;
class SatoriAllocationContext;
struct ReleaseArea;
struct ThreadLocalRootCache;
struct ThreadLocalStayRuns;

class SatoriBatches
{
public:
    static void Initialize(SatoriHeap* heap);
    static SatoriObject* ReserveTail(SatoriRegion* region, SatoriAllocationContext* context,
        size_t size, size_t reserved, bool shared);
    static SatoriObject* ReserveLargeTail(SatoriRegion* region, size_t size);
    static void Close(SatoriRegion* region);
    static void CollectLocal(SatoriRegion* region, ThreadLocalRootCache* roots, ThreadLocalStayRuns* runs);
private:
    static void CompactTail(SatoriRegion* region, ThreadLocalRootCache* roots, ThreadLocalStayRuns* runs);
    static size_t ReserveHigh(SatoriRegion* region, size_t amount, SatoriAllocationContext* context);
    static void RelocateInterior(SatoriRegion* region);
};
