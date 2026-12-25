using DiNet.HashSimilarityTK.Cli.Handlers.Common;
using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure.FileSystem;
using System.Text.RegularExpressions;

namespace DiNet.HashSimilarityTK.Cli.Services.FileSystem;

public interface IFileSystemProvider
{
    public IFileSystem Provide(RootBaseQuery config);
}
public class IgnoredFileSystemProvider : IFileSystemProvider
{
    public IFileSystem Provide(RootBaseQuery config)
    {
        return new GitIgnoredFileSystem(
            new RegexExtensionFileSystem(
                new IOFileSystem(),
                config.OnlyExtensions?.Value ?? new Regex(".*")),
            config.Ignore);
    }
}
