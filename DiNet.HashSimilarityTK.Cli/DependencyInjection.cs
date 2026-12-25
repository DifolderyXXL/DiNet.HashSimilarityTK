using DiNet.CliToolkit.Abstraction;
using DiNet.CliToolkit.Services;
using DiNet.HashSimilarityTK.Cli.Handlers.LongestSequence;
using DiNet.HashSimilarityTK.Cli.Handlers.RepositoryStatistics;
using DiNet.HashSimilarityTK.Cli.Handlers.TopFileSimilarity;
using DiNet.HashSimilarityTK.Cli.Services.FileSystem;
using DiNet.HashSimilarityTK.Cli.Services.LSH;
using DiNet.HashSimilarityTK.Cli.Services.Telemetry;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure;
using DiNet.HashSimilarityTK.FileProcessing.Infrastructure.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace DiNet.HashSimilarityTK.Cli;

public static class DependencyInjection
{
    private static readonly Lock ConsoleLock = new();
    public static void ConfigureObservability(this HostApplicationBuilder builder, LogLevel logLevel)
    {
        builder.Logging.ClearProviders();
        builder.Logging.SetMinimumLevel(logLevel);

        if (logLevel != LogLevel.None)
        {
            builder.Logging.AddConsole();
            builder.Logging.AddFilter("Microsoft.Hosting", LogLevel.Warning);
            builder.Logging.AddFilter("Microsoft.Extensions.Hosting", LogLevel.Warning);
        }

        builder.Services.AddSingleton(Diagnostics.Source);
        builder.Services.AddSingleton<ITelemetry, Telemetry>();

        if(logLevel <= LogLevel.Debug)
        {
            ActivitySource.AddActivityListener(new ActivityListener
            {
                ShouldListenTo = source => source.Name == Diagnostics.Source.Name,
                Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
                ActivityStopped = activity =>
                {
                    var ms = activity.Duration.TotalMilliseconds;
                    var isError = activity.Status == ActivityStatusCode.Error;

                    var depth = 0;
                    var parent = activity.Parent;
                    while (parent is not null)
                    {
                        depth++;
                        parent = parent.Parent;
                    }
                    var indent = new string('\t', depth);

                    lock (ConsoleLock)
                    {
                        Console.ForegroundColor = isError ? ConsoleColor.Red : ConsoleColor.DarkGray;

                        Console.Error.WriteLine($"[trace] {indent}{activity.DisplayName} — {ms:F1} ms {(isError ? "[FAILED]" : "")}");
                        Console.ResetColor();
                    }

                }
            });
        }
    }

    public static void ConfigureBusinessServices(this IServiceCollection services)
    {
        services.AddSingleton<ILSHBuilderFactory, LSHBuilderFactory>();
        services.AddSingleton<IDocumentMatchService, DocumentMatchService>();
        services.AddSingleton(new LineFilterBuilder()
            .IgnoreWhitespace()
            .MinLength(3)
            .IgnoreStructuralSymbols()
            .IgnoreComments()
            .IgnoreImports()
            .Build());

        services.AddSingleton<DocumentReader>();
        services.AddSingleton<IDocumentReader>(sp => sp.GetRequiredService<DocumentReader>());
        services.Decorate<IDocumentReader, FilteredDocumentReader>();


        services.AddSingleton<ISequenceSimilarityService, StraightSequenceSimilarityService>();
        services.AddSingleton<ITopSimilarityService, JaccardTopSimilarityService>();
        services.AddSingleton<IRepositoryIndexer, FilteredRepositoryIndexer>();
        services.AddSingleton<IFileSystemProvider, IgnoredFileSystemProvider>();

        services.AddSingleton<ISimilarityContextProvider, SimilarityContextProvider>();
    }

    public static void ConfigureCli(this IServiceCollection services)
    {
        services.AddCliToolkit(cli =>
        {
            cli.UseKebabCaseFormatter();
            cli.Handlers
                .IntroduceHelpCommand("help")
                .Register<GetTopFileSimilarityHandler>("top")
                .Register<GetLongestSequenceSimilarityHandler>("seq")
                .Register<IndexingStatisticsHandler>("index");

            cli.Presenters.Register<TopFileSimilarityResponse, TopFileSimilarityPresenter>();
            cli.Presenters.Register<LongestSequenceResponse, LongestSequencePresenter>();
        });

        services.AddSingleton<IQueryHandlerResolver>(sp =>
            new TelemetryQueryHandlerResolver(
                new DefaultQueryHandlerResolver(sp),
                sp.GetRequiredService<ITelemetry>()));
    }
}
