using DiNet.HashSimilarityTK.Core;
using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;
using DiNet.HashSimilarityTK.MetricsEngine.Application;
using DiNet.HashSimilarityTK.MetricsEngine.Core;

namespace DiNet.HashSimilarityTK.Cli.Handlers.TopFileSimilarity;

public interface ITopSimilarityService
{
    List<FileCompareScore> ComputeSimilarity(
        Match<DocumentFileLine> groups,
        IDocumentStore store,
        JaccardSimilarityOptions options);
}


internal sealed class JaccardTopSimilarityService : ITopSimilarityService
{
    public List<FileCompareScore> ComputeSimilarity(
        Match<DocumentFileLine> groups,
        IDocumentStore store,
        JaccardSimilarityOptions options)
    {
        var jaccard = new JaccardSimilarityService(options);
        return [.. jaccard.ComputeSimilarity(groups, store).GetAllScores()];
    }
}
