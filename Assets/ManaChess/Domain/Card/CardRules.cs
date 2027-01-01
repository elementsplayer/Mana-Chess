using System;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Decides which rarity of tactic card a captured piece gives its owner.
    /// 决定棋子被吃时，失主得到哪个等级的战术卡。
    /// </summary>
    public static class CardRules
    {
        public static Rarity TacticRarityFor(PieceType capturedType)
        {
            switch (capturedType)
            {
                case PieceType.Pawn:
                    return Rarity.Common;
                
                case PieceType.Knight:
                case PieceType.Bishop:
                    return Rarity.Rare;
                
                case PieceType.Rook:
                    return Rarity.Epic;
                
                case PieceType.Queen:
                    return Rarity.Legendary;
                
                default:
                    throw new ArgumentOutOfRangeException(nameof(capturedType));
            }
        }
    }
}