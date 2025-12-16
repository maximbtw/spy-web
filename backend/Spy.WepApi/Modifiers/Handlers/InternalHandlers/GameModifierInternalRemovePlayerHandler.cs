using Spy.WepApi.Models;

namespace Spy.WepApi.Modifiers.Handlers.InternalHandlers;

public class GameModifierInternalRemovePlayerHandler
{
    public void RemovePlayer(GameRoom game, string userId)
    {
        Player? player = game.Players.FirstOrDefault(x => x.UserId == userId);
        if (player == null)
        {
            return;
        }
        
        if (game.State == GameState.InProgress)
        {
            player.IsConnected = false;   
            
            return;
        }

        if (player.IsHost)
        {
            Player? newHostPlayer = game.Players.FirstOrDefault(x => x.UserId != userId);
            if (newHostPlayer != null)
            {
                newHostPlayer.IsHost = true;
                player.IsHost = false;
            }
        }
        
        game.Players.Remove(player);
    }
}