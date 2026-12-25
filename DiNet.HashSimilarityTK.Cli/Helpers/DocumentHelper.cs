using DiNet.HashSimilarityTK.FileProcessing.Infrastructure;

namespace DiNet.HashSimilarityTK.Cli.Helpers;

public static class DocumentHelper
{
    public static async Task<List<string>> ReadLineRange(this IAsyncEnumerable<LineData> lines, int startLine, int length)
        => await lines.Skip(startLine).Take(length).Select(x => x.Text).ToListAsync();

}
