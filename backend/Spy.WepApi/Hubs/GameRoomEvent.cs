namespace Spy.WepApi.Hubs;

public enum GameRoomEventError
{
    UnexpectedError,
    ExpectedError,
    UnauthorizedError,
}


public enum GameRoomEvent
{
    GameChangedNotify,
    GameRoundFinishedNotify,
}
