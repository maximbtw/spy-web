using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierResetDataPuckItemStatesHandler : GameModifierHandlerBase
{
    internal GameModifierResetDataPuckItemStatesHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameService gameService, 
        IGameLockProvider gameLockProvider) : base(hub, sessionService, gameService, gameLockProvider)
    {
    }

    internal async Task ResetDataPuckItemStates(string gameId)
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
                await SendUnexpectedErrorToCaller("Game not found!");
                return;
            }

            Game game = getResult.Value!;

            if (!await Validate(game, user.UserId))
            {
                return;
            }

            foreach (GameDataPuckItem item in game.DataPuckItems)
            {
                item.State = DataDataPuckItemCardState.None;
            }

            await UpdateAndNotifyGameUpdated(game);
        }
    }

    private async Task<bool> Validate(Game game, string userId)
    {
        GamePlayer? player = game.Players.FirstOrDefault(p => p.UserId == userId);
        if (player == null)
        {
            await SendUnexpectedErrorToCaller("Player are not host");
            return false;
        }
        
        if (!player.IsSpy)
        {
            await SendUnexpectedErrorToCaller("Player is not spy");
            return false;
        }
        

        return true;
    }
}