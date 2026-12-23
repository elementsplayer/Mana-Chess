using System;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Read-only description of one card: its id, name, type and rarity.
    /// 一张卡的只读资料：编号、名字、类型和等级。
    /// </summary>
    public sealed class CardData
    {
        public string Id { get; }
        public string Name { get; }
        public CardType Type { get; }
        public Rarity Rarity { get; }

        public CardData(string id, string name, CardType type, Rarity rarity)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Card id is required", nameof(id));
            }
            
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Card name is required", nameof(name));
            }
            
            Id = id;
            Name = name;
            Type = type;
            Rarity = rarity;
        }
    }
}