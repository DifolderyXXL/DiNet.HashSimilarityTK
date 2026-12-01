using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;

namespace DiNet.HashSimilarityTK.FileProcessing.Core;

public interface IDocumentDirectory : ITreeRoute
{
    public long DocumentCount { get; }
    public long DirectoryCount { get; }
    public IEnumerable<IDocumentDirectory> GetDirectories();
    public IEnumerable<IDocument> GetDocuments();
}
