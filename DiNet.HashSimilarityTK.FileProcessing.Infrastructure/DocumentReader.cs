using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure.ZeroAllocationText;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace DiNet.HashSimilarityTK.FileProcessing.Infrastructure;

public class DocumentReader : IDocumentReader
{
    public long CountLines(IDocument document, CancellationToken ct = default)
    {
        long count = 0;
        ForEachLine(document, (_, _, _) => count++, ct);
        return count;
    }

    public void ForEachLine(IDocument document, LineSpanAction action, CancellationToken ct = default)
    {
        using var reader = document.OpenTextReader();
        char[] rented = ArrayPool<char>.Shared.Rent(8192);
        try
        {
            var lineReader = new BufferedLineReader(reader, rented);

            long lineNumber = 0;
            while (lineReader.TryReadLine(out ReadOnlySpan<char> line))
            {
                action(lineNumber, lineNumber, line);
                lineNumber++;
            }
        }
        finally
        {
            ArrayPool<char>.Shared.Return(rented);
        }
    }

    public async IAsyncEnumerable<LineData> EnumerateLines(
        IDocument document,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var reader = document.OpenTextReader();
        long originalLineNumber = 0;
        string? line;
        while ((line = await reader.ReadLineAsync(ct)) != null)
        {
            yield return new LineData(originalLineNumber, line);
            originalLineNumber++;
        }
    }
}
