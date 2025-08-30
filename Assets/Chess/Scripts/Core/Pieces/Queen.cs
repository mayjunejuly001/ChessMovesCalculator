using Chess.Scripts.Core.MovementStrategies;

namespace Chess.Scripts.Core.Pieces
{
    public class Queen : ChessPiece
    {
        protected override void InitializeMovementStrategy()
        {
            _pieceType = ChessPieceType.Queen;
            _movementStrategy = new QueenMovementStrategy(_team);
        }
    }
}