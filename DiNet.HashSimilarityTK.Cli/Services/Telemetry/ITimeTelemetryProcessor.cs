namespace DiNet.HashSimilarityTK.Cli.Services.Telemetry;

public interface ITelemetry
{
    Task<T> ProcessAsync<T>(string name,
        Func<CancellationToken, Task<T>> operation,
        CancellationToken ct = default);

    Task ProcessAsync(string name,
        Func<CancellationToken, Task> operation,
        CancellationToken ct = default);


    T Process<T>(string name,
        Func<T> operation);

    void Process(string name,
        Action operation);
    Task<TResult> ProcessAsync<TState, TResult>(string name, TState state, Func<TState, CancellationToken, Task<TResult>> operation, CancellationToken ct = default);
    TResult Process<TState, TResult>(string name, TState state, Func<TState, TResult> operation);
}
