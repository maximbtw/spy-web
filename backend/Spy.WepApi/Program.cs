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
    
    // TODO: удалить
    options.Events.OnRedirectToAuthorizationEndpoint = context =>
    {
        Console.WriteLine($"[OAUTH DEBUG] Original URI: {context.RedirectUri}");
    
        if (context.RedirectUri.Contains("http://dota-2-spy.ru"))
        {
            context.RedirectUri = context.RedirectUri.Replace("http://dota-2-spy.ru", "https://dota-2-spy.ru");
        }
    
        Console.WriteLine($"[OAUTH DEBUG] Modified URI: {context.RedirectUri}");
        context.Response.Redirect(context.RedirectUri);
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
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
forwardedOptions.KnownIPNetworks.Clear(); 
forwardedOptions.KnownProxies.Clear();    
app.UseForwardedHeaders(forwardedOptions);

app.Use((context, next) =>
{
    if (context.Request.Headers.TryGetValue("X-Forwarded-Proto", out StringValues proto))
    {
        context.Request.Scheme = proto.ToString();
    }
    return next();
});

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