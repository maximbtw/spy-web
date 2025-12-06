using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spy.WepApi.Models;
using Spy.WepApi.Services;

namespace Spy.WepApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoomsController : ControllerBase
{
    private readonly RoomService _roomService;
    private readonly SessionService _sessionService;

    public RoomsController(RoomService roomService, SessionService sessionService)
    {
        _roomService = roomService;
        _sessionService = sessionService;
    }

    private User? GetCurrentUser()
    {
        var sessionId = User.FindFirst("SessionId")?.Value;
        return string.IsNullOrEmpty(sessionId) ? null : _sessionService.GetUserBySessionId(sessionId);
    }

    [HttpPost("create")]
    public IActionResult CreateRoom([FromBody] CreateRoomRequest request)
    {
        var user = GetCurrentUser();
        if (user == null)
            return Unauthorized();

        var room = _roomService.CreateRoom(user, request.Location);
        var link = $"{Request.Scheme}://{Request.Host}/room/{room.Id}";

        return Ok(new CreateRoomResponse(room.Id, room.ShortCode, link));
    }

    [HttpPost("join")]
    public IActionResult JoinRoom([FromBody] JoinRoomRequest request)
    {
        var user = GetCurrentUser();
        if (user == null)
            return Unauthorized();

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
            return NotFound(new { message = "Room not found" });

        if (!_roomService.JoinRoom(room.Id, user))
            return BadRequest(new { message = "Cannot join room" });

        return Ok(new { roomId = room.Id });
    }

    [HttpGet("{id}")]
    public IActionResult GetRoom(string id)
    {
        var user = GetCurrentUser();
        if (user == null)
            return Unauthorized();

        var room = _roomService.GetRoom(id);
        if (room == null)
            return NotFound();

        var isHost = room.Players.Any(p => p.UserId == user.DiscordId && p.IsHost);
        var currentPlayer = room.Players.FirstOrDefault(p => p.UserId == user.DiscordId);

        var players = room.Players.Select(p => new PlayerDto(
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
    public IActionResult StartGame(string id, [FromBody] StartGameRequest request)
    {
        var user = GetCurrentUser();
        if (user == null)
            return Unauthorized();

        if (!_roomService.StartGame(id, user.DiscordId, request.Location))
            return BadRequest(new { message = "Cannot start game" });

        return Ok();
    }

    [HttpPost("{id}/leave")]
    public IActionResult LeaveRoom(string id)
    {
        var user = GetCurrentUser();
        if (user == null)
            return Unauthorized();

        if (!_roomService.LeaveRoom(id, user.DiscordId))
            return BadRequest(new { message = "Cannot leave room" });

        return Ok();
    }
}
