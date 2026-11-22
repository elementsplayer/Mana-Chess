namespace ManaChess.Core
{
    public interface ICommandExecutor
    {
        /// <summary>
        /// validates and runs a command. On failure the board is unchanged
        /// 验证并执行指令，如果执行失败，棋盘状态保持不变
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        CommandResult Execute(IGameCommand command);
    }
}