namespace Spy.WepApi.Hubs;

public enum GameEventError
{
    UnexpectedError,
    ExpectedError,
    UnauthorizedError,
}


public enum GameEvent
{
    GameChangedNotify,
    ForceDisconnect
}
