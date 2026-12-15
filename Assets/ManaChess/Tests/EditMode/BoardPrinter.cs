using System.Collections.Generic;
using System.Text;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Prints a board as text for debugging. White is uppercase, black is lowercase.
    /// 把棋盘印成文字方便除错。白方大写，黑方小写。
    /// </summary>
    public static class BoardPrinter
    {
        private static readonly Dictionary<PieceType, char> Letters = new Dictionary<PieceType, char>
        {
            { PieceType.Pawn, 'P' }, { PieceType.Knight, 'N' }, { PieceType.Bishop, 'B' },
            { PieceType.Rook, 'R' }, { PieceType.Queen, 'Q' }, { PieceType.King, 'K' }
        };

        public static string ToText(BoardState board)
        {
            var text = new StringBuilder();
            for (int row = BoardState.Size - 1; row >= 0; row--)
            {
                text.Append(row + 1).Append("  ");
                for (int col = 0; col < BoardState.Size; col++)
                {
                    text.Append(CellText(board, row, col)).Append(' ');
                }
                text.AppendLine();
            }
            text.AppendLine("   a b c d e f g h");
            return text.ToString();
        }

        public static string ToIdText(BoardState board)
        {
            var text = new StringBuilder();
            for (int row = BoardState.Size - 1; row >= 0; row--)
            {
                text.Append(row + 1).Append("  ");
                for (int col = 0; col < BoardState.Size; col++)
                {
                    bool found = board.TryGetPieceAt(new Position(row, col), out PieceState piece);
                    text.Append(found ? piece.Id.Value.ToString().PadLeft(3) : "  .");
                }
                text.AppendLine();
            }
            text.AppendLine("     a  b  c  d  e  f  g  h");
            return text.ToString();
        }

        private static char CellText(BoardState board, int row, int col)
        {
            if (!board.TryGetPieceAt(new Position(row, col), out PieceState piece))
            {
                return '.';
            }

            char letter = Letters[piece.Type];
            return piece.Team == Team.White ? letter : char.ToLower(letter);
        }
        
        [Test, Explicit]
        public static void Print_StandardSetup()
        {
            BoardState board = StandardSetup.Create();
            TestContext.WriteLine(ToText(board));
            TestContext.WriteLine(ToIdText(board));
        }
    }
}