using System;
using System.Collections.Generic;

namespace ManaChess.Domain
{
    /// <summary>
    /// The cards switched on for this game, looked up by card id.
    /// 这一局开启了哪些卡，可以用卡的 id 查询。
    /// </summary>
    public sealed class CardEffects
    {
        private readonly Dictionary<string, ICardEffect> effects = new Dictionary<string, ICardEffect>();

        public CardEffects(params ICardEffect[] enabled)
        {
            if (enabled == null)
            {
                throw new ArgumentNullException(nameof(enabled));
            }

            foreach (ICardEffect effect in enabled)
            {
                effects.Add(effect.CardId, effect);
            }
        }

        public bool TryGet(string cardId, out ICardEffect effect)
        {
            return effects.TryGetValue(cardId, out effect);
        }
    }
}