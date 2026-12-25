using DiNet.HashSimilarityTK.Cli.Handlers.Common;
using DiNet.HashSimilarityTK.Cli.Services.LSH;
using DiNet.HashSimilarityTK.Core;
using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;

namespace DiNet.HashSimilarityTK.Cli.Handlers.TopFileSimilarity;


public record DocumentMatchContext(
    Match<DocumentFileLine> Groups,
    IDocumentStore Store
);

public interface IDocumentMatchService
{
    Task<DocumentMatchContext> ExtractMatchGroupsAsync(
        IDocumentStore store,
        LSHBaseQuery config,
        CancellationToken ct = default);
}

public class DocumentMatchService(ILSHBuilderFactory engineFactory) : IDocumentMatchService
{
    public async Task<DocumentMatchContext> ExtractMatchGroupsAsync(
        IDocumentStore store,
        LSHBaseQuery config,
        CancellationToken ct = default)
    {
        var engine = engineFactory.Create(config);
        var groups = await engine.BuildAsync(store, ct);
        return new DocumentMatchContext(groups, store);
    }
}
