using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Resources;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierStartRoundHandler : GameModifierHandlerBase
{
    private readonly IDataPuckService _dataPuckService;
    
    public GameModifierStartRoundHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameService gameService, 
        IGameLockProvider gameLockProvider,
        IDataPuckService dataPuckService,
        ILogger<GameModifierStartRoundHandler> logger) : base(hub, sessionService, gameService, gameLockProvider, logger)
    {
        _dataPuckService = dataPuckService;
    }
    
    internal async Task StartRound(string gameId)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }

        TimeSpan delay;
        DateTime roundStartedAt;
        await using (await this.GameLockProvider.AcquireLock(gameId))
        {
            Result<Game> getResult = await GetGame(gameId);
            if (!getResult.IsSuccess)
            {
                return;
            } 

            Game game = getResult.Value!;

            if (!await Validate(game, user.UserId))
            {
                return;
            }
            
            ResetGame(game);

            int[] dataPuckItemIds = GetDataPuckItemIds(game.Settings);
            
            GamePlayer[] players = game.Players.ToArray();
            Random.Shared.Shuffle(players);
            
            for (int i = 0; i < players.Length; i++)
            {
                GamePlayer player = players[i];
                player.IsSpy = i < game.Settings.SpiesCount;
            }
            game.SpyTargetId = dataPuckItemIds[Random.Shared.Next(dataPuckItemIds.Length)];
            game.State = GameState.InProgress;
            game.RoundStartedAt = DateTime.UtcNow;
            game.DataPuckItems = dataPuckItemIds.Select(x => new GameDataPuckItem
            {
                ItemId = x,
                State = DataDataPuckItemCardState.None
            }).ToList();

            await UpdateAndNotifyGameUpdated(game);
            
            delay = TimeSpan.FromSeconds(game.Settings.RoundDurationInSeconds);
            roundStartedAt = (DateTime)game.RoundStartedAt!;
        }

        _ = Task.Run(() => FinishRound(gameId, delay, roundStartedAt));
    }

    private int[] GetDataPuckItemIds(GameSettings settings)
    {
        if (settings.DataPuck == GameDataPuck.DotaHeroes)
        {
            int[] ids = _dataPuckService
                .GetData<Dota2Hero>(GameDataPuck.DotaHeroes)
                .Select(x => x.Id)
                .ToArray();
            
            if (settings.TotalDataPuckItems == null)
            {
                return ids;
            }
            
            Random.Shared.Shuffle(ids);

            return ids.Take((int)settings.TotalDataPuckItems!).ToArray();
        }

        throw new NotSupportedException($"{settings.DataPuck} is not supported.");
    }

    private static void ResetGame(Game game)
    {
        foreach (GamePlayer player in game.Players)
        {
            player.IsSpy = false;
            player.IsEliminated = false;
            player.SpyTargetId = null;
            player.VoteCount = 0;
        }

        game.Vote = null;
        game.RoundDetails = null;
        game.DataPuckItems = [];
        game.Chat = new GameChat();
    }
    
    private async Task<bool> Validate(Game game, string userId)
    {
        GamePlayer? host = game.Players.FirstOrDefault(p => p.UserId == userId && p.IsHost);
        if (host == null)
        {
            await LogInvalidGameStateAndNotify(game," Player is not the host");
            return false;
        }
 
        if (game.State is GameState.InProgress)
        {
            await LogInvalidGameStateAndNotify(game,"Game already started!");
            return false;
        }

        int minRequiredPlayers = game.Settings.SpiesCount * 2 + 1;
        if (game.Players.Count < minRequiredPlayers)
        {
            await SendValidationErrorToCaller(string.Format(Res.Error_NotEnoughPlayers, minRequiredPlayers));
            return false;
        }

        return true;
    }
    
    private async Task FinishRound(string gameId, TimeSpan delay, DateTime roundStartedAt)
    {
        await Task.Delay(delay);
        
        await using (await this.GameLockProvider.AcquireLock(gameId))
        {
            Result<Game> getResult = this.GameService.Get(gameId: gameId);
            if (!getResult.IsSuccess)
            {
                return;
            }

            Game game = getResult.Value!;
            if (roundStartedAt == game.RoundStartedAt)
            {
                this.InternalModifier.FinishRound(game, GameRoundOutcome.SpiesWonTimeExpired);

                await UpdateAndNotifyGameUpdated(game);
            }
        }
    }
}