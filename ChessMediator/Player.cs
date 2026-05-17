namespace ChessMediator;

public class Player (bool isWhite) : IMediator<Mediator>
{
    public bool isWhite = isWhite;

    public Mediator Mediator { get; set; }
    
    public void SendMove(Move move) => Mediator.SendMove(move);

    public void OnMoveEvent(string? moveError)
    {
        string color = isWhite ? "White" : "Black";
        Console.WriteLine($"  [{color} Player] {moveError}");
    }
}