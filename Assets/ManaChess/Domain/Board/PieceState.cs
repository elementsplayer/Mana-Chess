using System;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// A mutable piece used inside the engine. Other modules only see it as PieceInfo.
    /// 引擎内部使用的可变棋子，其他模块只能透过 PieceInfo 看到它。
    /// </summary>
    public sealed class PieceState
    {
        public bool HasMoved { get; private set; }
        private const int InitialMana = 0;

        public PieceId Id { get; }
        public Team Team { get; }
        public PieceType Type { get; private set; }
        public Position Position { get; private set; }

        public PieceState(PieceId id, PieceType type, Team team, Position position, bool hasMoved)
        {
            Id = id;
            Type = type;
            Team = team;
            Position = position;
            HasMoved = hasMoved;
        }

        public void MoveTo(Position to)
        {
            Position = to;
            HasMoved = true;
        }

        public void Promote(PieceType newType)
        {
            if (Type != PieceType.Pawn)
            {
                throw new InvalidOperationException($"{Id} is a {Type}; only pawns can promote");
            }

            if (newType is not (PieceType.Rook or PieceType.Queen or PieceType.Bishop or PieceType.Knight))
            {
                throw new ArgumentException($"Cannot promote to {newType}", nameof(newType));
            }

            Type = newType;
        }

        public PieceState Copy()
        {
            return new PieceState(Id, Type, Team, Position, HasMoved);
        }

        public PieceInfo ToInfo()
        {
            return new PieceInfo(Id, Type, Team, Position, InitialMana);
        }
    }
}