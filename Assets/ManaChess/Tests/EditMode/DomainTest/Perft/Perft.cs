using System.Collections.Generic;
using ManaChess.Core;
using ManaChess.Domain;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Counts leaf positions of the legal move tree to verify move generation against known numbers.
    /// 数出合法走法树在某一层的局面数，和标准答案比对以验证走法产生是否正确。
    /// </summary>
    public static class Perft
    {
        public static long Count(BoardState board, Team sideToMove, int depth)
        {
            if (depth == 0)
            {
                return 1;
            }
            
            long total = 0;
            foreach (Move move in LegalMoveFilter.GetAllLegalMoves(board, sideToMove))
            {
                BoardState clone = board.Clone();
                MoveApplier.Apply(clone, move);
                total += Count(clone, Teams.OpponentOf(sideToMove), depth - 1);
            }
            return total;
        }

        public static Dictionary<string, long> Divide(BoardState board, Team sideToMove, int depth)
        {
            var result = new Dictionary<string, long>();
            foreach (Move move in LegalMoveFilter.GetAllLegalMoves(board, sideToMove))
            {
                BoardState clone = board.Clone();
                MoveApplier.Apply(clone, move);
                long nodes = Count(clone, Teams.OpponentOf(sideToMove), depth - 1);
                result.Add(move.ToString(), nodes);
            }
            return result;

        }
    }
}