namespace ManaChess.Core
{
    public interface IGameStatusQuery
    {
        /// <summary>
        /// Asks about check, checkmate and stalemate. Use it after each move to decide if the game is over.
        /// 查询将军、将死和逼和的状态。每步棋之后用它判断对局是否结束。
        /// </summary>
        /// <param name="team">The team being checked, not the attacker. 被将军的一方，不是攻击方</param>
        bool IsInCheck(Team team);
        
        /// <summary>
        /// In check with no legal move (normal moves only, abilities ignored)
        /// 检查是不是“被将军”且无合法走法的状态（仅考虑常规走法，忽略特殊能力）
        /// </summary>
        bool IsCheckmate(Team team);
        
        /// <summary>
        /// Not in check but no legal move
        /// 判断是否处于“未被将军”但无合法走法的状态（即“逼和”）
        /// </summary>
        bool IsStalemate(Team team);    
    }
}