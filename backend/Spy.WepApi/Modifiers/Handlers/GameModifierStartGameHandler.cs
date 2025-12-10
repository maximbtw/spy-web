using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierStartGameHandler : GameModifierHandlerBase
{
    private readonly IDataPuckService _dataPuckService;
    
    public GameModifierStartGameHandler(
        GameModifier gameModifier,
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider,
        IDataPuckService dataPuckService) : base(gameModifier, hub, sessionService, gameRoomService, gameLockProvider)
    {
        _dataPuckService = dataPuckService;
    }
    
    internal async Task StartGame(string roomId)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }
        
        using (this.GameLockProvider.AcquireLock(roomId))
        {
            Result<GameRoom> getRoomResult = this.GameRoomService.Get(gameId: roomId);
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

            int[] dataPuckItemIds = GetDataPuckItemIds(gameRoom.Settings);
            int spyTargetId = dataPuckItemIds[Random.Shared.Next(dataPuckItemIds.Length)];
            
            Player[] players = gameRoom.Players.ToArray();
            Random.Shared.Shuffle(players);
            
            for (int i = 0; i < players.Length; i++)
            {
                Player player = players[i];
                if (i < gameRoom.Settings.SpiesCount)
                {
                    player.IsSpy = true;
                    player.SpyTargetId = spyTargetId; 
                }
                else
                {
                    player.IsSpy = false;
                    player.SpyTargetId = null;
                }
            }

            gameRoom.State = GameState.InProgress;
            gameRoom.RoundStartedAt = DateTime.UtcNow;
            gameRoom.DataPuckItemIds = dataPuckItemIds.ToList();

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
            
        if (gameRoom.Players.Count - gameRoom.Settings.SpiesCount < 2)
        {
            await SendExpectedErrorToCaller($"Required minimum {gameRoom.Settings.SpiesCount + 2} players");
            return false;
        }

        return true;
    }
}