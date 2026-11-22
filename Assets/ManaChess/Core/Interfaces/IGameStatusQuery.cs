namespace ManaChess.Core
{
    public interface IGameStatusQuery
    {
        /// <summary>
        /// validates and runs a command. On failure the board is unchanged
        /// 验证并执行指令，如果执行失败，棋盘状态保持不变
        /// </summary>
        /// <param name="team"></param>
        /// <returns></returns>
        bool IsInCheck(Team team);
        
        /// <summary>
        /// In check with no legal move (normal moves only, abilities ignored)
        /// 检查是不是“被将军”且无合法走法的状态（仅考虑常规走法，忽略特殊能力）
        /// </summary>
        /// <param name="team"></param>
        /// <returns></returns>
        bool IsCheckmate(Team team);
        
        /// <summary>
        /// Not in check but no legal move
        /// 判断是否处于“未被将军”但无合法走法的状态（即“逼和”）
        /// </summary>
        /// <param name="team"></param>
        /// <returns></returns>
        bool IsStalemate(Team team);    
    }
}