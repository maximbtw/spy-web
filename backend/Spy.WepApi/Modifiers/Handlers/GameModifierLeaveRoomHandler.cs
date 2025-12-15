using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierLeaveRoomHandler : GameModifierHandlerBase
{
    internal GameModifierLeaveRoomHandler(
        GameModifier gameModifier,
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(gameModifier, hub, sessionService, gameRoomService, gameLockProvider)
    {
    }
    
    internal async Task LeaveRoom(string gameId)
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
                await SendUnexpectedErrorToCaller(getRoomResult.Error!);
                return;
            }

            GameRoom gameRoom = getRoomResult.Value!;

            Player? playerToRemove = gameRoom.Players.FirstOrDefault(x => x.UserId == user.DiscordId);
            if (playerToRemove == null)
            {
                 await NotifyGameUpdated(gameRoom);
                 return;
            }

            if (playerToRemove.IsHost)
            {
                Player? newHostPlayer = gameRoom.Players.FirstOrDefault(x => x.UserId != user.DiscordId && x.IsConnected);
                if (newHostPlayer == null)
                {
                    // TODO: Delete room

                    return;
                }

                newHostPlayer.IsHost = true;
            }

            gameRoom.Players.Remove(playerToRemove);
            
            await UpdateAndNotifyGameUpdated(gameRoom);
            await RemoveUserToGroup(gameRoom);
        }
    }
}