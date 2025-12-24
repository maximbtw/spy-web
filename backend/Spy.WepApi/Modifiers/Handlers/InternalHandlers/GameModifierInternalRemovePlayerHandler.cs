using Spy.WepApi.Models;

namespace Spy.WepApi.Modifiers.Handlers.InternalHandlers;

public class GameModifierInternalRemovePlayerHandler
{
    public void RemovePlayer(Game game, string userId)
    {
        GamePlayer? player = game.Players.FirstOrDefault(x => x.UserId == userId);
        if (player == null)
        {
            return;
        }

        if (game.State != GameState.WaitingForPlayers)
        {
            player.IsConnected = false;

            return;
        }

        if (player.IsHost)
        {
            GamePlayer? newHostPlayer = game.Players.FirstOrDefault(x => x.UserId != userId);
            if (newHostPlayer != null)
            {
                newHostPlayer.IsHost = true;
                player.IsHost = false;
                game.Players.Remove(player); 
            }
            else
            {
                player.IsConnected = false;
            }
        }
        else
        {
            game.Players.Remove(player);    
        }
    }
}