namespace Spy.WepApi.Hubs;

public enum GameRoomEventError
{
    InternalError,
    UnauthorizedError,
}


public enum GameRoomEvent
{
    GameChangedNotify,
    VoteChangedNotify,
    VoteFinished,
}
