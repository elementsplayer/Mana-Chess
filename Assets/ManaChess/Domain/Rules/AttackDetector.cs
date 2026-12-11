using System.Collections.Generic;
using System.Data;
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
            Position leftAttackerSquare = square.Offset(-forward, -1);
            Position rightAttackerSquare = square.Offset(-forward, 1);

            return IsPawnOf(board, leftAttackerSquare, byTeam) || IsPawnOf(board, rightAttackerSquare, byTeam);
        }

        private static bool IsPawnOf(BoardState board, Position at, Team byTeam)
        {
            return board.TryGetPieceAt(at, out PieceState piece)
                   && piece.Team == byTeam && piece.Type == PieceType.Pawn;
        }

        private static bool IsAttackedByPiece(BoardState board, PieceState attacker, Position square)
        {
            List<Move> moves = MovementTable.GenerateBasicMoves(board, attacker);
            
            foreach (Move move in moves)
            {
                if (move.To == square)
                {
                    return true;
                }
            }
            return false;
        }

        public static List<PieceState> GetAttackers(BoardState board, Position square, Team byTeam)
        {
            var attackers = new List<PieceState>();
            int forward = PawnPattern.ForwardOf(byTeam);
            
            AddPawnAttacker(board, square.Offset(-forward, -1), byTeam, attackers);
            AddPawnAttacker(board, square.Offset(-forward, 1), byTeam, attackers);
            
            foreach (PieceState piece in board.GetPieces(byTeam))
            {
                if (piece.Type == PieceType.Pawn)
                {
                    continue;
                }
                
                if (IsAttackedByPiece(board, piece, square))
                {
                    attackers.Add(piece);
                }
            }
            return attackers;
            
        }

        private static void AddPawnAttacker(BoardState board, Position at, Team byTeam, List<PieceState> attackers)
        {
            if (board.TryGetPieceAt(at, out PieceState piece)
                && piece.Team == byTeam
                && piece.Type == PieceType.Pawn)
            {
                attackers.Add(piece);
            }
        }
    }
}