namespace Spy.WepApi.Models;

public class GameMessage
{
	public string Id { get; set; } = Guid.NewGuid().ToString();
	public string UserId { get; set; } = string.Empty;
	public string Username { get; set; } = string.Empty;
	public string AvatarUrl { get; set; } = string.Empty;
	public string Content { get; set; } = string.Empty;
}
