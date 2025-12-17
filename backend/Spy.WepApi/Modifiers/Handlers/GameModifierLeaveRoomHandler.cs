using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierLeaveRoomHandler : GameModifierHandlerBase
{
    internal GameModifierLeaveRoomHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(hub, sessionService, gameRoomService, gameLockProvider)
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

            GameRoom game = getRoomResult.Value!;
            
            this.InternalModifier.RemovePlayer(game, user.DiscordId);
            
            await UpdateAndNotifyGameUpdated(game);
            await RemoveUserToGroup(game);
        }
    }
}