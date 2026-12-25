using DiNet.CliToolkit.Abstraction;

namespace DiNet.HashSimilarityTK.Cli.Handlers.LongestSequence;

public sealed record LongestSequenceResponse(
    string Root,
    LongestSequenceData? Data);

public sealed record LongestSequenceData(
    string FileA,
    string FileB,
    long StartLineA,
    long StartLineB,
    long Length,
    IReadOnlyList<string> LinesA,
    IReadOnlyList<string> LinesB);
internal sealed class LongestSequencePresenter
    : IDataPresenter<LongestSequenceResponse>
{
    public void Present(LongestSequenceResponse response)
    {
        Console.WriteLine($"Longest sequence in: {response.Root}");

        if (response.Data is null)
        {
            Console.WriteLine("  No pairs with similarity found.");
            return;
        }

        var d = response.Data;

        Console.WriteLine($"  File A: {d.FileA} (lines {d.StartLineA}..{d.StartLineA + d.Length - 1})");
        Console.WriteLine($"  File B: {d.FileB} (lines {d.StartLineB}..{d.StartLineB + d.Length - 1})");
        Console.WriteLine();

        for (int i = 0; i < d.Length; i++)
        {
            var lineNumA = d.StartLineA + (uint)i;
            var lineNumB = d.StartLineB + (uint)i;

            var textA = i < d.LinesA.Count ? d.LinesA[i] : "<EOF>";
            var textB = i < d.LinesB.Count ? d.LinesB[i] : "<EOF>";

            if (textA == textB)
            {
                Console.WriteLine($"[{lineNumA,4} | {lineNumB,4}] {textA}");
            }
            else
            {
                Console.WriteLine($"[{lineNumA,4} A] {textA}");
                Console.WriteLine($"[{lineNumB,4} B] {textB}");
                Console.WriteLine(new string('-', 40));
            }
        }
    }
}