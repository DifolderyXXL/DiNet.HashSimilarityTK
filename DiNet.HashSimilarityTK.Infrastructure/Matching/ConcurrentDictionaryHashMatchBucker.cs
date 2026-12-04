using DiNet.HashSimilarityTK.Core;
using System.Collections;
using System.Collections.Concurrent;
using System.Numerics;
using System.Runtime.InteropServices;

namespace DiNet.HashSimilarityTK.Infrastructure;

public class ConcurrentDictionaryHashMatchBucker<T>(int signatureChunkStep, IHasher hasher) : IHashMatchBucket<T>
{
    private ConcurrentDictionary<Hash, List<T>> _entries = [];

    public IEnumerable<IEnumerable<T>> EnumerateAllMatchings()
    {
        return _entries.Values.Where(bucket => bucket.Count > 1);
    }

    public void Place(ReadOnlySpan<Hash> signature, T key)
    {
        for (int i = 0; i < signature.Length; i += signatureChunkStep)
        {
            int chunkSize = Math.Min(signatureChunkStep, signature.Length - i);
            var bytes = MemoryMarshal.Cast<Hash, byte>(signature.Slice(i, chunkSize));

            var entireHash = hasher.Hash(bytes);

            var list = _entries.GetOrAdd(entireHash, static _ => new(2));
            lock (list)
            {
                list.Add(key);
            }
        }
    }
}

public class ShardedHashMatchBucket<T> : IHashMatchBucket<T>
{
    private readonly int _signatureChunkStep;
    private readonly IHasher _hasher;
    private readonly ShardedContainer<T> _shardedContainer;
    public ShardedHashMatchBucket(int shardCountBits, int signatureChunkStep, IHasher hasher)
    {
        _signatureChunkStep = signatureChunkStep;
        _hasher = hasher;
        _shardedContainer = new(shardCountBits);
    }

    public IEnumerable<IEnumerable<T>> EnumerateAllMatchings()
    {
        return _shardedContainer.EnumerateGroups();
    }

    public void Place(ReadOnlySpan<Hash> signature, T key)
    {
        for (int i = 0; i < signature.Length; i += _signatureChunkStep)
        {
            int chunkSize = Math.Min(_signatureChunkStep, signature.Length - i);
            var bytes = MemoryMarshal.Cast<Hash, byte>(signature.Slice(i, chunkSize));

            var entireHash = _hasher.Hash(bytes);

            _shardedContainer.Add(entireHash, key);
        }
    }
}