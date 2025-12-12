namespace Spy.WepApi.Models;

public class GameResultDetails
{
    public List<GameResultDetailsItem> Items { get; set; } = new();
}

public class GameResultDetailsItem
{
    public string UserId { get; set; } = string.Empty;
    
    public int Difference { get; set; }
}