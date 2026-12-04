using DiNet.HashSimilarityTK.Core;
using System.Runtime.InteropServices;

namespace DiNet.HashSimilarityTK.Infrastructure;

public class ShardedContainer<T>
{
    private Shard<T>[] _shards;
    private const int InitialShardBits = 8;

    private uint _mask;

    public ShardedContainer(int shardsCapacityBitCount)
    {
        var count = 1 << shardsCapacityBitCount;

        _shards = new Shard<T>[count];
        for (int i = 0; i < count; i++)
            _shards[i] = new Shard<T>(InitialShardBits);

        _mask = (uint)count - 1;
    }

    public void Add(Hash key, T value)
    {
        var shard = (key.value & _mask) % _shards.Length;

        _shards[shard].Add(key, value);
    }

    public IEnumerable<IEnumerable<T>> EnumerateGroups()
    {
        foreach(var shard  in _shards)
        {
            foreach(var group in shard.EnumerateGroups())
                yield return group;
        }
    }
}


public class Shard<T>
{
    [StructLayout(LayoutKind.Sequential)]
    private struct HeadSlot
    {
        public long Key;
        public int HeadId;
        public int Count;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ArenaNode
    {
        public T Value;
        public int PreviousId;
    }

    private readonly object _sync = new();

    private const int MaxTableBits = 30;

    private int _bits;
    private int _uniqueCount;
    private int _threshold;

    private HeadSlot[] _heads;

    private const int ChunkShift = 16;
    private const int ChunkSize = 1 << ChunkShift;
    private const int ChunkMask = ChunkSize - 1;
    private int _arenaCount = 0;
    private readonly List<ArenaNode[]> _arenaChunks = new();

    public Shard(int initialBits)
    {
        _bits = initialBits;
        int cap = 1 << _bits;

        _heads = new HeadSlot[cap];
        _threshold = cap * 7 / 10;
        _arenaChunks.Add(new ArenaNode[ChunkSize]);
    }


    public void Add(Hash key, T value)
    {
        lock (_sync)
        {
            ulong mask = (1UL << _bits) - 1;

            long hash = key.value;
            int idx = (int)((ulong)key.value & mask);

            while (true)
            {
                if (_uniqueCount >= _threshold)
                    Rehash();

                ref var slot = ref _heads[idx];

                if (slot.Count == 0)
                {
                    var newId = AppendToArena(value, previousId: -1);
                    slot.Key = key.value;
                    slot.HeadId = newId;
                    slot.Count = 1;
                    _uniqueCount++;
                    return;
                }

                if (slot.Key == key.value)
                {
                    int newId = AppendToArena(value, previousId: slot.HeadId);
                    slot.HeadId = newId;
                    slot.Count++;
                    return;
                }

                idx = (int)((ulong)(idx + 1) & mask);
            }
        }
    }

    private void Rehash()
    {
        _bits++;

        if (_bits >= MaxTableBits)
        {
            throw new OverflowException("Buffer exceeded");
        }

        int cap = 1 << _bits;

        var newHead = new HeadSlot[cap];
        ulong mask = (1UL << _bits) - 1;

        foreach (ref readonly var oldSlot in _heads.AsSpan())
        {
            if (oldSlot.Count == 0) continue;

            int idx = (int)((ulong)oldSlot.Key & mask);
            while (newHead[idx].Count != 0)
                idx = (int)(((ulong)idx + 1) & mask);

            newHead[idx] = oldSlot;
        }


        _threshold = cap * 7 / 10;
        _heads = newHead;
    }

    private int AppendToArena(T value, int previousId)
    {
        var id = _arenaCount++;

        var arenaChunkIndex = id >> ChunkShift;
        var index = id & ChunkMask;

        if (arenaChunkIndex >= _arenaChunks.Count)
            _arenaChunks.Add(new ArenaNode[ChunkSize]);

        _arenaChunks[arenaChunkIndex][index] = new()
        {
            Value = value,
            PreviousId = previousId
        };


        return id;
    }

    private IEnumerable<T> EnumerateGroup(int head)
    {
        while (_arenaChunks[head >> ChunkShift][head & ChunkMask].PreviousId != -1)
        {
            var arenaItem = _arenaChunks[head >> ChunkShift][head & ChunkMask];
            head = arenaItem.PreviousId;
            yield return arenaItem.Value;
        }
    }
    public IEnumerable<IEnumerable<T>> EnumerateGroups()
    {
        foreach (var slot in _heads)
        {
            if (slot.Count > 0)
            {
                var head = slot.HeadId;

                yield return EnumerateGroup(head);
            }
        }
    }
}