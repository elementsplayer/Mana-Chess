using System;
using ManaChess.Core;

namespace ManaChess.Composition
{
    /// <summary>
    /// One piece to place on the debug board, edited in the Inspector.
    /// 除错棋盘上要摆放的一颗棋子，在 Inspector 里编辑。
    /// </summary>
    [Serializable]
    public struct PiecePlacement
    {
        public PieceType Type;
        public Team Team;
        public string Square;
    }
}