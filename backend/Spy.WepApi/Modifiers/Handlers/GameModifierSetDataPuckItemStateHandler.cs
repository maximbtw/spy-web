using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierSetDataPuckItemStateHandler : GameModifierHandlerBase
{
    internal GameModifierSetDataPuckItemStateHandler(
        GameModifier gameModifier,
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(gameModifier, hub, sessionService, gameRoomService, gameLockProvider)
    {
    }

    internal async Task SetDataPuckItemState(string gameId, int targetId, DataDataPuckItemCardState state)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }
        
        using (this.GameLockProvider.AcquireLock(gameId))
        {
            Result<GameRoom> getRoomResult = this.GameRoomService.Get(gameId: gameId);
            if (!getRoomResult.IsSuccess)
            {
                await SendUnexpectedErrorToCaller("Room not found!");
                return;
            }

            GameRoom gameRoom = getRoomResult.Value!;

            if (!await Validate(gameRoom, user.DiscordId, targetId))
            {
                return;
            }
            
            GameDataPuckItem item = gameRoom.DataPuckItems.First(x=>x.ItemId == targetId);

            item.State = state;

            await UpdateAndNotifyGameUpdated(gameRoom);
        }
    }

    private async Task<bool> Validate(GameRoom gameRoom, string userId, int targetId)
    {
        Player? player = gameRoom.Players.FirstOrDefault(p => p.UserId == userId);
        if (player == null)
        {
            await SendUnexpectedErrorToCaller("Player are not host");
            return false;
        }
        
        // if (!player.IsSpy)
        // {
        //     await SendUnexpectedErrorToCaller("Player is not spy");
        //     return false;
        // }

        if (gameRoom.DataPuckItems.All(x => x.ItemId != targetId))
        {
            await SendUnexpectedErrorToCaller("Data puck items are not exist");
            return false;
        }

        return true;
    }
}