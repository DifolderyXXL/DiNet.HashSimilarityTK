using DiNet.HashSimilarityTK.Core;

namespace DiNet.HashSimilarityTK.FileProcessing.Core.Documents;

public readonly record struct DocumentFileLine(long DocumentId, long LineIndex, Hash LineHash);