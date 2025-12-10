using Spy.WepApi.Models;

namespace Spy.WepApi.Interfaces;

public interface ISessionService
{
    bool TryGetUserBySessionId(string sessionId, out User? user);
    
    string CreateSession(string discordId, string username, string avatarUrl);
    
    void RemoveSession(string sessionId);
}