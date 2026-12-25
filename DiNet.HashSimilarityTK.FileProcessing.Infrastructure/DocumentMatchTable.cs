using DiNet.HashSimilarityTK.Core;
using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure.ZeroAllocationText;
using System.Buffers;

namespace DiNet.HashSimilarityTK.FileProcessing.Infrastructure;

public class DocumentMatchTable<TDocumentKey>(
    ITextMatchTable<DocumentFileLine> matchTable,
    Func<IDocument, long, DocumentFileLine> indexer) : IDocumentMatchTable<TDocumentKey>
{
    public Task Add(IDocument document, CancellationToken ct = default)
    {
        long lineNumber = 0;
        using var reader = document.OpenTextReader();

        char[] buffer = ArrayPool<char>.Shared.Rent(8192);
        var lineReader = new BufferedLineReader(reader, buffer);
        try
        {
            while (lineReader.TryReadLine(out var result))
            {
                ct.ThrowIfCancellationRequested();
                var key = indexer(document, lineNumber);
                matchTable.Add(result, key);
                lineNumber++;
            }
        }
        finally
        {
            ArrayPool<char>.Shared.Return(buffer);
        }

        return Task.CompletedTask;
    }

    public IEnumerable<IEnumerable<DocumentFileLine>> GetAllMatches()
        => matchTable.EnumerateAllMatchings().Result;
}