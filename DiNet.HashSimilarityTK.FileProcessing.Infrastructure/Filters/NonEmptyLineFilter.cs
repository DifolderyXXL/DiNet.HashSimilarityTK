using DiNet.HashSimilarityTK.FileProcessing.Core;

namespace DiNet.HashSimilarityTK.FileProcessing.Infrastructure.Filters;

public class NonEmptyLineFilter : IDocumentLineFilter
{
    public bool FilterLine(ReadOnlySpan<char> line)
        => !(line.IsWhiteSpace() || line.IsEmpty); 
}
