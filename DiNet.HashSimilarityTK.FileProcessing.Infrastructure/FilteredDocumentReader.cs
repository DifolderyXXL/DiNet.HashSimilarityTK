using DiNet.HashSimilarityTK.FileProcessing.Core;
using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;

namespace DiNet.HashSimilarityTK.FileProcessing.Infrastructure;

public class FilteredDocumentReader(IDocumentReader baseReader, IDocumentLineFilter filter) : IDocumentReader
{
    public long CountLines(IDocument document, CancellationToken ct = default)
    {
        long count = 0;
        ForEachLine(document, (_, _, _) => count++, ct);
        return count;
    }

    public IAsyncEnumerable<LineData> EnumerateLines(
        IDocument document,
        CancellationToken ct = default)
    {
        return baseReader.EnumerateLines(document, ct)
            .Where(x => filter.FilterLine(x.Text));
    }

    public void ForEachLine(IDocument document, LineSpanAction action, CancellationToken ct = default)
    {
        long realNumber = 0;
        baseReader.ForEachLine(document, (number, original, line) =>
        {
            if (filter.FilterLine(line))
                action(realNumber++, original, line);
        }, ct);
    }
}