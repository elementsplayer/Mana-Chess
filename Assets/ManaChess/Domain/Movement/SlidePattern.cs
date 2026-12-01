using System;
using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Moves along each direction until blocked, up to a maximum distance. Used by rook, bishop, queen and king.
    /// 沿每个方向滑行直到被挡住或到达最大距离，车、象、后、王使用。
    /// </summary>
    public sealed class SlidePattern : IMovePattern
    {
        public const int Unlimited = BoardState.Size - 1;

        private readonly IReadOnlyList<(int Row, int Col)> directions;
        private readonly int maxDistance;

        public SlidePattern(IReadOnlyList<(int Row, int Col)> directions, int maxDistance)
        {
            if (maxDistance < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxDistance));
            }
            
            this.directions = directions ?? throw new ArgumentNullException(nameof(directions));
            this.maxDistance = maxDistance;
        }

        public IEnumerable<Move> Generate(Position from, Team team, BoardState board)
        {
            var moves = new List<Move>();
            foreach ((int row, int col) direction in directions)
            {
                for (int distance = 1; distance <= maxDistance; distance++)
                {
                    Position target = from.Offset(
                        direction.row * distance, direction.col * distance);
                    if (!BoardState.IsInside(target))
                    {
                        break;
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
                    break;
                }
            }
            return moves;
        }
    }
}