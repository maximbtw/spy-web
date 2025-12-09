using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Configuration;
using Spy.WepApi.Hubs;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers;

internal abstract class GameModifierHandlerBase
{
    private readonly Hub _hub;
    protected readonly ISessionService SessionService;
    protected readonly IGameRoomService GameRoomService;
    protected readonly IGameLockProvider GameLockProvider;


    public GameModifierHandlerBase(
        Hub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider)
    {
        _hub = hub;

        SessionService = sessionService;
        GameRoomService = gameRoomService;
        GameLockProvider = gameLockProvider;
    }

    protected async ValueTask<User?> GetUserOrNull(bool call = true)
    {
        ClaimsPrincipal? claims = _hub.Context.User;
        if (claims != null)
        {
            string? sessionId = claims.FindFirst(Constants.SessionId)?.Value;
            if (!string.IsNullOrEmpty(sessionId))
            {
                if (SessionService.TryGetUserBySessionId(Guid.Parse(sessionId), out User? user))
                {
                    return user;
                }
            }
        }

        if (call)
        {
            await _hub.Clients.Caller.SendAsync(nameof(GameRoomEventError.UnauthorizedError));   
        }

        return null;
    }

    protected async Task AddUserToGroup(GameRoom gameRoom)
    {
        await _hub.Groups.AddToGroupAsync(_hub.Context.ConnectionId, gameRoom.Id);
    }
    
    protected async Task RemoveUserToGroup(GameRoom gameRoom)
    {
         await _hub.Groups.RemoveFromGroupAsync(_hub.Context.ConnectionId, gameRoom.Id);
    }
    
    protected async Task<bool> UpdateAndNotifyGameUpdated(GameRoom gameRoom)
    {
        Result<GameRoom> gameUpdate = this.GameRoomService.Update(gameRoom);
        if (gameUpdate.IsSuccess)
        {
            await _hub.Clients.Group(gameRoom.Id).SendAsync(nameof(GameRoomEvent.GameChangedNotify), gameRoom);   
            return true;
        }

        await SendUnexpectedErrorToCaller(gameUpdate.Error!);

        return false;
    }

    protected async Task NotifyGameUpdated(GameRoom gameRoom)
    {
        await _hub.Clients.Group(gameRoom.Id).SendAsync(nameof(GameRoomEvent.GameChangedNotify), gameRoom);
    }
    
    protected async Task SendUnexpectedErrorToCaller(string error)
    {
        await _hub.Clients.Caller.SendAsync(nameof(GameRoomEventError.UnexpectedError), error);
    }
    
    protected async Task SendExpectedErrorToCaller(string error)
    {
        await _hub.Clients.Caller.SendAsync(nameof(GameRoomEventError.ExpectedError), error);
    }
}