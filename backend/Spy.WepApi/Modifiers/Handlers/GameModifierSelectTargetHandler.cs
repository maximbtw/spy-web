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
        IGameLockProvider gameLockProvider) : base(hub, sessionService, gameService, gameLockProvider)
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
            Result<Game> getResult = this.GameService.Get(gameId: gameId);
            if (!getResult.IsSuccess)
            {
                await SendUnexpectedErrorToCaller(getResult.Error!);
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
            await SendUnexpectedErrorToCaller("You cannot perform this action because you are not the spy or caught");
            return false;
        }

        if (game.SpyTargetId == null)
        {
            await SendUnexpectedErrorToCaller("SpyTargetId must be provided");
            return false;
        }
        
        return true;
    }
}