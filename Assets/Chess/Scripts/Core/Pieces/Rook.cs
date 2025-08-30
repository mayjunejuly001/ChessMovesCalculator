using Chess.Scripts.Core.MovementStrategies;

namespace Chess.Scripts.Core.Pieces
{
    public class Rook : ChessPiece
    {
        protected override void InitializeMovementStrategy()
        {
            _pieceType = ChessPieceType.Rook;
            _movementStrategy = new RookMovementStrategy(_team);
        }
    }
}
