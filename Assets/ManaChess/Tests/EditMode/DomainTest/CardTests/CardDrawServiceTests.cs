using System;
using System.Collections.Generic;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that draws follow the rarity chances and the random numbers.
    /// 测试抽卡会照等级机率和随机数字决定结果。
    /// </summary>
    public class CardDrawServiceTests
    {
        [Test]
        public void Draw_RandomIndex_PicksThatCard()
        {
            IReadOnlyList<CardData> rareCards = CardCatalog.GetCards(CardType.Ability, Rarity.Rare);
            var service = new CardDrawService(new FakeRandom(1));

            CardData card = service.Draw(CardType.Ability, Rarity.Rare);

            Assert.AreSame(rareCards[1], card);
        }

        [TestCase(0, Rarity.Common)]
        [TestCase(49, Rarity.Common)]
        [TestCase(50, Rarity.Rare)]
        [TestCase(79, Rarity.Rare)]
        [TestCase(80, Rarity.Epic)]
        [TestCase(94, Rarity.Epic)]
        [TestCase(95, Rarity.Legendary)]
        [TestCase(99, Rarity.Legendary)]
        public void DrawAbility_Roll_DecidesRarity(int roll, Rarity expected)
        {
            var service = new CardDrawService(new FakeRandom(roll, 0));

            CardData card = service.DrawAbility();

            Assert.AreEqual(expected, card.Rarity);
            Assert.AreEqual(CardType.Ability, card.Type);
        }

        [Test]
        public void Draw_Tactic_ReturnsTacticCard()
        {
            var service = new CardDrawService(new FakeRandom(0));

            CardData card = service.Draw(CardType.Tactic, Rarity.Epic);

            Assert.AreEqual(CardType.Tactic, card.Type);
            Assert.AreEqual(Rarity.Epic, card.Rarity);
        }

        [Test]
        public void Constructor_NullRandom_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new CardDrawService(null));
        }
    }
}