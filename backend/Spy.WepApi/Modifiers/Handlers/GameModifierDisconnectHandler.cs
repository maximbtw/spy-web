using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierDisconnectHandler(
    GameModifierHub hub,
    ISessionService sessionService,
    IGameService gameService,
    IGameLockProvider gameLockProvider,
    ILogger<GameModifierDisconnectHandler> logger) : GameModifierHandlerBase(
    hub,
    sessionService,
    gameService,
    gameLockProvider,
    logger)
{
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
                Result<Game> result = GameService.Get(gameId);
                if (!result.IsSuccess)
                {
                    continue;
                }

                Game game = result.Value!;

                this.InternalModifier.RemovePlayer(game, user.UserId);

                await UpdateAndNotifyGameUpdated(game);
            }
        }
    }
}
