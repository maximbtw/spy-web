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
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IHubContext<GameHub> hubContext,
        ISessionService sessionService,
        IGameService gameService,
        IConnectionService connectionService,
        IGameLockProvider gameLockProvider,
        IDataPuckService dataPuckService,
        IConfiguration configuration,
        ILoggerFactory loggerFactory)
    {
        _hubContext = hubContext;
        _sessionService = sessionService;
        _connectionService = connectionService;
        _configuration = configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>()!;
        _logger =  loggerFactory.CreateLogger<AuthController>();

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
    }

    private string ClientUrl => _configuration.Urls.Web;

    [HttpGet("dev-login")]
    public async Task<IActionResult> DevLogin([FromQuery] string returnPath = "/games")
    {
#if !DEBUG
        return NotFound();
#else
        var username = CreateFakeUserName();
        var discordId = "dev_id_" + Guid.NewGuid();
        var avatarUrl = $"https://api.dicebear.com/6.x/bottts/svg?seed={username}";

        string sessionId = _sessionService.CreateSession(discordId, username, avatarUrl);
        
        _logger.LogInformation("Dev Session created for {DiscordId}", discordId);

        var redirectUrl = $"{ClientUrl.TrimEnd('/')}/{returnPath.TrimStart('/')}";
        return await CompleteSignIn(discordId, username, sessionId, redirectUrl);
#endif
    }

    [HttpGet("login")] 
    public IActionResult Login([FromQuery] string returnPath = "/games")
    {
        string? callbackUrl = Url.Action("LoginCallback", "Auth", new { returnPath });
        var properties = new AuthenticationProperties
        {
            RedirectUri = callbackUrl,
            IsPersistent = true
        };
        return Challenge(properties, DiscordAuthenticationDefaults.AuthenticationScheme);
    }

    [HttpGet("callback")]
    public async Task<IActionResult> LoginCallback([FromQuery] string returnPath = "/games")
    {
        AuthenticateResult result = await HttpContext.AuthenticateAsync(DiscordAuthenticationDefaults.AuthenticationScheme);
        if (!result.Succeeded)
        {
            _logger.LogWarning("Failed login attempt for Discord authentication");
            return Redirect($"{ClientUrl}/");
        }

        string discordId = result.Principal?.FindFirstValue(ClaimTypes.NameIdentifier) ?? Guid.NewGuid().ToString();
        string username = result.Principal?.FindFirstValue(ClaimTypes.Name) ?? CreateFakeUserName();
        string avatarUrl = GetDiscordAvatarUrl(discordId, result.Principal?.FindFirstValue("urn:discord:avatar"));

        string sessionId = _sessionService.CreateSession(discordId, username, avatarUrl);

        var redirectUrl = $"{ClientUrl.TrimEnd('/')}/{returnPath.TrimStart('/')}";
        
        return await CompleteSignIn(discordId, username, sessionId, redirectUrl);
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

        var response = new UserInfoResponse(user!.UserId, user.Username, user.AvatarUrl);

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
                if (_connectionService.TryGetConnectionId(user!.UserId, out string connectionId))
                {
                    await _hubContext.Clients.Client(connectionId).SendAsync(nameof(GameEvent.ForceDisconnect));
                }
            }

            await _gameModifier.Disconnect();
            _sessionService.RemoveSession(sessionId);
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }

    
    private async Task<IActionResult> CompleteSignIn(string userId, string username, string sessionId, string returnUrl)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, username),
            new(Constants.SessionId, sessionId) 
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            }
        );

        return Redirect(returnUrl);
    }

    private string CreateFakeUserName()
    {
        return string.Concat("User_", Guid.NewGuid().ToString().AsSpan(0, 5));
    }

    private static string GetDiscordAvatarUrl(string discordId, string? avatarHash)
    {
        return !string.IsNullOrEmpty(avatarHash) && avatarHash != "null"
            ? $"https://cdn.discordapp.com/avatars/{discordId}/{avatarHash}.png"
            : "https://cdn.discordapp.com/embed/avatars/0.png";
    }
}