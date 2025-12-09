namespace Spy.WepApi.Models;

public class GameRoom
{
    public string Id { get; set; } = string.Empty;
    public string ShortCode { get; set; } = string.Empty;
    public GameState State { get; set; }
    public GameRoomSettings Settings { get; set; } = null!;
    public List<Player> Players { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; } 
    public DateTime? RoundStartedAt { get; set; } 
}

public class GameRoomSettings
{
    public int RoundDurationInSeconds { get; set; }
    public int SpiesCount { get; set; }
    public int VoteCount { get; set; } = 1;
    public GameDataPuckType DataPuck { get; set; }
}

public class Player
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public string? SpyTargetId { get; set; }
    public bool IsHost { get; set; }
    public bool IsActive { get; set; }
    public bool IsSpy { get; set; }
    public int VoteCount { get; set; }
}

public enum GameState
{
    WaitingForPlayers,
    InProgress,
    RoundFinished,
    Finished
}

public enum GameDataPuckType
{
    DotaHeroes
}
