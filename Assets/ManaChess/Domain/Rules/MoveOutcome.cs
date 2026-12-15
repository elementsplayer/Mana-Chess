using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// What happened when a move was applied: who moved, the move itself, and the captured piece if any.
    /// 一步棋执行后的结果：谁移动了、走了哪一步，以及被吃掉的棋子（如果有）。
    /// </summary>
    public readonly struct MoveOutcome
    {
        public PieceId MovedPieceId { get; }
        public Move Move { get; }
        public PieceInfo? Captured { get; }

        public MoveOutcome(PieceId movedPieceId, Move move, PieceInfo? captured)
        {
            MovedPieceId = movedPieceId;
            Move = move;
            Captured = captured;
        }
    }
}