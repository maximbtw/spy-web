using System.Collections.Concurrent;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;

namespace Spy.WepApi.Services;

public class GameRoomRoomService : IGameRoomService
{
    private readonly ConcurrentDictionary<string, GameRoom> _roomIdToRoomIndex = new();
    private readonly ConcurrentDictionary<string, string> _shortCodeToIdIndex = new();
    
    private readonly Random _random = new();

    public Result<GameRoom> Create(User host, GameRoomSettings settings)
    {
        var room = new GameRoom
        {
            Id = Guid.NewGuid().ToString(),
            ShortCode = GenerateShortCode(),
            State = GameState.WaitingForPlayers,
            CreatedAt = DateTime.UtcNow,
            Settings = settings
        };

        var player = new Player
        {
            IsActive = true,
            UserId = host.DiscordId,
            Username = host.Username,
            AvatarUrl = host.AvatarUrl,
            IsHost = true
        };

        room.Players.Add(player);
        _roomIdToRoomIndex[room.Id] = room;
        _shortCodeToIdIndex[room.ShortCode] = room.Id;

        return Result<GameRoom>.Ok(room);
    }
    
    public Result<GameRoom> GetByShortCode(string code)
    {
        if (!_shortCodeToIdIndex.TryGetValue(code, out string? roomId))
        {
            return Result<GameRoom>.Fail("Room not found");
        }

        return Get(roomId);
    }

    public Result<GameRoom> Get(string roomId)
    {
        return _roomIdToRoomIndex.TryGetValue(roomId, out GameRoom? room)
            ? Result<GameRoom>.Ok(CloneHelper.CloneDeep(room))
            : Result<GameRoom>.Fail("Room not found");
    }

    public IEnumerable<GameRoom> GetAll()
    {
        return _roomIdToRoomIndex.Values;
    }

    public Result<GameRoom> Update(GameRoom gameRoom)
    {
        gameRoom.UpdatedAt = DateTime.UtcNow;
        
        _roomIdToRoomIndex[gameRoom.Id] = gameRoom;
        
        return Result<GameRoom>.Ok(CloneHelper.CloneDeep(gameRoom));
    }

    public Result<GameRoom> Delete(string roomId)
    {
        throw new NotImplementedException();
    }

    private string GenerateShortCode()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        string code;
        do
        {
            code = new string(Enumerable.Range(0, 6)
                .Select(_ => chars[_random.Next(chars.Length)])
                .ToArray());
        } while (_shortCodeToIdIndex.ContainsKey(code));

        return code;
    }
}
