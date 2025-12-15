using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierStartVotingHandler : GameModifierHandlerBase
{
    public GameModifierStartVotingHandler(
        GameModifier gameModifier,
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(gameModifier, hub, sessionService, gameRoomService, gameLockProvider)
    {
    }

    internal async Task StartVoting(string roomId, string targetUserId)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }
        
        await using (await this.GameLockProvider.AcquireLock(roomId))
        {
            Result<GameRoom> getRoomResult = this.GameRoomService.Get(gameId: roomId);
            if (!getRoomResult.IsSuccess)
            {
                await SendUnexpectedErrorToCaller("Room not found!");
                return;
            }

            GameRoom gameRoom = getRoomResult.Value!;
            
            Player player = gameRoom.Players.First(x => x.UserId == user.DiscordId);
            if (player.VoteCount == gameRoom.Settings.VoteCount)
            {
                await SendUnexpectedErrorToCaller("Player doesn't have votes.");
                return;
            }

            if (gameRoom.Vote != null)
            {
                await SendUnexpectedErrorToCaller("Voting in process");
                return;
            }

            player.VoteCount++;

            gameRoom.Vote = new GameVote
            {
                TargetUserId = targetUserId,
                AgreeingUserIds = [user.DiscordId],
            };

            await UpdateAndNotifyGameUpdated(gameRoom);
        }
    }
}