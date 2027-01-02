using System;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that a hand keeps its cards in order and refuses more than its capacity.
    /// 测试手牌会照顺序保存卡牌，并拒绝超过上限的卡。
    /// </summary>
    public class HandInventoryTests
    {
        private static readonly CardData Freeze =
            new CardData("freeze", "Freeze", CardType.Ability, Rarity.Common);
        private static readonly CardData Swap =
            new CardData("swap", "Swap", CardType.Ability, Rarity.Common);

        [Test]
        public void TryAdd_EmptyHand_AddsCard()
        {
            var hand = new HandInventory(2);

            bool added = hand.TryAdd(Freeze);

            Assert.IsTrue(added);
            Assert.AreEqual(1, hand.Cards.Count);
            Assert.AreSame(Freeze, hand.Cards[0]);
        }
        
        [Test]
        public void TryAdd_FullHand_ReturnsFalseAndKeepsCards()
        {
            var hand = new HandInventory(1);

            bool addedFreeze = hand.TryAdd(Freeze);
            bool addedSwap = hand.TryAdd(Swap);

            Assert.IsTrue(addedFreeze);
            Assert.IsFalse(addedSwap);
            
            Assert.AreEqual(1, hand.Cards.Count);
            Assert.AreSame(Freeze, hand.Cards[0]);
        }
        
        [Test]
        public void TryAdd_SameCardTwice_KeepsBoth()
        {
            var hand = new HandInventory(2);

            bool addedFreeze = hand.TryAdd(Freeze);
            bool addedFreeze2 = hand.TryAdd(Freeze);

            Assert.IsTrue(addedFreeze);
            Assert.IsTrue(addedFreeze2);
            
            Assert.AreEqual(2, hand.Cards.Count);
        }
        
        [Test]
        public void TryAdd_Null_Throws()
        {
            var hand = new HandInventory(1);
            
            Assert.Throws<ArgumentNullException>(() => hand.TryAdd(null));
        }
        
        [Test]
        public void IsFull_LastSlotFilled_BecomesTrue()
        {
            var hand = new HandInventory(2);

            hand.TryAdd(Freeze);
            Assert.IsFalse(hand.IsFull);

            hand.TryAdd(Swap);
            Assert.IsTrue(hand.IsFull);
        }
        
        [Test]
        public void Constructor_NegativeCapacity_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new HandInventory(-1));
        }
        
        [Test]
        public void TryAdd_ZeroCapacity_ReturnsFalse()
        {
            var hand = new HandInventory(0);
            
            Assert.IsFalse(hand.TryAdd(Freeze));
            Assert.AreEqual(0, hand.Cards.Count);
            Assert.IsTrue(hand.IsFull);
        }

        [Test]
        public void TryRemove_CardInHand_RemovesIt()
        {
            var hand = new HandInventory(2);
            
            hand.TryAdd(Freeze);
            hand.TryAdd(Swap);
            
            Assert.IsTrue(hand.TryRemove("freeze", out CardData card));
            Assert.AreSame(card, Freeze);
            Assert.AreSame(hand.Cards[0], Swap);
            Assert.AreEqual(1, hand.Cards.Count);
        }

        [Test]
        public void TryRemove_SameCardTwice_RemovesOnlyOne()
        {
            var hand = new HandInventory(2);
            
            hand.TryAdd(Freeze);
            hand.TryAdd(Freeze);
            
            Assert.IsTrue(hand.TryRemove("freeze", out _));
            
            Assert.AreEqual(1, hand.Cards.Count);
        }

        [Test]
        public void TryRemove_CardNotInHand_ReturnsFalseAndKeepsCards()
        {
            var hand = new HandInventory(1);
            
            hand.TryAdd(Freeze);
            
            Assert.IsFalse(hand.TryRemove("swap", out _));
            
            Assert.AreEqual(1, hand.Cards.Count);
        }
    }
}