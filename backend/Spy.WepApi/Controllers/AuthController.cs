using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AspNet.Security.OAuth.Discord;
using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Configuration;
using Spy.WepApi.Hubs;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Models.Api;
using Spy.WepApi.Modifiers;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly GameModifier _gameModifier;
    
    private readonly IHubContext<GameHub> _hubContext;
    private readonly ISessionService _sessionService;
    private readonly IConnectionService _connectionService;
    private readonly ApiConfiguration _configuration;

    public AuthController(
        IHubContext<GameHub> hubContext, 
        ISessionService sessionService,
        IGameRoomService gameRoomService, 
        IConnectionService connectionService, 
        IGameLockProvider gameLockProvider,
        IDataPuckService dataPuckService,
        IConfiguration configuration)
    {
        var gameModifierHub = new GameModifierHub(
            hubContext,
            getUser: () => this.User,
            getCallerContext: () => null,
            getCaller: () => null);
        
        _gameModifier = new GameModifier(gameModifierHub, sessionService, gameRoomService, gameLockProvider, dataPuckService);
        
        _hubContext = hubContext;
        _sessionService = sessionService;
        _connectionService = connectionService;
        _configuration = configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>()!;
    }

    [HttpGet("dev-login")]
    public async Task<IActionResult> DevLogin()
    {
        var username = "test" + Guid.NewGuid().ToString().Substring(0, 5);
        
        string discordId = Guid.NewGuid().ToString();
        string avatarUrl = $"https://api.dicebear.com/6.x/bottts/svg?seed={username}";

        string sessionId = _sessionService.CreateSession(discordId, username, avatarUrl);
        
        return await Login(discordId, username, sessionId, "http://localhost:5173/rooms");
    }

    [HttpGet("login")]
    public IActionResult Login(string redirectUri = "/api/auth/callback")
    {
        var properties = new AuthenticationProperties
        {
            RedirectUri = redirectUri,
            IsPersistent = true
        };
        return Challenge(properties, DiscordAuthenticationDefaults.AuthenticationScheme);
    }

    [HttpGet("callback")]
    public async Task<IActionResult> LoginCallback([FromQuery] string? returnUrl = null)
    {
        returnUrl ??= $"{_configuration.Urls.Web}/rooms";

        AuthenticateResult result = await HttpContext.AuthenticateAsync(DiscordAuthenticationDefaults.AuthenticationScheme);
        if (!result.Succeeded)
        {
            return Redirect("/");
        }
        
        string discordId = result.Principal?.FindFirstValue(ClaimTypes.NameIdentifier) ?? Guid.NewGuid().ToString();
        var username = result.Principal?.FindFirstValue(ClaimTypes.Name) ?? "Unknown";
        string? avatarHash = result.Principal?.FindFirstValue("urn:discord:avatar");

        string avatarUrl = GetDiscordAvatarUrl(discordId, avatarHash);
        string sessionId = _sessionService.CreateSession(discordId, username, avatarUrl);

        return await Login(discordId, username, sessionId, returnUrl);
    }
    
    [HttpGet("me")]
    public IActionResult GetCurrentUser()
    {
        string? sessionId = User.FindFirst(Constants.SessionId)?.Value;
        if (string.IsNullOrEmpty(sessionId))
        {
            return Unauthorized();
        }
        
        if (!_sessionService.TryGetUserBySessionId(sessionId, out User? user))
        {
            return Unauthorized();
        }

        var response = new UserInfoResponse(user!.DiscordId, user.Username, user.AvatarUrl);
        
        return Ok(response);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        string? sessionId = User.FindFirst(Constants.SessionId)?.Value;
        if (!string.IsNullOrEmpty(sessionId))
        {
            if (_sessionService.TryGetUserBySessionId(sessionId, out User? user))
            {
                if (_connectionService.TryGetConnectionId(user!.DiscordId, out string connectionId))
                {
                    await _hubContext.Clients.Client(connectionId).SendAsync(nameof(GameRoomEvent.ForceDisconnect));
                }
            }
            
            await _gameModifier.Disconnect();
            _sessionService.RemoveSession(sessionId);
        }
        

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }

    private async Task<IActionResult> Login(string discordId, string username, string sessionId, string returnUrl)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, discordId),
            new(ClaimTypes.Name, username),
            new(Constants.SessionId, sessionId)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true }
        );
        
        return Redirect(returnUrl);
    }
    
    private static string GetDiscordAvatarUrl(string discordId, string? avatarHash)
    {
        return !string.IsNullOrEmpty(avatarHash) && avatarHash != "null"
            ? $"https://cdn.discordapp.com/avatars/{discordId}/{avatarHash}.png"
            : "https://cdn.discordapp.com/embed/avatars/0.png";
    }
}
