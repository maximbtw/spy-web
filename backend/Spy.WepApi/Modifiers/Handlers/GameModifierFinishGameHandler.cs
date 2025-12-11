using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierFinishGameHandler : GameModifierHandlerBase
{
    internal GameModifierFinishGameHandler(
        GameModifier gameModifier,
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(gameModifier, hub, sessionService, gameRoomService, gameLockProvider)
    {
    }

    internal async Task FinishGame(string roomId)
    {
        using (this.GameLockProvider.AcquireLock(roomId))
        {
            Result<GameRoom> gameRoomResult = this.GameRoomService.Get(roomId);
            if (!gameRoomResult.IsSuccess)
            {
                return;
            }
        
            GameRoom gameRoom = gameRoomResult.Value!;
            
            if (gameRoom.State != GameState.InProgress)
            {
                return;
            }

            bool finishedByVote = RoundShouldBeCompletedByVote(gameRoom);
            if (finishedByVote)
            {
                //TODO: Add points to player
            }

            gameRoom.State = GameState.RoundFinished;
            gameRoom.RoundStartedAt = null;
            gameRoom.Vote = null;

            await UpdateAndNotifyGameUpdated(gameRoom);   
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