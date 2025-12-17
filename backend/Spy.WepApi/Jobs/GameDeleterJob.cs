using Quartz;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Jobs;

public class GameDeleterJob : IJob
{
    private const int InactiveMinutesToDelete = 30;
    
    private readonly IGameRoomService _gameRoomService;
    private readonly IGameLockProvider _gameLockProvider;

    public GameDeleterJob(IGameRoomService gameRoomService, IGameLockProvider  gameLockProvider)
    {
        _gameRoomService = gameRoomService;
        _gameLockProvider = gameLockProvider;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            await ExecuteCore(context);
        }
        catch (Exception)
        {

        }
    }

    private Task ExecuteCore(IJobExecutionContext context)
    {
        DateTime now  = DateTime.UtcNow;

        IEnumerable<string> gameIds = _gameRoomService
            .GetAll()
            .Where(x => x.State != GameState.InProgress)
            .Where(x => (now - x.UpdatedAt).TotalMinutes > InactiveMinutesToDelete)
            .Where(x => x.Players.Count(p => p.IsConnected) == 0)
            .Select(x => x.Id);
        
        foreach (string gameId in gameIds)
        {
            _gameRoomService.Delete(gameId);
            _gameLockProvider.RemoveLock(gameId);
        }
        
        return Task.CompletedTask;
    }
}