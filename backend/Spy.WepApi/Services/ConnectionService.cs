using System.Collections.Concurrent;
using Spy.WepApi.Interfaces;

namespace Spy.WepApi.Services;

public class ConnectionService : IConnectionService
{
    private readonly ConcurrentDictionary<string, string> _userToConnectionIdIndex = new();

    public void Add(string userId, string connectionId)
    {
        _userToConnectionIdIndex[userId] = connectionId;
    }

    public void Remove(string connectionId)
    {
        var pair = _userToConnectionIdIndex.FirstOrDefault(x => x.Value == connectionId);
        if (!string.IsNullOrEmpty(pair.Key))
            _userToConnectionIdIndex.TryRemove(pair.Key, out _);
    }

    public bool TryGetConnectionId(string userId, out string connectionId)
    {
        return _userToConnectionIdIndex.TryGetValue(userId, out connectionId!);
    }
}