namespace Spy.WepApi.Utils.Lock;

public interface IGameLockProvider
{
    public Task<IAsyncDisposable> AcquireLock(string gameId);
}