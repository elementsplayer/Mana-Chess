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
        [SerializeField] private List<Sprite> pieceImages = new();
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Image pieceImage;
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
            string pieceType = piece.Type.ToString().ToLower();
            string pieceTeam = piece.Team.ToString().ToLower();

            foreach (Sprite sprite in pieceImages)
            {
                string name = sprite.name;
                if (name.Contains(pieceType) && name.Contains(pieceTeam))
                {
                    pieceImage.sprite = sprite;
                }
            }

            pieceImage.enabled = true;
        }

        public void Clear()
        {
            pieceImage.enabled = false;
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