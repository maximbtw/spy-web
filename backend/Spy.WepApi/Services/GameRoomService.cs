using System.Collections.Concurrent;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;

namespace Spy.WepApi.Services;

public class GameRoomService : IGameRoomService
{
    private readonly ConcurrentDictionary<string, GameRoom> _roomIdToRoomIndex = new();
    private readonly ConcurrentDictionary<string, string> _shortCodeToIdIndex = new();

    public Result<GameRoom> Add(GameRoom gameRoom)
    {
        if (!_roomIdToRoomIndex.TryAdd(gameRoom.Id, gameRoom))
        {
            return Result<GameRoom>.Fail("GameRoom already exists");
        }

        _shortCodeToIdIndex[gameRoom.ShortCode] = gameRoom.Id;
        
        return Result<GameRoom>.Ok(gameRoom);
    }

    public Result<GameRoom> GetByShortCode(string code)
    {
        if (!_shortCodeToIdIndex.TryGetValue(code, out string? roomId))
        {
            return Result<GameRoom>.Fail("Room not found");
        }

        return Get(roomId);
    }

    public Result<GameRoom> Get(string gameId)
    {
        return _roomIdToRoomIndex.TryGetValue(gameId, out GameRoom? room)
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

    public Result<GameRoom> Delete(string gameId)
    {
        throw new NotImplementedException();
    }
}
