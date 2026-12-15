using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// One building block of piece movement. Returns the moves this block allows, ignoring check.
    /// 棋子走法的一块积木，回传这块积木允许的走法（不考虑将军）。
    /// </summary>
    public interface IMovePattern
    {
        IEnumerable<Move> Generate(Position from, Team team, BoardState board);
    }
}