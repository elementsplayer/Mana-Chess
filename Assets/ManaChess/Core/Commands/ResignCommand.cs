namespace ManaChess.Core
{
    /// <summary>
    /// A player's request to give up; the opponent wins.
    /// 玩家要求认输，对方获胜。
    /// </summary>
    public sealed class ResignCommand : IGameCommand
    {
        public Team Issuer { get; }

        public ResignCommand(Team issuer)
        {
            Issuer = issuer;
        }
    }
}