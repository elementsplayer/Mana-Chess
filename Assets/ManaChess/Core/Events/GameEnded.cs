using System;

namespace ManaChess.Core
{
    /// <summary>
    /// Published once when the game ends, with the result and the reason.
    /// 比赛结束时发出一次，附上结果和原因。
    /// </summary>
    public readonly struct GameEnded
    {
        public GameResult Result { get; }
        public GameEndReason Reason { get; }

        public GameEnded(GameResult result, GameEndReason reason)
        {
            if (result == GameResult.Ongoing)
            {
                throw new ArgumentException("A finished game needs a result", nameof(result));
            }
            Result = result;
            Reason = reason;
        }
    }
}