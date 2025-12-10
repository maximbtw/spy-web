using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Configuration;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Modifiers;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Hubs;

[Authorize]
public class GameHub : Hub
{
    private readonly GameModifier _gameModifier;
    
    private static readonly TimeSpan DisconnectDelay = TimeSpan.FromSeconds(10);
    
    private readonly ISessionService _sessionService;

    public GameHub(
        IHubContext<GameHub> hubContext, 
        IGameRoomService gameRoomService, 
        ISessionService sessionService,
        IGameLockProvider gameLockProvider)
    {
        var gameModifierHub = new GameModifierHub(hubContext, () => this.Context, () => this.Clients.Caller);
        
        _gameModifier = new GameModifier(gameModifierHub, sessionService, gameRoomService, gameLockProvider);
        
        _sessionService = sessionService;
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    { 
        // TODO
        /*User? user = await GetUserOrNull(call: false);
        if (user != null)
        {
            List<string> roomIds = _roomService.DisconnectPlayer(user);
            
            _ = Task.Run(async () =>
            {
                await Task.Delay(DisconnectDelay);
                
                foreach (string roomId in roomIds)
                {
                    _roomService.DisconnectPlayer(user);
                    Result<GameRoom> result = _roomService.GetRoom(roomId);
                    
                    if (!result.IsSuccess)
                    {
                        continue;
                    }
                    
                    Player? player = result.Value!.Players.FirstOrDefault(x => x.UserId == user.DiscordId);
                    if (player is not { IsActive: true })
                    {
                        await Clients.Group(roomId).SendAsync(nameof(GameRoomEvent.UpdateState), result.Value!);   
                    }
                }
            });
        }*/

        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinRoom(string? shortCode = null, string? roomId = null) =>
        await _gameModifier.JoinRoom(shortCode, roomId);
    
    public async Task LeaveRoom(string roomId)=> await _gameModifier.LeaveRoom(roomId);
    
    public async Task StartGame(string roomId) => await _gameModifier.StartGame(roomId);

    public async Task StartVoting(string roomId, string targetUserId) =>
        await _gameModifier.StartVoting(roomId, targetUserId);
    
    public async Task Vote(string roomId, bool agreeWithVote) =>  await _gameModifier.Vote(roomId, agreeWithVote);

    private async ValueTask<User?> GetUserOrNull(bool call = true)
    {
        string? sessionId = Context.User!.FindFirst(Constants.SessionId)?.Value;
        if (!string.IsNullOrEmpty(sessionId))
        {
            if (_sessionService.TryGetUserBySessionId(Guid.Parse(sessionId), out User? user))
            {
                return user;
            }
        }

        if (call)
        {
            await Clients.Caller.SendAsync(nameof(GameRoomEventError.UnauthorizedError));   
        }

        return null;
    }
}

