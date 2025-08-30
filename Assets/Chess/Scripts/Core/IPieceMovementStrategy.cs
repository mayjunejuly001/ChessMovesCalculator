using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Chess.Scripts.Core
{
    public interface IPieceMovementStrategy
    {
        List<Vector2Int> CalculatePossibleMoves(Vector2Int currentPosition , ChessBoard board);
        List<Vector2Int> CalculateAttackMoves(Vector2Int currentPosition , ChessBoard board);
    }

}
