namespace Spy.WepApi.Models;

public class GameRoom
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ShortCode { get; set; } = string.Empty;
    public List<Player> Players { get; set; } = new();
    public GameState State { get; set; } = GameState.Waiting;
    public string? SpyPlayerId { get; set; }
    public string? Location { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Player
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public string? Role { get; set; }
    public bool IsHost { get; set; }
}

public enum GameState
{
    Waiting,
    InProgress,
    Finished
}
