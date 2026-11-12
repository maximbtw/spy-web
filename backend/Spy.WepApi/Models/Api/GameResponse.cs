using System.Text.Json.Serialization;

namespace Spy.WepApi.Models.Api;
 
public sealed record GameResponse(
	string Id,
	string ShortCode,
	GameState State,
	GameSettings Settings,
	IReadOnlyList<GamePlayerResponse> Players,
	GameVote? Vote,
	GameChat Chat,
	int? SpyTargetId,
	DateTime? RoundStartedAt,
	GameRoundResultDetails? RoundDetails,
	IReadOnlyList<GameDataPuckItem> DataPuckItems)
{
	public static GameResponse ForPlayer(Game game, string userId)
	{
		GamePlayer viewer = game.Players.First(p => p.UserId == userId);
		
		bool revealRound = game.State is GameState.RoundFinished or GameState.Finished;
		bool hasRole = game.State == GameState.InProgress || revealRound;

		GamePlayerResponse[] players = game.Players
			.Select(p => new GamePlayerResponse(
				p.UserId,
				p.Username,
				p.AvatarUrl,
				p.IsHost,
				p.IsConnected,
				IsSpy: hasRole && (revealRound || p.UserId == userId) ? p.IsSpy : null,
				p.VoteCount,
				p.IsEliminated,
				p.Points,
				SpyTargetId: hasRole && (revealRound || p.UserId == userId) ? p.SpyTargetId : null))
			.ToArray();
		
		int? spyTargetId = revealRound || (hasRole && !viewer.IsSpy) ? game.SpyTargetId : null;

		return new GameResponse(
			game.Id, 
			game.ShortCode,
			game.State, 
			game.Settings,
			players,
			game.Vote,
			new GameChat
			{
				GeneralMessages = game.Chat.GeneralMessages.ToList(),
				SpyMessages = hasRole && viewer.IsSpy ? game.Chat.SpyMessages.ToList() : []
			},
			spyTargetId,
			game.RoundStartedAt,
			revealRound ? game.RoundDetails : null, 
			game.DataPuckItems);
	}
}

public sealed record GamePlayerResponse(
	string UserId,
	string Username,
	string AvatarUrl,
	bool IsHost,
	bool IsConnected,
	[property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	bool? IsSpy,
	int VoteCount,
	bool IsEliminated,
	int Points,
	[property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	int? SpyTargetId);