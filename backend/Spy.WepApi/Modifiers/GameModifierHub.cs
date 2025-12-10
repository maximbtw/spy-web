using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Hubs;

namespace Spy.WepApi.Modifiers;

public class GameModifierHub
{
    public GameModifierHub(
        IHubContext<GameHub> hubContext, 
        Func<ClaimsPrincipal?> getUser,
        Func<HubCallerContext?> getCallerContext,
        Func<ISingleClientProxy?> getCaller)
    {
        HubContext = hubContext;
        GetCallerContext = getCallerContext;
        GetCaller = getCaller;
        GetUser = getUser;
    }

    public IHubContext<GameHub> HubContext { get; private set; }
    
    public Func<ClaimsPrincipal?> GetUser { get; private set; }

    public Func<HubCallerContext?> GetCallerContext { get; private set; }

    public Func<ISingleClientProxy?> GetCaller { get; private set; }
}