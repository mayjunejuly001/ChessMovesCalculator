using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Chess.Scripts.Core.MovementStrategies
{
    public class KnightMovementStrategy : IPieceMovementStrategy
    {
        private readonly ChessTeam _team;

        public KnightMovementStrategy(ChessTeam team)
        {
            _team = team;
        }
        public List<Vector2Int> CalculatePossibleMoves(Vector2Int currentPosition, ChessBoard board)
        {
            var moves = new List<Vector2Int>();

            Vector2Int[] knightMoves =
            {
                new Vector2Int(2,1) , new Vector2Int(2,-1),
                new Vector2Int(-2,1) , new Vector2Int(-2,-1),
                new Vector2Int(1,2) , new Vector2Int(1,-2),
                new Vector2Int(-1,2) , new Vector2Int(-1,-2)
            };

            foreach (var move in knightMoves)
            {
                var targetPosition = currentPosition + move;

                if(board.IsValidPosition(targetPosition) && (board.IsPositionEmpty(targetPosition) || board.IsEnemyPiece(targetPosition, _team)))
                {

                    moves.Add(targetPosition);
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
