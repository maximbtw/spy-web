using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Spy.WepApi.Configuration;
using Spy.WepApi.Services;
using Spy.WepApi.Hubs;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Jobs;
using Spy.WepApi.Utils.Lock;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

var discordOptions = builder.Configuration.GetSection(nameof(DiscordOptions)).Get<DiscordOptions>()!;
var apiConfiguration = builder.Configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>()!;

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy(Constants.CorsPolicyName, policy =>
    {
        policy.WithOrigins(apiConfiguration.Urls.Web, apiConfiguration.Urls.Web)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
}).AddCookie(options =>
{
    options.LoginPath = "/api/auth/login";
    options.LogoutPath = "/api/auth/logout";
}) .AddDiscord(options =>
{
    options.ClientId = discordOptions.ClientId;
    options.ClientSecret = discordOptions.ClientSecret;
    options.Scope.Add("identify");
    options.SaveTokens = true;
    
    options.ClaimActions.MapJsonKey("urn:discord:avatar", "avatar");
    options.ClaimActions.MapJsonKey("urn:discord:user:discriminator", "discriminator");
});


builder.Services.AddSingleton<ISessionService, SessionService>();
builder.Services.AddSingleton<IGameRoomService, GameRoomService>();
builder.Services.AddSingleton<IDataPuckService, DataPuckService>();
builder.Services.AddSingleton<IConnectionService, ConnectionService>();

builder.Services.AddSingleton<IGameLockProvider, GameLockProvider>();

builder.Services.RegisterJobs();
builder.Services.AddSignalR();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(Constants.CorsPolicyName);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<GameHub>("/hubs/game");

app.Run();
