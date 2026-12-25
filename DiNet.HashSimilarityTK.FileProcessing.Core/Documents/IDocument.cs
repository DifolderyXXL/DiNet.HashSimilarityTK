namespace DiNet.HashSimilarityTK.FileProcessing.Core.Documents;

public interface IDocument : ITreeRoute
{
    public long LineCount { get; }
    public TextReader OpenTextReader();
}
