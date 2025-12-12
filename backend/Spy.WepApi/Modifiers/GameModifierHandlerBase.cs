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
    private readonly GameModifierHub _gameModifierHub;
    
    protected readonly GameModifier GameModifier;
    protected readonly ISessionService SessionService;
    protected readonly IGameRoomService GameRoomService;
    protected readonly IGameLockProvider GameLockProvider;


    public GameModifierHandlerBase(
        GameModifier gameModifier,
        GameModifierHub gameModifierHub,
        ISessionService sessionService,
        IGameRoomService gameRoomService,
        IGameLockProvider gameLockProvider)
    {
        _gameModifierHub = gameModifierHub;

        GameModifier = gameModifier;
        SessionService = sessionService;
        GameRoomService = gameRoomService;
        GameLockProvider = gameLockProvider;
    }

    protected async ValueTask<User?> GetUserOrNull(bool call = true)
    {
        ClaimsPrincipal? claims = _gameModifierHub.GetUser();
        if (claims != null)
        {
            string? sessionId = claims.FindFirst(Constants.SessionId)?.Value;
            if (!string.IsNullOrEmpty(sessionId))
            {
                if (this.SessionService.TryGetUserBySessionId(sessionId, out User? user))
                {
                    return user;
                }
            }
        }

        if (call)
        {
            await TrySendMessageToCaller(nameof(GameRoomEventError.UnauthorizedError));
        }

        return null;
    }

    protected async Task AddUserToGroup(GameRoom gameRoom)
    {
        HubCallerContext context = _gameModifierHub.GetCallerContext()!;

        await _gameModifierHub.HubContext.Groups.AddToGroupAsync(context.ConnectionId, gameRoom.Id);
    }

    protected async Task RemoveUserToGroup(GameRoom gameRoom)
    {
        HubCallerContext context = _gameModifierHub.GetCallerContext()!;

        await _gameModifierHub.HubContext.Groups.RemoveFromGroupAsync(context.ConnectionId, gameRoom.Id);
    }

    protected async Task<bool> UpdateAndNotifyGameUpdated(GameRoom gameRoom)
    {
        Result<GameRoom> gameUpdate = this.GameRoomService.Update(gameRoom);
        if (gameUpdate.IsSuccess)
        {
            await NotifySubscribers(GameRoomEvent.GameChangedNotify, gameRoom);
            
            return true;
        }

        await SendUnexpectedErrorToCaller(gameUpdate.Error!);

        return false;
    }

    protected async Task NotifyGameUpdated(GameRoom gameRoom)
    {
        await NotifySubscribers(GameRoomEvent.GameChangedNotify, gameRoom);
    }
    
    protected async Task NotifySubscribers(GameRoomEvent @event, GameRoom gameRoom)
    {
        await _gameModifierHub.HubContext.Clients.Group(gameRoom.Id).SendAsync(nameof(@event), gameRoom);
    }
    protected async Task NotifySubscribers(GameRoomEvent @event, GameRoom gameRoom, object arg1)
    {
        await _gameModifierHub.HubContext.Clients.Group(gameRoom.Id).SendAsync(nameof(@event), gameRoom, arg1);
    }

    protected async Task SendUnexpectedErrorToCaller(string error)
    {
        await TrySendMessageToCaller(nameof(GameRoomEventError.UnexpectedError), error);
    }

    protected async Task SendExpectedErrorToCaller(string error)
    {
        await TrySendMessageToCaller(nameof(GameRoomEventError.ExpectedError), error);
    }

    private async Task TrySendMessageToCaller(string name, string? message = null)
    {
        ISingleClientProxy? caller = _gameModifierHub.GetCaller();
        if (caller != null)
        {
            await caller.SendAsync(name, message);
        }
    }
}