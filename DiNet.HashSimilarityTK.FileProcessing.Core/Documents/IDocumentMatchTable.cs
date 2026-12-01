namespace DiNet.HashSimilarityTK.FileProcessing.Core.Documents;

public interface IDocumentMatchTable<TDocumentKey>
{
    public Task Add(IDocument document, CancellationToken ct);
    public IEnumerable<IEnumerable<DocumentFileLine>> GetAllMatches();
}
