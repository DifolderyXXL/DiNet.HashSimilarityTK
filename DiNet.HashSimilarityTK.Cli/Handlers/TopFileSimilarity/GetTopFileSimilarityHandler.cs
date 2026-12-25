using DiNet.CliToolkit.Abstraction;
using DiNet.HashSimilarityTK.Cli.Handlers.Common;
using DiNet.HashSimilarityTK.Cli.Services.Telemetry;
using DiNet.HashSimilarityTK.MetricsEngine.Application;

namespace DiNet.HashSimilarityTK.Cli.Handlers.TopFileSimilarity;


public record GetTopFileSimilarityQuery(
    JaccardSimilarityOptions options,
    int Top = 5) : LSHBaseQuery, IQuery<TopFileSimilarityResponse>;

internal class GetTopFileSimilarityHandler(
    ISimilarityContextProvider contextProvider,
    ITopSimilarityService similarityService,
    ITelemetry telemetry) : IQueryHandler<GetTopFileSimilarityQuery, TopFileSimilarityResponse>
{
    public async Task<TopFileSimilarityResponse> Handle(GetTopFileSimilarityQuery query, CancellationToken ct)
    {
        var context = await contextProvider.PrepareAsync(query, ct);

        var topScores = telemetry.Process(
                    "Compute similarity",
                    (context, query, similarityService),
                    static state => state.similarityService
                        .ComputeSimilarity(state.context.Groups, state.context.Store, state.query.options)
                        .OrderByDescending(x => x.Similarity)
                        .Take(state.query.Top)
                        .ToList());

        var pairs = topScores
           .Select(s => new TopFilePair(
               context.Store.GetDocument(s.FileA)?.FullPath ?? "Unknown",
               context.Store.GetDocument(s.FileB)?.FullPath ?? "Unknown",
               s.Similarity))
           .ToList();

        return new TopFileSimilarityResponse(query.Root, query.Top, pairs);
    }
}
