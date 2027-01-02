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
        public const int MaxMana = 4;

        public PieceId Id { get; }
        public Team Team { get; }
        public PieceType Type { get; private set; }
        public Position Position { get; private set; }
        public int Mana { get; private set; }

        public PieceState(PieceId id, PieceType type, Team team, Position position, bool hasMoved, int mana)
        {
            Id = id;
            Type = type;
            Team = team;
            Position = position;
            HasMoved = hasMoved;
            Mana = mana;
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
            return new PieceState(Id, Type, Team, Position, HasMoved, Mana);
        }

        public PieceInfo ToInfo()
        {
            return new PieceInfo(Id, Type, Team, Position, Mana);
        }

        public void AddMana(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            Mana += amount;
            if (Mana > MaxMana)
            {
                Mana = MaxMana;
            }
        }

        public void ClearMana()
        {
            Mana = 0;
        }
    }
}