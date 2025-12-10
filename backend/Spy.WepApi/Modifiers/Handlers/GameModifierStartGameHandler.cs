using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierStartGameHandler : GameModifierHandlerBase
{
    public GameModifierStartGameHandler(
        GameModifier gameModifier,
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(gameModifier, hub, sessionService, gameRoomService, gameLockProvider)
    {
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
            Result<GameRoom> getRoomResult = this.GameRoomService.Get(roomId: roomId);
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

            int spyCounter = 0;
            IEnumerable<Player> spies = gameRoom.Players.OrderBy(_ => Guid.NewGuid());
            foreach (Player player in spies)
            {
                if (spyCounter == gameRoom.Settings.SpiesCount)
                {
                    player.SpyTargetId = 1.ToString();
                    player.IsSpy = true;

                    spyCounter++;
                }
                else
                {
                    player.IsSpy = false;
                }
            }

            gameRoom.State = GameState.InProgress;
            gameRoom.RoundStartedAt = DateTime.UtcNow;

            await UpdateAndNotifyGameUpdated(gameRoom);
        }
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