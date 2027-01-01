using System;
using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Random source that returns the given numbers in order, so draws are predictable.
    /// 照顺序回传指定数字的随机来源，让抽卡结果可以预测。
    /// </summary>
    public sealed class FakeRandom : IRandomSource
    {
        private readonly Queue<int> values;

        public FakeRandom(params int[] values)
        {
            this.values = new Queue<int>(values);
        }

        public int Next(int maxExclusive)
        {
            int value = values.Dequeue();
            if (value >= maxExclusive)
            {
                throw new InvalidOperationException($"{value} is not below {maxExclusive}");
            }

            return value;
        }
    }
}