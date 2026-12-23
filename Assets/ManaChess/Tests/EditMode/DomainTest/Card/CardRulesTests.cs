using System;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests which card rarities each piece can use and which tactic card its loss gives.
    /// 测试每种棋子能用哪些等级的卡，以及被吃时给哪个等级的战术卡。
    /// </summary>
    public class CardRulesTests
    {
        [TestCase(Rarity.Common, true)]
        [TestCase(Rarity.Rare, false)]
        [TestCase(Rarity.Epic, false)]
        [TestCase(Rarity.Legendary, false)]
        public void CanUse_Pawn_OnlyCommon(Rarity rarity, bool expected)
        {
            bool canUse = CardRules.CanUse(PieceType.Pawn, rarity);

            Assert.AreEqual(expected, canUse);
        }

        [TestCase(Rarity.Common, true)]
        [TestCase(Rarity.Rare, true)]
        [TestCase(Rarity.Epic, false)]
        [TestCase(Rarity.Legendary, false)]
        public void CanUse_KnightAndBishop_CommonAndRare(Rarity rarity, bool expected)
        {
            bool knightCanUse = CardRules.CanUse(PieceType.Knight, rarity);
            bool bishopCanUse = CardRules.CanUse(PieceType.Bishop, rarity);
            
            Assert.AreEqual(expected, knightCanUse, "Knight");
            Assert.AreEqual(expected, bishopCanUse, "Bishop");
        }
        
        [TestCase(Rarity.Common, false)]
        [TestCase(Rarity.Rare, true)]
        [TestCase(Rarity.Epic, true)]
        [TestCase(Rarity.Legendary, false)]
        public void CanUse_Rook_RareAndEpic(Rarity rarity, bool expected)
        {
            bool canUse = CardRules.CanUse(PieceType.Rook, rarity);
            
            Assert.AreEqual(expected, canUse);
        }
        
        [TestCase(Rarity.Common, false)]
        [TestCase(Rarity.Rare, true)]
        [TestCase(Rarity.Epic, true)]
        [TestCase(Rarity.Legendary, true)]
        public void CanUse_QueenAndKing_RareAndAbove(Rarity rarity, bool expected)
        {
            bool queenCanUse = CardRules.CanUse(PieceType.Queen, rarity);
            bool kingCanUse = CardRules.CanUse(PieceType.King, rarity);
            
            Assert.AreEqual(expected, queenCanUse, "Queen");
            Assert.AreEqual(expected, kingCanUse, "King");
        }
        
        [TestCase(PieceType.Pawn, Rarity.Common)]
        [TestCase(PieceType.Rook, Rarity.Epic)]
        [TestCase(PieceType.Knight, Rarity.Rare)]
        [TestCase(PieceType.Bishop, Rarity.Rare)]
        [TestCase(PieceType.Queen, Rarity.Legendary)]
        public void TacticRarityFor_CapturedPiece_ReturnsRarity(PieceType capturedType, Rarity expected)
        {
            Rarity rarity = CardRules.TacticRarityFor(capturedType);
            
            Assert.AreEqual(expected, rarity);
        }
        
        [Test]
        public void TacticRarityFor_King_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CardRules.TacticRarityFor(PieceType.King));
        }
    }
}