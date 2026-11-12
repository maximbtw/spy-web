using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Configuration;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers.Handlers;

internal class GameModifierAddMessageHandler(
    GameModifierHub hub,
    ISessionService sessionService,
    IGameService gameService,
    IGameLockProvider gameLockProvider,
    ILogger<GameModifierAddMessageHandler> logger) : GameModifierHandlerBase(
    hub,
    sessionService,
    gameService,
    gameLockProvider,
    logger)
{
    internal async Task AddMessage(string? gameId, string? content, bool isSpyMessage)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }
        
        if (string.IsNullOrWhiteSpace(gameId))
        {
            await SendValidationErrorToCaller("Game ID is required.");
            return;
        }

        bool invalidContent = string.IsNullOrWhiteSpace(content) || content.Length > ChatLimits.MaxMessageLength;
        if (invalidContent || content == null)
        {
            await SendValidationErrorToCaller($"Message must contain 1 to {ChatLimits.MaxMessageLength} characters.");
            return;
        }

        await using (await GameLockProvider.AcquireLock(gameId))
        {
            Result<Game> getResult = await GetGame(gameId);
            if (!getResult.IsSuccess)
            {
                return;
            }

            Game game = getResult.Value!;

            GamePlayer? player = game.Players.FirstOrDefault(p => p.UserId == user.UserId);
            if (player is not { IsConnected: true })
            {
                await SendValidationErrorToCaller("Only connected game participants can send messages.");
                return;
            }

            bool roleAssigned = game.State is GameState.InProgress or GameState.RoundFinished or GameState.Finished;
            bool forbiddenSpyMessage = isSpyMessage && (!roleAssigned || !player.IsSpy);
            if (forbiddenSpyMessage)
            {
                await SendValidationErrorToCaller("Only spies can send messages to the secret chat.");
                return;
            }

            var gameMessage = new GameMessage
            {
                UserId = user.UserId,
                Username = user.Username,
                AvatarUrl = user.AvatarUrl,
                Content = content.Trim()
            };

            List<GameMessage> messages = isSpyMessage ? game.Chat.SpyMessages : game.Chat.GeneralMessages;
            messages.Add(gameMessage);
            int excessMessages = messages.Count - ChatLimits.MaxHistoryMessages;
            if (excessMessages > 0)
            {
                messages.RemoveRange(0, excessMessages);
            }
            
            await UpdateAndNotifyGameUpdated(game);
        }
    }
}
