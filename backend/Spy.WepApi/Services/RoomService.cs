using System.Collections.Concurrent;
using Spy.WepApi.Models;

namespace Spy.WepApi.Services;

public class RoomService : IRoomService
{
    private readonly ConcurrentDictionary<Guid, GameRoom> _rooms = new();
    private readonly ConcurrentDictionary<string, Guid> _shortCodeToId = new();
    private readonly Random _random = new();

    public GameRoom CreateRoom(User host)
    {
        var room = new GameRoom
        {
            Id = Guid.NewGuid(),
            ShortCode = GenerateShortCode(),
            State = GameState.Waiting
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

    public bool TryGetRoom(Guid roomId, out GameRoom? room)
    {
        return _rooms.TryGetValue(roomId, out room);
    }

    public bool TryGetRoom(string code, out GameRoom? room)
    {
        room = null;
        if (_shortCodeToId.TryGetValue(code.ToUpper(), out Guid roomId))
        {
            return TryGetRoom(roomId, out room);
        }

        return false;
    }

    public bool TryJoinRoom(Guid roomId, User user)
    {
        if (!TryGetRoom(roomId, out GameRoom? room))
        {
            return false;
        }

        if (room!.State != GameState.Waiting)
        {
            return false;
        }

        if (room.Players.Any(p => p.UserId == user.DiscordId))
        {
            return true;
        }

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

    public bool TryLeaveRoom(Guid roomId, string userId)
    {
        if (!TryGetRoom(roomId, out GameRoom? room))
        {
            return false;
        }

        Player? player = room!.Players.FirstOrDefault(p => p.UserId == userId);
        if (player == null)
        {
            return false;
        }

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

    public bool TryStartGame(Guid roomId, string hostId, string spyTargetId)
    {
        if (!TryGetRoom(roomId, out GameRoom? room))
        {
            return false;
        }

        Player? host = room!.Players.FirstOrDefault(p => p.UserId == hostId && p.IsHost);
        if (host == null)
        {
            return false;
        }

        if (room.Players.Count - room.SpyCount < 3)
        {
            return false;
        }

        if (room.State != GameState.Waiting)
        {
            return false;
        }

        IEnumerable<Player> spies = room.Players.OrderBy(_ => Guid.NewGuid()).Take(room.SpyCount);
        foreach (Player player in spies)
        {
            player.SpyTargetId = spyTargetId;
            room.SpyPlayerIds.Add(player.UserId);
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
