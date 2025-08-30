using System.Collections.Generic;
using UnityEngine;

namespace Chess.Scripts.Core.MovementStrategies
{
    public class KingMovementStrategy : IPieceMovementStrategy
    {
        private readonly ChessTeam _team;

        public KingMovementStrategy(ChessTeam team)
        {
            _team = team;
        }

        public List<Vector2Int> CalculatePossibleMoves(Vector2Int currentPosition, ChessBoard board)
        {
            var moves = new List<Vector2Int>();

          
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    if (x == 0 && y == 0) continue;

                    var targetPosition = currentPosition + new Vector2Int(x, y);

                    if (board.IsValidPosition(targetPosition) &&
                        (board.IsPositionEmpty(targetPosition) || board.IsEnemyPiece(targetPosition, _team)))
                    {
                        moves.Add(targetPosition);
                    }
                }
            }

            return moves;
        }

        public List<Vector2Int> CalculateAttackMoves(Vector2Int currentPosition, ChessBoard board)
        {
            return CalculatePossibleMoves(currentPosition, board);
        }
    }
}
