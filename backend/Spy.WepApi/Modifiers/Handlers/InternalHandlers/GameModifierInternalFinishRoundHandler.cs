using Spy.WepApi.Models;
using Spy.WepApi.Utils;

namespace Spy.WepApi.Modifiers.Handlers.InternalHandlers;

internal class GameModifierInternalFinishRoundHandler
{
    internal void FinishRound(GameRoom game, GameRoundOutcome outcome)
    {
        if (!NeedToExecute(game))
        {
            return;
        }
        
        game.RoundDetails = new GameRoundResultDetails
        {
            ResultMessage = CreateResultMessage(outcome)
        };

        foreach (Player player in game.Players)
        {
            int initialPoints = player.Points;

            CalculatePoints(game, player, outcome);

            var item = new GameResultDetailsItem
            {
                UserId = player.UserId,
                Username = player.Username,
                AvatarUrl = player.AvatarUrl,
                InitialPoints = initialPoints,
                FinalPoints = player.Points
            };

            game.RoundDetails.Items.Add(item);
        }

        game.State = GameState.RoundFinished;
        game.RoundStartedAt = null;
        game.Vote = null;

    }

    private bool NeedToExecute(GameRoom game)
    {
        if (game.State != GameState.InProgress)
        {
            return false;
        }
        
        return true;
    }

    private string CreateResultMessage(GameRoundOutcome outcome)
    {
        return outcome switch
        {
            GameRoundOutcome.CiviliansWonSpyFound =>
                "VICTORY! The Spy was exposed.",

            GameRoundOutcome.CiviliansWonSpiesFailedGuess =>
                "VICTORY! The Spy guessed wrong.",

            GameRoundOutcome.SpiesWonTargetGuessed =>
                "DEFEAT! The Spy guessed the target.",

            GameRoundOutcome.SpiesWonTimeExpired =>
                "DEFEAT! Time ran out.",

            GameRoundOutcome.SpiesWonVotesExhausted =>
                "DEFEAT! No votes left.",

            GameRoundOutcome.SpiesWonCivilianWasEliminated =>
                "DEFEAT! A civilian was eliminated.",

            _ => "Round ended."
        };
    }

    private void CalculatePoints(GameRoom gameRoom, Player player, GameRoundOutcome outcome)
    {
        DateTime now = DateTime.UtcNow;

        int elapsedSeconds = (int)(now - (DateTime)gameRoom.RoundStartedAt!).TotalSeconds;
        int totalSeconds = gameRoom.Settings.RoundDurationInSeconds;

        int playersCount = gameRoom.Players.Count;

        // Множители динамики (НЕ ИЗМЕНЯЮТСЯ)
        double timeMultiplier = 1.0 + (double)elapsedSeconds / totalSeconds;
        double difficultyMultiplier = 1.0 + playersCount / 15.0;

        // ИСХОД ИГРЫ (Определяется по параметру outcome)
        bool civilianWon =
            outcome is GameRoundOutcome.CiviliansWonSpyFound or GameRoundOutcome.CiviliansWonSpiesFailedGuess;

        // БОНУС ШПИОНА (Определяется по параметру outcome)
        bool spiesWonByGuessedTarget = outcome == GameRoundOutcome.SpiesWonTargetGuessed;
        double spyOutcomeMultiplier = spiesWonByGuessedTarget ? 1.3 : 1.0;

        // --- ШТРАФЫ ---
        const int baseSpyCaughtPenalty = 40;
        const int baseCivilCaughtPenalty = 20;

        if (civilianWon)
        {
            // МИРНЫЕ ВЫИГРАЛИ
            const int baseWinPoints = 80;
            const int baseSpyLosePoints = 25;

            if (player.IsSpy)
            {
                // Шпион (проиграл)
                int penalty = (int)(baseSpyCaughtPenalty * timeMultiplier);
                player.Points -= penalty;

                player.Points += (int)(baseSpyLosePoints * timeMultiplier);
            }
            else
            {
                // Мирный (победил)
                int reward = (int)(baseWinPoints * timeMultiplier * difficultyMultiplier);
                player.Points += reward;

                // Наказание, если его ошибочно поймали
                if (player.IsEliminated)
                {
                    int penalty = (int)(baseCivilCaughtPenalty * timeMultiplier);
                    player.Points -= penalty;
                }
            }
        }
        else // ШПИОНЫ ВЫИГРАЛИ
        {
            const int baseSpyWinPoints = 120;
            const int baseCivilLosePoints = 35;

            if (!player.IsSpy)
            {
                // Мирный (проиграл)
                player.Points += (int)(baseCivilLosePoints * timeMultiplier);

                // Наказание, если его ошибочно поймали
                if (player.IsEliminated)
                {
                    int penalty = (int)(baseCivilCaughtPenalty * timeMultiplier);
                    player.Points -= penalty;
                }
            }
            else
            {
                // Шпион (победил)
                int reward = (int)(
                    baseSpyWinPoints *
                    timeMultiplier *
                    difficultyMultiplier *
                    spyOutcomeMultiplier
                );
                player.Points += reward;

                // Если поймали (но команда шпионов победила)
                if (player.IsEliminated)
                {
                    int penalty = (int)(baseSpyCaughtPenalty * timeMultiplier);
                    player.Points -= penalty;
                }
            }
        }
    }
}