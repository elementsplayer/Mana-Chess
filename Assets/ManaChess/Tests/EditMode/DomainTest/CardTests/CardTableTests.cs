using System;
using System.Collections.Generic;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that opening hands, ability draws and tactic cards go to the right player.
    /// 测试开局手牌、抽能力卡和战术卡都会给到正确的玩家。
    /// </summary>
    public class CardTableTests
    {
        private static readonly CardData Freeze =
            new CardData("freeze", "Freeze", CardType.Ability, Rarity.Common);

        [Test]
        public void DealOpeningHands_WhiteFirst_ThenBlack()
        {
            IReadOnlyList<CardData> commonCards = CardCatalog.GetCards(CardType.Ability, Rarity.Common);
            CardTable table = NewTable(0, 0, 0, 0, 0, 1, 1, 1, 1, 1);

            table.DealOpeningHands();

            IReadOnlyList<CardData> white = table.AbilityHandOf(Team.White).Cards;
            IReadOnlyList<CardData> black = table.AbilityHandOf(Team.Black).Cards;
            
            Assert.AreSame(commonCards[0], white[0]);
            Assert.AreSame(commonCards[1], black[0]);
        }

        [Test]
        public void DealOpeningHands_EachTeam_ThreeCommonTwoRare()
        {
            CardTable table = NewTable(0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
            
            table.DealOpeningHands();
            
            IReadOnlyList<CardData> white = table.AbilityHandOf(Team.White).Cards;
            IReadOnlyList<CardData> black = table.AbilityHandOf(Team.Black).Cards;
            
            Assert.AreEqual(5, white.Count);
            Assert.AreEqual(5, black.Count);

            for (int i = 0; i < 3; i++)
            {
                Assert.AreEqual(Rarity.Common, white[i].Rarity, $"{i}");
                Assert.AreEqual(Rarity.Common, black[i].Rarity, $"{i}");
            }

            for (int j = 3; j < 5; j++)
            {
                Assert.AreEqual(Rarity.Rare, white[j].Rarity, $"{j}");
                Assert.AreEqual(Rarity.Rare, black[j].Rarity, $"{j}");
            }
        }
        
        [Test]
        public void TryDrawAbility_HasSpace_AddsToThatTeam()
        {
            CardTable table = NewTable(50, 0);
            
            bool drawn = table.TryDrawAbility(Team.White, out CardData card);
            
            IReadOnlyList<CardData> white = table.AbilityHandOf(Team.White).Cards;
            IReadOnlyList<CardData> black = table.AbilityHandOf(Team.Black).Cards;
            
            Assert.IsTrue(drawn);
            Assert.AreEqual(1, white.Count);
            Assert.AreEqual(0, black.Count);
            Assert.AreSame(white[0], card);
        }
        
        [Test]
        public void TryDrawAbility_FullHand_DrawsNothing()
        {
            CardTable table = NewTable();
            HandInventory whiteHand = table.AbilityHandOf(Team.White);

            while (!whiteHand.IsFull)
            {
                whiteHand.TryAdd(Freeze);
            }
            
            bool drawn = table.TryDrawAbility(Team.White, out CardData card);
            
            IReadOnlyList<CardData> white = whiteHand.Cards;
            
            Assert.IsFalse(drawn);
            Assert.IsNull(card);
            Assert.AreEqual(7, white.Count);
        }

        [Test]
        public void TryGiveTactic_FullHand_GivesNothing()
        {
            CardTable table = NewTable();
            HandInventory blackHand = table.TacticHandOf(Team.Black);

            while (!blackHand.IsFull)
            {
                blackHand.TryAdd(Freeze);
            }

            bool drawn = table.TryGiveTactic(Team.Black, PieceType.Rook, out CardData card);
            
            IReadOnlyList<CardData> black = blackHand.Cards;
            
            Assert.IsFalse(drawn);
            Assert.IsNull(card);
            Assert.AreEqual(3, black.Count);
        }
        
        [Test]
        public void TryGiveTactic_RookCaptured_OwnerGetsEpic()
        {
            CardTable table = NewTable(0);
            
            bool drawn = table.TryGiveTactic(Team.Black, PieceType.Rook, out CardData card);
            
            IReadOnlyList<CardData> white = table.TacticHandOf(Team.White).Cards;
            IReadOnlyList<CardData> black = table.TacticHandOf(Team.Black).Cards;
            
            Assert.IsTrue(drawn);
            Assert.AreEqual(Rarity.Epic, card.Rarity);
            Assert.AreEqual(CardType.Tactic, card.Type);
            
            Assert.AreEqual(0, white.Count);
            Assert.AreEqual(1, black.Count);
        }
        
        [Test]
        public void Constructor_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new CardTable(null));
        }

        private static CardTable NewTable(params int[] numbers)
        {
            return new CardTable(new CardDrawService(new FakeRandom(numbers)));
        }
    }
}