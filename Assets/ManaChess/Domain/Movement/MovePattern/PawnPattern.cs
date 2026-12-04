using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Pawn moves: one step forward, two from the start row, and diagonal captures. Promotion and en passant come later.
    /// 兵的走法：前进一格、在起点可走两格、斜前方吃子。升变与吃过路兵之后再加。
    /// </summary>
    public sealed class PawnPattern : IMovePattern
    {
        private const int WhiteStartRow = 1;
        private const int BlackStartRow = 6;

        public IEnumerable<Move> Generate(Position from, Team team, BoardState board)
        {
            var moves = new List<Move>();
            int forward = ForwardOf(team);

            Position oneStep = from.Offset(forward, 0);
            if (BoardState.IsInside(oneStep) && !board.TryGetPieceAt(oneStep, out _))
            {
                moves.Add(new Move(from, oneStep, MoveKind.Normal));

                Position twoSteps = from.Offset(forward * 2, 0);
                if (from.Row == StartRowOf(team) && !board.TryGetPieceAt(twoSteps, out _))
                {
                    moves.Add(new Move(from, twoSteps, MoveKind.Normal));
                }
            }
            AddCaptureIfEnemy(moves, from, from.Offset(forward, -1), team, board);
            AddCaptureIfEnemy(moves, from, from.Offset(forward, 1), team, board);

            return moves;
        }
        

        private static int ForwardOf(Team team)
        {
            return team == Team.White ? 1 : -1;
        }

        private static int StartRowOf(Team team)
        {
            return team == Team.White ? WhiteStartRow : BlackStartRow;
        }

        private static void AddCaptureIfEnemy(List<Move> moves, Position from, Position target, Team team, BoardState board)
        {
            if (!BoardState.IsInside(target))
            {
                return;
            }

            if (!board.TryGetPieceAt(target, out PieceState piece))
            {
                return;
            }

            if (piece.Team != team)
            {
                moves.Add(new Move(from, target, MoveKind.Capture));
            }
        }
    }
}