using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierSelectTargetHandler : GameModifierHandlerBase
{
    internal GameModifierSelectTargetHandler(
        GameModifier gameModifier,
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(gameModifier, hub, sessionService, gameRoomService, gameLockProvider)
    {
    }

    internal async Task SelectTarget(string gameId, int targetId)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }
        
        bool needToCompleteRound = false;
        GameRoundOutcome outcome = default;

        await using (await this.GameLockProvider.AcquireLock(gameId))
        {
            Result<GameRoom> getRoomResult = this.GameRoomService.Get(gameId: gameId);
            if (!getRoomResult.IsSuccess)
            {
                await SendUnexpectedErrorToCaller(getRoomResult.Error!);
                return;
            }
            
            GameRoom gameRoom = getRoomResult.Value!;
            
            if (!await Validate(gameRoom, user.DiscordId))
            {
                return;
            }

            Player player = gameRoom.Players.First(p => p.UserId == user.DiscordId);
            if (gameRoom.SpyTargetId == targetId)
            {
                player.SpyTargetId = targetId;
                needToCompleteRound = true;
                outcome = GameRoundOutcome.SpiesWonTargetGuessed;
            }
            else
            {
                player.IsEliminated = true;
                if (gameRoom.Players.Where(x => x.IsSpy).All(x => x.IsEliminated))
                {
                    needToCompleteRound = true;
                    outcome = GameRoundOutcome.CiviliansWonSpiesFailedGuess;
                }
            }
            
            bool updated = await UpdateAndNotifyGameUpdated(gameRoom);
            if (!updated)
            {
                needToCompleteRound = false;
            }
        }
        
        if (needToCompleteRound)
        {
            await Task.Delay(100);

            await this.GameModifier.FinishRound(gameId, outcome);
        }
    }
    
    private async Task<bool> Validate(GameRoom gameRoom, string userId)
    {
        Player? player = gameRoom.Players.FirstOrDefault(p => p.UserId == userId );
        if (player is not { IsSpy: true } || player.IsEliminated)
        {
            await SendUnexpectedErrorToCaller("You cannot perform this action because you are not the spy or caught");
            return false;
        }

        if (gameRoom.SpyTargetId == null)
        {
            await SendUnexpectedErrorToCaller("SpyTargetId must be provided");
            return false;
        }
        
        return true;
    }
}