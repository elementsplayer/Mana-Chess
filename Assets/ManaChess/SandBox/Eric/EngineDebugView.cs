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
        [SerializeField] private Color darkColor = new Color(0.46f, 0.59f, 0.34f);
        [SerializeField] private Color lightColor = new Color(0.93f, 0.93f, 0.82f);

        private readonly SquareView[,] squares = new SquareView[BoardSize, BoardSize];
        private IBoardQuery query;

        public void Initialize(IBoardQuery boardQuery)
        {
            query = boardQuery;
            BuildSquares();
            Redraw();
        }

        public void Redraw()
        {
            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    squares[row, col].Clear();
                }

            }
            foreach (PieceInfo piece in query.GetAllPieces())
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
                    SquareView square = Instantiate(squarePrefab, grid);
                    Color color = (row + col) % 2 == 0 ? darkColor : lightColor;
                    square.Setup(new Position(row, col), color, OnSquareClicked);
                    squares[row, col] = square;
                }
            }
        }

        private void OnSquareClicked(Position position)
        {
            if (!query.TryGetPieceAt(position, out PieceInfo piece))
            {
                infoLabel.text = $"{position} empty";
            } 
            else
            {
                infoLabel.text = piece.ToString();
            }
        }
    }
}