using System;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Builds a board from a FEN string (placement, side to move, castling rights, en passant).
    /// 从 FEN 字串建立棋盘（棋子位置、轮到谁、易位权利、吃过路兵格）。
    /// </summary>
    public static class FenParser
    {
        public const string StartPosition = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";

        public static BoardState Parse(string fen, out Team sideToMove)
        {
            if (string.IsNullOrEmpty(fen))
            {
                throw new ArgumentException("Fen cannot be empty", nameof(fen));
            }

            string[] parts = fen.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 4)
            {
                throw new ArgumentException("Parts less than 4", nameof(fen));
            }

            var board = new BoardState();
            PlacePieces(board, parts[0], parts[2]);
            sideToMove = parts[1] switch
            {
                "w" => Team.White, "b" => Team.Black, _ => throw new ArgumentException(nameof(fen))
            };

            if (parts[3] != "-")
            {
                board.EnPassantTarget = ParseSquare(parts[3]);
            }

            return board;
        }

        public static Position ParseSquare(string square)
        {
            if (string.IsNullOrEmpty(square) || square.Length != 2)
            {
                throw new ArgumentException($"Invalid square: {square}");
            }

            square = square.ToLowerInvariant();
            int row = square[1] - '1';
            int col = square[0] - 'a';

            if (!BoardState.IsInside(new Position(row, col)))
            {
                throw new ArgumentException($"Invalid square: {square}");
            }

            return new Position(row, col);
        }

        private static void PlacePieces(BoardState board, string placement, string castling)
        {
            string[] parts = placement.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 8)
            {
                throw new ArgumentException("Parts not 8", nameof(placement));
            }

            for (int rankIndex = 0; rankIndex < 8; rankIndex++)
            {
                int row = 7 - rankIndex;
                int col = 0;

                foreach (char symbol in parts[rankIndex])
                {
                    if (char.IsDigit(symbol))
                    {
                        col += symbol - '0';
                        continue;
                    }

                    if (!TryParsePiece(symbol, out PieceType type, out Team team))
                    {
                        throw new ArgumentException($"Invalid piece symbol: {symbol}");
                    }

                    var square = new Position(row, col);
                    bool hasMoved = HasMovedFromRights(type, team, square, castling);
                    board.AddPiece(type, team, square, hasMoved);
                    col++;
                }
            }
        }

        private static bool TryParsePiece(char symbol, out PieceType type, out Team team)
        {
            team = char.IsUpper(symbol) ? Team.White : Team.Black;
            switch (char.ToLowerInvariant(symbol))
            {
                case 'p':
                    type = PieceType.Pawn;
                    return true;
                case 'n':
                    type = PieceType.Knight;
                    return true;
                case 'b':
                    type = PieceType.Bishop;
                    return true;
                case 'r':
                    type = PieceType.Rook;
                    return true;
                case 'q':
                    type = PieceType.Queen;
                    return true;
                case 'k':
                    type = PieceType.King;
                    return true;
                default:
                    type = default;
                    return false;
            }
        }

        private static bool HasMovedFromRights(PieceType type, Team team, Position at, string castling)
        {
            if (type != PieceType.King && type != PieceType.Rook)
            {
                return false;
            }

            return (team, type, at.Row, at.Col) switch
            {
                (Team.White, PieceType.King, 0, 4) => !castling.Contains('K') && !castling.Contains('Q'),
                (Team.White, PieceType.Rook, 0, 7) => !castling.Contains('K'),
                (Team.White, PieceType.Rook, 0, 0) => !castling.Contains('Q'),
                (Team.Black, PieceType.King, 7, 4) => !castling.Contains('k') && !castling.Contains('q'),
                (Team.Black, PieceType.Rook, 7, 7) => !castling.Contains('k'),
                (Team.Black, PieceType.Rook, 7, 0) => !castling.Contains('q'),
                _ => true
            };
        }
    }
}