using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Keeps only moves that do not leave the mover's own king attacked, by trying each move on a clone.
    /// 在复制的棋盘上试走每一步，只保留走完后自己的王不被攻击的走法。
    /// </summary>
    public static class LegalMoveFilter
    {
        public static List<Move> GetLegalMoves(BoardState board, PieceState piece)
        {
            List<Move> pseudoLegal = MovementTable.GeneratePseudoLegalMoves(board, piece);
            var legal = new List<Move>();
            foreach (Move move in pseudoLegal)
            {
                if (!LeavesKingInCheck(board, move, piece.Team))
                {
                    legal.Add(move);
                }
            }

            return legal;
        }

        public static bool IsInCheck(BoardState board, Team team)
        {
            if (!TryFindKing(board, team, out PieceState king))
            {
                return false;
            }

            return AttackDetector.IsSquareAttacked(board, king.Position, Teams.OpponentOf(team));
        }

        private static bool LeavesKingInCheck(BoardState board, Move move, Team team)
        {
            BoardState clone = board.Clone();
            MoveApplier.Apply(clone, move);
            return IsInCheck(clone, team);
        }

        internal static bool TryFindKing(BoardState board, Team team, out PieceState king)
        {
            foreach (PieceState piece in board.GetPieces(team))
            {
                if (piece.Type == PieceType.King)
                {
                    king = piece;
                    return true;
                }
            }

            king = null;
            return false;
        }

        public static List<Move> GetAllLegalMoves(BoardState board, Team team)
        {
            List<Move> legalMoves = new List<Move>();
            foreach (PieceState piece in board.GetPieces(team))
            {
                legalMoves.AddRange(GetLegalMoves(board, piece));
            }

            return legalMoves;
        }
    }
}