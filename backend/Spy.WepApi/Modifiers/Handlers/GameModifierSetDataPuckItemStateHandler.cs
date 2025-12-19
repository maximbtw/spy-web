using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierSetDataPuckItemStateHandler : GameModifierHandlerBase
{
    internal GameModifierSetDataPuckItemStateHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameService gameService, 
        IGameLockProvider gameLockProvider,
        ILogger<GameModifierSetDataPuckItemStateHandler> logger) : base(hub, sessionService, gameService, gameLockProvider, logger)
    {
    }

    internal async Task SetDataPuckItemState(string gameId, int targetId, DataDataPuckItemCardState state)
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

            if (!await Validate(game, user.UserId, targetId))
            {
                return;
            }
            
            GameDataPuckItem item = game.DataPuckItems.First(x=>x.ItemId == targetId);

            item.State = state;

            await UpdateAndNotifyGameUpdated(game);
        }
    }

    private async Task<bool> Validate(Game game, string userId, int targetId)
    {
        GamePlayer? player = game.Players.FirstOrDefault(p => p.UserId == userId);
        if (player == null)
        {
            await LogInvalidGameStateAndNotify(game,"Player is not host");
            return false;
        }
        
        if (!player.IsSpy)
        {
            await LogInvalidGameStateAndNotify(game,"Player is not spy");
            return false;
        }

        if (game.DataPuckItems.All(x => x.ItemId != targetId))
        {
            await LogInvalidGameStateAndNotify(game,"Data puck items are not exist");
            return false;
        }

        return true;
    }
}