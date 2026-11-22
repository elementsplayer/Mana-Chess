namespace ManaChess.Core
{
    public interface IRandomSource
    {
        
        /// <summary>
        /// Random int in [0, maxExclusive). Online must use host's source
        /// 生成一个 [0, maxExclusive) 范围内的随机整数。在联机模式下，必须使用主机端的随机源
        /// </summary>
        /// <param name="maxExclusive"></param>
        /// <returns></returns>
        int Next(int maxExclusive);
    }
}