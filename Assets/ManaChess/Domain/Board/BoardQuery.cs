using System;
using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Read-only view of a BoardState for other modules. Hands out PieceInfo, never PieceState.
    /// BoardState 给其他模块的只读视图，只交出 PieceInfo，不交出 PieceState。
    /// </summary>
    public sealed class BoardQuery : IBoardQuery
    {
        private readonly BoardState board;

        public BoardQuery(BoardState board)
        {
            this.board = board ?? throw new ArgumentNullException(nameof(board));
        }

        public bool TryGetPieceAt(Position position, out PieceInfo piece)
        {
            if (!board.TryGetPieceAt(position, out PieceState state))
            {
                piece = default;
                return false;
            }

            piece = state.ToInfo();
            return true;
        }

        public IReadOnlyList<PieceInfo> GetAllPieces()
        {
            var result = new List<PieceInfo>();
            foreach (PieceState state in board.GetAllPieces())
            {
                result.Add(state.ToInfo());
            }
            return result;
        }
    }
}