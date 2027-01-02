using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace ManaChess.Domain
{
    /// <summary>
    /// One player's cards of one type; refuses new cards when full.
    /// 一位玩家手上的一种卡；满了就不再收新卡。
    /// </summary>
    public sealed class HandInventory
    {
        public const int AbilityCapacity = 7;
        public const int TacticCapacity = 3;

        private readonly int capacity;
        private readonly List<CardData> cards = new List<CardData>();

        public IReadOnlyList<CardData> Cards => cards;
        public bool IsFull => cards.Count >= capacity;

        // current how many cards at my hand
        public HandInventory(int capacity)
        {
            if (capacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity));
            }

            this.capacity = capacity;
        }

        public bool TryAdd(CardData card)
        {
            if (card == null)
            {
                throw new ArgumentNullException(nameof(card));
            }

            if (IsFull)
            {
                return false;
            }

            cards.Add(card);
            return true;
        }

        public bool TryRemove(string cardId, out CardData card)
        {
            foreach (CardData cardData in cards)
            {
                if (cardData.Id == cardId)
                {
                    card = cardData;
                    cards.Remove(cardData);
                    return true;
                }
            }

            card = null;
            return false;
        }
    }
}