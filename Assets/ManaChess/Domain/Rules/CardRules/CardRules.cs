using System;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Decides which card rarities a piece can use and which tactic card its loss gives.
    /// 决定棋子能用哪些等级的卡，以及它被吃时给哪个等级的战术卡。
    /// </summary>
    public static class CardRules
    {
        public static bool CanUse(PieceType pieceType, Rarity rarity)
        {
            switch (pieceType)
            {
                case PieceType.Pawn:
                    return rarity == Rarity.Common;
                
                case PieceType.Knight:
                case PieceType.Bishop:
                    return rarity == Rarity.Common || rarity == Rarity.Rare;
                
                case PieceType.Rook:
                    return rarity == Rarity.Rare || rarity == Rarity.Epic;
                
                case PieceType.Queen:
                case PieceType.King:
                    return rarity == Rarity.Rare || rarity == Rarity.Epic || rarity == Rarity.Legendary;
                
                default:
                    throw new ArgumentOutOfRangeException(nameof(pieceType));
            }
        }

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