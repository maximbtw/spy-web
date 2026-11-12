using Quartz;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Jobs;

public class GameDeleterJob(
    IGameService gameService,
    IGameLockProvider gameLockProvider,
    ILogger<GameDeleterJob> logger) : IJob
{
    private const int InactiveMinutesToDelete = 30;

    public async ValueTask Execute(
        IJobExecutionContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await ExecuteCore(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while executing GameDeleterJob");
        }
    }

    private async Task ExecuteCore(CancellationToken cancellationToken)
    {
        DateTime now = DateTime.UtcNow;
        string[] gameIds = gameService.GetAll()
            .Where(game => IsInactive(game, now))
            .Select(game => game.Id)
            .ToArray();

        foreach (string gameId in gameIds)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await using (await gameLockProvider.AcquireLock(gameId))
            {
                Result<Game> result = gameService.Get(gameId);
                bool shouldDelete = result.IsSuccess && IsInactive(result.Value!, DateTime.UtcNow);
                if (shouldDelete)
                {
                    gameService.Delete(gameId);
                }
            }
        }
    }

    private static bool IsInactive(Game game, DateTime now) =>
        game.State != GameState.InProgress
        && now - game.UpdatedAt > TimeSpan.FromMinutes(InactiveMinutesToDelete)
        && game.Players.All(player => !player.IsConnected);
}
