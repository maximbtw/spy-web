namespace Spy.WepApi.Interfaces;

public interface IConnectionService
{
    void Add(string userId, string connectionId);
    
    void Remove(string connectionId);
    
    bool TryGetConnectionId(string userId, out string connectionId);
}