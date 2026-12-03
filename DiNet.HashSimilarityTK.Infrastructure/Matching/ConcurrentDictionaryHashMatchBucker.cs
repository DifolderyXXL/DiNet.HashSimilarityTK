using DiNet.HashSimilarityTK.Core;
using System.Collections;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;

namespace DiNet.HashSimilarityTK.Infrastructure;

public class ConcurrentDictionaryHashMatchBucker<T>(int signatureChunkStep, IHasher hasher) : IHashMatchBucket<T>
{
    private ConcurrentDictionary<Hash, LazyList<T>> _entries = [];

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

            var list = _entries.GetOrAdd(entireHash, static _ => new(4));
            lock (list)
            {
                list.Add(key);
            }
        }
    }
}

public class LazyList<T> : IEnumerable<T>
{
    private T? _first;
    private List<T>? _rest;
    private readonly int _capacity;

    public T? First => _first;
    public List<T>? Rest => _rest;

    public int Count => _first == null ? 0 : (1 + _rest?.Count ?? 0);

    public LazyList(int capacity)
    {
        _capacity = capacity;
    }

    public void Add(T value)
    {
        if(_first == null)
        {
            _first = value;
            return;
        }

        if(_rest == null)
        {
            _rest = new List<T>(_capacity) { value };
        }
        else
        {
            _rest.Add(value);
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        if (_first != null)
        {
            yield return _first;

            if (_rest != null)
                foreach (var item in _rest)
                    yield return item;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}