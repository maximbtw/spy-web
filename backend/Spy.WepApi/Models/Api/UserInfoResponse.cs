namespace Spy.WepApi.Models.Api;

public record UserInfoResponse(
    string UserId,
    string Username,
    string AvatarUrl
);