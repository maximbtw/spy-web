using Spy.WepApi.Models;
using Spy.WepApi.Utils;

namespace Spy.WepApi.Interfaces;

public interface IGameService
{
    GameRoom CreateRoom(User hostUser, GameRoomSettings settings);
    
    Result<GameRoom> GetRoom(string? code = null, string? roomId = null);

    Result<GameRoom> AddPlayerToRoom(GameRoom room, User user);
    
    Result<GameRoom> RemovePlayerFromRoom(string roomId, User user);
    
    List<string>  DisconnectPlayer(User user);

    Result<GameRoom> StartGame(string roomId, User user);

    Result<GameVote> CreateVote(string roomId, string accusedUserId, User user);
    
    Result<GameVote> Vote(string roomId, bool vote, User user);
}