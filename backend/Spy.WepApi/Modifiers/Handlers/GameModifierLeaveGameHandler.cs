using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierLeaveGameHandler : GameModifierHandlerBase
{
    internal GameModifierLeaveGameHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameService gameService, 
        IGameLockProvider gameLockProvider,
        ILogger<GameModifierLeaveGameHandler> logger) : base(hub, sessionService, gameService, gameLockProvider, logger)
    {
    }
    
    internal async Task LeaveGame(string gameId)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }
        
        await using (await this.GameLockProvider.AcquireLock(gameId))
        {
            Result<Game> getResult = await GetGame(gameId);
            if (!getResult.IsSuccess)
            {
                return;
            } 

            Game game = getResult.Value!;
            
            this.InternalModifier.RemovePlayer(game, user.UserId);
            
            await UpdateAndNotifyGameUpdated(game);
            await RemoveUserToGroup(game);
        }
    }
}