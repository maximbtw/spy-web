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
    
    public GameHub(
        IHubContext<GameHub> hubContext, 
        IGameRoomService gameRoomService, 
        ISessionService sessionService,
        IGameLockProvider gameLockProvider,
        IDataPuckService dataPuckService,
        IConnectionService connectionService)
    {
        var gameModifierHub = new GameModifierHub(
            hubContext,
            getUser: () => this.Context.User,
            getCallerContext: () => this.Context,
            getCaller: () => this.Clients.Caller);
        
        _gameModifier = new GameModifier(gameModifierHub, sessionService, gameRoomService, gameLockProvider, dataPuckService);
        _connectionService = connectionService;
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    { 
        await _gameModifier.Disconnect();
        
        _connectionService.Remove(Context.ConnectionId);

        await base.OnDisconnectedAsync(exception);
    }

    public override Task OnConnectedAsync()
    {
        _connectionService.Add(Context.UserIdentifier!, Context.ConnectionId);
        
        return base.OnConnectedAsync();
    }

    public async Task JoinRoom(string? shortCode = null, string? roomId = null) =>
        await _gameModifier.JoinRoom(shortCode, roomId);
    
    public async Task LeaveRoom(string roomId)=> await _gameModifier.LeaveRoom(roomId);
    
    public async Task StartRound(string roomId) => await _gameModifier.StartRound(roomId);

    public async Task StartVoting(string roomId, string targetUserId) => await _gameModifier.StartVoting(roomId, targetUserId);
    
    public async Task Vote(string roomId, bool agreeWithVote) =>  await _gameModifier.Vote(roomId, agreeWithVote);
    
    public async Task SelectTarget(string roomId, int targetId) =>  await _gameModifier.SelectTarget(roomId, targetId);

    public async Task SetDataPuckItemState(string roomId, int targetId, DataDataPuckItemCardState state) =>
        await _gameModifier.SetDataPuckItemState(roomId, targetId, state);
    
    public async Task ResetDataPuckItemStates(string roomId) => await _gameModifier.ResetDataPuckItemStates(roomId);

    public async Task AddMessage(string roomId, string content, bool isSpyMessage) =>
        await _gameModifier.AddMessage(roomId, content, isSpyMessage);
}