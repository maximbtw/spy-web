using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Modifiers.Handlers;
using Spy.WepApi.Utils.Lock;

namespace Spy.WepApi.Modifiers;

internal class GameModifier
{
  //  private readonly GameModifierStartGameHandler _startGameHandler;
    private readonly GameModifierJoinRoomHandler _joinRoomHandler;
    private readonly GameModifierLeaveRoomHandler _leaveRoomHandler;
    private readonly GameModifierStartGameHandler _startGameHandler;
    private readonly GameModifierStartVotingHandler _startVotingHandler;
    private readonly GameModifierVoteHandler _voteHandler;


    internal GameModifier(
        Hub hub,
        ISessionService sessionService,
        IGameRoomService gameRoomService,
        IGameLockProvider gameLockProvider)
    {
        //_startGameHandler = new GameModifierStartGameHandler(hub, sessionService, gameService, gameLockProvider);
        _joinRoomHandler =  new GameModifierJoinRoomHandler(hub, sessionService, gameRoomService, gameLockProvider);
        _leaveRoomHandler =  new GameModifierLeaveRoomHandler(hub, sessionService, gameRoomService, gameLockProvider);
        _startGameHandler =  new GameModifierStartGameHandler(hub, sessionService, gameRoomService, gameLockProvider);
        _startVotingHandler =  new GameModifierStartVotingHandler(hub, sessionService, gameRoomService, gameLockProvider);
        _voteHandler =  new GameModifierVoteHandler(hub, sessionService, gameRoomService, gameLockProvider);
    }

    //internal Task StartGame() => _startGameHandler.StartGame();

    internal Task JoinRoom(string? shortCode = null, string? roomId = null) =>
        _joinRoomHandler.JoinRoom(shortCode, roomId);
    
    internal Task LeaveRoom(string roomId) => _leaveRoomHandler.LeaveRoom(roomId);
    
    internal Task StartGame(string roomId) => _startGameHandler.StartGame(roomId);
    
    internal Task StartVoting(string roomId, string targetUserId) => _startVotingHandler.StartVoting(roomId, targetUserId);
    
    internal Task Vote(string roomId, bool agreeWithVote) => _voteHandler.Vote(roomId, agreeWithVote);
}