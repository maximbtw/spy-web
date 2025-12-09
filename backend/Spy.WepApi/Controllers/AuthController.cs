using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Spy.WepApi.Services;
using System.Security.Claims;
using AspNet.Security.OAuth.Discord;
using Spy.WepApi.Configuration;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Models.Api;

namespace Spy.WepApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ISessionService _sessionService;
    private readonly ApiConfiguration _configuration;

    public AuthController(ISessionService sessionService, IConfiguration configuration)
    {
        _sessionService = sessionService;
        _configuration = configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>()!;
    }
    
    [HttpGet("dev-login")]
    public async Task<IActionResult> DevLogin()
    {
        var username = "test" + Guid.NewGuid().ToString().Substring(0, 5);
        
        string discordId = Guid.NewGuid().ToString();
        string avatarUrl = $"https://api.dicebear.com/6.x/bottts/svg?seed={username}";

        Guid sessionId = _sessionService.CreateSession(discordId, username, avatarUrl);
        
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
        
        string discordId = result.Principal?.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var username = result.Principal?.FindFirstValue(ClaimTypes.Name) ?? "Unknown";
        string? avatarHash = result.Principal?.FindFirstValue("urn:discord:avatar");

        string avatarUrl = GetDiscordAvatarUrl(discordId, avatarHash);
        Guid sessionId = _sessionService.CreateSession(discordId, username, avatarUrl);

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
        
        if (!_sessionService.TryGetUserBySessionId(Guid.Parse(sessionId), out User? user))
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
            _sessionService.RemoveSession(Guid.Parse(sessionId));
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }

    private async Task<IActionResult> Login(string discordId, string username, Guid sessionId, string returnUrl)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, discordId),
            new(ClaimTypes.Name, username),
            new(Constants.SessionId, sessionId.ToString())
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
