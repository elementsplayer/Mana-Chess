using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that every card in the catalog has an effect, made or placeholder.
    /// 测试目录里的每张卡都有效果，做好的或空白的都算。
    /// </summary>
    public class DefaultCardEffectsTests
    {
        [Test]
        public void Create_EveryCatalogCard_HasAnEffect()
        {
            CardEffects effects = DefaultCardEffects.Create();

            foreach (CardData card in CardCatalog.All)
            {
                Assert.IsTrue(effects.TryGet(card.Id, out _), $"{card.Id} has no effect");
            }
        }

        [Test]
        public void Create_Teleport_IsTheRealEffect()
        {
            CardEffects effects = DefaultCardEffects.Create();

            Assert.IsTrue(effects.TryGet("teleport", out ICardEffect effect));

            Assert.IsTrue(effect is TeleportEffect);
        }
    }
}