using System;
using UnityEngine;

namespace Chess.Scripts.Core {
    public class ChessPlayerPlacementHandler : MonoBehaviour {
        [SerializeField] public int row, column;

        private void Start()
        {
            var boardHandler = ChessBoardPlacementHandler.Instance;
            if (boardHandler != null)
            {
                var tile = boardHandler.GetTile(row, column);
                if (tile != null)
                {
                    transform.position = tile.transform.position;
                }
            }

            
            var chessPiece = GetComponent<ChessPiece>();
            if (chessPiece != null)
            {
                var field = typeof(ChessPiece).GetField("_currentPosition",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                field?.SetValue(chessPiece, new Vector2Int(row, column));
            }
        }
    }
}