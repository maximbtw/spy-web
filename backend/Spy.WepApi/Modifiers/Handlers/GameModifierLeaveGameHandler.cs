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
        IGameLockProvider gameLockProvider) : base(hub, sessionService, gameService, gameLockProvider)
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
            Result<Game> getResult = this.GameService.Get(gameId: gameId);
            if (!getResult.IsSuccess)
            {
                await SendUnexpectedErrorToCaller(getResult.Error!);
                return;
            }

            Game game = getResult.Value!;
            
            this.InternalModifier.RemovePlayer(game, user.UserId);
            
            await UpdateAndNotifyGameUpdated(game);
            await RemoveUserToGroup(game);
        }
    }
}