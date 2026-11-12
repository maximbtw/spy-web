using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierStartVotingHandler(
    GameModifierHub hub,
    ISessionService sessionService,
    IGameService gameService,
    IGameLockProvider gameLockProvider,
    ILogger<GameModifierStartVotingHandler> logger) : GameModifierHandlerBase(
    hub,
    sessionService,
    gameService,
    gameLockProvider,
    logger)
{
    private readonly TimeSpan _voteDelay = TimeSpan.FromSeconds(15);
    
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
            Result<Game> getResult = await GetGame(gameId);
            if (!getResult.IsSuccess)
            {
                return;
            } 

            Game game = getResult.Value!;
            
            GamePlayer? player = game.Players.FirstOrDefault(x => x.UserId == user.UserId);
            
            bool canStartVoting = game.State == GameState.InProgress && player is { IsEliminated: false, IsConnected: true };
            if (!canStartVoting || player == null)
            {
                await SendValidationErrorToCaller("Player cannot start voting in this game.");
                return;
            }

            GamePlayer? targetPlayer = game.Players.FirstOrDefault(x => x.UserId == targetUserId);
            bool validTarget = targetPlayer is { IsEliminated: false } && targetPlayer.UserId != user.UserId;
            if (!validTarget)
            {
                await SendValidationErrorToCaller("Invalid voting target.");
                return;
            }

            if (player.VoteCount >= game.Settings.VoteCount)
            {
                await SendValidationErrorToCaller("Player doesn't have votes.");
                return;
            }

            if (game.Vote != null)
            {
                await SendValidationErrorToCaller("Voting is already in process.");
                return;
            }

            player.VoteCount++;

            game.Vote = new GameVote
            {
                TargetUserId = targetUserId,
                AgreeingUserIds = [user.UserId],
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
            Result<Game> getResult = this.GameService.Get(gameId: gameId);
            if (!getResult.IsSuccess)
            {
                return;
            }
            
            Game game = getResult.Value!;
            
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