using System;
using System.Collections.Generic;
using ManaChess.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ManaChess.Composition
{
    /// <summary>
    /// One clickable square of the debug board. Shows a piece letter and reports clicks.
    /// 除错棋盘上可点击的一格，显示棋子字母并回报点击。
    /// </summary>
    public sealed class SquareView : MonoBehaviour
    {
        private static readonly Dictionary<PieceType, char> Letters = new Dictionary<PieceType, char>
        {
            { PieceType.Pawn, 'P' }, { PieceType.Knight, 'N' }, { PieceType.Bishop, 'B' },
            { PieceType.Rook, 'R' }, { PieceType.Queen, 'Q' }, { PieceType.King, 'K' }
        };

        [SerializeField] private Image background;
        [SerializeField] private TMP_Text label;
        [SerializeField] private PressGesture gesture;
        
        private Color baseColor;

        public Position Position { get; private set; }

        public void Setup(Position position, Color squareColor, Action<Position> onClicked, 
            Action<Position> onLongPressStart, Action onLongPressEnd)
        {
            Position = position;
            baseColor = squareColor;
            background.color = baseColor;
            gesture.Clicked += () => onClicked(Position);
            gesture.LongPressStarted += () => onLongPressStart(Position);
            gesture.LongPressEnded += onLongPressEnd;
            Clear();
        }

        public void ShowPiece(PieceInfo piece)
        {
            char letter = Letters[piece.Type];
            if (piece.Team == Team.Black)
            {
                letter = char.ToLower(letter);
            }
            
            label.text = letter.ToString();
            label.color = piece.Team == Team.White ? Color.white : Color.black;
        }

        public void Clear()
        {
            label.text = string.Empty;
        }

        //
        
        public void Highlight(Color color)
        {
            background.color = color;
        }

        public void ClearHighlight()
        {
            background.color = baseColor;
        }
    }
}