using DiNet.CliToolkit.Abstraction;

namespace DiNet.HashSimilarityTK.Cli.Handlers.TopFileSimilarity;

public sealed record TopFileSimilarityResponse(
    string Root,
    int Top,
    IReadOnlyList<TopFilePair> Pairs);

public sealed record TopFilePair(
    string FileA,
    string FileB,
    double Similarity);

internal sealed class TopFileSimilarityPresenter
    : IDataPresenter<TopFileSimilarityResponse>
{
    public void Present(TopFileSimilarityResponse response)
    {
        Console.WriteLine($"Top {response.Top} most similar files in: {response.Root}");

        if (response.Pairs.Count == 0)
        {
            Console.WriteLine("  No similar file pairs found.");
            return;
        }

        for (int i = 0; i < response.Pairs.Count; i++)
        {
           
            var p = response.Pairs[i];
            var r1 = Path.GetRelativePath(response.Root, p.FileA);
            var r2 = Path.GetRelativePath(response.Root, p.FileB);
            Console.WriteLine($"  {i + 1,2}. {p.Similarity,6:P2}  {r1}  ↔  {r2}");
        }
    }
}