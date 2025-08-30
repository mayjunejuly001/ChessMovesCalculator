using System.Collections.Generic;
using UnityEngine;

namespace Chess.Scripts.Core.MovementStrategies
{
    public class BishopMovementStrategy : IPieceMovementStrategy
    {
        private readonly ChessTeam _team;

        public BishopMovementStrategy(ChessTeam team)
        {
            _team = team;
        }

        public List<Vector2Int> CalculatePossibleMoves(Vector2Int currentPosition, ChessBoard board)
        {
            var moves = new List<Vector2Int>();

            
            Vector2Int[] directions = {
                new Vector2Int(1, 1), new Vector2Int(1, -1),
                new Vector2Int(-1, 1), new Vector2Int(-1, -1)
            };

            foreach (var direction in directions)
            {
                for (int i = 1; i < 8; i++)
                {
                    var targetPosition = currentPosition + direction * i;

                    if (!board.IsValidPosition(targetPosition))
                        break;

                    if (board.IsPositionEmpty(targetPosition))
                    {
                        moves.Add(targetPosition);
                    }
                    else
                    {
                        if (board.IsEnemyPiece(targetPosition, _team))
                        {
                            moves.Add(targetPosition);
                        }
                        break;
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