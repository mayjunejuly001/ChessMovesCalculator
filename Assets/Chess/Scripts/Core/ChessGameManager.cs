using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Chess.Scripts.Core
{
    public class ChessGameManager : MonoBehaviour
    {
        [Header("Game Configuration")]
        [SerializeField] private bool _enablePieceSelection = true;

        public static ChessGameManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        //private void Start()
        //{

        //}

        public void SelectPiece(ChessPiece piece)
        {
            if (_enablePieceSelection && piece != null)
            {
                piece.HighlightPossibleMoves();
            }
        }

        public void ClearSelection()
        {
            ChessBoardPlacementHandler.Instance?.ClearHighlights();
        }
    }
}