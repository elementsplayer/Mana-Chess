using System;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that a card keeps its data and rejects a missing id or name.
    /// 测试卡牌会保存自己的资料，并拒绝空的编号或名字。
    /// </summary>
    public class CardDataTests
    {
        [Test]
        public void Constructor_ValidValues_KeepsAll()
        {
            var card = new CardData("teleport", "Teleport", CardType.Ability, Rarity.Rare);

            Assert.AreEqual("teleport", card.Id);
            Assert.AreEqual("Teleport", card.Name);
            Assert.AreEqual(CardType.Ability, card.Type);
            Assert.AreEqual(Rarity.Rare, card.Rarity);
        }

        [Test]
        public void Constructor_TacticCard_KeepsTypeAndRarity()
        {
            var card = new CardData("revive", "Revive", CardType.Tactic, Rarity.Legendary);

            Assert.AreEqual("teleport", card.Id);
            Assert.AreEqual("Teleport", card.Name);
            Assert.AreEqual(CardType.Tactic, card.Type);
            Assert.AreEqual(Rarity.Legendary, card.Rarity);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase(" ")]
        public void Constructor_MissingId_Throws(string id)
        {
            Assert.Throws<ArgumentException>(() => new CardData(id, "Revive", CardType.Tactic, Rarity.Legendary));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase(" ")]
        public void Constructor_MissingName_Throws(string name)
        {
            Assert.Throws<ArgumentException>(() => new CardData("revive", name, CardType.Tactic, Rarity.Legendary));
        }
    }
}