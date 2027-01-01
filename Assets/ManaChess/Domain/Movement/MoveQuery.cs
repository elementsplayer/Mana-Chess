using System;
using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Answers which legal moves a piece can make; moves that leave its own king in check are excluded.
    /// 回答一颗棋子有哪些合法走法；会让自己的王被将军的走法已排除。
    /// </summary>
    public sealed class MoveQuery : IMoveQuery
    {
        private readonly BoardState board;

        public MoveQuery(BoardState board)
        {
            this.board = board ?? throw new ArgumentNullException(nameof(board));
        }

        public IReadOnlyList<Move> GetLegalMoves(PieceId pieceId)
        {
            if (!board.TryGetPieceById(pieceId, out PieceState piece))
            {
                return new List<Move>();
            }
            return LegalMoveFilter.GetLegalMoves(board, piece);
        }
    }
}