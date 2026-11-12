using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Configuration;
using Spy.WepApi.Hubs;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Modifiers.Handlers.InternalHandlers;
using Spy.WepApi.Resources;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers;

internal abstract class GameModifierHandlerBase
{
    private readonly GameModifierHub _gameModifierHub;
    
    protected readonly ISessionService SessionService;
    protected readonly IGameService GameService;
    protected readonly IGameLockProvider GameLockProvider;
    protected readonly GameModifierInternal InternalModifier;
    protected readonly ILogger Logger;


    public GameModifierHandlerBase(
        GameModifierHub gameModifierHub,
        ISessionService sessionService,
        IGameService gameService,
        IGameLockProvider gameLockProvider,
        ILogger logger)
    {
        _gameModifierHub = gameModifierHub;
        
        SessionService = sessionService;
        GameService = gameService;
        GameLockProvider = gameLockProvider;
        Logger = logger;

        InternalModifier = new GameModifierInternal();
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
            await TrySendMessageToCaller(nameof(GameEventError.UnauthorizedError));
        }

        return null;
    }

    protected async Task<Result<Game>> GetGame(string gameId)
    {
        Result<Game> getResult = this.GameService.Get(gameId);
        if (!getResult.IsSuccess)
        {
            await TrySendMessageToCaller(nameof(GameEventError.GameNotFoundError));
        }

        return getResult;
    }

    protected async Task AddUserToGroup(Game game)
    {
        HubCallerContext context = _gameModifierHub.GetCallerContext()!;

        await _gameModifierHub.HubContext.Groups.AddToGroupAsync(context.ConnectionId,
            GameNotifications.PlayerGroup(game.Id, context.UserIdentifier!));
    }

    protected async Task RemoveUserToGroup(Game game)
    {
        HubCallerContext context = _gameModifierHub.GetCallerContext()!;

        await _gameModifierHub.HubContext.Groups.RemoveFromGroupAsync(context.ConnectionId,
            GameNotifications.PlayerGroup(game.Id, context.UserIdentifier!));
    }

    protected async Task<bool> UpdateAndNotifyGameUpdated(Game game)
    {
        Result<Game> gameUpdateResult = this.GameService.Update(game);
        if (gameUpdateResult.IsSuccess)
        {
            await NotifySubscribers(nameof(GameEvent.GameChangedNotify), gameUpdateResult.Value!);
            
            return true;
        }

        await TrySendMessageToCaller(nameof(GameEventError.Error), gameUpdateResult.Error);

        return false;
    }

    protected async Task NotifyGameUpdated(Game game)
    {
        await NotifySubscribers(nameof(GameEvent.GameChangedNotify), game);
    }
    
    private async Task NotifySubscribers(string @event, Game game)
    {
        await GameNotifications.SendAsync(_gameModifierHub.HubContext, @event, game);
    }

    protected async Task LogInvalidGameStateAndNotify(Game game, string error)
    {
        Logger.LogWarning("Invalid game state for game {GameId}: {Error}", game.Id, error);
        
        await TrySendMessageToCaller(nameof(GameEventError.Error), Res.Error_SomethingWentWrong);
        await NotifySubscribers(nameof(GameEvent.GameChangedNotify), game);
    }

    protected async Task SendValidationErrorToCaller(string error)
    {
        await TrySendMessageToCaller(nameof(GameEventError.Error), error);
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