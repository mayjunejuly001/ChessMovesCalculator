using Chess.Scripts.Core.MovementStrategies;
using UnityEngine;

namespace Chess.Scripts.Core.Pieces
{
    public class Pawn : ChessPiece
    {
        [SerializeField] private bool _hasMoved = false;



        protected override void InitializeMovementStrategy()
        {
            _pieceType = ChessPieceType.Pawn;
            CheckIfOnStartingLine();
            _movementStrategy = new PawnMovementStrategy(_team, _hasMoved);

           
        }

        private void CheckIfOnStartingLine()
        {
            int currentX = _currentPosition.x; 

            if ((_team == ChessTeam.White && currentX == 1) ||
                (_team == ChessTeam.Black && currentX == 6))
            {
                _hasMoved = false; 
            }
            else
            {
                _hasMoved = true; 
            }
        }
    }
}