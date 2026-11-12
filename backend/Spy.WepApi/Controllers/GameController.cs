using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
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
    private readonly ILogger<GameController> _logger;

    public GameController(
        IHubContext<GameHub> hubContext, 
        IGameService gameService, 
        ISessionService sessionService,
        IGameLockProvider gameLockProvider,
        IDataPuckService dataPuckService,
        ILogger<GameController> logger,
        ILoggerFactory loggerFactory)
    {
        var gameModifierHub = new GameModifierHub(
            hubContext,
            getUser: () => this.User,
            getCallerContext: () => null,
            getCaller: () => null);

        _gameModifier = new GameModifier(
            gameModifierHub,
            sessionService,
            gameService,
            gameLockProvider,
            dataPuckService,
            loggerFactory);

        _logger = logger;
    }

    [HttpPost("create-game")]
    public async Task<IActionResult> CreateGame([FromBody] CreateGameRequest request)
    {
        Result<Game> createResult = await _gameModifier.CreateGame(
            request.RoundDurationInSeconds, 
            request.SpiesCount, 
            request.VoteCount,
            request.TotalDataPuckItems, 
            request.DataPuck);
        
        if (createResult.IsSuccess)
        {
            return Ok(GameResponse.ForPlayer(createResult.Value!, User.FindFirstValue(ClaimTypes.NameIdentifier)!));
        }
        
        _logger.LogWarning("Failed to create game: {Error}", createResult.Error);
        return BadRequest(createResult.Error);
    }
    
    // get-games
}
