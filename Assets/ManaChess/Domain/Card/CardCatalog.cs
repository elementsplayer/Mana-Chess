using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// The fixed list of every card in the game, searchable by type and rarity.
    /// 游戏中所有卡牌的固定清单，可按类型和等级查询。
    /// </summary>
    public static class CardCatalog
    {
        public static IReadOnlyList<CardData> All { get; } = new List<CardData>
        {
            new CardData("freeze", "Freeze", CardType.Ability, Rarity.Common),
            new CardData("walk_by", "Walk By", CardType.Ability, Rarity.Common),
            new CardData("swap", "Swap", CardType.Ability, Rarity.Rare),
            new CardData("teleport", "Teleport", CardType.Ability, Rarity.Rare),
            new CardData("mimic", "Mimic", CardType.Ability, Rarity.Rare),
            new CardData("undead", "Undead", CardType.Ability, Rarity.Epic),
            new CardData("stun", "Stun", CardType.Ability, Rarity.Epic),
            new CardData("promote", "Promote", CardType.Ability, Rarity.Epic),
            new CardData("extra_move", "Extra Move", CardType.Ability, Rarity.Legendary),
            new CardData("time_rewind", "Time Rewind", CardType.Ability, Rarity.Legendary),
            
            new CardData("stone_wall", "Stone Wall", CardType.Tactic, Rarity.Common),
            new CardData("mana_rain", "Mana Rain", CardType.Tactic, Rarity.Common),
            new CardData("mana_tax", "Mana Tax", CardType.Tactic, Rarity.Rare),
            new CardData("swampland", "Swampland", CardType.Tactic, Rarity.Rare),
            new CardData("peace_deal", "Peace Deal", CardType.Tactic, Rarity.Rare),
            new CardData("meteorite", "Meteorite", CardType.Tactic, Rarity.Epic),
            new CardData("anti_magic", "Anti Magic", CardType.Tactic, Rarity.Epic),
            new CardData("free_ability", "Free Ability", CardType.Tactic, Rarity.Epic),
            new CardData("revive", "Revive", CardType.Tactic, Rarity.Legendary),
            new CardData("arise", "Arise", CardType.Tactic, Rarity.Legendary),
        };

        
        public static IReadOnlyList<CardData> GetCards(CardType type, Rarity rarity)
        {
            List<CardData> cardData = new List<CardData>();
            foreach (CardData cards in All)
            {
                if (cards.Type == type && cards.Rarity == rarity)
                {
                    cardData.Add(cards);
                }
            }
            return cardData;
        }
    }
}