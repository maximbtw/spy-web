using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierJoinGameHandler : GameModifierHandlerBase
{
    public GameModifierJoinGameHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameService gameService, 
        IGameLockProvider gameLockProvider) : base(hub, sessionService, gameService, gameLockProvider)
    {
    }

    internal async Task JoinGame(string? shortCode = null, string? gameId = null)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(shortCode))
        {
            Result<Game> getResult = this.GameService.GetByShortCode(shortCode);
            if (!getResult.IsSuccess)
            {
                await SendExpectedErrorToCaller(getResult.Error!);
                return; 
            }
            
            gameId = getResult.Value!.Id;
        }
        
        await using (await this.GameLockProvider.AcquireLock(gameId!))
        {
            Result<Game> getResult = this.GameService.Get(gameId!);
            if (!getResult.IsSuccess)
            {
                await SendExpectedErrorToCaller(getResult.Error!);
                return; 
            }

            Game game = getResult.Value!;
            
            GamePlayer? existPlayer = game.Players.FirstOrDefault(p => p.UserId == user.UserId);
            if (existPlayer != null)
            {
                existPlayer.IsConnected = true;
            }
            else
            {
                if (game.State != GameState.WaitingForPlayers)
                {
                    await SendExpectedErrorToCaller("Game started!");
                    return;
                }
                
                var player = new GamePlayer
                {
                    IsConnected = true,
                    UserId = user.UserId,
                    Username = user.Username,
                    AvatarUrl = user.AvatarUrl,
                    IsHost = false
                };

                game.Players.Add(player);   
            }

            Result<Game> gameUpdate = this.GameService.Update(game);
            if (gameUpdate.IsSuccess)
            {
                await AddUserToGroup(game);
                await NotifyGameUpdated(game);
                
                return;
            }

            await SendUnexpectedErrorToCaller(gameUpdate.Error!);
        }
    }
}