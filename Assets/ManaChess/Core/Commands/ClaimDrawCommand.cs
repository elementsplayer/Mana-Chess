namespace ManaChess.Core
{
    /// <summary>
    /// A player's request to end the game as a draw while in stalemate.
    /// 玩家在逼和时要求以和棋结束比赛。
    /// </summary>
    public sealed class ClaimDrawCommand : IGameCommand
    {
        public Team Issuer { get; }

        public ClaimDrawCommand(Team issuer)
        {
            Issuer = issuer;
        }
    }
}