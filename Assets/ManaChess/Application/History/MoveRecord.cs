using System;
using ManaChess.Core;

namespace ManaChess.Application
{
    /// <summary>
    /// One executed move in the game history; can be turned back into the command that produced it.
    /// 对局纪录中已执行的一步；可以还原成产生它的指令。
    /// </summary>
    public readonly struct MoveRecord
    {
        public int Ply { get; }
        public Team Mover { get; }
        public PieceId PieceId { get; }
        public Move Move { get; }

        public int MoveNumber => (Ply + 1) / 2;

        public MoveRecord(int ply, Team mover, PieceId pieceId, Move move)
        {
            if (ply < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(ply));
            }
            Ply = ply;
            Mover = mover;
            PieceId = pieceId;
            Move = move;
        }

        public MoveCommand ToCommand()
        {
            return new MoveCommand(Mover, PieceId, Move.To, Move.PromoteTo);
        }
    }
}