namespace Spy.WepApi.Models.Api;

public class CreateRoomRequest
{
    public int RoundDurationInSeconds { get; set; } = 60 * 10;
    public int SpiesCount { get; set; } = 1;
    public int VoteCount { get; set; } = 1;
    public int? TotalDataPuckItems { get; set; }
    public GameDataPuck DataPuck { get; set; } = GameDataPuck.DotaHeroes;
}