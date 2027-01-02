using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// What every card must be able to do: say whether it can be used, and do its effect.
    /// 每张卡都要会的事：回答能不能用，以及执行效果。
    /// </summary>
    public interface ICardEffect
    {
        string CardId { get; }
        bool CanUse(BoardState board, Team issuer, PieceState user, Position? target);
        void Apply(BoardState board, Team issuer, PieceState user, Position? target);
    }
}