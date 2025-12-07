namespace Spy.WepApi.Models;

public record CreateRoomRequest();

public record CreateRoomResponse(Guid RoomId, string ShortCode, string Link);

public record JoinRoomRequest(string? ShortCode = null, string? RoomId = null);

public record RoomResponse(
    Guid Id,
    string ShortCode,
    List<PlayerDto> Players,
    string State,
    string? SpyTargetId,
    bool IsHost
);

public record PlayerDto(
    string UserId,
    string Username,
    string AvatarUrl,
    string? SpyTargetId,
    bool IsHost
);

public record StartGameRequest();

public record UserInfoResponse(
    string DiscordId,
    string Username,
    string AvatarUrl
);
