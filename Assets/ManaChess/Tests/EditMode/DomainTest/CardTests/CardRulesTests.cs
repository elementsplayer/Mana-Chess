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