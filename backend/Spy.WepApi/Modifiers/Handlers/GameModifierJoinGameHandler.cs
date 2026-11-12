using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Resources;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierJoinGameHandler : GameModifierHandlerBase
{
    public GameModifierJoinGameHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameService gameService, 
        IGameLockProvider gameLockProvider,
        ILogger<GameModifierJoinGameHandler> logger) : base(hub, sessionService, gameService, gameLockProvider, logger)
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
                await SendValidationErrorToCaller(Res.Error_GameNotFound);
                return; 
            }
            
            gameId = getResult.Value!.Id;
        }
        
        await using (await this.GameLockProvider.AcquireLock(gameId!))
        {
            Result<Game> getResult = await GetGame(gameId!);
            if (!getResult.IsSuccess)
            {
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
                    await SendValidationErrorToCaller(Res.Error_GameAlreadyStarted);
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

            await SendValidationErrorToCaller(Res.Error_GameNotFound);
        }
    }
}