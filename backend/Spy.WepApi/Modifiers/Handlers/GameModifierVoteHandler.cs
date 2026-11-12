using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierVoteHandler(
    GameModifierHub hub,
    ISessionService sessionService,
    IGameService gameService,
    IGameLockProvider gameLockProvider,
    ILogger<GameModifierVoteHandler> logger) : GameModifierHandlerBase(
    hub,
    sessionService,
    gameService,
    gameLockProvider,
    logger)
{
    internal async Task Vote(string gameId, bool agreeWithVote)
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
            GameVote? vote = game.Vote;
            bool votingIsActive = game.State == GameState.InProgress && vote != null;
            if (!votingIsActive || vote == null)
            {
                await SendValidationErrorToCaller("No active vote found.");
                return;
            }

            GamePlayer? player = game.Players.FirstOrDefault(x => x.UserId == user.UserId);
            bool canParticipate = player is { IsEliminated: false, IsConnected: true } && player.UserId != vote.TargetUserId;
            if (!canParticipate)
            {
                await SendValidationErrorToCaller("Player cannot participate in this vote.");
                return;
            }

            bool alreadyVoted = vote.AgreeingUserIds.Contains(user.UserId) || vote.DisagreeingUserIds.Contains(user.UserId);
            if (alreadyVoted)
            {
                await SendValidationErrorToCaller("Player has already voted.");
                return;
            }

            bool voteExpired = DateTime.UtcNow - vote.StartedAt >= TimeSpan.FromSeconds(15);
            if (voteExpired)
            {
                await SendValidationErrorToCaller("Voting has ended.");
                return;
            }

            GamePlayer? targetPlayer = game.Players.FirstOrDefault(x => x.UserId == vote.TargetUserId);
            if (targetPlayer is not { IsEliminated: false })
            {
                await SendValidationErrorToCaller("Voting target is no longer available.");
                return;
            }
            
            bool needToCompleteRound = false;
            GameRoundOutcome outcome = default;

            if (agreeWithVote)
            {
                vote.AgreeingUserIds.Add(user.UserId);
            }
            else
            {
                vote.DisagreeingUserIds.Add(user.UserId);
            }
            
            int activePlayers = game.Players.Count(x => !x.IsEliminated);
            int spiesInGame = game.Settings.SpiesCount - (game.Players.Count - activePlayers);
            
            int agreeingPlayersCountToCaught = activePlayers - spiesInGame;
            int disagreeingPlayersCountToReject = game.Settings.SpiesCount;
            
            if (vote.AgreeingUserIds.Count == agreeingPlayersCountToCaught)
            {
                targetPlayer.IsEliminated = true;
            }
            else if (vote.DisagreeingUserIds.Count == disagreeingPlayersCountToReject)
            {
                game.Vote = null;
            }

            bool votesExhausted = (game.Vote == null || targetPlayer.IsEliminated)
                && game.Players.Where(x => !x.IsEliminated)
                .All(x => x.VoteCount == game.Settings.VoteCount);

            if (votesExhausted)
            {
                needToCompleteRound = true;
                outcome = GameRoundOutcome.SpiesWonVotesExhausted;
            }

            bool wrongGuess = game.Vote != null && targetPlayer is { IsEliminated: true, IsSpy: false };
            if (wrongGuess)
            {
                needToCompleteRound = true;
                outcome = GameRoundOutcome.SpiesWonCivilianWasEliminated;
            }

            bool spyFound = game.Vote != null &&
                            game.Players.Count(x => x.IsEliminated) == game.Settings.SpiesCount;
            if (spyFound)
            {
                needToCompleteRound = true;
                outcome = GameRoundOutcome.CiviliansWonSpyFound;
            }

            if (needToCompleteRound)
            {
                this.InternalModifier.FinishRound(game, outcome);
            }
            else if (targetPlayer.IsEliminated)
            {
                game.Vote = null;
            }
            
            await UpdateAndNotifyGameUpdated(game);
        }
    }
}
