using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierVoteHandler : GameModifierHandlerBase
{
    internal GameModifierVoteHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(hub, sessionService, gameRoomService, gameLockProvider)
    {
    }

    internal async Task Vote(string gameId, bool agreeWithVote)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }
        
        await using (await this.GameLockProvider.AcquireLock(gameId))
        {
            Result<GameRoom> getRoomResult = this.GameRoomService.Get(gameId: gameId);
            if (!getRoomResult.IsSuccess)
            {
                await SendUnexpectedErrorToCaller("Room not found!");
                return;
            }
            
            GameRoom game = getRoomResult.Value!;
            if (game.Vote == null)
            {
                await SendUnexpectedErrorToCaller("No vote found!");
                return;
            }
            
            bool needToCompleteRound = false;
            GameRoundOutcome outcome = default;

            if (agreeWithVote)
            {
                game.Vote.AgreeingUserIds.Add(user.DiscordId);   
            }
            else
            {
                game.Vote.DisagreeingUserIds.Add(user.DiscordId);  
            }
            
            int activePlayers = game.Players.Count(x => !x.IsEliminated);
            int spiesInGame = game.Settings.SpiesCount - (game.Players.Count - activePlayers);
            
            int agreeingPlayersCountToCaught = activePlayers - spiesInGame;
            int disagreeingPlayersCountToReject = game.Settings.SpiesCount;
            
            Player targetPlayer = game.Players.First(x => x.UserId == game.Vote.TargetUserId);
            if (game.Vote.AgreeingUserIds.Count == agreeingPlayersCountToCaught)
            {
                targetPlayer.IsEliminated = true;
            }
            else if (game.Vote.DisagreeingUserIds.Count == disagreeingPlayersCountToReject)
            {
                game.Vote = null;
            }

            bool votesExhausted = game.Vote == null && game.Players.Where(x => !x.IsEliminated)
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
            
            await UpdateAndNotifyGameUpdated(game);
        }
    }
}