namespace ChessMediator;

public class Board : IMediator<Mediator>
{
    public static readonly Position BOARDSIZE = new Position(8, 8);
    private Random rng = new Random();

    public Mediator Mediator { get; set; }

    public void ProssesMove(Move move)
    {
        if (rng.Next(0, 2) == 0)
        {
            Mediator.NotifyPlayer($"X Invalid move - {move.piece} cannot move from ({move.from.x},{move.from.y}) to ({move.to.x},{move.to.y})", move.isWhite);
        }
        else
        {
            Mediator.NotifyPlayer($"V {move.piece} successfully moved: ({move.from.x},{move.from.y}) to ({move.to.x},{move.to.y})", move.isWhite);
        }
    }
}