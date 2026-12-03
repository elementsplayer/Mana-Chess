using System;
using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Answers which moves a piece can make. Currently returns pseudo-legal moves; check filtering comes later.
    /// 回答一颗棋子能怎么走。目前回传伪合法走法，将军过滤之后再加。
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
            return MovementTable.GeneratePseudoLegalMoves(board, piece);
        }
    }
}