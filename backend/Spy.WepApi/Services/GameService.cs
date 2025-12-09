using System.Collections.Concurrent;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Services;

public class GameService : IGameService
{
    private readonly IGameLockProvider  _gameLockProvider;
    
    private readonly ConcurrentDictionary<string, GameRoom> _roomIdToRoomIndex = new();
    private readonly ConcurrentDictionary<string, string> _shortCodeToIdIndex = new();
    private readonly ConcurrentDictionary<string, GameVote> _roomIdToVoteIndex = new();
    
    private readonly Random _random = new();

    public GameService(IGameLockProvider gameLockProvider)
    {
        _gameLockProvider = gameLockProvider;
    }

    public GameRoom CreateRoom(User host, GameRoomSettings settings)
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

        return room;
    }
    
    public Result<GameRoom> GetRoom(string? code = null, string? roomId = null)
    {
        if (!string.IsNullOrEmpty(code))
        {
            _shortCodeToIdIndex.TryGetValue(code, out roomId);
        }
        
        if (!string.IsNullOrEmpty(roomId))
        {
            if (_roomIdToRoomIndex.TryGetValue(roomId, out GameRoom? room))
            {
                return Result<GameRoom>.Ok(CloneHelper.CloneDeep(room));
            }
        }
        
        return Result<GameRoom>.Fail("Room not found");  
    }

    public Result<GameRoom> AddPlayerToRoom(GameRoom room, User user)
    {
        using (_gameLockProvider.AcquireLock(room.Id))
        {
            if (room.State != GameState.WaitingForPlayers)
            {
                return Result<GameRoom>.Fail("Game started!");
            }

            Player? existPlayer = room.Players.FirstOrDefault(p => p.UserId == user.DiscordId);
            if (existPlayer != null)
            {
                existPlayer.IsActive = true;

                return Result<GameRoom>.Ok(room);
            }

            var player = new Player
            {
                IsActive = true,
                UserId = user.DiscordId,
                Username = user.Username,
                AvatarUrl = user.AvatarUrl,
                IsHost = false
            };

            room.Players.Add(player);

            UpdateRoom(room);

            return Result<GameRoom>.Ok(room);
        }
    }

    public Result<GameRoom> RemovePlayerFromRoom(string roomId, User user)
    {
        using (_gameLockProvider.AcquireLock(roomId))
        {
            Result<GameRoom> getRoomResult = GetRoom(roomId: roomId);
            if (!getRoomResult.IsSuccess)
            {
                return getRoomResult;
            }

            GameRoom room = getRoomResult.Value!;

            Player? playerToRemove = room.Players.FirstOrDefault(x => x.UserId == user.DiscordId);
            if (playerToRemove == null)
            {
                return Result<GameRoom>.Ok(room);
            }

            if (playerToRemove.IsHost)
            {
                Player? newHostPlayer = room.Players.FirstOrDefault(x => x.UserId != user.DiscordId && x.IsActive);
                if (newHostPlayer == null)
                {
                    // TODO: Delete room

                    return Result<GameRoom>.Ok(room);
                }

                newHostPlayer.IsHost = true;
            }

            room.Players.Remove(playerToRemove);

            UpdateRoom(room);

            return Result<GameRoom>.Ok(room);
        }
    }

    public List<string> DisconnectPlayer(User user)
    {
        var roomIds = new List<string>();
        foreach (GameRoom room in _roomIdToRoomIndex.Values)
        {
            Player? player = room.Players.FirstOrDefault(x => x.UserId == user.DiscordId);
            if (player != null)
            {
                player.IsActive = false;
                roomIds.Add(room.Id);
            }
            
            UpdateRoom(room);
        }
        
        return roomIds;
    }

    public Result<GameRoom> StartGame(string roomId, User user)
    {
        using (_gameLockProvider.AcquireLock(roomId))
        {
            Result<GameRoom> getRoomResult = GetRoom(roomId: roomId);
            if (!getRoomResult.IsSuccess)
            {
                return getRoomResult;
            }

            GameRoom room = getRoomResult.Value!;

            Player? host = room.Players.FirstOrDefault(p => p.UserId == user.DiscordId && p.IsHost);
            if (host == null)
            {
                return Result<GameRoom>.Fail("You are not host");
            }

            if (room.Players.Count - room.Settings.SpiesCount < 3)
            {
                return Result<GameRoom>.Fail($"Required minimum {room.Settings.SpiesCount + 2} players");
            }

            if (room.State is GameState.InProgress)
            {
                return Result<GameRoom>.Fail("Game started!");
            }

            if (room.State is GameState.Finished)
            {
                return Result<GameRoom>.Fail("Game finished!");
            }

            int spyCounter = 0;
            IEnumerable<Player> spies = room.Players.OrderBy(_ => Guid.NewGuid());
            foreach (Player player in spies)
            {
                if (spyCounter == room.Settings.SpiesCount)
                {
                    player.SpyTargetId = 1.ToString();
                    player.IsSpy = true;

                    spyCounter++;
                }
                else
                {
                    player.IsSpy = false;
                }
            }

            room.State = GameState.InProgress;
            room.RoundStartedAt = DateTime.UtcNow;

            UpdateRoom(room);

            return Result<GameRoom>.Ok(room);
        }
    }

    public Result<GameVote> CreateVote(string roomId, string accusedUserId, User user)
    {
        using (_gameLockProvider.AcquireLock(roomId))
        {
            Result<GameRoom> getRoomResult = GetRoom(roomId: roomId);
            if (!getRoomResult.IsSuccess)
            {
                return Result<GameVote>.Fail(getRoomResult.Error!);
            }

            GameRoom room = getRoomResult.Value!;
            Player player = room.Players.First(x => x.UserId == user.DiscordId);
            if (player.VoteCount == room.Settings.VoteCount)
            {
                return Result<GameVote>.Fail("Player doesn't have votes.");
            }

            player.VoteCount++;
            UpdateRoom(room);

            var vote = new GameVote
            {
                RoomId = roomId,
                AccusedUserId = accusedUserId,
                AgreeingUserIds = [user.DiscordId],
            };

            _roomIdToVoteIndex[roomId] = vote;

            return Result<GameVote>.Ok(vote);
        }
    }

    public Result<GameVote> Vote(string roomId, bool vote, User user)
    {
        using (_gameLockProvider.AcquireLock(roomId))
        {
            Result<GameRoom> getRoomResult = GetRoom(roomId: roomId);
            if (!getRoomResult.IsSuccess)
            {
                return Result<GameVote>.Fail(getRoomResult.Error!);
            }

            GameRoom room = getRoomResult.Value!;
            GameVote gameVote = _roomIdToVoteIndex[roomId];

            if (vote)
            {
                gameVote.AgreeingUserIds.Add(user.DiscordId);
            }
            else
            {
                gameVote.DisagreeingUserIds.Add(user.DiscordId);
            }

            return Result<GameVote>.Ok(gameVote);
        }
    }

    private void UpdateRoom(GameRoom room)
    {
        room.UpdatedAt = DateTime.UtcNow;
        
        _roomIdToRoomIndex[room.Id] = room;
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
