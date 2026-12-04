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
                    captured = RemoveCapturedPiece(board, move, mover);
                    break;
                
                case MoveKind.Castle or MoveKind.EnPassant:
                    throw new NotSupportedException($"{move.Kind} is not supported yet");
            }
            board.MovePiece(mover, move.To);
            return new MoveOutcome(mover.Id, move, captured);
        }

        private static PieceInfo? RemoveCapturedPiece(BoardState board, Move move, PieceState mover)
        {
            
            if (!board.TryGetPieceAt(move.To, out PieceState target))
            {
                throw new InvalidOperationException($"Capture at {move.To} but the square is empty");
            }

            if (target.Team == mover.Team)
            {
                throw new InvalidOperationException($"Cannot capture own piece at {move.To}");
            }
            PieceInfo snapshot = target.ToInfo();
            board.RemovePiece(target);
            return snapshot;
        }
    }
}