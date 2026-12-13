using System;
using ManaChess.Core;

namespace ManaChess.Application
{
    /// <summary>
    /// Converts moves and squares into coordinate notation text such as "e2e4" or "e7e8=Q".
    /// 把走法与格子转换成坐标记谱文字，例如 "e2e4"、"e7e8=Q"。
    /// </summary>
    public static class MoveNotation
    {
        public static string SquareName(Position at)
        {
            char col = (char)('a' + at.Col);
            char row = (char)('1' + at.Row);

            return $"{col}{row}";
        }

        public static string ToText(Move move)
        {
            string from = SquareName(move.From);
            string to = SquareName(move.To);
            string capture = move.IsCapture ? "x" : "";
            string promote = move.IsPromotion ? "=" + PromotionLetter(move.PromoteTo.Value) : "";

            return $"{from}{capture}{to}{promote}";
        }

        private static string PromotionLetter(PieceType type)
        {
            switch (type)
            {
                case PieceType.Queen:
                    return "Q";

                case PieceType.Rook:
                    return "R";

                case PieceType.Knight:
                    return "N";

                case PieceType.Bishop:
                    return "B";

                default:
                    throw new ArgumentOutOfRangeException(nameof(type));
            }
        }
    }
}