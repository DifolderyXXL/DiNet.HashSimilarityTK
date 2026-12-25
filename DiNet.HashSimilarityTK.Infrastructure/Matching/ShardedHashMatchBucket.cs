using DiNet.HashSimilarityTK.Core;
using System.Runtime.InteropServices;

namespace DiNet.HashSimilarityTK.Infrastructure;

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