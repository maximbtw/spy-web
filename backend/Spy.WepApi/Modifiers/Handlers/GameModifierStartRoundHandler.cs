using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierStartRoundHandler : GameModifierHandlerBase
{
    private readonly IDataPuckService _dataPuckService;
    
    public GameModifierStartRoundHandler(
        GameModifier gameModifier,
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider,
        IDataPuckService dataPuckService) : base(gameModifier, hub, sessionService, gameRoomService, gameLockProvider)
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
        
        await using (await this.GameLockProvider.AcquireLock(gameId))
        {
            Result<GameRoom> getRoomResult = this.GameRoomService.Get(gameId: gameId);
            if (!getRoomResult.IsSuccess)
            {
                await SendUnexpectedErrorToCaller("Room not found!");
                return;
            }

            GameRoom gameRoom = getRoomResult.Value!;

            if (!await Validate(gameRoom, user.DiscordId))
            {
                return;
            }

            ResetGame(gameRoom);

            int[] dataPuckItemIds = GetDataPuckItemIds(gameRoom.Settings);
            
            Player[] players = gameRoom.Players.ToArray();
            Random.Shared.Shuffle(players);
            
            for (int i = 0; i < players.Length; i++)
            {
                Player player = players[i];
                if (i < gameRoom.Settings.SpiesCount)
                {
                    player.IsSpy = true;
                }
                else
                {
                    player.IsSpy = false;
                }
            }
            gameRoom.SpyTargetId = dataPuckItemIds[Random.Shared.Next(dataPuckItemIds.Length)];
            gameRoom.State = GameState.InProgress;
            gameRoom.RoundStartedAt = DateTime.UtcNow;
            gameRoom.DataPuckItems = dataPuckItemIds.Select(x => new GameDataPuckItem
            {
                ItemId = x,
                State = DataDataPuckItemCardState.None
            }).ToList();

            await UpdateAndNotifyGameUpdated(gameRoom);
        }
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
}