namespace Spy.WepApi.Models;

public record CreateRoomRequest(string? Location = null);

public record CreateRoomResponse(string RoomId, string ShortCode, string Link);

public record JoinRoomRequest(string? ShortCode = null, string? RoomId = null);

public record RoomResponse(
    string Id,
    string ShortCode,
    List<PlayerDto> Players,
    string State,
    string? CurrentRole,
    string? Location,
    bool IsHost
);

public record PlayerDto(
    string UserId,
    string Username,
    string AvatarUrl,
    string? Role,
    bool IsHost
);

public record StartGameRequest(string? Location = null);

public record UserInfoResponse(
    string DiscordId,
    string Username,
    string AvatarUrl
);
