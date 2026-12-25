using DiNet.HashSimilarityTK.FileProcessing.Core;

namespace DiNet.HashSimilarityTK.FileProcessing.Infrastructure.Filters;

public class PrefixExcludeLineFilter : IDocumentLineFilter
{
    public PrefixExcludeLineFilter(string[] excludePrefixes)
    {
        ExcludePrefixes = excludePrefixes;
    }

    public string[] ExcludePrefixes { get; }

    public bool FilterLine(ReadOnlySpan<char> line)
    {
        var trimmed = line.Trim();
        foreach (var prefix in ExcludePrefixes)
        {
            if (trimmed.StartsWith(prefix, StringComparison.Ordinal))
                return false;
        }
        return true;
    }
}
