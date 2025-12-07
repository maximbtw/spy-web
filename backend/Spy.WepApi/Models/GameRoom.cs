namespace Spy.WepApi.Models;

public class GameRoom
{
    public Guid Id { get; set; }
    public string ShortCode { get; set; } = string.Empty;
    public List<Player> Players { get; set; } = new();
    public GameState State { get; set; }

    public GameDataPuckType GameDataPuckType { get; set; }
    
    public List<string> SpyPlayerIds { get; set; } = new();
    
    public int SpyCount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class Player
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public string? SpyTargetId { get; set; }
    public bool IsHost { get; set; }
}

public enum GameState
{
    Waiting,
    InProgress,
    Finished
}

public enum GameDataPuckType
{
    DotaHeroes
}
