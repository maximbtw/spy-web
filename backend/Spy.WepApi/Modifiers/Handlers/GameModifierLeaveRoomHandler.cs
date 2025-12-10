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
    
    internal async Task LeaveRoom(string roomId)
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

            Player? playerToRemove = gameRoom.Players.FirstOrDefault(x => x.UserId == user.DiscordId);
            if (playerToRemove == null)
            {
                 await NotifyGameUpdated(gameRoom);
                 return;
            }

            if (playerToRemove.IsHost)
            {
                Player? newHostPlayer = gameRoom.Players.FirstOrDefault(x => x.UserId != user.DiscordId && x.IsActive);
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