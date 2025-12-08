namespace Spy.WepApi.Hubs;

public enum GameRoomEventError
{
    InternalError,
    UnauthorizedError,
}


public enum GameRoomEvent
{
    PlayerJoined,
    PlayerLeft,
    UpdateState
}
