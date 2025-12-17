using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierAddMessageHandler : GameModifierHandlerBase
{
    internal GameModifierAddMessageHandler(
        GameModifierHub hub,
        ISessionService sessionService, 
        IGameService gameService, 
        IGameLockProvider gameLockProvider) : base(hub, sessionService, gameService, gameLockProvider)
    {
    }

    internal async Task AddMessage(string gameId, string content, bool isSpyMessage)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }
        
        await using (await this.GameLockProvider.AcquireLock(gameId))
        {
            Result<Game> getGameResult = this.GameService.Get(gameId);
            if (!getGameResult.IsSuccess)
            {
                await SendExpectedErrorToCaller(getGameResult.Error!);
                return; 
            }

            Game game = getGameResult.Value!;

            var gameMessage = new GameMessage
            {
                UserId = user.UserId,
                Username = user.Username,
                AvatarUrl = user.AvatarUrl,
                Content = content
            };

            if (isSpyMessage)
            {
                game.Chat.SpyMessages.Add(gameMessage);
            }
            else
            {
                game.Chat.GeneralMessages.Add(gameMessage);
            }
            
            await UpdateAndNotifyGameUpdated(game);
        }
    }
}