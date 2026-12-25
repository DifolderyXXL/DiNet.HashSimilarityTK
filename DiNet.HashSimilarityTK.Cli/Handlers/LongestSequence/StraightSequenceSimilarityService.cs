using DiNet.HashSimilarityTK.Core;
using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;
using DiNet.HashSimilarityTK.MetricsEngine.Application;

namespace DiNet.HashSimilarityTK.Cli.Handlers.LongestSequence;

public interface ISequenceSimilarityService
{
    SequenceResult? ComputeSimilarity(
        Match<DocumentFileLine> groups,
        uint maxBucketSizeLimit,
        bool compareDifferentDocuments);
}

internal sealed class StraightSequenceSimilarityService : ISequenceSimilarityService
{
    private readonly StraightSimilarityBlockService _inner = new();

    public SequenceResult? ComputeSimilarity(
        Match<DocumentFileLine> groups, uint maxBucketSizeLimit, bool compareDifferentDocuments) =>
        _inner.ComputeSimilarity(groups, maxBucketSizeLimit, compareDifferentDocuments);
}
