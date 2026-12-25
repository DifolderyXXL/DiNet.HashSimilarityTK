using DiNet.CliToolkit.Abstraction;
using DiNet.HashSimilarityTK.Cli.Handlers.Common;
using DiNet.HashSimilarityTK.Cli.Services.FileSystem;
using DiNet.HashSimilarityTK.Cli.Services.Telemetry;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure;

namespace DiNet.HashSimilarityTK.Cli.Handlers.RepositoryStatistics;

public record GetIndexingStatisticsQuery(
    bool Verbose = false) : RootBaseQuery, IQuery<bool>;

public class IndexingStatisticsHandler(
    IRepositoryIndexer indexer,
    IDocumentReader reader,
    ITelemetry telemetry) : IQueryHandler<GetIndexingStatisticsQuery, bool>
{
    public async Task<bool> Handle(GetIndexingStatisticsQuery query, CancellationToken ct)
    {
        var store = telemetry.Process("Index", () => indexer.Index(query));

        var uniqueExtensions = new HashSet<string>();
        long totalLineCount = 0;
        foreach (var doc in store.GetAllDocuments())
        {
            uniqueExtensions.Add(Path.GetExtension(doc.FullPath));
            long lineCount = reader.CountLines(doc, ct);

            totalLineCount += lineCount;

            if (query.Verbose)
            {
                Console.WriteLine($"{doc.FullPath}\t=\t{lineCount}");
            }
        }

        double averageLinesPerDoc = store.DocumentCount > 0
            ? (double)totalLineCount / store.DocumentCount
            : 0;

        Console.WriteLine($"Total Documents Processed : {store.DocumentCount:N0}");

        Console.WriteLine($"Total Lines Indexed       : {totalLineCount:N0}");
        Console.WriteLine($"Average Lines per Doc     : {averageLinesPerDoc:F2}");
        Console.WriteLine($"Unique file extensions    : {string.Join(", ", uniqueExtensions)}");

        return true;
    }
}