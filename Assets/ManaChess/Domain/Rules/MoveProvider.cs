using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// The single place that decides which moves a piece may make in the current mode.
    /// 唯一决定棋子在目前模式下能怎么走的地方。
    /// </summary>
    public static class MoveProvider
    {
        public static List<Move> GetMoves(BoardState board, PieceState piece, MoveMode mode)
        {
            if (mode == MoveMode.Free)
            {
                return MovementTable.GeneratePseudoLegalMoves(board, piece);
            }
            
            return LegalMoveFilter.GetLegalMoves(board, piece);
        }
    }
}