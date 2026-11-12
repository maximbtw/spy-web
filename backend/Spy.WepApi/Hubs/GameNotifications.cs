using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Models;
using Spy.WepApi.Models.Api;

namespace Spy.WepApi.Hubs;

public static class GameNotifications
{
    public static string PlayerGroup(string gameId, string userId) =>
        $"game:{gameId.Length}:{gameId}:player:{userId}";

    public static Task SendAsync(IHubContext<GameHub> hub, string eventName, Game game) =>
        Task.WhenAll(game.Players.Select(player => hub.Clients
            .Group(PlayerGroup(game.Id, player.UserId))
            .SendAsync(eventName, GameResponse.ForPlayer(game, player.UserId))));
}
