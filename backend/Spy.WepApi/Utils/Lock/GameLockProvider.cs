using System.Collections.Concurrent;

namespace Spy.WepApi.Utils.Lock;

public class GameLockProvider : IGameLockProvider
{
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();

    public IDisposable AcquireLock(string roomId)
    {
        SemaphoreSlim semaphore = _locks.GetOrAdd(roomId, _ => new SemaphoreSlim(1, 1));
        semaphore.Wait();

        return new Releaser(() =>
        {
            semaphore.Release();
        });
    }

    public void RemoveLock(string roomId)
    {
        if (_locks.TryRemove(roomId, out SemaphoreSlim? semaphore))
        {
            semaphore.Dispose();
        }
    }

    private class Releaser : IDisposable
    {
        private readonly Action _release;
        private bool _disposed;

        public Releaser(Action release)
        {
            _release = release;
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _release();
                _disposed = true;
            }
        }
    }
}