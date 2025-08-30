using System.Collections.Generic;
using UnityEngine;

namespace Chess.Scripts.Core
{
    public abstract class ChessPiece : MonoBehaviour
    {
        [Header("Piece Configuration")]
        [SerializeField] protected ChessPieceType _pieceType;
        [SerializeField] protected ChessTeam _team;
        [SerializeField] protected Vector2Int _currentPosition;

        protected IPieceMovementStrategy _movementStrategy;
        protected ChessBoard _chessBoard;

        public ChessPieceType PieceType => _pieceType;
        public ChessTeam Team => _team;
        public Vector2Int CurrentPosition => _currentPosition;

        protected virtual void Awake()
        {
            InitializeMovementStrategy();
        }

        protected virtual void Start()
        {
            _chessBoard = ChessBoard.Instance;
            if (_chessBoard != null)
            {
                _chessBoard.RegisterPiece(this);
                UpdatePosition();
            }
        }

        protected abstract void InitializeMovementStrategy();

        protected virtual void UpdatePosition()
        {
            var tile = ChessBoardPlacementHandler.Instance.GetTile(_currentPosition.x, _currentPosition.y);
            if (tile != null)
            {
                transform.position = tile.transform.position;
            }
        }

        public virtual List<Vector2Int> GetPossibleMoves()
        {
            if (_movementStrategy == null || _chessBoard == null)
                return new List<Vector2Int>();

            return _movementStrategy.CalculatePossibleMoves(_currentPosition, _chessBoard);
        }

        public virtual List<Vector2Int> GetAttackMoves()
        {
            if (_movementStrategy == null || _chessBoard == null)
                return new List<Vector2Int>();

            return _movementStrategy.CalculateAttackMoves(_currentPosition, _chessBoard);
        }

        public virtual void HighlightPossibleMoves()
{
        ChessBoardPlacementHandler.Instance.ClearHighlights();
        var possibleMoves = GetPossibleMoves();
        var attackMoves = GetAttackMoves();

            foreach (var move in possibleMoves)
            {
                
                var pieceAtPosition = _chessBoard.GetPieceAt(move);
        
                if (pieceAtPosition != null && pieceAtPosition.Team != _team)
                {
                    
                    ChessBoardPlacementHandler.Instance.HighlightAttack(move.x, move.y);
                }
                else
                {
                   
                    ChessBoardPlacementHandler.Instance.Highlight(move.x, move.y);
                }
            }

            foreach (var attackMove in attackMoves)
            {
                if (!possibleMoves.Contains(attackMove))
                {
                    ChessBoardPlacementHandler.Instance.HighlightAttack(attackMove.x, attackMove.y);
                }
            }
}

        protected virtual void OnMouseDown()
        {
            Debug.Log($"{gameObject.name} clicked at position {_currentPosition}");
            HighlightPossibleMoves();
        }
    }
}