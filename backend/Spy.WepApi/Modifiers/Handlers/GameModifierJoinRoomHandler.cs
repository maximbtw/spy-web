using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierJoinRoomHandler : GameModifierHandlerBase
{
    public GameModifierJoinRoomHandler(
        GameModifier gameModifier,
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameRoomService gameRoomService, 
        IGameLockProvider gameLockProvider) : base(gameModifier, hub, sessionService, gameRoomService, gameLockProvider)
    {
    }

    internal async Task JoinRoom(string? shortCode = null, string? roomId = null)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }

        Result<GameRoom> getRoomResult = !string.IsNullOrEmpty(shortCode)
            ? this.GameRoomService.GetByShortCode(shortCode)
            : this.GameRoomService.Get(roomId!);
        
        if (!getRoomResult.IsSuccess)
        {
            await SendExpectedErrorToCaller(getRoomResult.Error!);
            return; 
        }

        GameRoom gameRoom = getRoomResult.Value!;
        
        using (GameLockProvider.AcquireLock(gameRoom.Id))
        {
            Player? existPlayer = gameRoom.Players.FirstOrDefault(p => p.UserId == user.DiscordId);
            if (existPlayer != null)
            {
                existPlayer.IsConnected = true;
            }
            else
            {
                if (gameRoom.State != GameState.WaitingForPlayers)
                {
                    await SendExpectedErrorToCaller("Game started!");
                    return;
                }
                
                var player = new Player
                {
                    IsConnected = true,
                    UserId = user.DiscordId,
                    Username = user.Username,
                    AvatarUrl = user.AvatarUrl,
                    IsHost = false
                };

                gameRoom.Players.Add(player);   
            }

            Result<GameRoom> gameUpdate = this.GameRoomService.Update(gameRoom);
            if (gameUpdate.IsSuccess)
            {
                await AddUserToGroup(gameRoom);
                await NotifyGameUpdated(gameRoom);
                
                return;
            }

            await SendUnexpectedErrorToCaller(gameUpdate.Error!);
        }
    }
}