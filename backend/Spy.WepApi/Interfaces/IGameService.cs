using Spy.WepApi.Models;
using Spy.WepApi.Utils;

namespace Spy.WepApi.Interfaces;

public interface IGameService
{
    Result<Game> Add(Game game);
    
    Result<Game> GetByShortCode(string shortCode);
    
    Result<Game> Get(string gameId);
    
    IEnumerable<Game> GetAll();
    
    Result<Game> Update(Game game);
    
    HashSet<string> GetUserGameIds(string userId);
    
    Result<Game> Delete(string gameId);
}