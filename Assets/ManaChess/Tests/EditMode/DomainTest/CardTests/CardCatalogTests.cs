using System.Collections.Generic;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that the catalog has cards for every draw and finds them correctly.
    /// 测试卡表在每种抽卡情况下都有卡，而且查询结果正确。
    /// </summary>
    public class CardCatalogTests
    {
        [TestCase (CardType.Ability, Rarity.Common)]
        [TestCase (CardType.Ability, Rarity.Rare)]
        [TestCase (CardType.Ability, Rarity.Epic)]
        [TestCase (CardType.Ability, Rarity.Legendary)]
        [TestCase (CardType.Tactic, Rarity.Common)]
        [TestCase (CardType.Tactic, Rarity.Rare)]
        [TestCase (CardType.Tactic, Rarity.Epic)]
        [TestCase (CardType.Tactic, Rarity.Legendary)]
        public void GetCards_EveryTypeAndRarity_HasCards(CardType cardType, Rarity rarity)
        {
            IReadOnlyList<CardData> cards = CardCatalog.GetCards(cardType, rarity);

            Assert.IsTrue(cards.Count > 0);
            foreach (CardData card in cards)
            {
                Assert.AreEqual(cardType, card.Type, card.Id);
                Assert.AreEqual(rarity, card.Rarity, card.Id);
            }
        }
        
        [Test]
        public void All_IdsAndNames_AreUnique()
        {
            IReadOnlyList<CardData> cards = CardCatalog.All;

            Assert.IsTrue(cards.Count > 0);
            
            HashSet<string> cardIds = new HashSet<string>();
            HashSet<string> cardNames = new HashSet<string>();
            foreach (CardData card in cards)
            {
                Assert.IsTrue(cardIds.Add(card.Id), $"Duplicate id: {card.Id}");
                Assert.IsTrue(cardNames.Add(card.Name), $"Duplicate name: {card.Name}");
            }
        }
        
        [Test]
        public void All_ReadTwice_ReturnsSameList()
        {
            IReadOnlyList<CardData> first = CardCatalog.All;
            IReadOnlyList<CardData> second = CardCatalog.All;

            Assert.AreSame(first, second);
        }
    }
}