using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierStartRoundHandler : GameModifierHandlerBase
{
    private readonly IDataPuckService _dataPuckService;
    
    public GameModifierStartRoundHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider,
        IDataPuckService dataPuckService) : base(hub, sessionService, gameRoomService, gameLockProvider)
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
            Result<GameRoom> getRoomResult = this.GameRoomService.Get(gameId: gameId);
            if (!getRoomResult.IsSuccess)
            {
                await SendUnexpectedErrorToCaller("Room not found!");
                return;
            }

            GameRoom game = getRoomResult.Value!;

            if (!await Validate(game, user.DiscordId))
            {
                return;
            }
            
            ResetGame(game);

            int[] dataPuckItemIds = GetDataPuckItemIds(game.Settings);
            
            Player[] players = game.Players.ToArray();
            Random.Shared.Shuffle(players);
            
            for (int i = 0; i < players.Length; i++)
            {
                Player player = players[i];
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

    private int[] GetDataPuckItemIds(GameRoomSettings settings)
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

    private static void ResetGame(GameRoom gameRoom)
    {
        foreach (Player player in gameRoom.Players)
        {
            player.IsSpy = false;
            player.IsEliminated = false;
            player.SpyTargetId = null;
            player.VoteCount = 0;
        }

        gameRoom.Vote = null;
        gameRoom.RoundDetails = null;
        gameRoom.DataPuckItems = [];
        gameRoom.Chat = new GameChat();
    }
    
    private async Task<bool> Validate(GameRoom gameRoom, string userId)
    {
        Player? host = gameRoom.Players.FirstOrDefault(p => p.UserId == userId && p.IsHost);
        if (host == null)
        {
            await SendUnexpectedErrorToCaller("Player are not host");
            return false;
        }
 
        if (gameRoom.State is GameState.InProgress)
        {
            await SendUnexpectedErrorToCaller("Game started!");
            return false;
        }

        if (gameRoom.State is GameState.Finished)
        {
            await SendUnexpectedErrorToCaller("Game finished!");
            return false;
        }

        int minRequiredPlayers = gameRoom.Settings.SpiesCount * 2 + 1;
        if (gameRoom.Players.Count < minRequiredPlayers)
        {
            await SendExpectedErrorToCaller($"Required minimum {minRequiredPlayers} players");
            return false;
        }

        return true;
    }
    
    private async Task FinishRound(string gameId, TimeSpan delay, DateTime roundStartedAt)
    {
        await Task.Delay(delay);
        
        await using (await this.GameLockProvider.AcquireLock(gameId))
        {
            Result<GameRoom> getRoomResult = this.GameRoomService.Get(gameId: gameId);
            if (!getRoomResult.IsSuccess)
            {
                return;
            }

            GameRoom game = getRoomResult.Value!;
            if (roundStartedAt == game.RoundStartedAt)
            {
                this.InternalModifier.FinishRound(game, GameRoundOutcome.SpiesWonTimeExpired);

                await UpdateAndNotifyGameUpdated(game);
            }
        }
    }
}