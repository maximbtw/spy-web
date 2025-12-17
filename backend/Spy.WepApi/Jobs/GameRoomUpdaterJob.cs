using Microsoft.AspNetCore.SignalR;
using Quartz;
using Spy.WepApi.Hubs;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Modifiers;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Jobs;

public class GameRoomUpdaterJob : IJob
{
    private readonly GameModifier _gameModifier;
    
    private readonly IGameRoomService _gameRoomService;
    private readonly IGameLockProvider _gameLockProvider;

    public GameRoomUpdaterJob(
        IHubContext<GameHub> hubContext, 
        IGameRoomService gameRoomService,
        ISessionService sessionService, 
        IGameLockProvider gameLockProvider,
        IDataPuckService dataPuckService)
    {
        var gameModifierHub = new GameModifierHub(
            hubContext,
            getUser: () => null,
            getCallerContext: () => null,
            getCaller: () => null);

        _gameModifier = new GameModifier(
            gameModifierHub, 
            sessionService, 
            gameRoomService, 
            gameLockProvider,
            dataPuckService);
        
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
        return Task.CompletedTask;

        /*IEnumerable<string> gameIds = _gameRoomService
            .GetAll()
            .Where(x => x.State == GameState.InProgress)
            .Select(x=>x.Id)
            .ToList();

        DateTime now  = DateTime.UtcNow;
        foreach (string gameId in gameIds)
        {
            Result<GameRoom> getGameResult = _gameRoomService.Get(gameId);
            if (!getGameResult.IsSuccess)
            {
                continue;
            }

            GameRoom game = getGameResult.Value!;
            if (game.State != GameState.InProgress)
            {
                continue;
            }

            double gameTimeTotalSeconds = (now - game.RoundStartedAt!).Value.TotalSeconds;
            if (gameTimeTotalSeconds > game.Settings.RoundDurationInSeconds)
            {
                await _gameModifier.FinishRound(gameId, GameRoundOutcome.SpiesWonTimeExpired);
            }
        }*/
    }
}