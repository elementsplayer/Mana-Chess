using System;
using System.Collections.Generic;
using ManaChess.Core;
using TMPro;
using UnityEngine;

namespace ManaChess.Composition
{
    /// <summary>
    /// Debug board that draws pieces from IBoardQuery and shows info for clicked squares.
    /// 除错用棋盘，照 IBoardQuery 画出棋子，并显示被点击格子的资讯。
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const int BoardSize = 8;

        [SerializeField] private SquareView squarePrefab;
        [SerializeField] private Transform board;
        [SerializeField] private TMP_Text infoLabel;
        [SerializeField] private Color moveHighlightColor = new Color(0.96f, 0.85f, 0.35f);
        [SerializeField] private Color captureHighlightColor = new Color(0.90f, 0.40f, 0.35f);
        [SerializeField] private Color darkColor = new Color(0.46f, 0.59f, 0.34f);
        [SerializeField] private Color lightColor = new Color(0.93f, 0.93f, 0.82f);

        private readonly SquareView[,] squares = new SquareView[BoardSize, BoardSize];
        private IBoardQuery boardQuery;
        private IMoveQuery moveQuery;
        private ITurnQuery turnQuery;
        private Action<Move> onMoveChosen;
        private IReadOnlyList<Move> selectedMoves = Array.Empty<Move>();
        private string statusMessage =  string.Empty;
        private Team localTeam;
        
        public void Initialize(IBoardQuery boardQuery, IMoveQuery moveQuery, ITurnQuery turnQuery, Action<Move> onMoveChosen)
        {
            this.boardQuery = boardQuery;
            this.moveQuery = moveQuery;
            this.onMoveChosen = onMoveChosen;
            this.turnQuery = turnQuery;

            if (turnQuery is TurnManager turnManager)
            {
                localTeam = turnManager.GetLocalTeam();
            }

            BuildSquares(localTeam);
            Redraw();
        }

        public void Redraw()
        {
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

        private void BuildSquares(Team localTeam)
        {
            if (localTeam == Team.White)
            {
                for (int row = BoardSize - 1; row >= 0; row--)
                {
                    for (int col = 0; col < BoardSize; col++)
                    {
                        SpawnSquare(row, col);
                    }
                }
            }
            else
            {
                for (int row = 0; row < BoardSize; row++)
                {
                    for (int col = BoardSize - 1; col >= 0; col--)
                    {
                        SpawnSquare(row, col);
                    }
                }                
            }
        }

        private void SpawnSquare(int row, int col)
        {
            SquareView square = Instantiate(squarePrefab, board);
            Color color = (row + col) % 2 == 0 ? darkColor : lightColor;
            square.Setup(new Position(row, col), color, 
                OnSquareClicked, OnSquareLongPressStart, OnSquareLongPressEnd);
            squares[row, col] = square;
        }

        private void OnSquareClicked(Position position)
        {
            if (TryGetSelectedMoveTo(position, out Move move))
            {
                onMoveChosen?.Invoke(move);
                return;
            }
            
            infoLabel.text = statusMessage;
            ClearHighlights();
            selectedMoves = new List<Move>();
            if (!boardQuery.TryGetPieceAt(position, out PieceInfo piece))
            {
                return;
            } 
            if (turnQuery.CurrentTeam != localTeam)
            {
                infoLabel.text = $"{statusMessage}  (not your turn)";
                return;
            }
            if (piece.Team != localTeam)
            {
                infoLabel.text = $"{statusMessage}  (not your piece)";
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
        
        //
        private bool TryGetSelectedMoveTo(Position target, out Move move)
        {
            foreach (Move candidate in selectedMoves)
            {
                if (candidate.To == target)
                {
                    move = candidate;
                    return true;
                }
            }
            move = default;
            return false;
        }
    }
}