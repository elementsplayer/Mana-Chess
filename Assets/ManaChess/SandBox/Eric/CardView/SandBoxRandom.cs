using ManaChess.Core;

namespace ManaChess.Sandbox
{
    /// <summary>
    /// Seeded random source for the debug scenes; the same seed always gives the same cards.
    /// 测试场景用的随机来源；同一个 seed 永远抽到同样的卡。
    /// </summary>
    public sealed class SandboxRandom : IRandomSource
    {
        private readonly System.Random random;

        public SandboxRandom(int seed)
        {
            random = new System.Random(seed);
        }

        public int Next(int maxExclusive)
        {
            return random.Next(maxExclusive);
        }
    }
}