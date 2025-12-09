using System.Collections.Concurrent;

namespace Spy.WepApi.Utils;

public class RoomLock : IDisposable
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();

    private readonly SemaphoreSlim _semaphore;
    private bool _disposed;
    
    public RoomLock(string roomId)
    {
        _semaphore = _locks.GetOrAdd(roomId, _ => new SemaphoreSlim(1, 1));
        _semaphore.Wait(); // блокируем
    }
    
    public void Dispose()
    {
        if (!_disposed)
        {
            _semaphore.Release(); 
            _disposed = true;
        }
    }
}