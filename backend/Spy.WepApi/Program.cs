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
using Microsoft.AspNetCore.Localization;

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
    
    options.ClaimActions.MapJsonKey("urn:discord:avatar", "avatar");
});

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.AddSingleton<ISessionService, SessionService>();
builder.Services.AddSingleton<IGameService, GameService>();
builder.Services.AddSingleton<IDataPuckService, DataPuckService>();
builder.Services.AddSingleton<IConnectionService, ConnectionService>();
builder.Services.AddSingleton<IGameLockProvider, GameLockProvider>();

builder.Services.AddHealthChecks();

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

var supportedCultures = new[] { "en", "ru" };
RequestLocalizationOptions localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

localizationOptions.RequestCultureProviders.Clear();
localizationOptions.RequestCultureProviders.Add(new QueryStringRequestCultureProvider());
localizationOptions.RequestCultureProviders.Add(new AcceptLanguageHeaderRequestCultureProvider());

app.UseRequestLocalization(localizationOptions);

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");

app.MapControllers();
app.MapHub<GameHub>("/hubs/game");

app.Run();