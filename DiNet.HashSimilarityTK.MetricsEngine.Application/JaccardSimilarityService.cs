using DiNet.HashSimilarityTK.Core;
using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;
using DiNet.HashSimilarityTK.MetricsEngine.Core;
using System.Runtime.InteropServices;

namespace DiNet.HashSimilarityTK.MetricsEngine.Application;

public class JaccardSimilarityService(JaccardSimilarityOptions options) : ISimilarityService
{
    public SimilarityTable ComputeSimilarity(Match<DocumentFileLine> match, IDocumentStore store)
    {
        var intersectionCounts = new Dictionary<(long, long), int>();

        var docSizes = new Dictionary<long, int>();

        var seen = new HashSet<long>();
        var uniqueDocs = new List<long>();
        foreach (var group in match.Result)
        {
            uniqueDocs.Clear();
            seen.Clear();

            foreach (var item in group)
            {
                if (seen.Add(item.DocumentId))
                    uniqueDocs.Add(item.DocumentId);
            }

            int n = uniqueDocs.Count;
            if (n == 0) continue;

            for (int k = 0; k < n; k++)
            {
                ref int sz = ref CollectionsMarshal.GetValueRefOrAddDefault(
                    docSizes, uniqueDocs[k], out _);
                sz++;
            }

            if (n < 2) continue; // We are expecting any pair, so skipping

            if (n > options.MaximumBucketSizeAbsolute)
            {
                continue;
            }

            for (int x = 0; x < n; x++)
            {
                long id1 = uniqueDocs[x];
                for (int y = x + 1; y < n; y++)
                {
                    long id2 = uniqueDocs[y];
                    long a = id1 < id2 ? id1 : id2;
                    long b = id1 < id2 ? id2 : id1;

                    ref int c = ref CollectionsMarshal.GetValueRefOrAddDefault(
                        intersectionCounts, (a, b), out _);
                    c++;
                }
            }
        }

        var scores = new Dictionary<(long, long), double>();

        foreach (var kvp in intersectionCounts)
        {
            (long doc1, long doc2) = kvp.Key;
            var intersection = kvp.Value;

            if (!docSizes.TryGetValue(doc1, out int s1) || s1 == 0) continue;
            if (!docSizes.TryGetValue(doc2, out int s2) || s2 == 0) continue;

            int union = s1 + s2 - intersection;
            if (union == 0) continue;

            scores[kvp.Key] = (double)intersection / union;
        }

        return new(scores);
    }
}

public sealed class JaccardSimilarityOptions
{
    /// <summary>
    /// Buckets larger than this are skipped so we don't generate too many unnecessary pairs (memory + time).
    /// Typically these are high-frequency tokens
    /// </summary>
    public int MaximumBucketSizeAbsolute { get; set; } = 1000;
}