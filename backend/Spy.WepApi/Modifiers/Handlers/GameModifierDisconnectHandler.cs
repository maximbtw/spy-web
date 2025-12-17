using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierDisconnectHandler : GameModifierHandlerBase
{
    internal GameModifierDisconnectHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameService gameService, 
        IGameLockProvider gameLockProvider) : base(hub, sessionService, gameService, gameLockProvider)
    {
    }
    
    internal async Task Disconnect()
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }

        HashSet<string> gameIds = this.GameService.GetUserGameIds(user.UserId);
        foreach (string gameId in gameIds)
        {
            await using (await this.GameLockProvider.AcquireLock(gameId))
            {
                Game game = this.GameService.Get(gameId).Value!;

                this.InternalModifier.RemovePlayer(game, user.UserId);

                await UpdateAndNotifyGameUpdated(game);
            }
        }
    }
}