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
    private readonly RoomService _roomService;
    private readonly SessionService _sessionService;
    private readonly IHubContext<GameHub> _hubContext;

    public RoomsController(RoomService roomService, SessionService sessionService, IHubContext<GameHub> hubContext)
    {
        _roomService = roomService;
        _sessionService = sessionService;
        _hubContext = hubContext;
    }

    private User? GetCurrentUser()
    {
        string? sessionId = User.FindFirst(Constants.SessionId)?.Value;

        return string.IsNullOrEmpty(sessionId) ? null : _sessionService.GetUserBySessionId(sessionId);
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomRequest request)
    {
        User? user = GetCurrentUser();
        if (user == null)
        {
            return Unauthorized();
        }
        
        GameRoom room = _roomService.CreateRoom(user);
        var link = $"{Request.Scheme}://{Request.Host}/room/{room.Id}";

        await _hubContext.Clients.Group(room.Id).SendAsync("RoomUpdated", room.Id);

        var response = new CreateRoomResponse(room.Id, room.ShortCode, link);

        return Ok(response);

    }

    [HttpPost("join")]
    public async Task<IActionResult> JoinRoom([FromBody] JoinRoomRequest request)
    {
        User? user = GetCurrentUser();
        if (user == null)
        {
            return Unauthorized();
        }

        GameRoom? room = null;

        if (!string.IsNullOrEmpty(request.ShortCode))
        {
            room = _roomService.GetRoomByShortCode(request.ShortCode);
        }
        else if (!string.IsNullOrEmpty(request.RoomId))
        {
            room = _roomService.GetRoom(request.RoomId);
        }

        if (room == null)
        {
            return NotFound(new { message = "Room not found" });
        }

        if (!_roomService.JoinRoom(room.Id, user))
        {
            return BadRequest(new { message = "Cannot join room" });
        }

        await _hubContext.Clients.Group(room.Id).SendAsync("RoomUpdated", room.Id);

        return Ok(new { roomId = room.Id });
    }

    [HttpGet("{id}")]
    public IActionResult GetRoom(string id)
    {
        User? user = GetCurrentUser();
        if (user == null)
        {
            return Unauthorized();
        }

        GameRoom? room = _roomService.GetRoom(id);
        if (room == null)
        {
            return NotFound();
        }
        
        bool isHost = room.Players.Any(p => p.UserId == user.DiscordId && p.IsHost);
        Player? currentPlayer = room.Players.FirstOrDefault(p => p.UserId == user.DiscordId);

        List<PlayerDto> players = room.Players.Select(p => new PlayerDto(
            p.UserId,
            p.Username,
            p.AvatarUrl,
            p.UserId == user.DiscordId ? p.Role : null,
            p.IsHost
        )).ToList();

        return Ok(new RoomResponse(
            room.Id,
            room.ShortCode,
            players,
            room.State.ToString(),
            currentPlayer?.Role,
            room.Location,
            isHost
        ));

    }

    [HttpPost("{id}/start")]
    public async Task<IActionResult> StartGame(string id, [FromBody] StartGameRequest request)
    {
        User? user = GetCurrentUser();
        if (user == null)
        {
            return Unauthorized();
        }

        if (!_roomService.StartGame(id, user.DiscordId, request.Location))
        {
            return BadRequest(new { message = "Cannot start game" });
        }

        await _hubContext.Clients.Group(id).SendAsync("RoomUpdated", id);

        return Ok();
    }

    [HttpPost("{id}/leave")]
    public async Task<IActionResult> LeaveRoom(string id)
    {
        User? user = GetCurrentUser();
        if (user == null)
        {
            return Unauthorized();
        }
        if (!_roomService.LeaveRoom(id, user.DiscordId))
        {
            return BadRequest(new { message = "Cannot leave room" });
        }

        await _hubContext.Clients.Group(id).SendAsync("RoomUpdated", id);

        return Ok();

    }
}
