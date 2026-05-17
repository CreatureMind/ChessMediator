
using ChessMediator;

Board board = new Board();
Player whitePlayer = new Player(true);
Player blackPlayer = new Player(false);
List<Player> players = new List<Player> { whitePlayer, blackPlayer };
Mediator mediator = new Mediator(players, board);

whitePlayer.Mediator = mediator;
blackPlayer.Mediator = mediator;
board.Mediator = mediator;

Console.WriteLine("---------------------------------------");
Console.WriteLine("   CHESS GAME - MEDIATOR PATTERN DEMO");
Console.WriteLine("---------------------------------------\n");

Move[] gameMoves =
[
    new Move(true, new Position(4, 1), new Position(4, 3), PieceType.Pawn),
    new Move(false, new Position(4, 6), new Position(4, 4), PieceType.Pawn),
    new Move(true, new Position(6, 0), new Position(5, 2), PieceType.Knight),
    new Move(false, new Position(1, 7), new Position(2, 5), PieceType.Knight),
    new Move(true, new Position(5, 0), new Position(2, 3), PieceType.Bishop),
    new Move(false, new Position(5, 7), new Position(2, 4), PieceType.Bishop)
];

for (int i = 0; i < gameMoves.Length; i++)
{
    Move move = gameMoves[i];
    string color = move.isWhite ? "White" : "Black";
    Player currentPlayer = move.isWhite ? whitePlayer : blackPlayer;

    Console.WriteLine($"Turn {i + 1}: {color} moves {move.piece}...");
    currentPlayer.SendMove(move);
    Console.WriteLine();
}

Console.WriteLine("---------------------------------------");
Console.WriteLine("           GAME COMPLETED!");
Console.WriteLine("---------------------------------------");