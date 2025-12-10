using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Hubs;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Models.Api;
using Spy.WepApi.Modifiers;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GameController : ControllerBase
{
    private readonly GameModifier _gameModifier;

    public GameController(
        IHubContext<GameHub> hubContext, 
        IGameRoomService gameRoomService, 
        ISessionService sessionService,
        IGameLockProvider gameLockProvider,
        IDataPuckService dataPuckService)
    {
        var gameModifierHub = new GameModifierHub(
            hubContext,
            getUser: () => this.User,
            getCallerContext: () => null,
            getCaller: () => null);

        _gameModifier = new GameModifier(
            gameModifierHub,
            sessionService,
            gameRoomService,
            gameLockProvider,
            dataPuckService);
    }

    [HttpPost("create-room")]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomRequest request)
    {
        Result<GameRoom> createResult = await _gameModifier.CreateRoom(
            request.RoundDurationInSeconds, 
            request.SpiesCount, 
            request.VoteCount,
            request.TotalDataPuckItems, 
            request.DataPuck);
        
        if (createResult.IsSuccess)
        {
            return Ok(createResult.Value);   
        }
        
        return BadRequest(createResult.Error);
    }
    
    // get-rooms
}
