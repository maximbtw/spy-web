using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierDisconnectHandler : GameModifierHandlerBase
{
    internal GameModifierDisconnectHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(hub, sessionService, gameRoomService, gameLockProvider)
    {
    }
    
    internal async Task Disconnect()
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }

        HashSet<string> gameIds = this.GameRoomService.GetUserGameIds(user.DiscordId);
        foreach (string gameId in gameIds)
        {
            await using (await this.GameLockProvider.AcquireLock(gameId))
            {
                GameRoom game = this.GameRoomService.Get(gameId).Value!;

                this.InternalModifier.RemovePlayer(game, user.DiscordId);

                await UpdateAndNotifyGameUpdated(game);
            }
        }
    }
}