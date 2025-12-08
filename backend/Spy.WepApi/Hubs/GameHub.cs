using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Configuration;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Services;
using Spy.WepApi.Utils;

namespace Spy.WepApi.Hubs;

[Authorize]
public class GameHub : Hub
{
    private static readonly TimeSpan DisconnectDelay = TimeSpan.FromSeconds(30);
    
    private readonly IRoomService _roomService;
    private readonly ISessionService _sessionService;

    public GameHub(IRoomService roomService, ISessionService sessionService)
    {
        _roomService = roomService;
        _sessionService = sessionService;
    }
    
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        User? user = await GetUserOrNull(call: false);
        if (user != null)
        {
            _roomService.DisconnectPlayer(user);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinRoom(string? code = null, string? roomId = null)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }
        
        Result<GameRoom> getRoomResult = _roomService.GetRoom(code, roomId);
        if (!getRoomResult.IsSuccess)
        {
            await Clients.Caller.SendAsync(nameof(GameRoomEventError.InternalError), getRoomResult.Error);
            return; 
        }

        GameRoom room = getRoomResult.Value!;
        
        Result<GameRoom> result =_roomService.AddPlayerToRoom(room, user);
        if (!result.IsSuccess)
        {
            await Clients.Caller.SendAsync(nameof(GameRoomEventError.InternalError), result.Error);
            return; 
        }
        
        
        await Groups.AddToGroupAsync(Context.ConnectionId, room.Id);
        await Clients.Group(room.Id).SendAsync(nameof(GameRoomEvent.PlayerJoined), result.Value!);
    }
    
    public async Task LeaveRoom(string roomId)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }

        Result<GameRoom> result = _roomService.RemovePlayerFromRoom(roomId, user);
        if (!result.IsSuccess)
        {
            await Clients.Caller.SendAsync(nameof(GameRoomEventError.InternalError), result.Error);
        }
        
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
        await Clients.Group(roomId).SendAsync(nameof(GameRoomEvent.PlayerLeft), result.Value!);
    }
    
    public async Task StartGame(string roomId)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }

        Result<GameRoom> result = _roomService.StartGame(roomId, user);
        if (!result.IsSuccess)
        {
            await Clients.Caller.SendAsync(nameof(GameRoomEventError.InternalError), result.Error);
        }
        
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
        await Clients.Group(roomId).SendAsync(nameof(GameRoomEvent.UpdateState), result.Value!);
    }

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

