namespace Spy.WepApi.Models.Api;

public record CreateRoomRequest(int RoundDurationInSeconds, int SpiesCount, GameDataPuckType DataPuck)
{
    public static CreateRoomRequest Default => new(10 * 60, 1, GameDataPuckType.DotaHeroes);
}