using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Answers whether a square is attacked by a team, using each piece's own move patterns.
    /// 判断某一格是否被某一方攻击，使用每颗棋子自己的走法积木来计算。
    /// </summary>
    public static class AttackDetector
    {
        public static bool IsSquareAttacked(BoardState board, Position square, Team byTeam)
        {
            if (IsAttackedByPawn(board, square, byTeam))
            {
                return true;
            }

            foreach (PieceState piece in board.GetPieces(byTeam))
            {
                if (piece.Type == PieceType.Pawn)
                {
                    continue;
                }
                
                if (IsAttackedByPiece(board, piece, square))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsAttackedByPawn(BoardState board, Position square, Team byTeam)
        {
            int forward = PawnPattern.ForwardOf(byTeam);
            Position leftSideAttack = square.Offset(-forward, -1);
            Position rightSideAttack = square.Offset(-forward, 1);
            
            if (IsPawnOf(board, leftSideAttack, byTeam) || IsPawnOf(board, rightSideAttack, byTeam))
            {
                return true;
            }
            return false;
        }

        private static bool IsPawnOf(BoardState board, Position sideAttack, Team byTeam)
        {
            return board.TryGetPieceAt(sideAttack, out PieceState piece)
                   && piece.Team == byTeam && piece.Type == PieceType.Pawn;
        }

        private static bool IsAttackedByPiece(BoardState board, PieceState attacker, Position square)
        {
            List<Move> moves = MovementTable.GeneratePseudoLegalMoves(board, attacker);
            
            foreach (Move move in moves)
            {
                if (move.To == square)
                {
                    return true;
                }
            }
            return false;
        }
    }
}