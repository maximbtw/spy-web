using Spy.WepApi.Models;

namespace Spy.WepApi.Interfaces;

public interface ISessionService
{
    bool TryGetUserBySessionId(Guid sessionId, out User? user);
    
    Guid CreateSession(string discordId, string username, string avatarUrl);
    
    void RemoveSession(Guid sessionId);
}