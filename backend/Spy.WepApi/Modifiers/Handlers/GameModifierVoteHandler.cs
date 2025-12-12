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

    internal async Task Vote(string gameId, bool agreeWithVote)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }

        bool needToCompleteRound;
        
        using (this.GameLockProvider.AcquireLock(gameId))
        {
            Result<GameRoom> getRoomResult = this.GameRoomService.Get(gameId: gameId);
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
            
            int activePlayers = gameRoom.Players.Count(x => !x.IsEliminated);
            int spiesInGame = gameRoom.Settings.SpiesCount - (gameRoom.Players.Count - activePlayers);
            
            int agreeingPlayersCountToCaught = activePlayers - spiesInGame;
            int disagreeingPlayersCountToReject = gameRoom.Settings.SpiesCount;
            
            Player targetPlayer = gameRoom.Players.First(x => x.UserId == gameRoom.Vote.TargetUserId);
            if (gameRoom.Vote.AgreeingUserIds.Count == agreeingPlayersCountToCaught)
            {
                targetPlayer.IsEliminated = true;
            }
            else if (gameRoom.Vote.DisagreeingUserIds.Count == disagreeingPlayersCountToReject)
            {
                gameRoom.Vote = null;
            }

            needToCompleteRound = 
                // Голосование закончилось отрицательно, у игроков не осталось голосов.
                (gameRoom.Vote == null && gameRoom.Players.Where(x => !x.IsEliminated).All(x => x.VoteCount == gameRoom.Settings.VoteCount)) || 
                // Голосование закончилось положительно, поймали не шпиона.
                (gameRoom.Vote != null && targetPlayer is { IsEliminated: true, IsSpy: false }) ||
                // Голосование закончилось положительно, все шпионы пойманы.
                (gameRoom.Vote != null && gameRoom.Players.Count(x => x.IsEliminated) ==  gameRoom.Settings.SpiesCount);

            bool updated = await UpdateAndNotifyGameUpdated(gameRoom);
            if (!updated)
            {
                needToCompleteRound = false;
            }
        }

        if (needToCompleteRound)
        {
            await Task.Delay(100);

            await this.GameModifier.FinishGame(gameId);
        }
    }
}