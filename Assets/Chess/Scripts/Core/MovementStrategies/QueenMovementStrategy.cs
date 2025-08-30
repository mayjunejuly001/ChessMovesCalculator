using System.Collections.Generic;
using UnityEngine;

namespace Chess.Scripts.Core.MovementStrategies
{
    public class QueenMovementStrategy : IPieceMovementStrategy
    {
        private readonly ChessTeam _team;
        private readonly RookMovementStrategy _rookStrategy;
        private readonly BishopMovementStrategy _bishopStrategy;

        public QueenMovementStrategy(ChessTeam team)
        {
            _team = team;
            _rookStrategy = new RookMovementStrategy(team);
            _bishopStrategy = new BishopMovementStrategy(team);
        }

        public List<Vector2Int> CalculatePossibleMoves(Vector2Int currentPosition, ChessBoard board)
        {
            var moves = new List<Vector2Int>();


            moves.AddRange(_rookStrategy.CalculatePossibleMoves(currentPosition, board));
            moves.AddRange(_bishopStrategy.CalculatePossibleMoves(currentPosition, board));

            return moves;
        }

        public List<Vector2Int> CalculateAttackMoves(Vector2Int currentPosition, ChessBoard board)
        {
            return CalculatePossibleMoves(currentPosition, board);
        }
    }
}