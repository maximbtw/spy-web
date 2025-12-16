using Spy.WepApi.Models;
using Spy.WepApi.Utils;

namespace Spy.WepApi.Modifiers.Handlers.InternalHandlers;

internal class GameModifierInternal
{
    private readonly GameModifierInternalFinishRoundHandler _finishRoundHandler;

    internal GameModifierInternal()
    {
        _finishRoundHandler = new GameModifierInternalFinishRoundHandler();
    }
    
    internal void FinishRound(GameRoom game, GameRoundOutcome outcome) => _finishRoundHandler.FinishRound(game, outcome);
}