using Spy.WepApi.Hubs;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierFinishRoundHandler : GameModifierHandlerBase
{
    internal GameModifierFinishRoundHandler(
        GameModifier gameModifier,
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(gameModifier, hub, sessionService, gameRoomService, gameLockProvider)
    {
    }

    internal async Task FinishRound(string gameId)
    {
        using (this.GameLockProvider.AcquireLock(gameId))
        {
            Result<GameRoom> gameRoomResult = this.GameRoomService.Get(gameId);
            if (!gameRoomResult.IsSuccess)
            {
                return;
            }
        
            GameRoom gameRoom = gameRoomResult.Value!;
            
            if (gameRoom.State != GameState.InProgress)
            {
                return;
            }

            var details = new GameResultDetails();
            
            foreach (Player player in gameRoom.Players)
            {
                int pointBefore = player.Points;   
                    
                CalculatePoints(gameRoom, player);

                var item = new GameResultDetailsItem
                {
                    UserId = player.UserId,
                    Difference = player.Points - pointBefore,
                };
                    
                details.Items.Add(item);
            }

            gameRoom.State = GameState.RoundFinished;
            gameRoom.RoundStartedAt = null;
            gameRoom.Vote = null;

            Result<GameRoom> gameUpdate = this.GameRoomService.Update(gameRoom);
            if (!gameUpdate.IsSuccess)
            {
                await SendUnexpectedErrorToCaller(gameUpdate.Error!);
                return;
            }
            
            await NotifySubscribers(GameRoomEvent.GameRoundFinishedNotify, gameRoom, details);
        }
    }

    private void CalculatePoints(GameRoom gameRoom, Player player)
    {
        DateTime now = DateTime.UtcNow;

        int elapsedSeconds = (int)(now - (DateTime)gameRoom.RoundStartedAt!).TotalSeconds;
        int totalSeconds = gameRoom.Settings.RoundDurationInSeconds;

        int playersCount = gameRoom.Players.Count;

        // Множители динамики
        double timeMultiplier = 1.0 + (double)elapsedSeconds / totalSeconds; // 1.0–2.0
        double difficultyMultiplier = 1.0 + playersCount / 15.0; // 1.0–1.8

        bool notSpiesWin = gameRoom.Players.Where(x => x.IsSpy).All(x => x.IsCaught);

        // --- ШТРАФЫ ---
        const int baseSpyCaughtPenalty = 40; 
        const int baseCivilCaughtPenalty = 20;

        if (notSpiesWin)
        {
            // МИРНЫЕ ВЫИГРАЛИ
            const int baseWinPoints = 80;
            const int baseSpyLosePoints = 25;

            if (player.IsSpy)
            {
                int penalty = (int)(baseSpyCaughtPenalty * timeMultiplier);
                player.Points -= penalty;

                player.Points += (int)(baseSpyLosePoints * timeMultiplier);
                return;
            }

            // Мирный победил
            int reward = (int)(baseWinPoints * timeMultiplier * difficultyMultiplier);

            // Наказание, если его ошибочно поймали
            if (player.IsCaught)
            {
                int penalty = (int)(baseCivilCaughtPenalty * timeMultiplier);
                player.Points -= penalty;
            }

            player.Points += reward;
        }
        else
        {
            // ШПИОНЫ ВЫИГРАЛИ
            const int baseSpyWinPoints = 120;
            const int baseCivilLosePoints = 35;

            bool spiesWonByGuessedTarget =
                gameRoom.Players.Any(x => x is { IsSpy: true, IsCaught: false, SpyTargetId: not null });

            double spyOutcomeMultiplier = spiesWonByGuessedTarget ? 1.3 : 1.0;

            if (!player.IsSpy)
            {
                // Мирный проиграл
                int penalty = (int)(baseCivilCaughtPenalty * timeMultiplier);
                if (player.IsCaught)
                {
                    player.Points -= penalty;
                }

                player.Points += (int)(baseCivilLosePoints * timeMultiplier);
                return;
            }

            // Шпион выиграл
            int reward = (int)(
                baseSpyWinPoints *
                timeMultiplier *
                difficultyMultiplier *
                spyOutcomeMultiplier
            );

            // Если поймали (такое возможно, если несколько шпионов)
            if (player.IsCaught)
            {
                int penalty = (int)(baseSpyCaughtPenalty * timeMultiplier);
                player.Points -= penalty;
            }

            player.Points += reward;
        }
    }
}