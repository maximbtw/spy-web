namespace Spy.WepApi.Utils.Lock;

public interface IGameLockProvider
{
    IDisposable AcquireLock(string roomId);
    
    void RemoveLock(string roomId);
}