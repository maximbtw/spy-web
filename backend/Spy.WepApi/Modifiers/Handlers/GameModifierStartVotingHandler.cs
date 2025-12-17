using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierStartVotingHandler : GameModifierHandlerBase
{
    private readonly TimeSpan _voteDelay = TimeSpan.FromSeconds(15);
    
    internal GameModifierStartVotingHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(hub, sessionService, gameRoomService, gameLockProvider)
    {
    }

    internal async Task StartVoting(string gameId, string targetUserId)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }
        
        DateTime voteStartedAt;
        await using (await this.GameLockProvider.AcquireLock(gameId))
        {
            Result<GameRoom> getRoomResult = this.GameRoomService.Get(gameId: gameId);
            if (!getRoomResult.IsSuccess)
            {
                await SendUnexpectedErrorToCaller("Room not found!");
                return;
            }

            GameRoom game = getRoomResult.Value!;
            
            Player player = game.Players.First(x => x.UserId == user.DiscordId);
            if (player.VoteCount == game.Settings.VoteCount)
            {
                await SendUnexpectedErrorToCaller("Player doesn't have votes.");
                return;
            }

            if (game.Vote != null)
            {
                await SendUnexpectedErrorToCaller("Voting in process");
                return;
            }

            player.VoteCount++;

            game.Vote = new GameVote
            {
                TargetUserId = targetUserId,
                AgreeingUserIds = [user.DiscordId],
                StartedAt = DateTime.UtcNow
            };

            await UpdateAndNotifyGameUpdated(game);
            
            voteStartedAt = game.Vote.StartedAt;
        }
        
        _ = Task.Run(() => FinishVote(gameId, voteStartedAt));
    }
    
    private async Task FinishVote(string gameId, DateTime voteStartedAt)
    {
        await Task.Delay(_voteDelay);
        
        await using (await this.GameLockProvider.AcquireLock(gameId))
        {
            Result<GameRoom> getRoomResult = this.GameRoomService.Get(gameId: gameId);
            if (!getRoomResult.IsSuccess)
            {
                return;
            }
            
            GameRoom game = getRoomResult.Value!;
            
            if (game.Vote == null)
            {
                return;
            }
            
            if (voteStartedAt == game.Vote.StartedAt)
            {
                game.Vote = null;
                
                bool votesExhausted = game.Vote == null && game.Players.Where(x => !x.IsEliminated)
                    .All(x => x.VoteCount == game.Settings.VoteCount);

                if (votesExhausted)
                {
                    this.InternalModifier.FinishRound(game, GameRoundOutcome.SpiesWonVotesExhausted);
                }

                await UpdateAndNotifyGameUpdated(game);
            }
        }
    }
}