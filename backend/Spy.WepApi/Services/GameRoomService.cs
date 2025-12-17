using System.Collections.Concurrent;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;

namespace Spy.WepApi.Services;

public class GameRoomService : IGameRoomService
{
    private readonly ConcurrentDictionary<string, GameRoom> _roomIdToRoomIndex = new();
    private readonly ConcurrentDictionary<string, string> _shortCodeToIdIndex = new();
    private readonly ConcurrentDictionary<string, HashSet<string>> _userIdToRoomIdsIndex = new();

    public Result<GameRoom> Add(GameRoom gameRoom)
    {
        if (!_roomIdToRoomIndex.TryAdd(gameRoom.Id, gameRoom))
        {
            return Result<GameRoom>.Fail("GameRoom already exists");
        }
        
        UpdateUserIndex(null, gameRoom);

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
        if (!_roomIdToRoomIndex.TryGetValue(gameRoom.Id, out GameRoom? oldModel))
        {
            return Result<GameRoom>.Fail("Room not found");
        }

        UpdateUserIndex(oldModel, gameRoom);
        
        gameRoom.UpdatedAt = DateTime.UtcNow;
        _roomIdToRoomIndex[gameRoom.Id] = gameRoom;
        
        return Result<GameRoom>.Ok(CloneHelper.CloneDeep(gameRoom));
    }

    public HashSet<string> GetUserGameIds(string userId)
    {
        _userIdToRoomIdsIndex.TryGetValue(userId, out HashSet<string>? roomIds);

        return roomIds ?? [];
    }

    public Result<GameRoom> Delete(string gameId)
    {
        if (_roomIdToRoomIndex.TryGetValue(gameId, out GameRoom? room))
        {
            _roomIdToRoomIndex.TryRemove(gameId, out _);
            _shortCodeToIdIndex.TryRemove(room.ShortCode, out _);
            
            return Result<GameRoom>.Ok(room);
        }
        
        return Result<GameRoom>.Fail("Room not found");
    }

    private void UpdateUserIndex(GameRoom? oldModel, GameRoom newModel)
    {
        HashSet<string> oldPlayerIds = oldModel?.Players.Select(p => p.UserId).ToHashSet() ?? [];
        HashSet<string> newPlayerIds = newModel.Players.Select(p => p.UserId).ToHashSet();
        
        foreach (string userId in oldPlayerIds.Except(newPlayerIds))
        {
            if (_userIdToRoomIdsIndex.TryGetValue(userId, out HashSet<string>? roomIds))
            {
                roomIds.Remove(newModel.Id);
                if (roomIds.Count == 0)
                {
                    _userIdToRoomIdsIndex.Remove(userId, out _);
                }
            }
        }

        foreach (string userId in newPlayerIds.Except(oldPlayerIds))
        {
            if (_userIdToRoomIdsIndex.TryGetValue(userId, out HashSet<string>? roomIds))
            {
                roomIds.Add(newModel.Id);
            }
            else
            {
                roomIds = [newModel.Id];
                _userIdToRoomIdsIndex[userId] = roomIds;
            }
        }
    }
}
