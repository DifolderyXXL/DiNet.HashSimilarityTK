using DiNet.HashSimilarityTK.Cli.Handlers.Common;
using DiNet.HashSimilarityTK.Cli.Services.FileSystem;
using DiNet.HashSimilarityTK.Cli.Services.Telemetry;

namespace DiNet.HashSimilarityTK.Cli.Handlers.TopFileSimilarity;

public interface ISimilarityContextProvider
{
    Task<DocumentMatchContext> PrepareAsync(LSHBaseQuery query, CancellationToken ct = default);
}
internal sealed class SimilarityContextProvider(
    IRepositoryIndexer indexer,
    IDocumentMatchService matchService,
    ITelemetry telemetry) : ISimilarityContextProvider
{
    public async Task<DocumentMatchContext> PrepareAsync(
        LSHBaseQuery query, CancellationToken ct = default)
    {
        var store = telemetry.Process("Index", () => indexer.Index(query));
        return await matchService.ExtractMatchGroupsAsync(store, query, ct);
    }
}