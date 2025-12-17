using Spy.WepApi.Models;
using Spy.WepApi.Utils;

namespace Spy.WepApi.Modifiers.Handlers.InternalHandlers;

internal class GameModifierInternal
{
    private readonly GameModifierInternalFinishRoundHandler _finishRoundHandler;
    private readonly GameModifierInternalRemovePlayerHandler _removePlayerHandler;

    internal GameModifierInternal()
    {
        _finishRoundHandler = new GameModifierInternalFinishRoundHandler();
        _removePlayerHandler = new GameModifierInternalRemovePlayerHandler();
    }
    
    internal void FinishRound(GameRoom game, GameRoundOutcome outcome) => _finishRoundHandler.FinishRound(game, outcome);
    
    internal void RemovePlayer(GameRoom game, string userId) => _removePlayerHandler.RemovePlayer(game, userId);
}