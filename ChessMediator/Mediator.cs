namespace ChessMediator;

public class Mediator (List<Player> players, Board board)
{
    public void NotifyPlayer(string? moveError, bool isWhite)
    {
        foreach (var player in players)
            if (player.isWhite == isWhite)
                player.OnMoveEvent(moveError);
    }

    public void SendMove(Move move) => board.ProssesMove(move);
}