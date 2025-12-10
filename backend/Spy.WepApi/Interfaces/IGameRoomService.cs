using Spy.WepApi.Models;
using Spy.WepApi.Utils;

namespace Spy.WepApi.Interfaces;

public interface IGameRoomService
{
    Result<GameRoom> Create(User hostUser, GameRoomSettings settings);
    
    Result<GameRoom> GetByShortCode(string shortCode);
    
    Result<GameRoom> Get(string roomId);
    
    IEnumerable<GameRoom> GetAll();
    
    Result<GameRoom> Update(GameRoom gameRoom);
    
    Result<GameRoom> Delete(string roomId);
}