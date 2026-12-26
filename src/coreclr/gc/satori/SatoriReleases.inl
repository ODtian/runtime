// A watch refers to the start bit in Satori's mark bitmap. There is no
// managed pointer in the index. Sweeping intersects bitmaps and publishes
// changed pages. The device enumerates IDs after the pause.
#ifndef SATORI_RELEASES_INL
#define SATORI_RELEASES_INL

#include "SatoriLock.h"

struct SatoriReleasePage;
struct SatoriReleaseQueue
{
    SatoriReleasePage* head = nullptr;
    SatoriLock gate;
    SatoriReleasePage* pages = nullptr;

    static SatoriReleasePage* Closed() { return (SatoriReleasePage*)1; }
};

struct SatoriReleaseEntry
{
    static constexpr uint32_t EXTERNAL = 127;
    uint32_t bit : 18;    // offset in 8-byte units within the 2 MiB region
    uint32_t index : 6;   // row in the block
    uint32_t link : 7;    // 0 ends the list, 1..64 address a local row
    uint32_t separate : 1; // id differs from the block's first id plus index
    SatoriReleaseEntry* Next();
    void SetNext(SatoriReleaseEntry* row);
};

// Entries move between regions without changing addresses. Reserve them in
// small native blocks. A long-lived registration can retain just its block,
// not the device's high-water allocation.
struct SatoriReleaseBlock
{
    static const int32_t SIZE = 64;
    SatoriReleaseEntry entries[SIZE];
    const uint64_t first;
    int32_t references = SIZE;
    SatoriReleaseEntry* external[SIZE];
    uint64_t numbers[SIZE];

    explicit SatoriReleaseBlock(uint64_t id) : first(id) {}
    static_assert(SIZE <= 64, "index capacity");
    static_assert(Satori::REGION_SIZE_GRANULARITY == (1 << 18) * sizeof(size_t), "position capacity");

    static SatoriReleaseBlock* Containing(SatoriReleaseEntry* entry)
    {
        return (SatoriReleaseBlock*)(entry - entry->index);
    }
    void Drop(int32_t n = 1)
    {
        if (Interlocked::ExchangeAdd(&references, -n) == n) delete this;
    }
};

static_assert(sizeof(SatoriReleaseEntry) == sizeof(uint32_t), "entry layout");
static_assert(offsetof(SatoriReleaseBlock, entries) == 0, "the entries start the block");

// Consecutive allocations in a region usually share a block. Only a
// link to a different block needs to touch the pointer array.
inline SatoriReleaseEntry* SatoriReleaseEntry::Next()
{
    if (!link) return nullptr;
    if (link != EXTERNAL) return this - index + (link - 1);
    return SatoriReleaseBlock::Containing(this)->external[index];
}

inline void SatoriReleaseEntry::SetNext(SatoriReleaseEntry* row)
{
    if (!row)
    {
        link = 0;
        return;
    }
    auto* block = SatoriReleaseBlock::Containing(this);
    size_t delta = (size_t)row - (size_t)block;
    if (delta < sizeof(block->entries))
    {
        link = (uint32_t)(delta / sizeof(SatoriReleaseEntry)) + 1;
        return;
    }
    block->external[index] = row;
    link = EXTERNAL;
}

struct SatoriReleaseMap
{
    SatoriLock gate;
    SatoriReleasePage* pages = nullptr;
    int32_t references = 1;

    SatoriReleasePage* For(SatoriReleaseQueue* queue, bool create);
    void Drop()
    {
        if (Interlocked::Decrement(&references) == 0) delete this;
    }
};

// Each region can serve independent queues. Only the affected 4 KiB
// address ranges need to be visited when the consumer asks for releases.
struct SatoriReleasePage
{
    static const size_t WORDS = Satori::REGION_SIZE_GRANULARITY / 512;
    static const size_t BLOCKS = WORDS / 8;
    static_assert(WORDS == 4096, "Expected a 2 MiB region");
    SatoriReleaseQueue* queue;
    SatoriReleaseMap* map;
    SatoriReleasePage* next;
    SatoriReleasePage* readyNext = nullptr;
    // The queue can close while clients still refer to their objects.
    // Link pages, not objects, so closing can retire every watch immediately.
    SatoriReleasePage* deviceNext = nullptr;
    SatoriReleasePage** deviceLink = nullptr;
    SatoriReleaseEntry* ready = nullptr;
    bool published = false;
    bool detached = false;
    SatoriReleaseBlock* current = nullptr;
    uint32_t index = 0;
    uint32_t count = 0;
    uint32_t firstBit = UINT32_MAX;
    uint32_t limitBit = 0;
    size_t dirty[BLOCKS / 64] = {};
    struct Bitmap
    {
        alignas(16) size_t alive[WORDS] = {};
        SatoriReleaseEntry* entries[BLOCKS] = {};
    };
    Bitmap* bits = nullptr;
    SatoriReleaseEntry* sparse = nullptr;

    // A few watches share a list. Grow it once the entries would otherwise
    // span more than two blocks. The nodes and their IDs stay in place.
    bool Reserve(uint32_t incoming)
    {
        if (bits || count + incoming <= 2 * SatoriReleaseBlock::SIZE) return true;
        auto* index = new (nothrow) Bitmap;
        if (!index) return false;
        while (sparse)
        {
            auto* entry = sparse;
            sparse = entry->Next();
            uint32_t bit = entry->bit;
            entry->SetNext(index->entries[bit >> 9]);
            index->entries[bit >> 9] = entry;
            index->alive[bit >> 6] |= (size_t)1 << (bit & 63);
        }
        bits = index;
        return true;
    }

    SatoriReleaseEntry*& Head(size_t block)
    {
        return bits ? bits->entries[block] : sparse;
    }

    SatoriReleasePage(SatoriReleaseQueue* q, SatoriReleaseMap* m) : queue(q), map(m), next(m->pages)
    {
        deviceLink = &q->pages;
        deviceNext = q->pages;
        if (deviceNext) deviceNext->deviceLink = &deviceNext;
        q->pages = this;
    }

    SatoriReleaseEntry* NewEntry(uint64_t id)
    {
        if (!current)
        {
            current = new (nothrow) SatoriReleaseBlock(id);
            if (!current) return nullptr;
            index = 0;
        }
        auto* value = &current->entries[index];
        value->index = index;
        value->separate = id != current->first + index;
        if (value->separate) current->numbers[index] = id;
        if (++index == SatoriReleaseBlock::SIZE) current = nullptr;
        return value;
    }

    ~SatoriReleasePage()
    {
        if (current) current->Drop(SatoriReleaseBlock::SIZE - (int32_t)index);
        if (count)
        {
            for (size_t i = 0; i < (bits ? BLOCKS : 1); ++i)
            {
                auto*& head = Head(i);
                while (head)
                {
                    SatoriReleaseEntry* entry = head;
                    head = entry->Next();
                    SatoriReleaseBlock::Containing(entry)->Drop();
                }
            }
        }
        delete bits;
        while (ready)
        {
            SatoriReleaseEntry* entry = ready;
            ready = entry->Next();
            SatoriReleaseBlock::Containing(entry)->Drop();
        }
    }

    // Always called under map->gate. A null link means Close already
    // took ownership, including a reference to the map.
    void Retire()
    {
        {
            SatoriLockHolder hold(&queue->gate);
            if (!deviceLink) return;
            *deviceLink = deviceNext;
            if (deviceNext) deviceNext->deviceLink = deviceLink;
        }
        delete this;
    }

    // The region lock protects both the page contents and publication.
    // A queued page keeps its map alive after the region has been recycled.
    void Publish()
    {
        if (published) return;
        do
        {
            readyNext = VolatileLoad(&queue->head);
            if (readyNext == SatoriReleaseQueue::Closed()) return;
        } while (Interlocked::CompareExchangePointer(&queue->head, this, readyNext) != readyNext);
        Interlocked::Increment(&map->references);
        published = true;
    }

    template<typename Predicate>
    void Extract(SatoriReleaseEntry*& head, Predicate dead)
    {
        SatoriReleaseEntry* previous = nullptr;
        auto* entry = head;
        while (entry)
        {
            auto* next = entry->Next();
            if (dead(entry->bit))
            {
                if (previous) previous->SetNext(next);
                else head = next;
                entry->SetNext(ready);
                ready = entry;
                --count;
            }
            else previous = entry;
            entry = next;
        }
    }

    void CaptureSparse(const size_t* marks, const SatoriRegion::SatoriReleaseGap* gaps, int n, size_t suffix)
    {
        Extract(sparse, [&](uint32_t bit)
        {
            if (bit >= suffix)
                return (marks[bit >> 6] & ((size_t)1 << (bit & 63))) == 0;
            for (int i = 0; i < n && gaps[i].first <= bit; ++i)
                if (bit < gaps[i].limit) return true;
            return false;
        });
        if (ready) Publish();
    }

    void Capture(const size_t* marks, size_t first)
    {
        size_t* alive = bits->alive;
        if (!count || first >= limitBit) return;
        first = max(first, (size_t)firstBit);
        size_t found = 0;
        size_t offset = first & 63;
        first >>= 6;
        if (offset)
        {
            size_t dead = alive[first] & ~marks[first] & (SIZE_MAX << offset);
            if (dead)
            {
                alive[first] ^= dead;
                dirty[first >> 9] |= (size_t)1 << ((first >> 3) & 63);
                found = 1;
            }
            ++first;
        }
        if (first % 8)
        {
            for (; first % 8; ++first)
            {
                if (alive[first] & ~marks[first])
                {
                    alive[first] &= marks[first];
                    dirty[first >> 9] |= (size_t)1 << ((first >> 3) & 63);
                    found = 1;
                }
            }
        }
        for (size_t block = first / 8; block < (limitBit + 511u) / 512u; ++block)
        {
            size_t i = block * 8;
#if defined(HOST_AMD64)
            auto a = (__m128i*)(alive + i);
            auto b = (const __m128i*)(marks + i);
            __m128i a0 = _mm_load_si128(a), a1 = _mm_load_si128(a + 1);
            __m128i a2 = _mm_load_si128(a + 2), a3 = _mm_load_si128(a + 3);
            __m128i d0 = _mm_andnot_si128(_mm_load_si128(b), a0);
            __m128i d1 = _mm_andnot_si128(_mm_load_si128(b + 1), a1);
            __m128i d2 = _mm_andnot_si128(_mm_load_si128(b + 2), a2);
            __m128i d3 = _mm_andnot_si128(_mm_load_si128(b + 3), a3);
            __m128i dead = _mm_or_si128(_mm_or_si128(d0, d1), _mm_or_si128(d2, d3));
            if (_mm_movemask_epi8(_mm_cmpeq_epi8(dead, _mm_setzero_si128())) == 0xffff) continue;
            _mm_store_si128(a, _mm_xor_si128(a0, d0));
            _mm_store_si128(a + 1, _mm_xor_si128(a1, d1));
            _mm_store_si128(a + 2, _mm_xor_si128(a2, d2));
            _mm_store_si128(a + 3, _mm_xor_si128(a3, d3));
#else
            size_t change = 0;
            for (size_t j = 0; j < 8; ++j)
                change |= alive[i+j] & ~marks[i+j];
            if (!change) continue;
            for (size_t j = 0; j < 8; ++j)
                alive[i+j] &= marks[i+j];
#endif
            dirty[block >> 6] |= (size_t)1 << (block & 63);
            found = 1;
        }
        if (found) Publish();
    }

    void ClearGap(uint32_t first, uint32_t end)
    {
        size_t* alive = bits->alive;
        first = max(first, firstBit);
        end = min(end, limitBit);
        if (first >= end) return;
        for (uint32_t i = first >> 6; i <= (end - 1) >> 6; ++i)
        {
            size_t selected = alive[i];
            if (i == (first >> 6)) selected &= SIZE_MAX << (first & 63);
            if (i == ((end - 1) >> 6) && (end & 63)) selected &= SIZE_MAX >> (64 - (end & 63));
            if (selected)
            {
                alive[i] ^= selected;
                dirty[i >> 9] |= (size_t)1 << ((i >> 3) & 63);
                Publish();
            }
        }
    }

    void Detach()
    {
        detached = true;
        if (count)
        {
            if (bits) memset(dirty, 0xff, sizeof(dirty));
            else dirty[0] = 1;
            Publish();
        }
        if (!published) Retire();
    }

    bool Has(uint32_t bit)
    {
        if (bits) return (bits->alive[bit >> 6] & ((size_t)1 << (bit & 63))) != 0;
        for (auto* entry = sparse; entry; entry = entry->Next())
            if (entry->bit == bit) return true;
        return false;
    }

    void Harvest(size_t block)
    {
        size_t flag = (size_t)1 << (block & 63);
        if (!(dirty[block >> 6] & flag)) return;
        dirty[block >> 6] &= ~flag;
        Extract(Head(block), [this](uint32_t bit) { return detached || !Has(bit); });
    }

    void Put(uint32_t bit, SatoriReleaseEntry* entry)
    {
        size_t block = bit >> 9;
        // The old object at this address may already be dead, even if
        // its device has not read the notification yet.
        Harvest(block);
        _ASSERTE(!Has(bit));
        firstBit = min(firstBit, bit);
        limitBit = max(limitBit, bit + 1);
        entry->bit = bit;
        auto*& head = Head(block);
        entry->SetNext(head);
        head = entry;
        if (bits) bits->alive[bit >> 6] |= (size_t)1 << (bit & 63);
        ++count;
    }

    SatoriReleaseEntry* Take(uint32_t bit)
    {
        if (bits && !Has(bit)) return nullptr;
        auto*& head = Head(bit >> 9);
        auto* entry = head;
        SatoriReleaseEntry* previous = nullptr;
        while (entry && entry->bit != bit)
        {
            previous = entry;
            entry = entry->Next();
        }
        if (!entry) return nullptr;
        if (previous) previous->SetNext(entry->Next());
        else head = entry->Next();
        if (bits) bits->alive[bit >> 6] &= ~((size_t)1 << (bit & 63));
        --count;
        return entry;
    }

    // Only called with the region lock held. Once detached all remaining
    // registrations are dead, including those left behind by evacuation.
    bool Read(uint64_t* ids, int32_t& filled, int32_t capacity)
    {
        for (size_t i = 0; i < BLOCKS / 64; ++i)
        {
            for (;;)
            {
                while (ready)
                {
                    if (filled == capacity) return true;
                    SatoriReleaseBlock* block = SatoriReleaseBlock::Containing(ready);
                    int32_t start = filled;
                    do
                    {
                        SatoriReleaseEntry* entry = ready;
                        ready = entry->Next();
                        ids[filled++] = entry->separate ? block->numbers[entry->index] : block->first + entry->index;
                    } while (ready && filled < capacity && SatoriReleaseBlock::Containing(ready) == block);
                    block->Drop(filled - start);
                }
                if (!dirty[i]) break;
                DWORD bit;
                BitScanForward64(&bit, dirty[i]);
                Harvest((i << 6) + bit);
            }
        }
        return false;
    }
};

SatoriReleasePage* SatoriReleaseMap::For(SatoriReleaseQueue* q, bool create)
{
    for (SatoriReleasePage* p = pages; p; p = p->next)
        if (p->queue == q) return p;
    if (!create) return nullptr;
    SatoriLockHolder hold(&q->gate);
    if (VolatileLoad(&q->head) == SatoriReleaseQueue::Closed()) return nullptr;
    SatoriReleasePage* page = new (nothrow) SatoriReleasePage(q, this);
    if (page) pages = page;
    return page;
}

extern "C" SatoriReleaseQueue* SatoriCreateReleases()
{
    return new (nothrow) SatoriReleaseQueue();
}

// Creation, read and close are serialized by the device. A mutator can be
// in preemptive mode while an unrelated collection processes the same page.
extern "C" void SatoriCloseReleases(SatoriReleaseQueue* q)
{
    SatoriReleasePage* list;
    {
        SatoriLockHolder hold(&q->gate);
        Interlocked::ExchangePointer(&q->head, SatoriReleaseQueue::Closed());
        list = q->pages;
        q->pages = nullptr;
        for (auto* p = list; p; p = p->deviceNext)
        {
            p->deviceLink = nullptr;
            Interlocked::Increment(&p->map->references);
        }
    }

    // Never acquire a region lock under the queue lock. A concurrent
    // sweep may have detached the page between the two critical sections.
    while (list)
    {
        auto* p = list;
        list = p->deviceNext;
        auto* map = p->map;
        {
            SatoriLockHolder hold(&map->gate);
            if (!p->detached)
            {
                auto** link = &map->pages;
                while (*link != p) link = &(*link)->next;
                *link = p->next;
            }
        }
        bool published = p->published;
        delete p;
        if (published) map->Drop();
        map->Drop();
    }
    delete q;
}

// SuppressGCTransition is safe only for this bounded, non-blocking load.
extern "C" int32_t SatoriHasReleases(SatoriReleaseQueue* q)
{
    return VolatileLoad(&q->head) != nullptr;
}

extern "C" int32_t SatoriReadReleases(SatoriReleaseQueue* q, uint64_t* ids, int32_t capacity)
{
    int32_t n = 0;
    while (n < capacity)
    {
        auto* p = VolatileLoad(&q->head);
        if (!p) break;
        if (Interlocked::CompareExchangePointer(&q->head, p->readyNext, p) != p)
            continue;
        auto* map = p->map;
        {
            SatoriLockHolder hold(&map->gate);
            p->published = false;
            if (p->Read(ids, n, capacity)) p->Publish();
            else if (p->detached) p->Retire();
        }
        map->Drop();
    }
    return n;
}

SatoriReleaseMap* SatoriRegion::GetReleaseMap()
{
    auto* map = VolatileLoad(&m_releaseMap);
    if (map) return map;
    map = new (nothrow) SatoriReleaseMap();
    if (!map) return nullptr;
    auto* other = Interlocked::CompareExchangePointer(&m_releaseMap, map, (SatoriReleaseMap*)nullptr);
    if (other)
    {
        delete map;
        return other;
    }
    return map;
}

// The pinned interior address is the first byte following the MethodTable.
// It is valid for the duration of the call. Nothing is written to the object.
extern "C" int32_t SatoriWatchRelease(SatoriReleaseQueue* q, uint8_t* data, uint64_t id)
{
    auto* object = (SatoriObject*)(data - sizeof(size_t));
    auto* region = object->ContainingRegion();
    auto* map = region->GetReleaseMap();
    if (!map) return 0;
    SatoriLockHolder hold(&map->gate);
    auto* page = map->For(q, true);
    if (!page || !page->Reserve(1)) return 0;
    auto* entry = page->NewEntry(id);
    if (!entry) return 0;
    page->Put((uint32_t)((object->Start() - region->Start()) >> 3), entry);
    return 1;
}

extern "C" int32_t SatoriCancelRelease(uint8_t* data)
{
    auto* object = (SatoriObject*)(data - sizeof(size_t));
    auto* region = object->ContainingRegion();
    return region->CancelRelease(object->Start());
}

int32_t SatoriRegion::CancelRelease(size_t address)
{
    auto* map = VolatileLoad(&m_releaseMap);
    if (!map) return 0;
    SatoriLockHolder hold(&map->gate);
    uint32_t bit = (uint32_t)((address - Start()) >> 3);
    for (auto* page = map->pages; page; page = page->next)
    {
        if (auto* entry = page->Take(bit))
        {
            SatoriReleaseBlock::Containing(entry)->Drop();
            return 1;
        }
    }
    return 0;
}

// Small numbers of holes fit in the stack buffer. Process a denser suffix
// with a single bitmap intersection. Only one lock acquisition per region.
void SatoriRegion::CaptureReleases(const SatoriReleaseGap* gaps, int count, size_t suffix)
{
    auto* map = VolatileLoad(&m_releaseMap);
    SatoriLockHolder hold(&map->gate);
    auto** link = &map->pages;
    while (*link)
    {
        auto* page = *link;
        bool detach = (!page->count && !page->published) ||
            VolatileLoad(&page->queue->head) == SatoriReleaseQueue::Closed();
        if (!page->bits && !detach)
        {
            // Only the escape-tracking sweep consumes marks on the fly.
            // With an intact bitmap a sparse lookup needs no gap search.
            page->CaptureSparse(m_bitmap, gaps, count, IsEscapeTracking() ? suffix : 0);
            link = &page->next;
            continue;
        }
        for (int i = 0; i < count && !detach; ++i)
        {
            auto range = gaps[i];
            if (range.first <= page->firstBit && range.limit >= page->limitBit)
                detach = true;
            else
                page->ClearGap(range.first, range.limit);
        }

        if (detach)
        {
            *link = page->next;
            page->Detach();
        }
        else
        {
            // SkipUnmarkedAndClear also cleared the marked object just
            // after the last gap. Start the intersection one bit beyond it.
            if (suffix < page->limitBit) page->Capture(m_bitmap, suffix);
            link = &page->next;
        }
    }
}

// A cancelled watch or a closed device can leave an empty page until
// the next collection. Under the region lock, discard idle pages and
// keep an already published page available to its consumer. The caller
// owns the region for sweeping, local compaction or evacuation.
bool SatoriRegion::HasReleaseEntries()
{
    auto* map = VolatileLoad(&m_releaseMap);
    SatoriLockHolder hold(&map->gate);
    auto** link = &map->pages;
    while (*link)
    {
        auto* page = *link;
        if (page->count) return true;
        if (page->published)
        {
            link = &page->next;
            continue;
        }
        *link = page->next;
        page->Retire();
    }
    return false;
}

void SatoriRegion::DetachReleases()
{
    auto* map = m_releaseMap;
    m_releaseMap = nullptr;
    {
        SatoriLockHolder hold(&map->gate);
        while (map->pages)
        {
            auto* p = map->pages;
            map->pages = p->next;
            p->Detach();
        }
    }
    map->Drop();
}

bool SatoriRegion::PrepareReleases(SatoriRegion* source)
{
    auto* from = source->m_releaseMap;
    SatoriLockHolder holdFrom(&from->gate);
    if (!from->pages) return true;
    auto* to = GetReleaseMap();
    if (!to) return false;
    SatoriLockHolder holdTo(&to->gate);
    for (auto* p = from->pages; p; p = p->next)
    {
        if (!p->count) continue;
        auto* page = to->For(p->queue, true);
        if (page)
        {
            if (!page->Reserve(p->count)) return false;
        }
        else if (VolatileLoad(&p->queue->head) != SatoriReleaseQueue::Closed()) return false;
    }
    return true;
}

// A source is evacuated as a whole or kept intact. Use its existing
// forwarding addresses only after the copy succeeded. No registration
// lookup, locking or bookkeeping in the collector's object copy loop.
void SatoriRegion::RelocateReleases()
{
    auto* sourceMap = m_releaseMap;
    SatoriLockHolder holdFrom(&sourceMap->gate);
    SatoriReleaseMap* destination = nullptr;
    for (auto* p = sourceMap->pages; p; p = p->next)
    {
        if (!p->count) continue;
        SatoriReleasePage* to = nullptr;
        size_t last = p->bits ? (p->limitBit - 1) >> 9 : 0;
        for (size_t block = p->bits ? p->firstBit >> 9 : 0; block <= last; ++block)
        {
            auto* entry = p->Head(block);
            SatoriReleaseEntry* previous = nullptr;
            while (entry)
            {
                auto* next = entry->Next();
                uint32_t bit = entry->bit;
                auto* old = (SatoriObject*)(Start() + ((size_t)bit << 3));
                // An unconsumed ID can refer to an earlier occupant of the
                // same address. A mark alone is not proof it survived.
                if ((p->bits && !p->Has(bit)) || !IsMarked(old))
                {
                    previous = entry;
                    entry = next;
                    continue;
                }
                SatoriObject* copy = old->RelocatedToUnchecked();
                SatoriRegion* target = copy->ContainingRegion();
                if (!to || destination != target->m_releaseMap)
                {
                    if (destination) destination->gate.Leave();
                    destination = target->m_releaseMap;
                    destination->gate.Enter();
                    to = destination->For(p->queue, false);
                    if (!to)
                    {
                        // Device closed between reserving the destination
                        // and committing the copy. Close owns the source IDs.
                        _ASSERTE(VolatileLoad(&p->queue->head) == SatoriReleaseQueue::Closed());
                        break;
                    }
                }
                if (previous) previous->SetNext(next);
                else p->Head(block) = next;
                --p->count;
                to->Put((uint32_t)((copy->Start() - target->Start()) >> 3), entry);
                entry = next;
            }
        }
    }
    if (destination) destination->gate.Leave();
}

// A local slide is different. The old bytes are overwritten by memmove.
// Walk in increasing order so overlapping source and destination are safe.
void SatoriRegion::SlideReleases(size_t from, size_t to, size_t bytes)
{
    auto* sourceMap = m_releaseMap;
    SatoriLockHolder holdFrom(&sourceMap->gate);
    uint32_t start = (uint32_t)((from - Start()) >> 3);
    uint32_t end = start + (uint32_t)(bytes >> 3);
    uint32_t dst = (uint32_t)((to - Start()) >> 3);
    for (auto* p = sourceMap->pages; p; p = p->next)
    {
        if (!p->count) continue;
        if (!p->bits)
        {
            for (auto* e = p->sparse; e; e = e->Next())
                if (e->bit >= start && e->bit < end) e->bit = dst + e->bit - start;
            continue;
        }
        for (uint32_t i = start >> 6; i <= (end - 1) >> 6; ++i)
        {
            size_t selected = p->bits->alive[i];
            if (i == (start >> 6)) selected &= SIZE_MAX << (start & 63);
            if (i == ((end - 1) >> 6) && (end & 63)) selected &= SIZE_MAX >> (64 - (end & 63));
            while (selected)
            {
                DWORD offset;
                BitScanForward64(&offset, selected);
                uint32_t bit = (i << 6) + offset;
                p->Put(dst + bit - start, p->Take(bit));
                selected &= selected - 1;
            }
        }
    }
}

#endif

