using Chess.Scripts.Core.MovementStrategies;

namespace Chess.Scripts.Core.Pieces
{
    public class Bishop : ChessPiece
    {
        protected override void InitializeMovementStrategy()
        {
            _pieceType = ChessPieceType.Bishop;
            _movementStrategy = new BishopMovementStrategy(_team);
        }
    }
}