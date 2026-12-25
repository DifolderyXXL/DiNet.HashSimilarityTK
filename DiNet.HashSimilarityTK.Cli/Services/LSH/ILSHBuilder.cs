using DiNet.HashSimilarityTK.Cli.Handlers.Common;
using DiNet.HashSimilarityTK.Cli.Services.Telemetry;
using DiNet.HashSimilarityTK.Core;
using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure.Indexing;
using DiNet.HashSimilarityTK.Infrastructure;

namespace DiNet.HashSimilarityTK.Cli.Services.LSH;

public interface ILSHBuilder
{
    Task<Match<DocumentFileLine>> BuildAsync(IDocumentStore store, CancellationToken ct);
}

public class LSHBuilder(
    LSHBaseQuery config,
    IDocumentReader reader,
    ITelemetry telemetry) : ILSHBuilder
{
    public async Task<Match<DocumentFileLine>> BuildAsync(IDocumentStore store, CancellationToken ct)
    {
        var matchTable = new MatchSet<DocumentFileLine>(
            config.ShingleSize, config.NumHashes, config.ChunkStep, config.Seed);

        var indexer = new DocumentIndexer(new XxHasher(config.Seed), reader, matchTable);
        var stats = new DocumentStatsStore(store);
        var proc = new ParallelDocumentProcessingService(store, indexer, stats);

        await telemetry.ProcessAsync("Document processing", proc.ProcessAllDocumentsAsync, ct);

        return matchTable.EnumerateAllMatchings();
    }
}
