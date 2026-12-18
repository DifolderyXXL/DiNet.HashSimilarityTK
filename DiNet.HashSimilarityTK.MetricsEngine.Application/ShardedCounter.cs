using System.Runtime.InteropServices;

namespace DiNet.HashSimilarityTK.MetricsEngine.Application;

public sealed class ShardedCounter<TKey> where TKey : notnull
{
    public const int MinShardBits = 1;
    public const int MaxShardBits = 16;

    private sealed class Shard
    {
        public readonly Lock Sync = new();
        public readonly Dictionary<TKey, int> Dict = new();
    }

    private readonly int _mask;
    private readonly Shard[] _shards;
    private readonly Func<TKey, int> _hash;

    public ShardedCounter(int shardBits, Func<TKey, int> hash)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(shardBits, MinShardBits);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(shardBits, MaxShardBits);

        int shardCount = 1 << shardBits;
        _mask = shardCount - 1;
        _shards = new Shard[shardCount];
        for (int i = 0; i < shardCount; i++)
            _shards[i] = new Shard();

        _hash = hash;
    }

    public void Increment(TKey key)
    {
        int idx = _hash(key) & _mask;
        var shard = _shards[idx];

        lock (shard.Sync)
        {
            ref int c = ref CollectionsMarshal.GetValueRefOrAddDefault(shard.Dict, key, out _);
            c++;
        }
    }

    /// <summary>
    /// Merges all shards into a single dictionary.
    /// Must be called only after all parallel <see cref="Increment"/> calls have completed.
    /// </summary>
    public Dictionary<TKey, int> MergeAll()
    {
        int totalCount = _shards.Sum(s => s.Dict.Count);
        var result = new Dictionary<TKey, int>(totalCount);

        foreach (var shard in _shards)
        {
            foreach (var (k, v) in shard.Dict)
                result[k] = v;
        }

        return result;
    }
}
