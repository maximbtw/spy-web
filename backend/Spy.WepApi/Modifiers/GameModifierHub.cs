using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Hubs;

namespace Spy.WepApi.Modifiers;

public class GameModifierHub
{
    public GameModifierHub(
        IHubContext<GameHub> hubContext, 
        Func<HubCallerContext?> getCallerContext,
        Func<ISingleClientProxy?> getCaller)
    {
        HubContext = hubContext;
        GetCallerContext = getCallerContext;
        GetCaller = getCaller;
    }

    public IHubContext<GameHub> HubContext { get; private set; }

    public Func<HubCallerContext?> GetCallerContext { get; private set; }

    public Func<ISingleClientProxy?> GetCaller { get; private set; }
}