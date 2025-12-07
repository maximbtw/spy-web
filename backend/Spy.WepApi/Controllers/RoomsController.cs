using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Configuration;
using Spy.WepApi.Models;
using Spy.WepApi.Services;
using Spy.WepApi.Hubs;

namespace Spy.WepApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;
    private readonly ISessionService _sessionService;
    private readonly IHubContext<GameHub> _hubContext;

    public RoomsController(IRoomService roomService, ISessionService sessionService, IHubContext<GameHub> hubContext)
    {
        _roomService = roomService;
        _sessionService = sessionService;
        _hubContext = hubContext;
    }

    private bool TryGetCurrentUser(out User? user)
    {
        string? sessionId = User.FindFirst(Constants.SessionId)?.Value;
        if (string.IsNullOrEmpty(sessionId))
        {
            user = null;
            
            return false;
        }

        return _sessionService.TryGetUserBySessionId(Guid.Parse(sessionId), out user);
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomRequest request)
    {
        if (!TryGetCurrentUser(out User? user))
        {
            return Unauthorized();
        }
        
        GameRoom room = _roomService.CreateRoom(user!);
        var link = $"{Request.Scheme}://{Request.Host}/room/{room.Id}";

        await _hubContext.Clients.Group(room.Id.ToString()).SendAsync("RoomUpdated", room.Id);

        var response = new CreateRoomResponse(room.Id, room.ShortCode, link);

        return Ok(response);

    }

    [HttpPost("join")]
    public async Task<IActionResult> JoinRoom([FromBody] JoinRoomRequest request)
    {
        if (!TryGetCurrentUser(out User? user))
        {
            return Unauthorized();
        }

        GameRoom? room = null;

        if (!string.IsNullOrEmpty(request.ShortCode))
        {
            _roomService.TryGetRoom(request.ShortCode, out room);
        }
        else if (!string.IsNullOrEmpty(request.RoomId))
        {
            _roomService.TryGetRoom(request.RoomId, out room);
        }

        if (room == null)
        {
            return NotFound(new { message = "Room not found" });
        }

        if (!_roomService.TryJoinRoom(room.Id, user!))
        {
            return BadRequest(new { message = "Cannot join room" });
        }

        await _hubContext.Clients.Group(room.Id.ToString()).SendAsync("RoomUpdated", room.Id);

        return Ok(new { roomId = room.Id });
    }

    [HttpGet("{id}")]
    public IActionResult GetRoom(string id)
    {
        if (!TryGetCurrentUser(out User? user))
        {
            return Unauthorized();
        }
        
        Guid roomId = Guid.Parse(id);
        if (!_roomService.TryGetRoom(roomId, out GameRoom? room))
        {
            return NotFound();
        }
        
        bool isHost = room!.Players.Any(p => p.UserId == user!.DiscordId && p.IsHost);
        
        Player? currentPlayer = room.Players.FirstOrDefault(p => p.UserId == user!.DiscordId);

        List<PlayerDto> players = room.Players.Select(p => new PlayerDto(
            p.UserId,
            p.Username,
            p.AvatarUrl,
            p.UserId == user!.DiscordId ? p.SpyTargetId : null,
            p.IsHost
        )).ToList();

        var response = new RoomResponse(
            room.Id,
            room.ShortCode,
            players,
            room.State.ToString(),
            currentPlayer?.SpyTargetId,
            isHost
        );

        return Ok(response);
    }

    [HttpPost("{id}/start")]
    public async Task<IActionResult> StartGame(string id)
    {
        if (!TryGetCurrentUser(out User? user))
        {
            return Unauthorized();
        }

        Guid roomId = Guid.Parse(id);

        if (!_roomService.TryStartGame(roomId, user!.DiscordId, 1.ToString()))
        {
            return BadRequest(new { message = "Cannot start game" });
        }

        await _hubContext.Clients.Group(id).SendAsync("RoomUpdated", id);

        return Ok();
    }

    [HttpPost("{id}/leave")]
    public async Task<IActionResult> LeaveRoom(string id)
    {
        if (!TryGetCurrentUser(out User? user))
        {
            return Unauthorized();
        }
        
        Guid roomId = Guid.Parse(id);
        if (!_roomService.TryLeaveRoom(roomId, user!.DiscordId))
        {
            return BadRequest(new { message = "Cannot leave room" });
        }

        await _hubContext.Clients.Group(id).SendAsync("RoomUpdated", id);

        return Ok();

    }
}
