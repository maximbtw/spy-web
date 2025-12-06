using System.Collections.Concurrent;
using Spy.WepApi.Models;

namespace Spy.WepApi.Services;

public class RoomService
{
    private readonly ConcurrentDictionary<string, GameRoom> _rooms = new();
    private readonly ConcurrentDictionary<string, string> _shortCodeToId = new();
    private readonly Random _random = new();

    private static readonly List<string> Locations = new()
    {
        "Airport", "Bank", "Beach", "Casino", "Cathedral", "Circus", "Corporate Party",
        "Crusader Army", "Day Spa", "Embassy", "Hospital", "Hotel", "Military Base",
        "Movie Studio", "Ocean Liner", "Passenger Train", "Pirate Ship", "Polar Station",
        "Police Station", "Restaurant", "School", "Service Station", "Space Station",
        "Submarine", "Supermarket", "Theater", "University", "World War II Squad"
    };

    public GameRoom CreateRoom(User host, string? location = null)
    {
        var room = new GameRoom
        {
            ShortCode = GenerateShortCode(),
            Location = location ?? Locations[_random.Next(Locations.Count)]
        };

        var player = new Player
        {
            UserId = host.DiscordId,
            Username = host.Username,
            AvatarUrl = host.AvatarUrl,
            IsHost = true
        };

        room.Players.Add(player);
        _rooms[room.Id] = room;
        _shortCodeToId[room.ShortCode] = room.Id;

        return room;
    }

    public GameRoom? GetRoom(string roomId)
    {
        _rooms.TryGetValue(roomId, out var room);
        return room;
    }

    public GameRoom? GetRoomByShortCode(string shortCode)
    {
        if (_shortCodeToId.TryGetValue(shortCode.ToUpper(), out var roomId))
        {
            return GetRoom(roomId);
        }
        return null;
    }

    public bool JoinRoom(string roomId, User user)
    {
        if (!_rooms.TryGetValue(roomId, out var room))
            return false;

        if (room.State != GameState.Waiting)
            return false;

        if (room.Players.Any(p => p.UserId == user.DiscordId))
            return true;

        var player = new Player
        {
            UserId = user.DiscordId,
            Username = user.Username,
            AvatarUrl = user.AvatarUrl,
            IsHost = false
        };

        room.Players.Add(player);
        return true;
    }

    public bool LeaveRoom(string roomId, string userId)
    {
        if (!_rooms.TryGetValue(roomId, out var room))
            return false;

        var player = room.Players.FirstOrDefault(p => p.UserId == userId);
        if (player == null)
            return false;

        room.Players.Remove(player);

        if (room.Players.Count == 0)
        {
            _rooms.TryRemove(roomId, out _);
            _shortCodeToId.TryRemove(room.ShortCode, out _);
        }
        else if (player.IsHost)
        {
            room.Players[0].IsHost = true;
        }

        return true;
    }

    public bool StartGame(string roomId, string hostId, string? location = null)
    {
        if (!_rooms.TryGetValue(roomId, out var room))
            return false;

        var host = room.Players.FirstOrDefault(p => p.UserId == hostId && p.IsHost);
        if (host == null)
            return false;

        if (room.Players.Count < 3)
            return false;

        if (room.State != GameState.Waiting)
            return false;

        if (!string.IsNullOrEmpty(location))
            room.Location = location;

        var spyIndex = _random.Next(room.Players.Count);
        room.SpyPlayerId = room.Players[spyIndex].UserId;

        for (int i = 0; i < room.Players.Count; i++)
        {
            room.Players[i].Role = i == spyIndex ? "Spy" : room.Location;
        }

        room.State = GameState.InProgress;
        return true;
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
        } while (_shortCodeToId.ContainsKey(code));

        return code;
    }
}
