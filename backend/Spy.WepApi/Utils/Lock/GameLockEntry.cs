namespace Spy.WepApi.Utils.Lock;

internal sealed class GameLockEntry
{
    public SemaphoreSlim Semaphore { get; } = new(1, 1);
    public int ReferenceCount { get; set; }
}
