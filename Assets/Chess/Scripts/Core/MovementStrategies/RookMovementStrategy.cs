using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Chess.Scripts.Core.MovementStrategies
{
    public class RookMovementStrategy : IPieceMovementStrategy
    {
        private readonly ChessTeam _team;

        public RookMovementStrategy(ChessTeam team)
        {
            _team = team;
        }
        public List<Vector2Int> CalculatePossibleMoves(Vector2Int currentPosition, ChessBoard board)
        {
            var moves = new List<Vector2Int>();

            Vector2Int[] directions = {Vector2Int.up ,  Vector2Int.down , Vector2Int.left , Vector2Int.right };

            foreach (var direction in directions)
            {
                for (int i = 1; i < 8; i++)
                {
                    var targetPosition = currentPosition + direction * i;

                    if (!board.IsValidPosition(targetPosition))
                    {
                        break;
                    }
                    if (board.IsPositionEmpty(targetPosition))
                    {
                        moves.Add(targetPosition);
                    }
                    else
                    {
                        if(board.IsEnemyPiece(targetPosition, _team))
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
