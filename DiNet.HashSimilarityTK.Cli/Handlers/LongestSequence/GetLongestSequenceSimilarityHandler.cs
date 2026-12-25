using DiNet.CliToolkit.Abstraction;
using DiNet.HashSimilarityTK.Cli.Handlers.Common;
using DiNet.HashSimilarityTK.Cli.Handlers.TopFileSimilarity;
using DiNet.HashSimilarityTK.Cli.Helpers;
using DiNet.HashSimilarityTK.Cli.Services.Telemetry;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure;

namespace DiNet.HashSimilarityTK.Cli.Handlers.LongestSequence;

public record GetLongestSequenceSimilarityQuery(
    uint MaxBucketSizeLimit = 100,
    bool CompareDifferentDocuments = false) : LSHBaseQuery, IQuery<LongestSequenceResponse>;

internal class GetLongestSequenceSimilarityHandler(
    ISimilarityContextProvider contextProvider,
    ISequenceSimilarityService sequenceService,
    DocumentReader reader,
    ITelemetry telemetry) : IQueryHandler<GetLongestSequenceSimilarityQuery, LongestSequenceResponse>
{
    public async Task<LongestSequenceResponse> Handle(GetLongestSequenceSimilarityQuery query, CancellationToken ct)
    {
        var context = await contextProvider.PrepareAsync(query, ct);

        var sequence = telemetry.Process("Compute similarity", () =>
            sequenceService.ComputeSimilarity(
                context.Groups,
                query.MaxBucketSizeLimit,
                query.CompareDifferentDocuments));

        if (sequence is null)
            return new LongestSequenceResponse(query.Root, null);

        var linesA = await reader.EnumerateLines(context.Store.GetDocument(sequence.DocA)!, ct)
            .ReadLineRange((int)sequence.StartLineA, (int)sequence.Length);

        var linesB = await reader.EnumerateLines(context.Store.GetDocument(sequence.DocB)!, ct)
            .ReadLineRange((int)sequence.StartLineB, (int)sequence.Length);

        var data = new LongestSequenceData(
            FileA: context.Store.GetDocument(sequence.DocA)?.FullPath ?? "Unknown",
            FileB: context.Store.GetDocument(sequence.DocB)?.FullPath ?? "Unknown",
            StartLineA: sequence.StartLineA,
            StartLineB: sequence.StartLineB,
            Length: sequence.Length,
            LinesA: linesA,
            LinesB: linesB);

        return new LongestSequenceResponse(query.Root, data);
    }
}
 