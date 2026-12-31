using System;
using System.Collections.Generic;
using ManaChess.Core;
using TMPro;
using UnityEngine;

namespace ManaChess.Sandbox
{
    /// <summary>
    /// Debug board that draws pieces from IBoardQuery and shows info for clicked squares.
    /// 除错用棋盘，照 IBoardQuery 画出棋子，并显示被点击格子的资讯。
    /// </summary>
    public sealed class EngineDebugView : MonoBehaviour
    {
        private const int BoardSize = 8;

        [SerializeField] private SquareView squarePrefab;
        [SerializeField] private Transform grid;
        [SerializeField] private TMP_Text infoLabel;
        [SerializeField] private Color moveHighlightColor = new Color(0.96f, 0.85f, 0.35f);
        [SerializeField] private Color captureHighlightColor = new Color(0.90f, 0.40f, 0.35f);
        [SerializeField] private Color darkColor = new Color(0.46f, 0.59f, 0.34f);
        [SerializeField] private Color lightColor = new Color(0.93f, 0.93f, 0.82f);
        [SerializeField] private PromotionPanel promotionPanel;

        private readonly SquareView[,] squares = new SquareView[BoardSize, BoardSize];
        private IBoardQuery boardQuery;
        private IMoveQuery moveQuery;
        private ITurnQuery turnQuery;
        private Action<Move> onMoveChosen;
        private IReadOnlyList<Move> selectedMoves = Array.Empty<Move>();
        private string statusMessage = string.Empty;

        public void Initialize(IBoardQuery boardQuery, IMoveQuery moveQuery, ITurnQuery turnQuery,
            Action<Move> onMoveChosen)
        {
            this.boardQuery = boardQuery;
            this.moveQuery = moveQuery;
            this.onMoveChosen = onMoveChosen;
            this.turnQuery = turnQuery;

            // make sure do not recreate the 64-square grid when restarting
            if (squares[0, 0] == null)
            {
                BuildSquares();
            }

            Redraw();
        }

        // Actually The view never moves pieces by hand
        // Clear whole board then redraw every piece from the board data
        public void Redraw()
        {
            // close panel first
            HidePromotionPanel();

            ClearHighlights();
            selectedMoves = new List<Move>();
            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    squares[row, col].Clear();
                }
            }

            foreach (PieceInfo piece in boardQuery.GetAllPieces())
            {
                squares[piece.Position.Row, piece.Position.Col].ShowPiece(piece);
            }
        }

        private void BuildSquares()
        {
            for (int row = BoardSize - 1; row >= 0; row--)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    // Imagine it like a stamp, stamp a new blank from a prefab
                    // The scene has no any tiles before run
                    SquareView square = Instantiate(squarePrefab, grid);

                    Color color = (row + col) % 2 == 0 ? darkColor : lightColor;
                    square.Setup(new Position(row, col), color,
                        OnSquareClicked, OnSquareLongPressStart, OnSquareLongPressEnd);
                    squares[row, col] = square;
                }
            }
        }

        private void OnSquareClicked(Position position)
        {
            HidePromotionPanel();

            // Several moves to one square = promotion: ask the player first
            List<Move> moves = GetSelectedMovesTo(position);
            if (moves.Count > 1 && promotionPanel != null)
            {
                promotionPanel.Show(moves, onMoveChosen);
                return;
            }

            // Nothing to choose (or no panel in this scene): play the move right away
            if (moves.Count > 0)
            {
                onMoveChosen.Invoke(moves[0]);
                return;
            }

            infoLabel.text = statusMessage;
            ClearHighlights();
            selectedMoves = new List<Move>();
            if (!boardQuery.TryGetPieceAt(position, out PieceInfo piece))
            {
                return;
            }

            // no highlights the board when not your team
            if (piece.Team != turnQuery.CurrentTeam)
            {
                infoLabel.text = $"{statusMessage}  (not your turn)";
                return;
            }

            ShowMoves(piece.Id);
        }

        private void OnSquareLongPressStart(Position position)
        {
            if (!boardQuery.TryGetPieceAt(position, out PieceInfo piece))
            {
                infoLabel.text = $"{position} empty";
                return;
            }

            infoLabel.text = piece.ToString();
        }

        private void OnSquareLongPressEnd()
        {
            infoLabel.text = statusMessage;
        }

        //

        private void ClearHighlights()
        {
            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    squares[row, col].ClearHighlight();
                }
            }
        }

        private void ShowMoves(PieceId pieceId)
        {
            selectedMoves = moveQuery.GetLegalMoves(pieceId);
            foreach (Move move in selectedMoves)
            {
                Color color = move.IsCapture ? captureHighlightColor : moveHighlightColor;
                squares[move.To.Row, move.To.Col].Highlight(color);
            }
        }

        public void ShowMessage(string message)
        {
            statusMessage = message;
            infoLabel.text = message;
        }

        private List<Move> GetSelectedMovesTo(Position target)
        {
            var moves = new List<Move>();
            foreach (Move candidate in selectedMoves)
            {
                if (candidate.To == target)
                {
                    moves.Add(candidate);
                }
            }

            return moves;
        }

        private void HidePromotionPanel()
        {
            if (promotionPanel != null)
            {
                promotionPanel.Hide();
            }
        }
    }
}