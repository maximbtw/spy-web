using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierResetDataPuckItemStatesHandler : GameModifierHandlerBase
{
    internal GameModifierResetDataPuckItemStatesHandler(
        GameModifier gameModifier,
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(gameModifier, hub, sessionService, gameRoomService, gameLockProvider)
    {
    }

    internal async Task ResetDataPuckItemStates(string gameId)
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

            foreach (GameDataPuckItem item in gameRoom.DataPuckItems)
            {
                item.State = DataDataPuckItemCardState.None;
            }

            await UpdateAndNotifyGameUpdated(gameRoom);
        }
    }

    private async Task<bool> Validate(GameRoom gameRoom, string userId)
    {
        Player? player = gameRoom.Players.FirstOrDefault(p => p.UserId == userId);
        if (player == null)
        {
            await SendUnexpectedErrorToCaller("Player are not host");
            return false;
        }
        
        if (!player.IsSpy)
        {
            await SendUnexpectedErrorToCaller("Player is not spy");
            return false;
        }
        

        return true;
    }
}