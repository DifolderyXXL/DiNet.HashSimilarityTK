using DiNet.HashSimilarityTK.Core;
using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;
using System.Runtime.InteropServices;

namespace DiNet.HashSimilarityTK.FileProcessing.Infrastructure.Indexing;

public sealed class DocumentIndexer(
    IHasher hasher,
    IDocumentReader reader,
    ITextMatchTable<DocumentFileLine> matchTable) : IDocumentIndexer
{
    public Task<DocumentIndexResult> IndexAsync(IDocument document, CancellationToken ct)
    {
        var hashes = new List<Hash>();
        long lastLine = -1;

        reader.ForEachLine(document, (number, original, line) =>
        {
            var hash = hasher.Hash(MemoryMarshal.AsBytes(line));
            matchTable.Add(line, new DocumentFileLine(document.Id, original, hash));
            hashes.Add(hash);
            lastLine = original;
        }, ct);

        return Task.FromResult(new DocumentIndexResult(document.Id, hashes, lastLine + 1));
    }
}
