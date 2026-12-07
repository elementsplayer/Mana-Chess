using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Castling moves for a king; kept outside MovementTable so AttackDetector never uses it.
    /// 王的易位走法；放在 MovementTable 之外，避免 AttackDetector 用到它造成无限循环。
    /// </summary>
    public static class CastlePattern
    {
        private const int KingStartCol = 4;
        private const int KingsideRookCol = 7;
        private const int QueensideRookCol = 0;

        private const int KingsideTargetCol = 6;
        private const int QueensideTargetCol = 2;

        private const int KingsideRookTargetCol = 5;
        private const int QueensideRookTargetCol = 3;

        private static readonly int[] KingsideMustBeEmpty = { 5, 6 };
        private static readonly int[] KingsideMustBeSafe = { 5, 6 };
        private static readonly int[] QueensideMustBeEmpty = { 1, 2, 3 };
        private static readonly int[] QueensideMustBeSafe = { 3, 2 };

        public static List<Move> Generate(BoardState board, PieceState king)
        {
            List<Move> moves = new List<Move>();
            if (king.Type != PieceType.King
                || king.HasMoved
                || king.Position != new Position(HomeRowOf(king.Team), KingStartCol))
            {
                return new List<Move>();
            }

            if (AttackDetector.IsSquareAttacked
                    (board, king.Position, Teams.OpponentOf(king.Team)))
            {
                return new List<Move>();
            }

            AddCastleIfAllowed(moves, board, king, KingsideRookCol, KingsideTargetCol, KingsideMustBeEmpty,
                KingsideMustBeSafe);
            AddCastleIfAllowed(moves, board, king, QueensideRookCol, QueensideTargetCol, QueensideMustBeEmpty,
                QueensideMustBeSafe);
            return moves;
        }

        internal static (Position From, Position To) RookMoveFor(Move kingMove)
        {
            int row = kingMove.From.Row;
            if (kingMove.To.Col == KingsideTargetCol)
            {
                return (new Position(row, KingsideRookCol), new Position(row, KingsideRookTargetCol));
            }

            return (new Position(row, QueensideRookCol), new Position(row, QueensideRookTargetCol));
        }

        private static void AddCastleIfAllowed(List<Move> moves, BoardState board, PieceState king,
            int rookCol, int targetCol, int[] mustBeEmpty, int[] mustBeSafe)
        {
            int row = king.Position.Row;
            if (!IsRookReady(board, new Position(row, rookCol), king.Team)
                || !AreAllEmpty(board, row, mustBeEmpty)
                || !AreAllSafe(board, row, mustBeSafe, Teams.OpponentOf(king.Team)))
            {
                return;
            }

            moves.Add(new Move(king.Position, new Position(row, targetCol), MoveKind.Castle));
        }

        private static bool IsRookReady(BoardState board, Position at, Team team)
        {
            return board.TryGetPieceAt(new Position(at.Row, at.Col), out var piece)
                   && piece.Team == team
                   && piece.Type == PieceType.Rook
                   && !piece.HasMoved;
        }

        private static bool AreAllEmpty(BoardState board, int row, int[] cols)
        {
            foreach (var col in cols)
            {
                if (board.TryGetPieceAt(new Position(row, col), out var _))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool AreAllSafe(BoardState board, int row, int[] cols, Team enemy)
        {
            foreach (var col in cols)
            {
                if (AttackDetector.IsSquareAttacked(board, new Position(row, col), enemy))
                {
                    return false;
                }
            }

            return true;
        }

        private static int HomeRowOf(Team team)
        {
            return team == Team.White ? 0 : BoardState.Size - 1;
        }
    }
}