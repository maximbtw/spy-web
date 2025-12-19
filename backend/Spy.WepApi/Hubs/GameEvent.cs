namespace Spy.WepApi.Hubs;

public enum GameEventError
{
    Error,
    UnauthorizedError,
    GameNotFoundError,
    Warning
}


public enum GameEvent
{
    GameChangedNotify,
    ForceDisconnect
}
