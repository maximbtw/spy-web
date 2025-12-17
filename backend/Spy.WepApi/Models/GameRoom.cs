namespace Spy.WepApi.Models;

public class GameRoom
{
    public string Id { get; set; } = string.Empty;
    public string ShortCode { get; set; } = string.Empty;
    public GameState State { get; set; }
    public GameRoomSettings Settings { get; set; } = null!;
    public List<Player> Players { get; set; } = new();
    public GameVote? Vote { get; set; }
    public GameChat Chat { get; set; } = null!;
    public int? SpyTargetId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; } 
    public DateTime? RoundStartedAt { get; set; }
    public GameRoundResultDetails? RoundDetails { get; set; }
    public List<GameDataPuckItem> DataPuckItems { get; set; } = new();
}

public class GameRoomSettings
{
    public int RoundDurationInSeconds { get; set; }
    public int SpiesCount { get; set; }
    public int VoteCount { get; set; } = 1;
    public int? TotalDataPuckItems { get; set; } 
    public GameDataPuck DataPuck { get; set; }
}

public class Player
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public bool IsHost { get; set; }
    public bool IsConnected { get; set; }
    public bool IsSpy { get; set; }
    public int VoteCount { get; set; }
    public bool IsEliminated { get; set; }
    public int Points { get; set; }
    public int? SpyTargetId { get; set; }
}

public class GameVote
{
    public string TargetUserId { get; set; } = string.Empty;

    public List<string> AgreeingUserIds { get; set; } = new();
    
    public List<string> DisagreeingUserIds { get; set; } = new();
    
    public DateTime StartedAt { get; set; } 
}

public class GameRoundResultDetails
{
    public string ResultMessage { get; set; } = string.Empty;
    public List<GameResultDetailsItem> Items { get; set; } = new();
}

public class GameResultDetailsItem
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public int InitialPoints { get; set; }
    public int FinalPoints { get; set; }
}

public class GameDataPuckItem
{
    public int ItemId { get; set; }
    public DataDataPuckItemCardState State { get; set; }
}

public class GameChat
{
    public List<GameMessage> GeneralMessages { get; set; } = new();
    public List<GameMessage> SpyMessages { get; set; } = new();
}

public class GameMessage
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public enum DataDataPuckItemCardState
{
    None,
    Eliminated,
    Suspicious
}

public enum GameState
{
    WaitingForPlayers,
    InProgress,
    RoundFinished,
    Finished
}

public enum GameDataPuck
{
    DotaHeroes
}
