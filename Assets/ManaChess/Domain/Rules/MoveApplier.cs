using System;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Applies an already-validated move to the board and reports what happened. Does not check chess legality.
    /// 把已经检查过的走法执行到棋盘上，并回报发生了什么。不检查象棋规则是否合法。
    /// </summary>
    public static class MoveApplier
    {
        public static MoveOutcome Apply(BoardState board, Move move)
        {
            if (!board.TryGetPieceAt(move.From, out PieceState mover))
            {
                throw new InvalidOperationException($"No piece at {move.From} to move");
            }

            PieceInfo? captured = null;
            switch (move.Kind)
            {
                case MoveKind.Normal:
                    break;

                case MoveKind.Capture:
                    captured = RemoveCapturedPiece(board, move.To, mover);
                    break;

                case MoveKind.EnPassant:
                    captured = RemoveCapturedPiece(board, new Position(move.From.Row, move.To.Col), mover);
                    break;

                case MoveKind.Castle:
                    MoveCastlingRook(board, move);
                    break;

                default:
                    throw new NotSupportedException($"{move.Kind} is not supported yet");
            }

            board.MovePiece(mover, move.To);
            if (move.IsPromotion)
            {
                mover.Promote(move.PromoteTo.Value);
            }

            UpdateEnPassantTarget(board, mover, move);
            return new MoveOutcome(mover.Id, move, captured);
        }

        private static PieceInfo? RemoveCapturedPiece(BoardState board, Position capturedAt, PieceState mover)
        {
            if (!board.TryGetPieceAt(capturedAt, out PieceState target))
            {
                throw new InvalidOperationException($"Capture at {capturedAt} but the square is empty");
            }

            if (target.Team == mover.Team)
            {
                throw new InvalidOperationException($"Cannot capture own piece at {capturedAt}");
            }

            PieceInfo snapshot = target.ToInfo();
            board.RemovePiece(target);
            return snapshot;
        }

        private static void UpdateEnPassantTarget(BoardState board, PieceState mover, Move move)
        {
            board.EnPassantTarget = null;
            if (mover.Type == PieceType.Pawn && Math.Abs(move.To.Row - move.From.Row) == 2)
            {
                int row = (move.From.Row + move.To.Row) / 2;
                board.EnPassantTarget = new Position(row, move.From.Col);
            }
        }

        private static void MoveCastlingRook(BoardState board, Move kingMove)
        {
            (Position rookFrom, Position rookTo) = CastlePattern.RookMoveFor(kingMove);
            if (!board.TryGetPieceAt(rookFrom, out PieceState rook))
            {
                throw new InvalidOperationException($"Castle needs a rook at {rookFrom}");
            }

            board.MovePiece(rook, rookTo);
        }
    }
}