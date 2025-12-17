namespace Spy.WepApi.Utils.Lock;

public interface IGameLockProvider
{
    Task<IAsyncDisposable> AcquireLock(string gameId);
    
    void RemoveLock(string gameId);
}