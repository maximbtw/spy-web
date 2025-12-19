using Microsoft.Extensions.Logging;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierCreateGameHandler : GameModifierHandlerBase
{
    private const string Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    internal GameModifierCreateGameHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameService gameService, 
        IGameLockProvider gameLockProvider,
        ILogger<GameModifierCreateGameHandler> logger) : base(hub, sessionService, gameService, gameLockProvider, logger)
    {
    }

    internal async Task<Result<Game>> CreateGame(
        int roundDurationInSeconds,
        int spiesCount, 
        int voteCount, 
        int? totalDataPuckItems,
        GameDataPuck dataPuck)
    {
        User? user = await GetUserOrNull(call: false);
        if (user == null)
        {
            return Result<Game>.Fail("User not found");
        }
        
        var game = new Game
        {
            Id = Guid.NewGuid().ToString(),
            ShortCode = GenerateShortCode(),
            State = GameState.WaitingForPlayers,
            CreatedAt = DateTime.UtcNow,
            Settings = new GameSettings
            {
                RoundDurationInSeconds = roundDurationInSeconds,
                SpiesCount = spiesCount,
                VoteCount = voteCount,
                TotalDataPuckItems = totalDataPuckItems,
                DataPuck = dataPuck
            },
            Chat = new GameChat()
        };

        var player = new GamePlayer
        {
            IsConnected = true,
            UserId = user.UserId,
            Username = user.Username,
            AvatarUrl = user.AvatarUrl,
            IsHost = true
        };

        game.Players.Add(player);

        Result<Game> result = this.GameService.Add(game);
        if (result.IsSuccess)
        {
            Logger.LogInformation("Game {GameId} created with short code {ShortCode} by user {UserId}", game.Id, game.ShortCode, user.Username);
        }
        else
        {
            Logger.LogWarning("Failed to add game {GameId} to GameService: {Error}", game.Id, result.Error);
        }

        return result;
    }
    
    private string GenerateShortCode()
    {
        string shortCode = new string(Enumerable.Range(0, 6)
            .Select(_ => Chars[Random.Shared.Next(Chars.Length)])
            .ToArray());

        Result<Game> getResult = this.GameService.GetByShortCode(shortCode);
        
        return getResult.IsSuccess ? GenerateShortCode() : shortCode;
    }
}