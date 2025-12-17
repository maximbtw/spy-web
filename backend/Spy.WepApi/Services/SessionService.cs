using System.Collections.Concurrent;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;

namespace Spy.WepApi.Services;

public class SessionService : ISessionService
{
    private readonly ConcurrentDictionary<string, User> _sessions = new();

    public bool TryGetUserBySessionId(string sessionId, out User? user)
    {
        return _sessions.TryGetValue(sessionId, out  user);
    }

    public string CreateSession(string userId, string username, string avatarUrl)
    {
        var sessionId = Guid.NewGuid().ToString();
        var user = new User
        {
            UserId = userId,
            Username = username,
            AvatarUrl = avatarUrl,
            SessionId = sessionId
        };
        
        _sessions[sessionId] = user;
        
        return sessionId;
    }

    public void RemoveSession(string sessionId)
    {
        _sessions.TryRemove(sessionId, out _);
    }
}
