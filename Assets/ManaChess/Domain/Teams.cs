using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Team helpers shared by the rules engine.
    /// 规则引擎共用的阵营工具。
    /// </summary>
    public static class Teams
    {
        public static Team OpponentOf(Team team)
        {
            return team == Team.Black ? Team.White : Team.Black;
        }
    }
}