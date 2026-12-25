using DiNet.HashSimilarityTK.Cli.Handlers.Common;
using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure.Indexing;

namespace DiNet.HashSimilarityTK.Cli.Services.FileSystem;

public interface IRepositoryIndexer
{
    IDocumentStore Index(RootBaseQuery query);
}

internal sealed class FilteredRepositoryIndexer(
    IFileSystemProvider fileSystemProvider) : IRepositoryIndexer
{
    public IDocumentStore Index(RootBaseQuery query)
    {
        var fileSystem = fileSystemProvider.Provide(query);
        var indexer = new FileSystemIndexer(fileSystem);
        return indexer.BuildIndex(query.Root);
    }
}
