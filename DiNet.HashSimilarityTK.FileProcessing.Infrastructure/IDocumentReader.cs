using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;

namespace DiNet.HashSimilarityTK.FileProcessing.Infrastructure;

public readonly record struct LineData(long OriginalLineNumber, string Text);

public delegate void LineSpanAction(long lineNumber, long originalNumber, ReadOnlySpan<char> line);

public interface IDocumentReader
{
    public void ForEachLine(IDocument document, LineSpanAction action, CancellationToken ct = default);
    IAsyncEnumerable<LineData> EnumerateLines(IDocument document, CancellationToken ct);
    long CountLines(IDocument document, CancellationToken ct = default);
}