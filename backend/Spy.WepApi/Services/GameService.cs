using System.Collections.Concurrent;
using System.Collections.Immutable;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;

namespace Spy.WepApi.Services;

public class GameService(ILogger<GameService> logger) : IGameService
{
    private readonly Lock _indexSyncRoot = new();
    private readonly ConcurrentDictionary<string, Game> _gameIdToModelIndex = new();
    private readonly ConcurrentDictionary<string, string> _shortCodeToGameIdIndex = new();
    private readonly ConcurrentDictionary<string, ImmutableHashSet<string>> _userIdToGameIdsIndex = new();

    public Result<Game> Add(Game game)
    {
        Game storedGame = CloneHelper.CloneDeep(game);
        ImmutableHashSet<string> playerIds = GetPlayerIds(storedGame);

        lock (_indexSyncRoot)
        {
            bool alreadyExists = _gameIdToModelIndex.ContainsKey(storedGame.Id) ||
                                 _shortCodeToGameIdIndex.ContainsKey(storedGame.ShortCode);
            if (alreadyExists)
            {
                return Result<Game>.Fail("Game ID or short code already exists");
            }

            storedGame.UpdatedAt = DateTime.UtcNow;
            _shortCodeToGameIdIndex[storedGame.ShortCode] = storedGame.Id;

            UpdateUserIndex(storedGame.Id, ImmutableHashSet<string>.Empty, playerIds);

            _gameIdToModelIndex[storedGame.Id] = storedGame;
        }

        logger.LogInformation("Game {GameId} added with short code {ShortCode}", storedGame.Id, storedGame.ShortCode);

        return Result<Game>.Ok(CloneHelper.CloneDeep(storedGame));
    }

    public Result<Game> GetByShortCode(string code)
    {
        Game game;
        lock (_indexSyncRoot)
        {
            if (!_shortCodeToGameIdIndex.TryGetValue(code, out string? gameId))
            {
                return Result<Game>.Fail("Game not found");
            }

            if (!_gameIdToModelIndex.TryGetValue(gameId, out Game? storedGame))
            {
                return Result<Game>.Fail("Game not found");
            }

            game = storedGame;
        }

        return Result<Game>.Ok(CloneHelper.CloneDeep(game));
    }

    public Result<Game> Get(string gameId) =>
        _gameIdToModelIndex.TryGetValue(gameId, out Game? game)
            ? Result<Game>.Ok(CloneHelper.CloneDeep(game))
            : Result<Game>.Fail($"Game {gameId} not found");

    public IEnumerable<Game> GetAll() =>
        _gameIdToModelIndex.ToArray().Select(pair => CloneHelper.CloneDeep(pair.Value)).ToArray();

    public Result<Game> Update(Game game)
    {
        Game storedGame = CloneHelper.CloneDeep(game);
        ImmutableHashSet<string> playerIds = GetPlayerIds(storedGame);

        lock (_indexSyncRoot)
        {
            if (!_gameIdToModelIndex.TryGetValue(storedGame.Id, out Game? oldModel))
            {
                return Result<Game>.Fail("Game not found");
            }

            bool codeTaken =
                _shortCodeToGameIdIndex.TryGetValue(storedGame.ShortCode, out string? ownerId) &&
                ownerId != storedGame.Id;
            
            if (codeTaken)
            {
                return Result<Game>.Fail("Short code already exists");
            }

            storedGame.UpdatedAt = DateTime.UtcNow;
            
            ImmutableHashSet<string> oldPlayerIds = GetPlayerIds(oldModel);
            UpdateUserIndex(storedGame.Id, oldPlayerIds, playerIds);
            
            _shortCodeToGameIdIndex.TryRemove(oldModel.ShortCode, out _);
            _shortCodeToGameIdIndex[storedGame.ShortCode] = storedGame.Id;
            _gameIdToModelIndex[storedGame.Id] = storedGame;
        }

        return Result<Game>.Ok(CloneHelper.CloneDeep(storedGame));
    }

    public HashSet<string> GetUserGameIds(string userId)
    {
        ImmutableHashSet<string> snapshot;
        lock (_indexSyncRoot)
        {
            snapshot = _userIdToGameIdsIndex.TryGetValue(userId, out ImmutableHashSet<string>? gameIds)
                ? gameIds
                : ImmutableHashSet<string>.Empty;
        }

        return snapshot.ToHashSet();
    }

    public Result<Game> Delete(string gameId)
    {
        Game? game;
        lock (_indexSyncRoot)
        {
            if (!_gameIdToModelIndex.TryGetValue(gameId, out game))
            {
                return Result<Game>.Fail("Game not found");
            }

            ImmutableHashSet<string> playerIds = GetPlayerIds(game);
            _shortCodeToGameIdIndex.TryRemove(game.ShortCode, out _);
            
            UpdateUserIndex(gameId, playerIds, ImmutableHashSet<string>.Empty);
            
            _gameIdToModelIndex.TryRemove(gameId, out _);
        }

        return Result<Game>.Ok(CloneHelper.CloneDeep(game));
    }

    private void UpdateUserIndex(
        string gameId,
        ImmutableHashSet<string> oldPlayerIds,
        ImmutableHashSet<string> newPlayerIds)
    {
        foreach (string userId in oldPlayerIds.Except(newPlayerIds))
        {
            if (!_userIdToGameIdsIndex.TryGetValue(userId, out ImmutableHashSet<string>? gameIds))
            {
                continue;
            }
            
            ImmutableHashSet<string> remainingIds = gameIds.Remove(gameId);
            if (remainingIds.IsEmpty)
            {
                _userIdToGameIdsIndex.TryRemove(userId, out _);
            }
            else
            {
                _userIdToGameIdsIndex[userId] = remainingIds;
            }
        }

        foreach (string userId in newPlayerIds.Except(oldPlayerIds))
        {
            ImmutableHashSet<string> gameIds =
                _userIdToGameIdsIndex.TryGetValue(userId, out ImmutableHashSet<string>? existingIds)
                    ? existingIds
                    : ImmutableHashSet<string>.Empty;
            
            _userIdToGameIdsIndex[userId] = gameIds.Add(gameId);
        }
    }

    private static ImmutableHashSet<string> GetPlayerIds(Game game) =>
        game.Players.Select(player => player.UserId).ToImmutableHashSet();
}
