using DiNet.HashSimilarityTK.Core;
using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;
using DiNet.HashSimilarityTK.MetricsEngine.Core;

namespace DiNet.HashSimilarityTK.MetricsEngine.Application;


public class JaccardSimilarityService(JaccardSimilarityOptions options) : ISimilarityService
{

    public SimilarityTable ComputeSimilarity(Match<DocumentFileLine> match, IDocumentStore store)
    {
        using var threadSeen = new ThreadLocal<HashSet<long>>(() =>
        {
            return [];
        });

        using var threadUnique = new ThreadLocal<List<long>>(() =>
        {
            return [];
        });


        var intersectionCounts = new ShardedCounter<(long, long)>(
            shardBits: options.IntersectionShardBits,
            hash: static k => HashCode.Combine(k.Item1, k.Item2));

        var docSizes = new ShardedCounter<long>(
            shardBits: options.DocSizeShardBits,
            hash: static k => HashCode.Combine(k));

        Parallel.ForEach(match.Result, (group) =>
        {
            var seen = threadSeen.Value!;
            var uniqueDocs = threadUnique.Value!;

            try
            {
                foreach (var item in group)
                    if (seen.Add(item.DocumentId)) uniqueDocs.Add(item.DocumentId);

                int n = uniqueDocs.Count;
                if (n < 2 || n > options.MaximumBucketSizeAbsolute) return; // We are expecting any pair, or bounded bucket, so skipping

                for (int k = 0; k < n; k++)
                {
                    var key = uniqueDocs[k];
                    docSizes.Increment(key);
                }


                for (int x = 0; x < n; x++)
                {
                    long id1 = uniqueDocs[x];
                    for (int y = x + 1; y < n; y++)
                    {
                        long id2 = uniqueDocs[y];
                        long a = id1 < id2 ? id1 : id2;
                        long b = id1 < id2 ? id2 : id1;

                        
                        intersectionCounts.Increment((a, b));
                    }
                }
            }
            finally
            {
                uniqueDocs.Clear();
                seen.Clear();
            }
        });

        var docSizesDict = docSizes.MergeAll();
        var intersectionsDict = intersectionCounts.MergeAll();

        var scores = new Dictionary<(long, long), double>(intersectionsDict.Count);

        foreach (var kvp in intersectionsDict)
        {
            (long doc1, long doc2) = kvp.Key;
            var intersection = kvp.Value;

            if (!docSizesDict.TryGetValue(doc1, out int s1) || s1 == 0) continue;
            if (!docSizesDict.TryGetValue(doc2, out int s2) || s2 == 0) continue;

            int union = s1 + s2 - intersection;
            if (union == 0) continue;

            scores[kvp.Key] = (double)intersection / union;
        }

        return new(scores);
    }
}

public sealed class JaccardSimilarityOptions
{
    public const int DefaultDocSizeShardBits = 5;      // 32 
    public const int DefaultIntersectionShardBits = 7; // 128 

    /// <summary>
    /// Buckets larger than this are skipped so we don't generate too many unnecessary pairs (memory + time).
    /// Typically these are high-frequency tokens
    /// </summary>
    public int MaximumBucketSizeAbsolute { get; set; } = 1000;
    public int DocSizeShardBits { get; set; } = DefaultDocSizeShardBits; // For document size counter - high hit rate at the same doc
    public int IntersectionShardBits { get; set; } = DefaultIntersectionShardBits; // For intersection table (docA, docB) - low hit rate at the same pair
}