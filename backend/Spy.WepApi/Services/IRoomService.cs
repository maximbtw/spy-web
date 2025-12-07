using Spy.WepApi.Models;

namespace Spy.WepApi.Services;

public interface IRoomService
{
    GameRoom CreateRoom(User hostUser);

    bool TryGetRoom(Guid roomId, out GameRoom? room);

    bool TryGetRoom(string code, out GameRoom? room);

    bool TryJoinRoom(Guid roomId, User user);

    bool TryLeaveRoom(Guid roomId, string userId);

    bool TryStartGame(Guid roomId, string hostId, string spyTargetId);
}