namespace DiNet.HashSimilarityTK.FileProcessing.Core.Documents;

public interface IDocumentStore
{
    long DocumentCount { get; }
    IDocument? GetDocument(long id);
    IEnumerable<IDocument> GetAllDocuments();
}
