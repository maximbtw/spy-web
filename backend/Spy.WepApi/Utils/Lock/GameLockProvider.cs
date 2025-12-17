using System.Collections.Concurrent;

namespace Spy.WepApi.Utils.Lock;

public class GameLockProvider : IGameLockProvider
{
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();

    public async Task<IAsyncDisposable> AcquireLock(string gameId)
    {
        SemaphoreSlim semaphore = _locks.GetOrAdd(
            gameId,
            _ => new SemaphoreSlim(1, 1)
        );

        await semaphore.WaitAsync().ConfigureAwait(false);

        return new AsyncReleaser(semaphore);
    }

    public void RemoveLock(string gameId)
    {
        if (_locks.TryRemove(gameId, out SemaphoreSlim? semaphore))
        {
            semaphore.Dispose();
        }
    }

    private sealed class AsyncReleaser : IAsyncDisposable
    {
        private readonly SemaphoreSlim _semaphore;
        private bool _released;

        public AsyncReleaser(SemaphoreSlim semaphore)
        {
            _semaphore = semaphore;
        }

        public ValueTask DisposeAsync()
        {
            if (_released)
            {
                return ValueTask.CompletedTask;
            }

            _released = true;
            _semaphore.Release();
            return ValueTask.CompletedTask;
        }
    }
}