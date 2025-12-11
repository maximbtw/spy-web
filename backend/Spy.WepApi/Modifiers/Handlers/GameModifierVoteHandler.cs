using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierVoteHandler : GameModifierHandlerBase
{
    internal GameModifierVoteHandler(
        GameModifier gameModifier,
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(gameModifier, hub, sessionService, gameRoomService, gameLockProvider)
    {
    }

    internal async Task Vote(string roomId, bool agreeWithVote)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }

        bool needToCompleteRound;
        
        using (this.GameLockProvider.AcquireLock(roomId))
        {
            Result<GameRoom> getRoomResult = this.GameRoomService.Get(gameId: roomId);
            if (!getRoomResult.IsSuccess)
            {
                await SendUnexpectedErrorToCaller("Room not found!");
                return;
            }
            
            GameRoom gameRoom = getRoomResult.Value!;
            if (gameRoom.Vote == null)
            {
                await SendUnexpectedErrorToCaller("No vote found!");
                return;
            }

            if (agreeWithVote)
            {
                gameRoom.Vote.AgreeingUserIds.Add(user.DiscordId);   
            }
            else
            {
                gameRoom.Vote.DisagreeingUserIds.Add(user.DiscordId);  
            }
            
            needToCompleteRound = RoundShouldBeCompletedByVote(gameRoom);

            if (!needToCompleteRound)
            {
                if (gameRoom.Vote.DisagreeingUserIds.Count != 0)
                {
                    gameRoom.Vote = null;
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

            await this.GameModifier.FinishGame(roomId);
        }
    }
    
    private bool RoundShouldBeCompletedByVote(GameRoom gameRoom)
    {
        return gameRoom.Vote != null &&
               // Все проголосовали за
               (gameRoom.Vote.AgreeingUserIds.Count == gameRoom.Players.Count - gameRoom.Settings.SpiesCount ||
                // Не осталось голосов
                gameRoom.Players.All(x=>x.VoteCount == gameRoom.Settings.VoteCount));
    }
}