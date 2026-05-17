namespace ChessMediator;

public struct Position (int x, int y)
{
    public int x = x;
    public int y = y;
}

public struct Move
{
    public bool isWhite { get; private set; }
    public Position from { get; private set; }
    public Position to { get; private set; }
    public PieceType piece { get; private set; }

    public Move(bool isWhite, Position from, Position to, PieceType piece)
    {
        this.isWhite = isWhite;
        this.from = from;
        this.to = to;
        this.piece = piece;
    }
}

public enum PieceType
{
    Pawn,
    Knight,
    Bishop,
    Rook,
    Queen,
    King
}