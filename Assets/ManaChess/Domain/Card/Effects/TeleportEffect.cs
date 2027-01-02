using System;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Teleport card: moves one of your pieces to an empty square up to two squares away.
    /// 传送卡：把自己一颗棋子移到两格以内的空格。
    /// </summary>
    public sealed class TeleportEffect : ICardEffect
    {
        private const int MaxDistance = 2;

        public string CardId => "teleport";

        public bool CanUse(BoardState board, Team issuer, PieceState user, Position? target)
        {
            if (user == null || target == null)
            {
                return false;
            }

            if (user.Type == PieceType.King)
            {
                return false;
            }

            if (!BoardState.IsInside(target.Value))
            {
                return false;
            }

            if (board.TryGetPieceAt(target.Value, out _))
            {
                return false;
            }

            if (user.Type == PieceType.Pawn && IsLastRow(target.Value))
            {
                return false;
            }
            
            return IsInRange(user.Position, target.Value);
        }

        public void Apply(BoardState board, Team issuer, PieceState user, Position? target)
        {
            board.MovePiece(user, target.Value);
        }

        private static bool IsInRange(Position from, Position to)
        {
            int row = Math.Abs(to.Row - from.Row);
            int col = Math.Abs(to.Col - from.Col);
            
            return row <= MaxDistance && col <= MaxDistance;
        }

        private static bool IsLastRow(Position at)
        {
            return at.Row == 0 || at.Row == BoardState.Size - 1;
        }
    }
}