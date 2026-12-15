using System;
using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Maps each piece type to its move patterns and combines their moves for a piece.
    /// 记录每种棋子使用哪些走法积木，并合并一颗棋子所有积木的走法。
    /// </summary>
    public static class MovementTable
    {
        private static readonly Dictionary<PieceType, IReadOnlyList<IMovePattern>> PatternsByType =
            new Dictionary<PieceType, IReadOnlyList<IMovePattern>>
            {
                { PieceType.Pawn, new IMovePattern[] { new PawnPattern() }},

                {
                    PieceType.Rook, new IMovePattern[]
                        { new SlidePattern(Directions.Orthogonal, SlidePattern.Unlimited) }
                },

                {
                    PieceType.Knight, new IMovePattern[]
                        { new LeapPattern(Directions.KnightJumps) }
                },

                {
                    PieceType.Bishop, new IMovePattern[]
                        { new SlidePattern(Directions.Diagonal, SlidePattern.Unlimited) }
                },

                {
                    PieceType.King, new IMovePattern[]
                        { new SlidePattern(Directions.OrthogonalAndDiagonal, 1) }
                },

                {
                    PieceType.Queen, new IMovePattern[]
                        { new SlidePattern(Directions.OrthogonalAndDiagonal, SlidePattern.Unlimited) }
                }
            };

        public static IReadOnlyList<IMovePattern> GetPatterns(PieceType type)
        {
            if (!PatternsByType.TryGetValue(type, out IReadOnlyList<IMovePattern> patterns))
            {
                throw new InvalidOperationException($"No move patterns registered for {type}");
            }
            return patterns;           
        }

        public static List<Move> GeneratePseudoLegalMoves(BoardState board, PieceState piece)
        {
            List<Move> moves = GenerateBasicMoves(board, piece);
            if (piece.Type == PieceType.King)
            {
                moves.AddRange(CastlePattern.Generate(board, piece));
            }
            return moves;
        }

        public static List<Move> GenerateBasicMoves(BoardState board, PieceState piece)
        {
            var moves = new List<Move>();
            foreach (IMovePattern pattern in GetPatterns(piece.Type))
            {
                moves.AddRange(pattern.Generate(piece.Position, piece.Team, board));
            }
            return moves;
        }
    }
}