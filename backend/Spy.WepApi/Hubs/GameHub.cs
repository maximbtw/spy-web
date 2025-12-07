using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Services;

namespace Spy.WepApi.Hubs;

[Authorize]
public class GameHub : Hub
{
    private readonly RoomService _roomService;
    private readonly SessionService _sessionService;

    public GameHub(RoomService roomService, SessionService sessionService)
    {
        _roomService = roomService;
        _sessionService = sessionService;
    }

    public async Task JoinRoom(string roomId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
        await Clients.Group(roomId).SendAsync("PlayerJoined", roomId);
    }

    public async Task LeaveRoom(string roomId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
        await Clients.Group(roomId).SendAsync("PlayerLeft", roomId);
    }

    public async Task NotifyRoomUpdate(string roomId)
    {
        await Clients.Group(roomId).SendAsync("RoomUpdated", roomId);
    }
}

