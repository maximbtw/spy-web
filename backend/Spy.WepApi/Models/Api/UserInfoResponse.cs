namespace Spy.WepApi.Models.Api;

public record UserInfoResponse(
    string DiscordId,
    string Username,
    string AvatarUrl
);