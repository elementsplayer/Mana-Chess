using System.Collections.Generic;
using System.Linq;
using ManaChess.Core;
using ManaChess.Domain;


namespace ManaChess.Tests.EditMode
{
    public static class MoveTestHelpers
    {
        public static List<Move> GenerateMoves(IMovePattern pattern, BoardState board, Position from, Team team)
        {
            return pattern.Generate(from, team, board).ToList();
        }

        public static bool HasMoveTo(List<Move> moves, Position to)
        {
            return moves.Any(move => move.To == to);
        }

        public static Move GetMoveTo(List<Move> moves, Position to)
        {
            return moves.Single(move => move.To == to);
        }
    }
}