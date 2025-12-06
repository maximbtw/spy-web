using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Spy.WepApi.Services;
using System.Security.Claims;
using AspNet.Security.OAuth.Discord;
using Spy.WepApi.Configuration;
using Spy.WepApi.Models;

namespace Spy.WepApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly SessionService _sessionService;
    private readonly ApiConfiguration _configuration;

    public AuthController(SessionService sessionService, IConfiguration configuration)
    {
        _sessionService = sessionService;
        _configuration = configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>()!;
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
    public async Task<IActionResult> Callback([FromQuery] string? returnUrl = null)
    {
        // Устанавливаем дефолтный редирект из конфигурации или fallback
        returnUrl ??= $"{_configuration.Urls.Web}/rooms";

        AuthenticateResult result = await HttpContext.AuthenticateAsync(DiscordAuthenticationDefaults.AuthenticationScheme);
        if (result.Succeeded)
        {
            string discordId = result.Principal?.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var username = result.Principal?.FindFirstValue(ClaimTypes.Name) ?? "Unknown";
            string? avatarHash = result.Principal?.FindFirstValue("urn:discord:avatar");

            var avatarUrl = GetDiscordAvatarUrl(discordId, avatarHash);

            var sessionId = _sessionService.CreateSession(discordId, username, avatarUrl);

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

        return Redirect("/");
    }
    
    [HttpGet("me")]
    public IActionResult GetCurrentUser()
    {
        string? sessionId = User.FindFirst(Constants.SessionId)?.Value;
        if (string.IsNullOrEmpty(sessionId))
        {
            return Unauthorized();
        }

        User? user = _sessionService.GetUserBySessionId(sessionId);
        if (user == null)
        {
            return Unauthorized();
        }

        var response = new UserInfoResponse(user.DiscordId, user.Username, user.AvatarUrl);
        
        return Ok(response);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        string? sessionId = User.FindFirst(Constants.SessionId)?.Value;
        if (!string.IsNullOrEmpty(sessionId))
        {
            _sessionService.RemoveSession(sessionId);
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }
    
    private static string GetDiscordAvatarUrl(string discordId, string? avatarHash)
    {
        return !string.IsNullOrEmpty(avatarHash) && avatarHash != "null"
            ? $"https://cdn.discordapp.com/avatars/{discordId}/{avatarHash}.png"
            : "https://cdn.discordapp.com/embed/avatars/0.png";
    }
}
