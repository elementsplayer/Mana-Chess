namespace ManaChess.Core
{
    public interface ITurnQuery
    {
        /// <summary>
        /// Team allowed to act now
        /// 轮到当前行动的阵营
        /// </summary>
        Team CurrentTeam { get; }
        Team GetLocalTeam();
    }
}