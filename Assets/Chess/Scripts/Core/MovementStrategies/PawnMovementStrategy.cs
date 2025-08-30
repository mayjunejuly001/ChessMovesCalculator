using System.Collections.Generic;
using UnityEngine;

namespace Chess.Scripts.Core.MovementStrategies
{
    public class PawnMovementStrategy : IPieceMovementStrategy
    {
        private readonly ChessTeam _team;
        private readonly bool _hasMoved;

        public PawnMovementStrategy(ChessTeam team, bool hasMoved = false)
        {
            _team = team;
            _hasMoved = hasMoved;
        }

        public List<Vector2Int> CalculatePossibleMoves(Vector2Int currentPosition, ChessBoard board)
        {
            var moves = new List<Vector2Int>();
            int direction = _team == ChessTeam.White ? 1 : -1;

            
            var oneStepForward = currentPosition + new Vector2Int(direction,0);
            if (board.IsValidPosition(oneStepForward) && board.IsPositionEmpty(oneStepForward))
            {
                moves.Add(oneStepForward);

                
                if (!_hasMoved)
                {
                    var twoStepsForward = currentPosition + new Vector2Int(direction * 2,0);
                    if (board.IsValidPosition(twoStepsForward) && board.IsPositionEmpty(twoStepsForward))
                    {
                        moves.Add(twoStepsForward);
                    }
                }
            }

            return moves;
        }

        public List<Vector2Int> CalculateAttackMoves(Vector2Int currentPosition, ChessBoard board)
        {
            var attackMoves = new List<Vector2Int>();
            int direction = _team == ChessTeam.White ? 1 : -1;
            
            var leftDiagonal = currentPosition + new Vector2Int(direction , -1);
            var rightDiagonal = currentPosition + new Vector2Int(direction, 1);

            if (board.IsValidPosition(leftDiagonal) && board.IsEnemyPiece(leftDiagonal, _team))
            {
                attackMoves.Add(leftDiagonal);
            }

            if (board.IsValidPosition(rightDiagonal) && board.IsEnemyPiece(rightDiagonal, _team))
            {
                attackMoves.Add(rightDiagonal);
            }

            return attackMoves;
        }
    }
}