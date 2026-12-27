// Included by SatoriRegion.cpp. Registered classes are ordinary managed
// objects. Only the designated unmanaged field survives reclamation.
#include "SatoriAllocationContext.h"

namespace
{
    constexpr unsigned PageCount = 256;
    static SatoriHeap* s_heap;
    static SatoriLock s_readyLock;
    static unsigned s_readyHead, s_readyCount;

    // This ring holds only the payloads, never pointers into the managed heap.
    // A single consumer borrows each page until its synchronous callback returns.
    struct ReleasePage
    {
        int64_t count;
        uint8_t* Bytes() { return (uint8_t*)(this + 1); }
    };

    struct Channel
    {
        void* methodTable;
        unsigned type, offset, width, pageBytes, perPage;
        uint8_t* storage;
        bool automatic;
        unsigned consumed; // Prefix of the head page owned by the sole reader.
        unsigned visible;  // First uncommitted ticket. Protected by s_readyLock.
        int32_t available;
        bool scheduled; // Enqueued or being drained, protected by s_readyLock.
        alignas(64) int32_t write;
        alignas(64) int32_t read;
        alignas(64) int32_t published[PageCount];

        // Only a page reservation can advance write. Its predecessor has already
        // committed the prefix, including any partial allocation granule. Two
        // producers racing for the same ticket can commit the same range on Windows.
        bool CommitPage(unsigned i)
        {
            size_t granule = SatoriUtil::CommitGranularity();
            size_t first = ALIGN_UP((size_t)i * pageBytes, granule);
            size_t limit = ALIGN_UP((size_t)(i + 1) * pageBytes, granule);
            return first == limit || GCToOSInterface::VirtualCommit(storage + first, limit - first);
        }

        ReleasePage* Page(unsigned i)
        {
            return (ReleasePage*)(storage + (size_t)i * pageBytes);
        }
    };
    // Registration is serialized by DestructionBatches. The assembly allocator
    // and the collector pin nothing, so each geometric index remains readable
    // for the lifetime of its non-collectible types. Only pointers are copied.
    struct BatchIndex
    {
        size_t mask;
        Channel** entries;
        unsigned count;

        Channel** Types() { return entries + mask + 1; }
        size_t Capacity() { return (mask + 1) / 2; }
        Channel*& Ready(unsigned i) { return Types()[Capacity() + (i & (Capacity() - 1))]; }

        void Insert(Channel* q)
        {
            size_t key = (uintptr_t)q->methodTable >> 4;
            while (entries[key & mask]) ++key;
            Types()[q->type] = q;
            VolatileStore(&count, q->type + 1);
            VolatileStore(&entries[key & mask], q);
        }
    };
    static BatchIndex s_indices[sizeof(size_t) * CHAR_BIT];
    extern "C" { BatchIndex* g_satoriBatches; }
    static_assert(offsetof(BatchIndex, mask) == 0 && offsetof(BatchIndex, entries) == sizeof(size_t));
    static_assert(offsetof(Channel, methodTable) == 0);
    static FORCEINLINE Channel* Lookup(void* mt)
    {
        auto* table = VolatileLoad(&g_satoriBatches);
        if (!table) return nullptr;
        size_t key = (uintptr_t)mt >> 4;
        for (;;)
        {
            Channel* q = VolatileLoad(&table->entries[key++ & table->mask]);
            if (!q || q->methodTable == mt) return q;
        }
    }

    // One entry per readable queue. The finalizer keeps the entry claimed
    // while running a callback. The ready lock never spans managed code.
    static bool Schedule(Channel& q)
    {
        if (!q.automatic || q.scheduled || VolatileLoad(&q.available) == 0)
            return false;
        auto* table = g_satoriBatches;
        _ASSERTE(s_readyCount < table->Capacity());
        table->Ready(s_readyHead + s_readyCount) = &q;
        q.scheduled = true;
        return s_readyCount++ == 0;
    }

    static void Signal()
    {
        GCToEEInterface::EnableFinalization(true);
    }

    struct Producer
    {
        struct Writer
        {
            Channel* channel;
            uint8_t* next;
            uint8_t* limit;
            int32_t* first;
            int32_t* current;
            Writer* children[2];

            // Publication of the first page waits for the entire region.
            // An unsuccessful refill can leave a sealed page but no current page.
            void Seal(Channel& q)
            {
                auto* page = q.Page((unsigned)(current - q.published));
                page->count = next == limit ? q.perPage : (next - page->Bytes()) / q.width;
                if (current != first) VolatileStore(current, 1);
                current = nullptr;
            }
        };
        // All links belong to this walk. A queue shared by two collectors
        // must never expose one collector's open page to the other.
        struct Writers
        {
            Writers* previous;
            size_t used;
            Writer items[(Satori::MARK_CHUNK_SIZE - 2 * sizeof(size_t)) / sizeof(Writer)];
        };
        static_assert(sizeof(Writers) <= Satori::MARK_CHUNK_SIZE);

        // The first bits select a writer directly. Only collisions consume
        // more bits, one per branch. No resizing or scans of older chunks.
        struct Directory
        {
            Writer* entries[Satori::MARK_CHUNK_COUNT];
        };
        static_assert(sizeof(Directory) == Satori::MARK_CHUNK_SIZE);
        struct
        {
            void* methodTable;
            Writer* writer;
        } recent;
        Writer first;
        Writers* active;
        Directory* directory;

        static FORCEINLINE size_t Key(void* mt)
        {
            size_t bits = (uintptr_t)mt / sizeof(void*);
            return bits ^ (bits / Satori::MARK_CHUNK_COUNT);
        }

        NOINLINE bool StartDirectory()
        {
            auto* chunk = s_heap->Allocator()->GetWorkChunk();
            if (!chunk) return false;
            directory = new (chunk) Directory{};
            directory->entries[Key(first.channel->methodTable) % Satori::MARK_CHUNK_COUNT] = &first;
            return true;
        }

        FORCEINLINE Writer* GetWriter(void* mt)
        {
            if (!directory)
            {
                if (!first.channel) return Bind(mt, nullptr);
                if (!StartDirectory()) return nullptr;
            }
            size_t bits = Key(mt);
            Writer** link = &directory->entries[bits % Satori::MARK_CHUNK_COUNT];
            bits /= Satori::MARK_CHUNK_COUNT;
            while (Writer* writer = *link)
            {
                if (writer->channel->methodTable == mt) return writer;
                link = &writer->children[bits & 1];
                bits >>= 1;
            }
            return Bind(mt, link);
        }

        NOINLINE Writer* Bind(void* mt, Writer** link)
        {
            Channel* q = Lookup(mt);
            // Satori can reuse holes between surviving resources after
            // a global sweep. An ordinary object has no release queue.
            if (!q) return nullptr;
            // The first queue needs no temporary storage. For all others
            // install the link only after the queue accepted a page.
            Writer* writer = &first;
            if (link)
            {
                if (!active || active->used == sizeof(active->items) / sizeof(Writer))
                {
                    auto* chunk = s_heap->Allocator()->GetWorkChunk();
                    if (!chunk) return nullptr;
                    auto* part = new (chunk) Writers;
                    part->previous = active;
                    part->used = 0;
                    active = part;
                }
                writer = &active->items[active->used];
            }
            // The first ticket belongs to the binding, not to a refill.
            // Until Open succeeds no field in a spare writer is needed.
            int32_t* ticket = Open(*q, *writer);
            if (!ticket) return nullptr;
            writer->channel = q;
            writer->first = ticket;
            if (link)
            {
                writer->children[0] = writer->children[1] = nullptr;
                ++active->used;
                *link = writer;
            }
            return writer;
        }

        int32_t* Open(Channel& q, Writer& writer)
        {
            int32_t seq = VolatileLoad(&q.write);
            for (;;)
            {
                if ((unsigned)seq - (unsigned)VolatileLoad(&q.read) >= PageCount)
                {
                    return nullptr;
                }
                // Commit before claiming the ticket so a failure can use the
                // ordinary retry path without leaving a hole in the queue.
                if ((unsigned)seq < PageCount && !q.CommitPage((unsigned)seq)) return nullptr;
                int32_t prev = Interlocked::CompareExchange(&q.write, (int32_t)((unsigned)seq + 1), seq);
                if (seq == prev) break;
                seq = prev;
            }
            unsigned index = (unsigned)seq & (PageCount-1);
            int32_t* ticket = &q.published[index];
            writer.current = ticket;
            writer.next = q.Page(index)->Bytes();
            writer.limit = writer.next + (size_t)q.perPage * q.width;
            return ticket;
        }

        static FORCEINLINE void CopyField(uint8_t* destination, const uint8_t* source, unsigned width)
        {
            // Common fixed-size handles and pairs avoid a library call. Do not
            // read beyond odd-sized or unaligned fields.
            switch (width)
            {
                case 4: memcpy(destination, source, 4); break;
                case 8: memcpy(destination, source, 8); break;
                case 16: memcpy(destination, source, 16); break;
                default: memcpy(destination, source, width); break;
            }
        }

        // The collector still owns the original fields. A false result
        // leaves this record with the collector for a later attempt.
        FORCEINLINE bool Copy(SatoriObject* o)
        {
            void* mt = o->RawGetMethodTable();
            Writer* writer = recent.writer;
            if (recent.methodTable != mt)
            {
                writer = GetWriter(mt);
                if (!writer) return false;
                recent = { mt, writer };
            }
            Writer& w = *writer;
            Channel* q = w.channel;
            uint8_t* destination = w.next;
            if (destination == w.limit)
            {
                if (w.current) w.Seal(*q);
                if (!Open(*q, w)) return false;
                destination = w.next;
            }
            unsigned width = q->width;
            w.next = destination + width;
            const uint8_t* source = (const uint8_t*)o + q->offset;
            CopyField(destination, source, width);
            return true;
        }

        void Publish()
        {
            // Until the first page is claimed, the producer is still
            // empty: no directory, additional writers or recent entry.
            if (!first.channel) return;
            bool wake = false;
            auto publish = [&](Writer& writer)
            {
                auto& q = *writer.channel;
                if (writer.current) writer.Seal(q);
                VolatileStore(writer.first, 1);
                // Writers can finish out of order. Expose only the contiguous
                // prefix. No consumer can use a page beyond this boundary.
                int count = 0;
                unsigned end = (unsigned)VolatileLoad(&q.write);
                while (q.visible != end)
                {
                    unsigned i = q.visible & (PageCount - 1);
                    if (!VolatileLoad(&q.published[i])) break;
                    count += (int)q.Page(i)->count;
                    ++q.visible;
                }
                if (count)
                {
                    Interlocked::ExchangeAdd(&q.available, count);
                    wake |= Schedule(q);
                }
            };
            {
                SatoriLockHolder guard(&s_readyLock);
                publish(first);
                for (Writers* part = active; part; part = part->previous)
                    for (size_t i = 0; i < part->used; ++i) publish(part->items[i]);
            }
            if (wake) Signal();
            if (directory)
                s_heap->Allocator()->ReturnWorkChunk(SatoriWorkChunk::InitializeAt((size_t)directory));
            while (active)
            {
                auto* storage = active;
                active = active->previous;
                s_heap->Allocator()->ReturnWorkChunk(SatoriWorkChunk::InitializeAt((size_t)storage));
            }
            *this = {};
        }
    };
}

extern "C" bool SatoriHasBatch(void* mt) { return Lookup(mt) != nullptr; }

extern "C" int32_t SatoriRegisterBatch(MethodTable* mt, unsigned group, unsigned offset, unsigned width, int32_t automatic)
{
    auto* table = VolatileLoad(&g_satoriBatches);
    if (!mt || mt->HasComponentSize() || mt->HasFinalizer() || mt->GetBaseSize() >= LARGE_OBJECT_SIZE ||
        offset < sizeof(void*) || offset > mt->GetBaseSize() - sizeof(void*) || !width ||
        width > mt->GetBaseSize() - sizeof(void*) - offset ||
        group != (table ? table->count : 0) || Lookup(mt))
        return false;
    if (!table || (size_t)group * 2 == table->mask + 1)
    {
        size_t buckets = table ? 2 * (table->mask + 1) : 8;
        // Hash buckets, callback indices, then one FIFO entry per possible
        // active queue. No storage is grown while the collector publishes.
        auto** entries = new (nothrow) Channel*[2 * buckets]();
        if (!entries) return false;
        auto* next = table ? table + 1 : s_indices;
        next->mask = buckets - 1;
        next->entries = entries;
        for (unsigned i = 0; i < group; ++i) next->Insert(table->Types()[i]);
        {
            SatoriLockHolder guard(&s_readyLock);
            for (unsigned i = 0; i < s_readyCount; ++i)
                next->Ready(i) = table->Ready(s_readyHead + i);
            s_readyHead = 0;
            VolatileStore(&g_satoriBatches, next);
        }
        table = next;
    }
    auto* q = new (nothrow) Channel{};
    if (!q) return false;
    q->perPage = max(1u, 4096u / width);
    q->pageBytes = (unsigned)ALIGN_UP(sizeof(ReleasePage) + (size_t)q->perPage * width, sizeof(size_t));
    size_t size = ALIGN_UP((size_t)PageCount * q->pageBytes, SatoriUtil::CommitGranularity());
    q->storage = (uint8_t*)GCToOSInterface::VirtualReserve(nullptr, size);
    if (!q->storage) { delete q; return false; }
    q->methodTable = mt;
    q->automatic = automatic != 0;
    q->type = group;
    q->offset = offset;
    q->width = width;
    table->Insert(q);
    return true;
}

// Each free span can grow a descending interval. A fresh region needs
// just one. Reused holes must not turn all the ordinary objects between
// two such intervals into candidates for destruction.
struct ReleaseSpan
{
    size_t low, high;
    size_t interiorFree, packedBytes;
};

struct ReleaseArea
{
    SatoriAllocationContext* context;
    ReleaseSpan first;
    ReleaseSpan* spans = &first;
    unsigned capacity = 1;
    unsigned count, active, scan;
    bool suffix;
    // A post-mark search can revisit the same empty words after a retry.
    uint16_t retryWord, lastEmptyWord;
    Producer batch;

    ~ReleaseArea() { if (spans != &first) delete[] spans; }

    ReleaseSpan& Last() { return spans[count-1]; }
    unsigned FrontCount() const { return count - (unsigned)suffix; }

    bool Reserve(unsigned required)
    {
        if (required <= capacity) return true;
        unsigned length = max(required, capacity * 2);
        auto* expanded = new (nothrow) ReleaseSpan[length];
        if (!expanded) return false;
        memcpy(expanded, spans, count * sizeof(ReleaseSpan));
        if (spans != &first) delete[] spans;
        spans = expanded;
        capacity = length;
        return true;
    }

    // A refill extends downwards. Relocation into existing free spans can
    // extend either end or bridge intervals. Keep one sorted disjoint union
    // so each gap is visited exactly once, without per-object metadata.
    bool Extend(size_t low, size_t high)
    {
        unsigned end = count;
        while (end && spans[end - 1].low > high) --end;
        unsigned begin = end;
        while (begin && spans[begin - 1].high >= low)
        {
            auto& current = spans[--begin];
            low = min(low, current.low);
            high = max(high, current.high);
        }
        if (end == begin && !Reserve(count + 1)) return false;
        if (end < count && begin + 1 != end)
            memmove(spans + begin + 1, spans + end, (count - end) * sizeof(ReleaseSpan));
        count = count - (end - begin) + 1;
        spans[begin] = {low, high};
        active = begin;
        return true;
    }
};

// The caller has already found no more marks in word. Word zero is in
// the region header, so a cleared retryWord never matches an object.
static inline size_t LastEmptyMarkWord(const ReleaseArea* area, size_t word)
{
    return area && area->retryWord == word ? area->lastEmptyWord : word;
}

void SatoriBatches::Initialize(SatoriHeap* heap) { s_heap = heap; }
inline bool SatoriRegion::HasOpenReleases() const
{
    return m_releaseArea && m_releaseArea->context;
}

inline size_t SatoriRegion::LocalLimit()
{
    auto* area = m_releaseArea;
    return area && area->suffix && m_maxParseableEnd <= area->Last().low ? area->Last().low : End();
}

inline bool SatoriRegion::HasFrontReleases() const
{
    return HasOpenReleases() && m_releaseArea->FrontCount() != 0;
}

void SatoriRegion::ReturnFrontSlack(SatoriAllocationContext* context)
{
    _ASSERTE(m_allocStart == (size_t)context->alloc_limit);
    m_allocZeroedEnd = max(m_allocZeroedEnd, m_allocStart);
    context->alloc_bytes -= context->alloc_limit - context->alloc_ptr;
    context->alloc_limit = context->alloc_ptr;
    m_allocStart = (size_t)context->alloc_ptr;
}

void SatoriRegion::CloseReleaseRuns()
{
    SatoriBatches::Close(this);
}

size_t SatoriRegion::ReleaseStart()
{
    auto* b = HasOpenReleases() ? m_releaseArea->context->Buffers() : nullptr;
    return b && b->current == this ? b->next : m_allocEnd;
}

void SatoriRegion::RetireReleaseSpace()
{
    if (!HasOpenReleases()) return;
    CloseReleaseRuns();
    auto* area = m_releaseArea;
    area->context = nullptr;
    if (area->suffix) m_maxParseableEnd = End();
    area->suffix = false;
    if (area->count && area->Last().low == area->Last().high) --area->count;
    if (!area->count)
    {
        delete area;
        m_releaseArea = nullptr;
    }
}

extern "C" int64_t SatoriBufferAdjustment(gc_alloc_context* context)
{
    return ((SatoriAllocationContext*)context)->BufferAdjustment();
}

// Close only this region's span. Either stream can be retired by a
// GC worker while the thread's other allocation buffers remain valid.
void SatoriBatches::Close(SatoriRegion* region)
{
    auto* area = region->m_releaseArea;
    if (!area->context) return;
    auto* b = area->context->Buffers();
    if (b->current != region) return;
    size_t unused = b->next - b->limit;
    _ASSERTE(!b->shared && region->m_allocEnd == b->limit);
    area->context->alloc_bytes -= unused;
    region->m_allocEnd += unused;
    region->m_tlgcAllocEnd += unused;
    auto& interval = area->spans[area->active];
    if (interval.low == b->limit) interval.low = b->next;
    b->current = nullptr;
    b->next = b->limit = 0;
}

// The native allocator has chosen the free span and granted the budget.
// Reserving at its high end spends exactly the same window as increasing
// m_allocStart at its low end. Moving both limits preserves the distinction
// between a collection window and the actual end of the free span.
size_t SatoriBatches::ReserveHigh(SatoriRegion* region, size_t amount, SatoriAllocationContext* context)
{
    _ASSERTE(amount <= region->GetTlgcAllocRemaining());
    size_t top = region->m_allocEnd;
    size_t bottom = top - amount;
    if (region->m_committed < top)
    {
        region->TryCommit();
        if (region->m_committed < top) return 0;
    }
    auto* area = region->m_releaseArea;
    if (!area)
    {
        area = new (nothrow) ReleaseArea();
        if (!area) return 0;
        region->m_releaseArea = area;
    }
    if (!area->Extend(bottom, top)) return 0;
    if (context)
    {
        area->context = context;
        if (top == region->End()) area->suffix = true;
    }
    if (area->suffix && area->active + 1 == area->count)
    {
        // A global sweep leaves a parseable free object extending to the
        // region end. Only the used low prefix is safe: the high end can
        // take back space previously reserved by the ordinary buffer.
        region->m_maxParseableEnd = min(region->m_maxParseableEnd, (size_t)context->alloc_ptr);
    }
    else
        region->m_maxParseableEnd = max(region->m_maxParseableEnd, top);

    // Opening the high end makes [used, top) part of the used prefix.
    // Keep the already zeroed space ahead of the ordinary allocator.
    if (max(region->m_allocStart, region->m_allocZeroedEnd) >= region->m_used)
        region->m_allocZeroedEnd = bottom - sizeof(size_t);
    else
        region->m_allocZeroedEnd = min(region->m_allocZeroedEnd, bottom - sizeof(size_t));
    region->m_used = max(region->m_used, top);
    region->m_allocEnd = bottom;
    region->m_tlgcAllocEnd = region->IsEscapeTracking() ? region->m_tlgcAllocEnd - amount : bottom;
    return bottom;
}

SatoriObject* SatoriBatches::ReserveTail(SatoriRegion* region, SatoriAllocationContext* context,
    size_t size, size_t reserved, bool shared)
{
    size_t bottom = ReserveHigh(region, reserved, shared ? nullptr : context);
    if (!bottom) return nullptr;
    size_t padding = shared ? Satori::MIN_FREE_SIZE : 0;
    size_t item = bottom + reserved - size;
    if (shared) region->IncrementUnfinishedAlloc();
    auto& b = *context->Buffers();
    _ASSERTE(!b.current);
    b.current = region;
    b.next = item;
    b.limit = bottom + padding;
    b.shared = shared;
    // The low separator of a shared tail is not payload, just like the
    // high separator of the ordinary refill in AllocRegularShared.
    context->alloc_bytes += reserved - padding;
    return (SatoriObject*)item;
}

// Satori serves large objects individually. They must not displace the
// active regular buffer or be charged to its local window.
SatoriObject* SatoriBatches::ReserveLargeTail(SatoriRegion* region, size_t size)
{
    return (SatoriObject*)ReserveHigh(region, size, nullptr);
}

size_t SatoriRegion::CaptureGap(size_t first, size_t limit, bool local)
{
    auto* area = m_releaseArea;
    // All three walks (local, sweep and evacuation) consume gaps in order.
    for (; area->scan < area->count; ++area->scan)
    {
        auto& span = area->spans[area->scan];
        if (limit <= span.low) break;
        size_t start = max(first, span.low);
        size_t stop = min(limit, span.high);
        if (start >= stop) continue;

        size_t retry = limit;
        for (size_t at = start; at < stop;)
        {
            auto* o = (SatoriObject*)at;
            _ASSERTE(!IsMarked(o));
            size_t size = o->Size();
            at += size;
            if (o->IsFree() || area->batch.Copy(o)) continue;

            auto* blocked = o->RawGetMethodTable();
            if (!Lookup(blocked)) continue;
            // From the first rejection on we only pin this class. Stop
            // before a different class so its queue can make progress.
            retry = o->Start();
            for (;;)
            {
                o->ForEachObjectRef([](SatoriObject** ref) { *ref = nullptr; }, size);
                SetMarked(o);
                if (local)
                {
                    SetEndLocal(o, size);
                    SetPinnedLocal(o);
                }

                // Free objects do not interrupt the run. Registration
                // excludes variable-size objects of the blocked class.
                while (at < stop && ((SatoriObject*)at)->IsFree())
                    at += ((SatoriObject*)at)->FreeObjSize();
                if (at >= stop) break;
                o = (SatoriObject*)at;
                if (o->RawGetMethodTable() != blocked) break;
                _ASSERTE(!IsMarked(o) && o->Size() == size);
                at += size;
            }
            if (!local)
            {
                // The original search found no mark before limit. The retry
                // may have marked several objects across free space. Only
                // skip whole words AFTER the last such object, never the
                // word containing the survivor (or the bitmap sentinel).
                constexpr size_t bytesPerWord = Satori::REGION_SIZE_GRANULARITY / BITMAP_LENGTH;
                static_assert(BITMAP_LENGTH <= UINT16_MAX);
                size_t word = (at - Start()) / bytesPerWord;
                size_t next = (limit - Start()) / bytesPerWord;
                area->retryWord = (uint16_t)word;
                area->lastEmptyWord = (uint16_t)max(word, next - 1);
            }
            break;
        }

        if (!local)
        {
            stop = min(stop,retry);
            if (start == span.low) span.low = stop;
            else if (stop == span.high) span.high = start;
            else span.interiorFree += stop - start;
        }
        if (retry < limit || limit < span.high) return retry;
    }
    return limit;
}

// A producer belongs to a region walk, not a thread. Never expose a
// record until the last destructive operation on its original interval.
void SatoriRegion::FinishReleases(bool local)
{
    auto* area = m_releaseArea;
    area->batch.Publish();
    area->scan = 0;
    if (local) return;
    area->retryWord = area->lastEmptyWord = 0;

    unsigned retained = 0;
    for (unsigned i = 0; i < area->count; ++i)
    {
        auto span = area->spans[i];
        if (span.low == span.high) continue;
        span.packedBytes = span.high - span.low - span.interiorFree;
        span.interiorFree = 0;
        area->spans[retained++] = span;
    }
    area->count = retained;
    if (!retained)
    {
        delete area;
        m_releaseArea = nullptr;
    }
}

// Secure space before writing forwarding addresses, just like the object
// space. A target with no intervals can take the source's storage directly.
bool SatoriRegion::ReserveReleaseRanges(SatoriRegion* from)
{
    return !m_releaseArea || m_releaseArea->Reserve(m_releaseArea->count + from->m_releaseArea->count);
}

void SatoriRegion::AdoptReleaseRange(SatoriRegion* from)
{
    // The first surviving object's existing forwarding address locates
    // the whole packed interval. Do not notify on the evacuated copies.
    auto* area = from->m_releaseArea;
    _ASSERTE(!HasOpenReleases() && !from->HasOpenReleases());
    for (unsigned i = 0; i < area->count; ++i)
    {
        auto& span = area->spans[i];
        span.low = *((size_t*)span.low - 1);
        span.high = span.low + span.packedBytes;
        if (m_releaseArea)
        {
            [[maybe_unused]] bool merged = m_releaseArea->Extend(span.low, span.high);
            _ASSERTE(merged);
        }
    }
    from->m_releaseArea = nullptr;
    if (m_releaseArea) delete area;
    else m_releaseArea = area;
}

// A split relocation can stop at any span boundary. The targets are still
// private to the worker here. Group the forwarding addresses into runs; if
// metadata allocation fails the ordinary rollback turns the copies into
// free objects and leaves the original intervals with their source.
bool SatoriRegion::DistributeReleaseRanges()
{
    _ASSERTE(IsPreSwept() && !HasOpenReleases());
    auto append = [](size_t low, size_t high)
    {
        SatoriRegion* target = ((SatoriObject*)low)->ContainingRegion();
        if (!target->m_releaseArea)
            target->m_releaseArea = new (nothrow) ReleaseArea();
        return target->m_releaseArea && target->m_releaseArea->Extend(low, high);
    };

    for (unsigned i = 0; i < m_releaseArea->count; ++i)
    {
        auto& span = m_releaseArea->spans[i];
        size_t low = 0, high = 0;
        for (size_t at = span.low; at < span.high;)
        {
            SatoriObject* o = SkipUnmarked((SatoriObject*)at);
            if (o->Start() >= span.high) break;
            size_t dst = *((size_t*)o - 1);
            if (dst != high)
            {
                if (low && !append(low, high)) return false;
                low = dst;
            }
            size_t size = o->Size();
            high = dst + size;
            at = o->Start() + size;
        }
        if (low && !append(low, high)) return false;
    }
    delete m_releaseArea;
    m_releaseArea = nullptr;
    return true;
}


// A run is used only by the rightward compactor. It represents adjacent
// movable survivors with the same displacement. A dense suffix that stays
// where it is never needs entries, object headers or per-object metadata.
struct TailRun
{
    unsigned start, end, shift, gap;
};

// A high-end reservation in a reused hole can have ordinary survivors
// above it. Let Satori slide this part with the rest of the prefix. The
// existing displacements give the new bounds before any source is erased.
// The common case (one suffix) does not visit any objects here.
void SatoriBatches::RelocateInterior(SatoriRegion* region)
{
    auto& area = *region->m_releaseArea;
    unsigned count = area.FrontCount();
    unsigned kept = 0;
    for (unsigned i = 0; i < count; ++i)
    {
        auto span = area.spans[i];
        size_t low = span.high, high = 0;
        for (size_t at = span.low; at < span.high;)
        {
            auto* o = region->SkipUnmarkedThreadLocal((SatoriObject*)at);
            if (o->Start() >= span.high) break;
            if (region->IsEscaped(o))
            {
                size_t next;
                size_t end = region->SkipEscapedThreadLocal(o->Start(), &next);
                low = min(low, o->Start());
                high = max(high, min(end, span.high));
                at = next;
            }
            else
            {
                size_t to = o->Start() - o->GetLocalReloc();
                size_t size = region->SizeLocal(o);
                low = min(low, to);
                high = max(high, to + size);
                at = o->Start() + size;
            }
        }
        if (!high) continue;
        // A slide past a pinned object can overlap an earlier interval.
        // Keep the union, otherwise a later sweep could deliver twice.
        while (kept && area.spans[kept-1].high >= low)
        {
            auto& earlier = area.spans[--kept];
            low = min(low, earlier.low);
            high = max(high, earlier.high);
        }
        area.spans[kept++] = {low, high};
    }
    if (area.suffix) area.spans[kept++] = area.Last();
    area.count = kept;
    area.scan = 0;
}

void SatoriBatches::CollectLocal(SatoriRegion* region, ThreadLocalRootCache* roots, ThreadLocalStayRuns* runs)
{
    auto* area = region->m_releaseArea;
    if (area->suffix) CompactTail(region,roots,runs);
    else
    {
        size_t denseEnd = region->ThreadLocalPlan(runs);
        RelocateInterior(region);
        region->ThreadLocalUpdatePointers(roots);
        region->ThreadLocalCompact(denseEnd,runs);
    }
    region->FinishReleases(true);
}

void SatoriBatches::CompactTail(SatoriRegion* region, ThreadLocalRootCache* roots, ThreadLocalStayRuns* runs)
{
    auto* area = region->m_releaseArea;
    const size_t base = region->Start();
    const size_t bottom = area->Last().low;
    const size_t top = region->End();
    const size_t frontEnd = region->m_maxParseableEnd;
    _ASSERTE(frontEnd <= bottom);
    const unsigned traced = (unsigned)region->m_objCount;
    bool hasMarks = traced || region->m_escapedSize;

    // A word of either native bitmap can straddle the allocation boundary.
    // Hide the suffix while applying the ordinary low-address plan.
    auto frontOnly = [&](auto action)
    {
        size_t word = (bottom - base) >> 9;
        if (bottom == top || (word << 9) + base >= frontEnd)
        {
            action();
            return;
        }
        size_t mask = ~(size_t)0 << ((bottom >> 3) & 63);
        size_t marks = region->m_bitmap[word] & mask;
        size_t locals = region->m_localBitmap[word] & mask;
        region->m_bitmap[word] &= ~mask;
        region->m_localBitmap[word] &= ~mask;
        action();
        region->m_bitmap[word] |= marks;
        region->m_localBitmap[word] |= locals;
    };
    size_t denseEnd = 0;
    frontOnly([&]()
    {
        denseEnd = region->ThreadLocalPlan(runs);
        if (area->FrontCount()) RelocateInterior(region);
    });

    // Plan the other end from the same mark and object-end bitmaps. Skip
    // dense runs without consulting their MethodTables. Only a gap enters
    // CaptureGap. Forward and reverse moves share a single pointer fixup.
    region->m_maxParseableEnd = top;
    TailRun* moves = nullptr;
    unsigned n = 0, begin = 0;
    size_t anchor = 0, newBottom = top;
    size_t liveBytes = 0;
    int32_t liveCount = 0;

    // The next pin, escaped run or the region end sets the upper bound
    // for everything since the previous immovable interval.
    auto pack = [&](size_t limit)
    {
        size_t dest = limit;
        // CaptureGap can pin the first object of a gap after its left
        // neighbor was recorded as movable. That last run now abuts a
        // pin and stays put. Earlier runs still pack up to its start.
        if (n != begin && base + moves[n - 1].end == limit)
            dest = base + moves[--n].start;
        for (unsigned i=n; i>begin;)
        {
            auto& run = moves[--i];
            run.shift = (unsigned)(dest - (base + run.end));
            _ASSERTE(run.shift != 0);
            dest -= run.end - run.start;
            for (auto* p=(SatoriObject*)(base+run.start); p->Start()<base+run.end; p=p->Next())
            {
                p->SetLocalReloc(-(int32_t)run.shift);
            }
        }
        if (!anchor) newBottom = dest;
        else if (anchor < dest)
        {
            if (begin != n) moves[begin].gap = (unsigned)(dest - anchor);
            else SatoriObject::FormatAsFree(anchor,dest-anchor);
        }
        begin = n;
    };

    size_t pos = bottom, search = bottom;
    while (pos < top)
    {
        size_t first = hasMarks && search < top ?
            region->SkipUnmarkedThreadLocal((SatoriObject*)search)->Start() : top;
        if (first > pos)
        {
            first = region->CaptureGap(pos,first,true);
            if (first == top) break;
            // If a full queue forced a retry, the gap now has marks.
            hasMarks = true;
        }

        size_t end = region->SkipDenseThreadLocal(first,&liveCount,&search);
        liveBytes += end - first;

        // Only the suffix following the last pin can slide. Anything
        // through that pin, or touching the region end, stays as a run.
        size_t slide = first;
        if (end == top) slide = end;
        while (slide < end)
        {
            size_t fixed = region->FindUnmovableThreadLocal(slide,end,true);
            if (fixed >= end) break;
            size_t next;
            slide = fixed + region->MarkedSizeThreadLocal((SatoriObject*)fixed,&next);
        }
        if (slide != first)
        {
            pack(first);
            anchor = slide;
        }
        if (slide < end)
        {
            // Each run has at least one movable traced object. Only
            // allocate scratch when there really is a run to relocate.
            if (!moves) moves = (TailRun*)_alloca(traced * sizeof(TailRun));
            _ASSERTE(n < traced);
            moves[n++] = {(unsigned)(slide-base), (unsigned)(end-base), 0, 0};
        }
        pos = end;
    }
    pack(top);

    if (!liveCount) region->m_maxParseableEnd = frontEnd;
    region->ThreadLocalUpdatePointers(roots);
    if (liveCount)
    {
        // Drop ordinary marks a word at a time. Escaped extents retain
        // their bits, and already empty gaps have no bits to clear.
        size_t ignored;
        region->ClearMarksOfDenseThreadLocal(bottom,top,&ignored);
    }
    region->m_maxParseableEnd = frontEnd;
    // Joining holes between stationary objects also invalidates indices:
    // the old entries can point inside a newly coalesced free object.
    if (liveBytes != top - bottom)
    {
        size_t first = region->LocationToIndex(bottom) + 1;
        memset((void*)&region->m_index[first],0,(Satori::INDEX_LENGTH+1-first)*sizeof(int));
    }

    // Slide from high addresses down. Movement, including the SyncBlock,
    // is a single memmove per displaced run. No release data is read here.
    while (n)
    {
        auto& run = moves[--n];
        size_t src = base + run.start;
        size_t dest = src + run.shift;
        for (auto* p=(SatoriObject*)src; p->Start()<base+run.end; p=p->Next())
        {
            p->ClearNextInLocalMarkStack();
            region->SetIndicesForObject((SatoriObject*)(p->Start()+run.shift),p->End()+run.shift);
        }
        memmove((void*)(dest-sizeof(size_t)),(void*)(src-sizeof(size_t)),run.end-run.start);
        if (run.gap) SatoriObject::FormatAsFree(dest-run.gap,run.gap);
    }
    if (bottom != newBottom) SatoriObject::FormatAsFree(bottom,newBottom-bottom);
    area->Last().low = newBottom;
    frontOnly([&]() { region->ThreadLocalCompact(denseEnd,runs); });
    region->SetOccupancy(region->m_occupancy + liveBytes, region->m_objCount + liveCount);
}

static FORCEINLINE Channel& GetChannel(unsigned group)
{
    auto* table = VolatileLoad(&g_satoriBatches);
    _ASSERTE(table && group < VolatileLoad(&table->count));
    return *table->Types()[group];
}

extern "C" int32_t SatoriTakeReady(int32_t* groups, unsigned capacity)
{
    unsigned n;
    bool wake;
    {
        SatoriLockHolder guard(&s_readyLock);
        n = min(s_readyCount, capacity);
        auto* table = g_satoriBatches;
        for (unsigned i = 0; i < n; ++i)
            groups[i] = table->Ready(s_readyHead++)->type;
        s_readyCount -= n;
        wake = s_readyCount != 0;
    }
    if (wake) Signal();
    return (int32_t)n;
}

extern "C" void SatoriFinishBatch(unsigned group)
{
    Channel& q = GetChannel(group);
    bool wake;
    {
        SatoriLockHolder guard(&s_readyLock);
        _ASSERTE(q.automatic && q.scheduled);
        q.scheduled = false;
        wake = Schedule(q);
    }
    if (wake) Signal();
}

extern "C" int32_t SatoriBatchCount(unsigned group)
{
    return VolatileLoad(&GetChannel(group).available);
}

extern "C" double SatoriBatchFillRatio(unsigned group)
{
    Channel& q = GetChannel(group);
    unsigned read = (unsigned)VolatileLoad(&q.read);
    unsigned used = (unsigned)VolatileLoad(&q.write) - read;
    return (double)min(used, PageCount) / PageCount;
}

// Single-consumer access is enforced by the managed queue or by the
// finalizer thread. No pointer is returned to user code.
extern "C" uint8_t* SatoriPeekBatch(unsigned group, int32_t* length)
{
    Channel& q = GetChannel(group);
    if (!VolatileLoad(&q.available)) return nullptr;
    auto* page = q.Page((unsigned)q.read & (PageCount - 1));
    *length = min(*length, (int32_t)(page->count - q.consumed));
    _ASSERTE(*length > 0);
    return page->Bytes() + (size_t)q.consumed * q.width;
}

extern "C" void SatoriAdvanceBatch(unsigned group, int32_t length)
{
    Channel& q = GetChannel(group);
    unsigned ticket = (unsigned)q.read;
    unsigned i = ticket & (PageCount - 1);
    q.consumed += length;
    Interlocked::ExchangeAdd(&q.available, -length);
    _ASSERTE(q.consumed <= q.Page(i)->count);
    if (q.consumed == q.Page(i)->count)
    {
        q.consumed = 0;
        VolatileStore(&q.published[i], 0);
        VolatileStore(&q.read, (int32_t)(ticket + 1));
    }
}
