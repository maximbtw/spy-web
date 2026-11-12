using Quartz;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Jobs;

public class GameDeleterJob : IJob
{
    private const int InactiveMinutesToDelete = 30;
    
    private readonly IGameService _gameService;
    private readonly IGameLockProvider _gameLockProvider;
    private readonly ILogger<GameDeleterJob> _logger;

    public GameDeleterJob(IGameService gameService, IGameLockProvider gameLockProvider, ILogger<GameDeleterJob> logger)
    {
        _gameService = gameService;
        _gameLockProvider = gameLockProvider;
        _logger = logger;
    }
    
    public async ValueTask Execute(
        IJobExecutionContext context,
        CancellationToken cancellationToken = new())
    {
        try
        {
            await ExecuteCore(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while executing GameDeleterJob");
        }
    }

    private Task ExecuteCore(IJobExecutionContext context)
    {
        DateTime now  = DateTime.UtcNow;

        IEnumerable<string> gameIds = _gameService
            .GetAll()
            .Where(x => x.State != GameState.InProgress)
            .Where(x => (now - x.UpdatedAt).TotalMinutes > InactiveMinutesToDelete)
            .Where(x => x.Players.Count(p => p.IsConnected) == 0)
            .Select(x => x.Id);
        
        foreach (string gameId in gameIds)
        {
            _gameService.Delete(gameId);
            _gameLockProvider.RemoveLock(gameId);
        }
        
        return Task.CompletedTask;
    }
}