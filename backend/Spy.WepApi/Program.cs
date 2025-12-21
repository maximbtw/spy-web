using Microsoft.AspNetCore.DataProtection;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Spy.WepApi.Configuration;
using Spy.WepApi.Services;
using Spy.WepApi.Hubs;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Jobs;
using Spy.WepApi.Utils.Lock;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Primitives;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

var discordOptions = builder.Configuration.GetSection(nameof(DiscordOptions)).Get<DiscordOptions>()!;
var apiConfiguration = builder.Configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>()!;

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo("/app/dp-keys"))
    .SetApplicationName("SpyGame");

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy(Constants.CorsPolicyName, policy =>
    {
        policy.WithOrigins(apiConfiguration.Urls.Web) 
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.Cookie.Name = "SpyGame.Auth";
    options.Cookie.SameSite = SameSiteMode.Lax; 
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
})
.AddDiscord(options =>
{
    options.ClientId = discordOptions.ClientId;
    options.ClientSecret = discordOptions.ClientSecret;
    options.CallbackPath = new PathString("/api/signin-discord");
    options.Scope.Add("identify");
    options.SaveTokens = true;
    
    // TODO: по какой-то причине с nginx приходит http заголовок. Разобраться с этим не поулчилось
    options.Events.OnRedirectToAuthorizationEndpoint = context =>
    {
        string url = context.RedirectUri;
        url = url.Replace("redirect_uri=http://", "redirect_uri=https://");
        url = url.Replace("redirect_uri=http%3A%2F%2F", "redirect_uri=https%3A%2F%2F");

        context.Response.Redirect(url);
        return Task.CompletedTask;
    };
    
    options.ClaimActions.MapJsonKey("urn:discord:avatar", "avatar");
});

builder.Services.AddSingleton<ISessionService, SessionService>();
builder.Services.AddSingleton<IGameService, GameService>();
builder.Services.AddSingleton<IDataPuckService, DataPuckService>();
builder.Services.AddSingleton<IConnectionService, ConnectionService>();
builder.Services.AddSingleton<IGameLockProvider, GameLockProvider>();

builder.Services.RegisterJobs();
builder.Services.AddSignalR();

WebApplication app = builder.Build();

var forwardedOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
    ForwardLimit = null 
};
forwardedOptions.KnownIPNetworks.Clear(); 
forwardedOptions.KnownProxies.Clear();    
app.UseForwardedHeaders(forwardedOptions);

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

string? pathBase = Environment.GetEnvironmentVariable("ASPNETCORE_PATHBASE");
if (!string.IsNullOrWhiteSpace(pathBase))
{
    app.UsePathBase(pathBase);
}

app.UseCors(Constants.CorsPolicyName);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<GameHub>("/hubs/game");

app.Run();