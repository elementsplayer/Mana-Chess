using System;
using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Holds both players' hands and puts drawn cards into them.
    /// 管理双方的手牌，并把抽到的卡放进手里。
    /// </summary>
    public sealed class CardTable
    {
        private const int OpeningCommonCount = 3;
        private const int OpeningRareCount = 2;

        private readonly CardDrawService drawService;
        private readonly Dictionary<Team, HandInventory> abilityHands = new Dictionary<Team, HandInventory>();
        private readonly Dictionary<Team, HandInventory> tacticHands = new Dictionary<Team, HandInventory>();

        // Exp: I'm team white, I have these cards, xx, yy, dd....
        public CardTable(CardDrawService drawService)
        {
            if (drawService == null)
            {
                throw new ArgumentNullException(nameof(drawService));
            }
            this.drawService = drawService;
            
            abilityHands[Team.White] = new HandInventory(HandInventory.AbilityCapacity);
            abilityHands[Team.Black] = new HandInventory(HandInventory.AbilityCapacity);
            
            tacticHands[Team.White] = new HandInventory(HandInventory.TacticCapacity);
            tacticHands[Team.Black] = new HandInventory(HandInventory.TacticCapacity);
        }

        public HandInventory AbilityHandOf(Team team)
        {
            return abilityHands[team];
        }

        public HandInventory TacticHandOf(Team team)
        {
            return tacticHands[team];
        }

        public void DealOpeningHands()
        {
            DealTo(Team.White);
            DealTo(Team.Black);
        }

        public bool TryDrawAbility(Team team, out CardData card)
        {
            card = null;
            
            if (AbilityHandOf(team).IsFull)
            {
                return false;
            }
            
            card = drawService.DrawAbility();
            return AbilityHandOf(team).TryAdd(card);
        }

        public bool TryGiveTactic(Team owner, PieceType capturedType, out CardData card)
        {
            card = null;
            
            if (TacticHandOf(owner).IsFull)
            {
                return false;
            }

            Rarity rarity = CardRules.TacticRarityFor(capturedType);
            card = drawService.Draw(CardType.Tactic, rarity);
            return TacticHandOf(owner).TryAdd(card);
        }

        private void DealTo(Team team)
        {
            DealCards(team, Rarity.Common, OpeningCommonCount);
            DealCards(team, Rarity.Rare, OpeningRareCount);
        }

        private void DealCards(Team team, Rarity rarity, int count)
        {
            for (int i = 0; i < count; i++)
            {
                CardData card = drawService.Draw(CardType.Ability, rarity);
                HandInventory hand = AbilityHandOf(team);
                
                if(!hand.TryAdd(card))
                {
                    throw new InvalidOperationException("Opening hand is larger than the hand limit");
                }
            }
        }
    }
}