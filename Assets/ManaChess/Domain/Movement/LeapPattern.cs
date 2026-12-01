using System;
using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Jumps straight to each fixed offset, ignoring pieces in between. Used by the knight.
    /// 直接跳到每个固定的偏移位置，不受中间棋子影响，马使用。
    /// </summary>
    public sealed class LeapPattern : IMovePattern
    {
        private readonly IReadOnlyList<(int Row, int Col)> offsets;

        public LeapPattern(IReadOnlyList<(int Row, int Col)> offsets)
        { 
            this.offsets = offsets ?? throw new ArgumentNullException(nameof(offsets));
        }

        public IEnumerable<Move> Generate(Position from, Team team, BoardState board)
        {
            var moves = new List<Move>();
            foreach ((int Row, int Col) offset in offsets)
            {
                Position target = from.Offset(offset.Row, offset.Col);
                if (!BoardState.IsInside(target))
                {
                    continue;
                }

                if (!board.TryGetPieceAt(target, out PieceState piece))
                {
                    moves.Add(new Move(from, target, MoveKind.Normal));
                    continue;
                }

                if (piece.Team != team)
                {
                    moves.Add(new Move(from, target, MoveKind.Capture));
                }
            }
            return moves;
        }
    }
}