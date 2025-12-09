namespace Spy.WepApi.Models;

public class GameVote
{
    public string RoomId { get; set; } = string.Empty;
    
    public string AccusedUserId { get; set; } = string.Empty;

    public List<string> AgreeingUserIds { get; set; } = new();
    
    public List<string> DisagreeingUserIds { get; set; } = new();
}