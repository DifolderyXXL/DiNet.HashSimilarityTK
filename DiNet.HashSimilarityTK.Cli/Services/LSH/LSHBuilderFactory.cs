using DiNet.HashSimilarityTK.Cli.Handlers.Common;
using DiNet.HashSimilarityTK.Cli.Services.Telemetry;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure;

namespace DiNet.HashSimilarityTK.Cli.Services.LSH;

public interface ILSHBuilderFactory
{
    ILSHBuilder Create(LSHBaseQuery config);
}


public class LSHBuilderFactory(
    IDocumentReader reader,
    ITelemetry telemetry) : ILSHBuilderFactory
{
    public ILSHBuilder Create(LSHBaseQuery config)
    {
        return new LSHBuilder(config, reader, telemetry);
    }
}