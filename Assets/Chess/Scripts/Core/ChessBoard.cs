using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Chess.Scripts.Core
{
    public class ChessBoard : MonoBehaviour
    {
        private ChessPiece[,] _board = new ChessPiece[8,8];
        private List<ChessPiece> _allPieces = new List<ChessPiece>();

        public static ChessBoard Instance { get;private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                InitializeBoard();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeBoard()
        {
            ChessPiece[] pieces = FindObjectsOfType<ChessPiece>();
            foreach(var piece in pieces)
            {
                RegisterPiece(piece);
            }
        }

        public void RegisterPiece(ChessPiece piece)
        {
            if (IsValidPosition(piece.CurrentPosition))
            {
                _board[piece.CurrentPosition.x, piece.CurrentPosition.y] = piece;
                if (!_allPieces.Contains(piece))
                {
                    _allPieces.Add(piece);
                }
            }
        }

        public void UnregisterPiece(ChessPiece piece)
        {
            if (IsValidPosition(piece.CurrentPosition))
            {
                _board[piece.CurrentPosition.x, piece.CurrentPosition.y] = piece;
                if (!_allPieces.Contains(piece))
                {
                    _allPieces.Remove(piece);
                }
            }
        }

        public ChessPiece GetPieceAt(Vector2Int position)
        {
            if (!IsValidPosition(position))
                return null;
            return _board[position.x, position.y];
        }

        public bool IsValidPosition(Vector2Int position)
        {
            return position.x >= 0 && position.x < 8 && position.y >= 0 && position.y < 8;
        }

        public bool IsPositionEmpty(Vector2Int position)
        {
            return GetPieceAt(position) == null;
        }

        public bool IsEnemyPiece(Vector2Int position , ChessTeam team)
        {
            ChessPiece piece = GetPieceAt(position);
            return piece != null && piece.Team != team;
        }

        public List<ChessPiece> GetAllPieces()
        {
            return new List<ChessPiece>(_allPieces);
        }
    }
}
