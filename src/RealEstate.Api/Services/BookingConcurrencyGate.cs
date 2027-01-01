namespace RealEstate.Api.Services;

/// <summary>
/// Singleton concurrency gate backed by <see cref="SemaphoreSlim"/> to serialize
/// appointment overlap checks and booking writes against SQLite.
/// </summary>
public sealed class BookingConcurrencyGate : IDisposable
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public Task WaitAsync(CancellationToken cancellationToken = default) =>
        _semaphore.WaitAsync(cancellationToken);

    public void Release() => _semaphore.Release();

    public void Dispose() => _semaphore.Dispose();
}
