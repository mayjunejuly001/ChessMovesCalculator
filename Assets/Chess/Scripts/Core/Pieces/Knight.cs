using Chess.Scripts.Core.MovementStrategies;

namespace Chess.Scripts.Core.Pieces
{
    public class Knight : ChessPiece
    {
        protected override void InitializeMovementStrategy()
        {
            _pieceType = ChessPieceType.Knight;
            _movementStrategy = new KnightMovementStrategy(_team);
        }
    }
}
