using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Modifiers;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Hubs;

[Authorize]
public class GameHub : Hub
{
    private readonly GameModifier _gameModifier;
    private readonly IConnectionService _connectionService;
    private readonly ILogger<GameHub> _logger;
    
    public GameHub(
        IHubContext<GameHub> hubContext, 
        IGameService gameService, 
        ISessionService sessionService,
        IGameLockProvider gameLockProvider,
        IDataPuckService dataPuckService,
        IConnectionService connectionService,
        ILoggerFactory loggerFactory)
    {
        var gameModifierHub = new GameModifierHub(
            hubContext,
            getUser: () => this.Context.User,
            getCallerContext: () => this.Context,
            getCaller: () => this.Clients.Caller);
        
        _gameModifier = new GameModifier(gameModifierHub, sessionService, gameService, gameLockProvider, dataPuckService, loggerFactory);
        _connectionService = connectionService;
        _logger = loggerFactory.CreateLogger<GameHub>();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    { 
        if (exception != null)
        {
            _logger.LogError(exception, "SignalR connection disconnected with error");
        }

        await _gameModifier.Disconnect();
        
        _connectionService.Remove(Context.ConnectionId);

        await base.OnDisconnectedAsync(exception);
    }

    public override Task OnConnectedAsync()
    {
        _connectionService.Add(Context.UserIdentifier!, Context.ConnectionId);
        
        return base.OnConnectedAsync();
    }

    public async Task JoinGame(string? shortCode = null, string? gameId = null) =>
        await _gameModifier.JoinGame(shortCode, gameId);
    
    public async Task LeaveGame(string gameId)=> await _gameModifier.LeaveGame(gameId);

    public async Task StartRound(string gameId)
    {
        var culture = this.Context.GetHttpContext()!.Request.Headers["Accept-Language"].ToString();
        
        Console.WriteLine(culture);
        
        await _gameModifier.StartRound(gameId);
    }

    public async Task StartVoting(string gameId, string targetUserId) => await _gameModifier.StartVoting(gameId, targetUserId);
    
    public async Task Vote(string gameId, bool agreeWithVote) =>  await _gameModifier.Vote(gameId, agreeWithVote);
    
    public async Task SelectTarget(string gameId, int targetId) =>  await _gameModifier.SelectTarget(gameId, targetId);

    public async Task SetDataPuckItemState(string gameId, int targetId, DataDataPuckItemCardState state) =>
        await _gameModifier.SetDataPuckItemState(gameId, targetId, state);
    
    public async Task ResetDataPuckItemStates(string gameId) => await _gameModifier.ResetDataPuckItemStates(gameId);

    public async Task AddMessage(string gameId, string content, bool isSpyMessage) =>
        await _gameModifier.AddMessage(gameId, content, isSpyMessage);
}