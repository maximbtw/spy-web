namespace Spy.WepApi.Utils.Lock;

public class GameLockProvider : IGameLockProvider
{
    private readonly System.Threading.Lock _syncRoot = new();
    private readonly Dictionary<string, GameLockEntry> _locks = new();

    public async Task<IAsyncDisposable> AcquireLock(string gameId)
    {
        GameLockEntry entry;
        lock (_syncRoot)
        {
            if (!_locks.TryGetValue(gameId, out GameLockEntry? existing))
            {
                existing = new GameLockEntry();
                _locks.Add(gameId, existing);
            }

            entry = existing;
            entry.ReferenceCount++;
        }

        await entry.Semaphore.WaitAsync().ConfigureAwait(false);
        return new GameLockLease(() => Release(gameId, entry));
    }

    private void Release(string gameId, GameLockEntry entry)
    {
        lock (_syncRoot)
        {
            entry.Semaphore.Release();
            entry.ReferenceCount--;
            if (entry.ReferenceCount == 0)
            {
                _locks.Remove(gameId);
                entry.Semaphore.Dispose();
            }
        }
    }
}
