using System.Collections.Concurrent;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;

namespace Spy.WepApi.Services;

public class GameService : IGameService
{
    private readonly ConcurrentDictionary<string, Game> _gameIdToModelIndex = new();
    private readonly ConcurrentDictionary<string, string> _shortCodeToGameIdIndex = new();
    private readonly ConcurrentDictionary<string, HashSet<string>> _userIdToGameIdsIndex = new();
    private readonly ILogger<GameService> _logger;

    public GameService(ILogger<GameService> logger)
    {
        _logger = logger;
    }

    public Result<Game> Add(Game game)
    {
        if (!_gameIdToModelIndex.TryAdd(game.Id, game))
        {
            _logger.LogWarning("Failed to add game {GameId}: Game already exists", game.Id);
            return Result<Game>.Fail("Game already exists");
        }
        
        UpdateUserIndex(null, game);

        _shortCodeToGameIdIndex[game.ShortCode] = game.Id;
        
        _logger.LogInformation("Game {GameId} added with short code {ShortCode}", game.Id, game.ShortCode);
        
        return Result<Game>.Ok(game);
    }

    public Result<Game> GetByShortCode(string code)
    {
        if (!_shortCodeToGameIdIndex.TryGetValue(code, out string? gameId))
        {
            return Result<Game>.Fail("Game not found");
        }

        return Get(gameId);
    }

    public Result<Game> Get(string gameId)
    {
        return _gameIdToModelIndex.TryGetValue(gameId, out Game? game)
            ? Result<Game>.Ok(CloneHelper.CloneDeep(game))
            : Result<Game>.Fail($"Game {gameId} not found");
    }

    public IEnumerable<Game> GetAll()
    {
        return _gameIdToModelIndex.Values;
    }

    public Result<Game> Update(Game game)
    {
        if (!_gameIdToModelIndex.TryGetValue(game.Id, out Game? oldModel))
        {
            return Result<Game>.Fail("Game not found");
        }

        UpdateUserIndex(oldModel, game);
        
        game.UpdatedAt = DateTime.UtcNow;
        _gameIdToModelIndex[game.Id] = game;
        
        return Result<Game>.Ok(CloneHelper.CloneDeep(game));
    }

    public HashSet<string> GetUserGameIds(string userId)
    {
        _userIdToGameIdsIndex.TryGetValue(userId, out HashSet<string>? gameIds);

        return gameIds ?? [];
    }

    public Result<Game> Delete(string gameId)
    {
        if (_gameIdToModelIndex.TryGetValue(gameId, out Game? game))
        {
            _gameIdToModelIndex.TryRemove(gameId, out _);
            _shortCodeToGameIdIndex.TryRemove(game.ShortCode, out _);
            
            return Result<Game>.Ok(game);
        }
        
        _logger.LogWarning("Failed to delete game {GameId}: Game not found", gameId);
        return Result<Game>.Fail("Game not found");
    }

    private void UpdateUserIndex(Game? oldModel, Game newModel)
    {
        HashSet<string> oldPlayerIds = oldModel?.Players.Select(p => p.UserId).ToHashSet() ?? [];
        HashSet<string> newPlayerIds = newModel.Players.Select(p => p.UserId).ToHashSet();
        
        foreach (string userId in oldPlayerIds.Except(newPlayerIds))
        {
            if (_userIdToGameIdsIndex.TryGetValue(userId, out HashSet<string>? gameIds))
            {
                gameIds.Remove(newModel.Id);
                if (gameIds.Count == 0)
                {
                    _userIdToGameIdsIndex.Remove(userId, out _);
                }
            }
        }

        foreach (string userId in newPlayerIds.Except(oldPlayerIds))
        {
            if (_userIdToGameIdsIndex.TryGetValue(userId, out HashSet<string>? gameIds))
            {
                gameIds.Add(newModel.Id);
            }
            else
            {
                gameIds = [newModel.Id];
                _userIdToGameIdsIndex[userId] = gameIds;
            }
        }
    }
}
