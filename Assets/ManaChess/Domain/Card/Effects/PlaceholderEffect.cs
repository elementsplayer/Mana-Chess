using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Stands in for a card whose effect is not made yet; it can be played but changes nothing.
    /// 代替还没做好的卡：可以打出去，但不会改变任何东西。
    /// </summary>
    public sealed class PlaceholderEffect : ICardEffect
    {
        public string CardId { get; }

        public PlaceholderEffect(string cardId)
        {
            CardId = cardId;
        }

        public bool CanUse(BoardState board, Team issuer, PieceState user, Position? target)
        {
            return true;
        }

        public void Apply(BoardState board, Team issuer, PieceState user, Position? target)
        {
            // Not made yet
        }
    }
}