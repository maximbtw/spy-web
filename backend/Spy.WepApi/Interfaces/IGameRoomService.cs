using Spy.WepApi.Models;
using Spy.WepApi.Utils;

namespace Spy.WepApi.Interfaces;

public interface IGameRoomService
{
    Result<GameRoom> Add(GameRoom gameRoom);
    
    Result<GameRoom> GetByShortCode(string shortCode);
    
    Result<GameRoom> Get(string gameId);
    
    IEnumerable<GameRoom> GetAll();
    
    Result<GameRoom> Update(GameRoom gameRoom);
    
    HashSet<string> GetUserGameIds(string userId);
    
    Result<GameRoom> Delete(string gameId);
}