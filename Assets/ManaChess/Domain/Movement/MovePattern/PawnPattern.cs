using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Pawn moves: forward one or two, diagonal captures, promotion, and en passant.
    /// 兵的走法：前进一格或两格、斜吃、升变、吃过路兵。
    /// </summary>
    public sealed class PawnPattern : IMovePattern
    {
        private const int WhiteStartRow = 1;
        private const int BlackStartRow = 6;
        private const int WhitePromotionRow = BoardState.Size - 1;
        private const int BlackPromotionRow = 0;
        private const int WhiteEnPassantRow = 4;
        private const int BlackEnPassantRow = 3;
        
        private static readonly PieceType[] PromotionChoices =
        {
            PieceType.Queen, PieceType.Rook, PieceType.Bishop, PieceType.Knight
        };

        public IEnumerable<Move> Generate(Position from, Team team, BoardState board)
        {
            var moves = new List<Move>();
            int forward = ForwardOf(team);

            Position oneStep = from.Offset(forward, 0);
            if (BoardState.IsInside(oneStep) && !board.TryGetPieceAt(oneStep, out _))
            {
                AddPawnMove(moves, from, oneStep, MoveKind.Normal, team);

                Position twoSteps = from.Offset(forward * 2, 0);
                if (from.Row == StartRowOf(team) && !board.TryGetPieceAt(twoSteps, out _))
                {
                    AddPawnMove(moves, from, twoSteps, MoveKind.Normal, team);
                }
            }
            AddCaptureIfEnemy(moves, from, from.Offset(forward, -1), team, board);
            AddCaptureIfEnemy(moves, from, from.Offset(forward, 1), team, board);
            AddEnPassantIfAvailable(moves, from, from.Offset(forward, -1), team, board);
            AddEnPassantIfAvailable(moves, from, from.Offset(forward, 1), team, board);

            return moves;
        }
        

        public static int ForwardOf(Team team)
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
                AddPawnMove(moves, from, target, MoveKind.Capture, team);
            }
        }

        private static int PromotionRowOf(Team team)
        {
            return team == Team.White ? WhitePromotionRow : BlackPromotionRow;
        }

        private static void AddPawnMove(List<Move> moves, Position from, Position to, MoveKind kind, Team team)
        {
            if (to.Row != PromotionRowOf(team))
            {
                moves.Add(new Move(from, to, kind));
                return;
            }

            foreach (PieceType choice in PromotionChoices)
            {
                moves.Add(new Move(from, to, kind, choice));
            }
        }

        private static int EnPassantRowOf(Team team)
        {
            return team == Team.White ? WhiteEnPassantRow : BlackEnPassantRow;
        }
        
        private static void AddEnPassantIfAvailable(List<Move> moves, Position from, Position target, Team team, BoardState board)
        {
            if (from.Row != EnPassantRowOf(team))
            {
                return;
            }
            
            if (board.EnPassantTarget != target)
            {
                return;
            }

            // a card may have put a piece here
            if (board.TryGetPieceAt(target, out _))
            {
                return;
            }
            
            Position capturedAt = new Position(from.Row, target.Col);
            if (!board.TryGetPieceAt(capturedAt, out PieceState victim)
                || victim.Team == team
                || victim.Type != PieceType.Pawn)
            {
                return;
            }
            moves.Add(new Move(from, target, MoveKind.EnPassant));
        }
    }
}