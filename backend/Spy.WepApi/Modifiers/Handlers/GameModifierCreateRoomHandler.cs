using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierCreateRoomHandler : GameModifierHandlerBase
{
    private const string Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    internal GameModifierCreateRoomHandler(
        GameModifier gameModifier,
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(gameModifier, hub, sessionService, gameRoomService, gameLockProvider)
    {
    }

    internal async Task<Result<GameRoom>> CreateRoom(
        int roundDurationInSeconds,
        int spiesCount, 
        int voteCount, 
        int? totalDataPuckItems,
        GameDataPuck dataPuck)
    {
        User? user = await GetUserOrNull(call: false);
        if (user == null)
        {
            return Result<GameRoom>.Fail("User not found");
        }
        
        var gameRoom = new GameRoom
        {
            Id = Guid.NewGuid().ToString(),
            ShortCode = GenerateShortCode(),
            State = GameState.WaitingForPlayers,
            CreatedAt = DateTime.UtcNow,
            Settings = new GameRoomSettings
            {
                RoundDurationInSeconds = roundDurationInSeconds,
                SpiesCount = spiesCount,
                VoteCount = voteCount,
                TotalDataPuckItems = totalDataPuckItems,
                DataPuck = dataPuck
            }
        };

        var player = new Player
        {
            IsConnected = true,
            UserId = user.DiscordId,
            Username = user.Username,
            AvatarUrl = user.AvatarUrl,
            IsHost = true
        };

        gameRoom.Players.Add(player);

        return this.GameRoomService.Add(gameRoom);
    }
    
    private string GenerateShortCode()
    {
        string shortCode = new string(Enumerable.Range(0, 6)
            .Select(_ => Chars[Random.Shared.Next(Chars.Length)])
            .ToArray());

        Result<GameRoom> getResult = this.GameRoomService.GetByShortCode(shortCode);
        
        return getResult.IsSuccess ? GenerateShortCode() : shortCode;
    }
}