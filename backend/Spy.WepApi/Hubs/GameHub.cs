using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Spy.WepApi.Configuration;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;
using Spy.WepApi.Utils;

namespace Spy.WepApi.Hubs;

[Authorize]
public class GameHub : Hub
{
    private static readonly TimeSpan DisconnectDelay = TimeSpan.FromSeconds(10);
    
    private readonly IGameService _gameService;
    private readonly ISessionService _sessionService;

    public GameHub(IGameService gameService, ISessionService sessionService)
    {
        _gameService = gameService;
        _sessionService = sessionService;
    }
    
    public override async Task OnDisconnectedAsync(Exception? exception)
    { 
        // TODO
        /*User? user = await GetUserOrNull(call: false);
        if (user != null)
        {
            List<string> roomIds = _roomService.DisconnectPlayer(user);
            
            _ = Task.Run(async () =>
            {
                await Task.Delay(DisconnectDelay);
                
                foreach (string roomId in roomIds)
                {
                    _roomService.DisconnectPlayer(user);
                    Result<GameRoom> result = _roomService.GetRoom(roomId);
                    
                    if (!result.IsSuccess)
                    {
                        continue;
                    }
                    
                    Player? player = result.Value!.Players.FirstOrDefault(x => x.UserId == user.DiscordId);
                    if (player is not { IsActive: true })
                    {
                        await Clients.Group(roomId).SendAsync(nameof(GameRoomEvent.UpdateState), result.Value!);   
                    }
                }
            });
        }*/

        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinRoom(string? shortCode = null, string? roomId = null)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }
        
        Result<GameRoom> getRoomResult = _gameService.GetRoom(shortCode, roomId);
        if (!getRoomResult.IsSuccess)
        {
            await Clients.Caller.SendAsync(nameof(GameRoomEventError.InternalError), getRoomResult.Error);
            return; 
        }

        GameRoom room = getRoomResult.Value!;
        
        Result<GameRoom> result =_gameService.AddPlayerToRoom(room, user);
        if (!result.IsSuccess)
        {
            await Clients.Caller.SendAsync(nameof(GameRoomEventError.InternalError), result.Error);
            return; 
        }
        
        
        await Groups.AddToGroupAsync(Context.ConnectionId, room.Id);
        await Clients.Group(room.Id).SendAsync(nameof(GameRoomEvent.GameChangedNotify), result.Value!);
    }
    
    public async Task LeaveRoom(string roomId)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }

        Result<GameRoom> result = _gameService.RemovePlayerFromRoom(roomId, user);
        if (!result.IsSuccess)
        {
            await Clients.Caller.SendAsync(nameof(GameRoomEventError.InternalError), result.Error);
        }
        
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
        await Clients.Group(roomId).SendAsync(nameof(GameRoomEvent.GameChangedNotify), result.Value!);
    }
    
    public async Task StartGame(string roomId)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }

        Result<GameRoom> result = _gameService.StartGame(roomId, user);
        if (!result.IsSuccess)
        {
            await Clients.Caller.SendAsync(nameof(GameRoomEventError.InternalError), result.Error);
        }
        
        await Clients.Group(roomId).SendAsync(nameof(GameRoomEvent.GameChangedNotify), result.Value!);
    }
    
    public async Task CreateVote(string roomId, string userId)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }

        Result<GameVote> voteResult = _gameService.CreateVote(roomId, userId, user);
        if (!voteResult.IsSuccess)
        {
            await Clients.Caller.SendAsync(nameof(GameRoomEventError.InternalError), voteResult.Error);
        }

        Result<GameRoom> roomResult = _gameService.GetRoom(roomId: roomId);
        if (!roomResult.IsSuccess)
        {
            await Clients.Caller.SendAsync(nameof(GameRoomEventError.InternalError), roomResult.Error);
        }
        
        await Clients.Group(roomId).SendAsync(nameof(GameRoomEvent.GameChangedNotify), roomResult.Value!);
        await Clients.Group(roomId).SendAsync(nameof(GameRoomEvent.VoteChangedNotify), voteResult.Value!);
    }
    
    public async Task Vote(string roomId, bool vote)
    {
        User? user = await GetUserOrNull();
        if (user == null)
        {
            return;
        }

        Result<GameRoom> roomResult = _gameService.GetRoom(roomId: roomId);
        if (!roomResult.IsSuccess)
        {
            await Clients.Caller.SendAsync(nameof(GameRoomEventError.InternalError), roomResult.Error);
        }
        
        Result<GameVote> voteResult = _gameService.Vote(roomId, vote, user);
        if (!voteResult.IsSuccess)
        {
            await Clients.Caller.SendAsync(nameof(GameRoomEventError.InternalError), voteResult.Error);
        }

        GameVote gameVote = voteResult.Value!;
        GameRoom room = roomResult.Value!;
        
        await Clients.Group(roomId).SendAsync(nameof(GameRoomEvent.VoteChangedNotify), voteResult.Value!);
        
        bool needToEndVote = gameVote.AgreeingUserIds.Count == room.Players.Count - room.Settings.SpiesCount ||
                             gameVote.DisagreeingUserIds.Count != 0;

        if (needToEndVote)
        {
            bool voteIsCorrect = room.Players
                .Where(x => x.IsSpy)
                .Any(x => x.UserId == gameVote.AccusedUserId);
            
            await Clients.Group(roomId).SendAsync(nameof(GameRoomEvent.VoteFinished), voteIsCorrect);   
        }
    }

    private async ValueTask<User?> GetUserOrNull(bool call = true)
    {
        string? sessionId = Context.User!.FindFirst(Constants.SessionId)?.Value;
        if (!string.IsNullOrEmpty(sessionId))
        {
            if (_sessionService.TryGetUserBySessionId(Guid.Parse(sessionId), out User? user))
            {
                return user;
            }
        }

        if (call)
        {
            await Clients.Caller.SendAsync(nameof(GameRoomEventError.UnauthorizedError));   
        }

        return null;
    }
}

