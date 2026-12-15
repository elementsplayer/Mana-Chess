using System.Collections.Generic;
using System.Linq;

namespace ManaChess.Domain
{
    /// <summary>
    /// Named direction tables for move patterns, as (row, col) steps.
    /// 走法积木用的方向表，每个方向是一步 (row, col) 的变化量。
    /// </summary>
    public static class Directions
    {
        public static readonly IReadOnlyList<(int Row, int Col)> Orthogonal = new[]
        {
            (1, 0), (-1, 0), (0, 1), (0, -1)
        };

        public static readonly IReadOnlyList<(int Row, int Col)> Diagonal = new[]
        {
            (1, 1), (1, -1), (-1, 1), (-1, -1)
        };

        public static readonly IReadOnlyList<(int Row, int Col)> OrthogonalAndDiagonal =
            Orthogonal.Concat(Diagonal).ToArray();

        public static readonly IReadOnlyList<(int Row, int Col)> KnightJumps = new[]
        {
            (2, 1), (2, -1), (-2, 1), (-2, -1),
            (1, 2), (1, -2), (-1, 2), (-1, -2)
        };
    }
}