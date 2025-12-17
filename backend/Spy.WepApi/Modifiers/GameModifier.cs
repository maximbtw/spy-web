using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Modifiers.Handlers;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers;

internal class GameModifier
{
    private readonly GameModifierCreateGameHandler _createGameHandler;
    private readonly GameModifierJoinGameHandler _joinGameHandler;
    private readonly GameModifierLeaveGameHandler _leaveGameHandler;
    private readonly GameModifierStartRoundHandler _startRoundHandler;
    private readonly GameModifierStartVotingHandler _startVotingHandler;
    private readonly GameModifierVoteHandler _voteHandler;
    private readonly GameModifierSelectTargetHandler _selectTargetHandler;
    private readonly GameModifierSetDataPuckItemStateHandler _setDataPuckItemStateHandler;
    private readonly GameModifierResetDataPuckItemStatesHandler _resetDataPuckItemStatesHandler;
    private readonly GameModifierDisconnectHandler _disconnectHandler;
    private readonly GameModifierAddMessageHandler _addMessageHandler;


    internal GameModifier(
        GameModifierHub hub,
        ISessionService sessionService,
        IGameService gameService,
        IGameLockProvider gameLockProvider,
        IDataPuckService dataPuckService)
    {
        _createGameHandler = new GameModifierCreateGameHandler(hub, sessionService, gameService, gameLockProvider);
        _joinGameHandler = new GameModifierJoinGameHandler(hub, sessionService, gameService, gameLockProvider);
        _leaveGameHandler = new GameModifierLeaveGameHandler(hub, sessionService, gameService, gameLockProvider);
        _startRoundHandler = new GameModifierStartRoundHandler(hub, sessionService, gameService, gameLockProvider, dataPuckService);
        _startVotingHandler = new GameModifierStartVotingHandler(hub, sessionService, gameService, gameLockProvider);
        _voteHandler = new GameModifierVoteHandler(hub, sessionService, gameService, gameLockProvider);
        _selectTargetHandler = new GameModifierSelectTargetHandler(hub, sessionService, gameService, gameLockProvider);
        _setDataPuckItemStateHandler = new GameModifierSetDataPuckItemStateHandler(hub, sessionService, gameService, gameLockProvider);
        _resetDataPuckItemStatesHandler = new GameModifierResetDataPuckItemStatesHandler(hub, sessionService, gameService, gameLockProvider);
        _disconnectHandler = new GameModifierDisconnectHandler(hub, sessionService, gameService, gameLockProvider);
        _addMessageHandler = new GameModifierAddMessageHandler(hub, sessionService, gameService, gameLockProvider);
    }

    internal Task<Result<Game>> CreateGame(
        int roundDurationInSeconds,
        int spiesCount,
        int voteCount,
        int? totalDataPuckItems,
        GameDataPuck dataPuck) => _createGameHandler.CreateGame(
        roundDurationInSeconds,
        spiesCount,
        voteCount,
        totalDataPuckItems,
        dataPuck);
    
    internal Task JoinGame(string? shortCode = null, string? gameId = null) =>
        _joinGameHandler.JoinGame(shortCode, gameId);
    
    internal Task LeaveGame(string gameId) => _leaveGameHandler.LeaveGame(gameId);
    
    internal Task StartRound(string gameId) => _startRoundHandler.StartRound(gameId);

    internal Task StartVoting(string gameId, string targetUserId) =>
        _startVotingHandler.StartVoting(gameId, targetUserId);
    
    internal Task Vote(string gameId, bool agreeWithVote) => _voteHandler.Vote(gameId, agreeWithVote);
    
    internal Task SelectTarget(string gameId, int targetId) => _selectTargetHandler.SelectTarget(gameId, targetId);

    internal Task SetDataPuckItemState(string gameId, int targetId, DataDataPuckItemCardState state) =>
        _setDataPuckItemStateHandler.SetDataPuckItemState(gameId, targetId, state);
    internal Task ResetDataPuckItemStates(string gameId) =>
        _resetDataPuckItemStatesHandler.ResetDataPuckItemStates(gameId);
    
    internal Task Disconnect() => _disconnectHandler.Disconnect();

    internal Task AddMessage(string gameId, string content, bool isSpyMessage) =>
        _addMessageHandler.AddMessage(gameId, content, isSpyMessage);
}