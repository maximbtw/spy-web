using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierSelectTargetHandler : GameModifierHandlerBase
{
    internal GameModifierSelectTargetHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameService gameService, 
        IGameLockProvider gameLockProvider,
        ILogger<GameModifierSelectTargetHandler> logger) : base(hub, sessionService, gameService, gameLockProvider, logger)
    {
    }

    internal async Task SelectTarget(string gameId, int targetId)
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
            
            if (!await Validate(game, user.UserId))
            {
                return;
            }
            
            bool needToCompleteRound = false;
            GameRoundOutcome outcome = default;

            GamePlayer player = game.Players.First(p => p.UserId == user.UserId);
            if (game.SpyTargetId == targetId)
            {
                player.SpyTargetId = targetId;
                needToCompleteRound = true;
                outcome = GameRoundOutcome.SpiesWonTargetGuessed;
            }
            else
            {
                player.IsEliminated = true;
                if (game.Players.Where(x => x.IsSpy).All(x => x.IsEliminated))
                {
                    needToCompleteRound = true;
                    outcome = GameRoundOutcome.CiviliansWonSpiesFailedGuess;
                }
            }

            if (needToCompleteRound)
            {
                this.InternalModifier.FinishRound(game, outcome);
            }
            
            await UpdateAndNotifyGameUpdated(game);
        }
    }
    
    private async Task<bool> Validate(Game game, string userId)
    {
        GamePlayer? player = game.Players.FirstOrDefault(p => p.UserId == userId );
        if (player is not { IsSpy: true } || player.IsEliminated)
        {
            await LogInvalidGameStateAndNotify(game,"Player is not the spy or eliminated");
            return false;
        }

        if (game.SpyTargetId == null)
        {
            await LogInvalidGameStateAndNotify(game,"SpyTargetId must be provided");
            return false;
        }
        
        return true;
    }
}