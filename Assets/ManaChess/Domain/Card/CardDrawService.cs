using System;
using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Draws a random card: rolls the rarity by chance, then picks a card of that rarity.
    /// 随机抽一张卡：先按机率决定等级，再从该等级里选一张。
    /// </summary>
    public sealed class CardDrawService
    {
        private const int CommonChance = 50;
        private const int RareChance = 30;
        private const int EpicChance = 15;
        private const int LegendaryChance = 5;
        private const int TotalChance = CommonChance + RareChance + EpicChance + LegendaryChance;

        private readonly IRandomSource random;

        public CardDrawService(IRandomSource random)
        {
            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }
            
            this.random = random;
        }

        
        // draw a card random from card pool
        public CardData DrawAbility()
        {
            Rarity rarity = RollRarity();
            return Draw(CardType.Ability, rarity);
        }
        
        public CardData Draw(CardType type, Rarity rarity)
        { 
            IReadOnlyList<CardData> cards = CardCatalog.GetCards(type, rarity);
            int index = random.Next(cards.Count);
            return cards[index];
        }
        
        private Rarity RollRarity()
        {
            switch (random.Next(TotalChance))
            {
                case < CommonChance:
                    return Rarity.Common;

                case < CommonChance + RareChance:
                    return Rarity.Rare;

                case < CommonChance + RareChance + EpicChance:
                    return Rarity.Epic;

                default:
                    return Rarity.Legendary;
            }
        }
    }
}