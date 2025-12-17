using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Modifiers.Handlers;
using Spy.WepApi.Utils;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers;

internal class GameModifier
{
    private readonly GameModifierCreateRoomHandler _createRoomHandler;
    private readonly GameModifierJoinRoomHandler _joinRoomHandler;
    private readonly GameModifierLeaveRoomHandler _leaveRoomHandler;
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
        IGameRoomService gameRoomService,
        IGameLockProvider gameLockProvider,
        IDataPuckService dataPuckService)
    {
        _createRoomHandler = new GameModifierCreateRoomHandler(hub, sessionService, gameRoomService, gameLockProvider);
        _joinRoomHandler = new GameModifierJoinRoomHandler(hub, sessionService, gameRoomService, gameLockProvider);
        _leaveRoomHandler = new GameModifierLeaveRoomHandler(hub, sessionService, gameRoomService, gameLockProvider);
        _startRoundHandler = new GameModifierStartRoundHandler(hub, sessionService, gameRoomService, gameLockProvider, dataPuckService);
        _startVotingHandler = new GameModifierStartVotingHandler(hub, sessionService, gameRoomService, gameLockProvider);
        _voteHandler = new GameModifierVoteHandler(hub, sessionService, gameRoomService, gameLockProvider);
        _selectTargetHandler = new GameModifierSelectTargetHandler(hub, sessionService, gameRoomService, gameLockProvider);
        _setDataPuckItemStateHandler = new GameModifierSetDataPuckItemStateHandler(hub, sessionService, gameRoomService, gameLockProvider);
        _resetDataPuckItemStatesHandler = new GameModifierResetDataPuckItemStatesHandler(hub, sessionService, gameRoomService, gameLockProvider);
        _disconnectHandler = new GameModifierDisconnectHandler(hub, sessionService, gameRoomService, gameLockProvider);
        _addMessageHandler = new GameModifierAddMessageHandler(hub, sessionService, gameRoomService, gameLockProvider);
    }

    internal Task<Result<GameRoom>> CreateRoom(
        int roundDurationInSeconds,
        int spiesCount,
        int voteCount,
        int? totalDataPuckItems,
        GameDataPuck dataPuck) => _createRoomHandler.CreateRoom(
        roundDurationInSeconds,
        spiesCount,
        voteCount,
        totalDataPuckItems,
        dataPuck);
    
    internal Task JoinRoom(string? shortCode = null, string? gameId = null) =>
        _joinRoomHandler.JoinRoom(shortCode, gameId);
    
    internal Task LeaveRoom(string gameId) => _leaveRoomHandler.LeaveRoom(gameId);
    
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