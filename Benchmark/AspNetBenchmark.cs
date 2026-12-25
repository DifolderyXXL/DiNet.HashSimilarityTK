using BenchmarkDotNet.Attributes;
using DiNet.HashSimilarityTK.Cli.Handlers.Common;
using DiNet.HashSimilarityTK.Cli.Handlers.RepositoryStatistics;
using DiNet.HashSimilarityTK.Cli.Primitives;
using DiNet.HashSimilarityTK.Cli.Services.FileSystem;
using DiNet.HashSimilarityTK.Cli.Services.Telemetry;
using DiNet.HashSimilarityTK.FileProcessing.Core.Documents;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure.FileSystem;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure.Indexing;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure.ZeroAllocationText;
using System.Buffers;
using System.Text;

class ZeroRepositoryIndexer : IRepositoryIndexer
{
    public IDocumentStore Index(RootBaseQuery query)
    {
        var fileSystem = new IOFileSystem();
        var indexer = new FileSystemIndexer(fileSystem);
        return indexer.BuildIndex(query.Root);
    }
}

[MemoryDiagnoser]
public class AspNetBenchmark
{
    private IDocumentReader _reader = new DocumentReader();
    private ITelemetry _telemetry = new ZeroRunnerTelemetry();
    private IRepositoryIndexer _indexer = new ZeroRepositoryIndexer();

    private IndexingStatisticsHandler _handler;
    private GetIndexingStatisticsQuery _query;
    public AspNetBenchmark()
    {
        _handler = new(_indexer, _reader, _telemetry);
        _query = new GetIndexingStatisticsQuery()
        {
            RootPath = @"C:\C#\Leasure\HSIM TEST REPOSITORIES\aspnetcore",
            Ignore = @"C:\C#\Leasure\DiNet.HashSimilarityTK\hsim.ignore",
            OnlyExtensions = RegexValue.Parse(".cs", null)
        };
    }

    [Benchmark]
    public void Index()
    {
        _handler.Handle(_query, default);
    }
}

[MemoryDiagnoser]
public class LineReaderBenchmark
{
    private byte[] _data = null!;

    [Params(10_000, 100_000)]
    public int LineCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var sb = new StringBuilder(LineCount * 60);
        for (int i = 0; i < LineCount; i++)
        {
            sb.Append($"Line #{i}: Some sample text payload for benchmarking line readers.\r\n");
        }
        _data = Encoding.UTF8.GetBytes(sb.ToString());
    }

    [Benchmark(Baseline = true)]
    public int StreamReader_Default()
    {
        using var ms = new MemoryStream(_data, writable: false);
        using var reader = new StreamReader(ms, Encoding.UTF8);

        int totalChars = 0;
        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            totalChars += line.Length;
        }
        return totalChars;
    }

    [Benchmark]
    public int BufferedLineReader_ArrayPool()
    {
        using var ms = new MemoryStream(_data, writable: false);
        using var reader = new StreamReader(ms, Encoding.UTF8);

        char[] rented = ArrayPool<char>.Shared.Rent(8192);
        try
        {
            var lineReader = new BufferedLineReader(reader, rented);
            int totalChars = 0;
            while (lineReader.TryReadLine(out ReadOnlySpan<char> line))
            {
                totalChars += line.Length;
            }
            return totalChars;
        }
        finally
        {
            ArrayPool<char>.Shared.Return(rented);
        }
    }

    [Benchmark]
    public int BufferedLineReader_Stackalloc()
    {
        using var ms = new MemoryStream(_data, writable: false);
        using var reader = new StreamReader(ms, Encoding.UTF8);

        Span<char> buffer = stackalloc char[4096];
        var lineReader = new BufferedLineReader(reader, buffer);

        int totalChars = 0;
        while (lineReader.TryReadLine(out ReadOnlySpan<char> line))
        {
            totalChars += line.Length;
        }
        return totalChars;
    }
}