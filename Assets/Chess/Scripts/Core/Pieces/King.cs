using Chess.Scripts.Core.MovementStrategies;

namespace Chess.Scripts.Core.Pieces
{
    public class King : ChessPiece
    {
        protected override void InitializeMovementStrategy()
        {
            _pieceType = ChessPieceType.King;
            _movementStrategy = new KingMovementStrategy(_team);
        }
    }
}