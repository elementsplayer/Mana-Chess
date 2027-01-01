using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Decides how much mana a move earns. Only calculates; never changes a piece.
    /// 决定一步棋能得到多少 mana。只计算，不会改动棋子。
    /// </summary>
    public static class ManaRules
    {
        private const int MoveGain = 1;
        private const int CaptureGain = 2;
        private const int CheckGain = 1;

        public static int GainFor(Move move, bool givesCheck)
        {
            int gain;
            if (move.IsCapture)
            {
                gain = CaptureGain;
            }
            else
            {
                gain = MoveGain;
            }

            if (givesCheck)
            {
                gain += CheckGain;
            }
            
            return gain;
        }
    }
}