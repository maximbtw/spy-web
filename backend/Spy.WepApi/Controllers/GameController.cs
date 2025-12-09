using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spy.WepApi.Configuration;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Models.Api;
using Spy.WepApi.Services;

namespace Spy.WepApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GameController : ControllerBase
{
    private readonly IGameService _gameService;
    private readonly ISessionService _sessionService;

    public GameController(IGameService gameService, ISessionService sessionService)
    {
        _gameService = gameService;
        _sessionService = sessionService;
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
    public IActionResult CreateRoom([FromBody] CreateRoomRequest request)
    {
        if (!TryGetCurrentUser(out User? user))
        {
            return Unauthorized();
        }
        
        request = CreateRoomRequest.Default;

        var settings = new GameRoomSettings
        {
            DataPuck = request.DataPuck,
            RoundDurationInSeconds = request.RoundDurationInSeconds,
            SpiesCount = request.SpiesCount
        };
        
        GameRoom room = _gameService.CreateRoom(user!, settings);

        return Ok(room);
    }
}
