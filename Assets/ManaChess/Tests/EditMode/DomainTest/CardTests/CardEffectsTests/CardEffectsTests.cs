using System;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that only the enabled cards can be found by id.
    /// 测试只有开启的卡才能用 id 查到。
    /// </summary>
    public class CardEffectsTests
    {
        [Test]
        public void TryGet_EnabledCard_ReturnsItsEffect()
        {
            var teleport = new FakeEffect("teleport");
            var effects = new CardEffects(teleport, new FakeEffect("swap"));

            bool found = effects.TryGet("teleport", out ICardEffect effect);

            Assert.IsTrue(found);
            Assert.AreSame(teleport, effect);
        }

        [Test]
        public void TryGet_CardNotEnabled_ReturnsFalse()
        {
            var effects = new CardEffects(new FakeEffect("swap"));
            
            bool found = effects.TryGet("teleport", out _);
            
            Assert.IsFalse(found);
        }

        [Test]
        public void Constructor_SameCardTwice_Throws()
        {
            Assert.Throws<ArgumentException>(() => new CardEffects(
                new FakeEffect("swap"), new FakeEffect("swap")));
        }

        private sealed class FakeEffect : ICardEffect
        {
            public string CardId { get; }

            public FakeEffect(string cardId)
            {
                CardId = cardId;
            }

            public bool CanUse(BoardState board, Team issuer, PieceState user, Position? target)
            {
                return true;
            }

            public void Apply(BoardState board, Team issuer, PieceState user, Position? target)
            {
            }
        }
    }
}