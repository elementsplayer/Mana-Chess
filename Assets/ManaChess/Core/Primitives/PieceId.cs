using System;

namespace ManaChess.Core
{
    
    /// <summary>
    /// Unique ID of a piece. It never changes, even after moving or promotion
    /// 棋子的唯一编号，移动或升变后都不会改变
    /// </summary>
    
    public readonly struct PieceId : IEquatable<PieceId>
    {
        public int Value { get; }

        public PieceId(int value)
        {
            Value = value;
        }

        public bool Equals(PieceId other)
        {
            return Value == other.Value;
        }

        public override bool Equals(object obj)
        {
            return obj is PieceId other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        public static bool operator ==(PieceId left, PieceId right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(PieceId left, PieceId right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return $"Piece#{Value}";
        }
    }
}