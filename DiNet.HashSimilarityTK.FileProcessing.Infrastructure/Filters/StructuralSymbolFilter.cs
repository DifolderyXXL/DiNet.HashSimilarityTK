using DiNet.HashSimilarityTK.FileProcessing.Core;

namespace DiNet.HashSimilarityTK.FileProcessing.Infrastructure.Filters;

public class StructuralSymbolFilter : IDocumentLineFilter
{
    private static readonly HashSet<string> StructuralSymbols = new(StringComparer.Ordinal)
    {
        "{", "}", "(", ")", ";", "};", "},", "[]", "{}"
    };

    private static readonly HashSet<string>.AlternateLookup<ReadOnlySpan<char>> StructuralSymbolsLookup =
        StructuralSymbols.GetAlternateLookup<ReadOnlySpan<char>>();

    public bool FilterLine(ReadOnlySpan<char> line)
        => !StructuralSymbolsLookup.Contains(line.Trim());
}
