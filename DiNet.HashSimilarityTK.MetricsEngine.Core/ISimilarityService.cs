using DiNet.HashSimilarityTK.Core;
using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;

namespace DiNet.HashSimilarityTK.MetricsEngine.Core;

public interface ISimilarityService
{
    SimilarityTable ComputeSimilarity(DistinctMatch<DocumentFileLine> match, IDocumentStore store);
}