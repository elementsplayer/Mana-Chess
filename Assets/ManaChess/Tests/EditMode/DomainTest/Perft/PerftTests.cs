using System.Collections.Generic;
using System.Linq;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Verifies move generation with perft counts from the start position and KiwiPete.
    /// 用开局和 KiwiPete 的 perft 数字验证走法产生。
    /// </summary>
    public class PerftTests
    {
        private const string KiwiPete =
            "r3k2r/p1ppqpb1/bn2pnp1/3PN3/1p2P3/2N2Q1p/PPPBBPPP/R3K2R w KQkq - 0 1";

        [TestCase(1, 20)]
        [TestCase(2, 400)]
        [TestCase(3, 8902)]
        public void StartPosition(int depth, long expected)
        {
            BoardState board = FenParser.Parse(FenParser.StartPosition, out Team side);

            long nodes = Perft.Count(board, side, depth);

            Assert.AreEqual(expected, nodes);
        }

        [TestCase(1, 48)]
        [TestCase(2, 2039)]
        [TestCase(3, 97862)]
        public void KiwiPetePosition(int depth, long expected)
        {
            BoardState board = FenParser.Parse(KiwiPete, out Team side);

            long nodes = Perft.Count(board, side, depth);

            Assert.AreEqual(expected, nodes);
        }

        [Test, Explicit]
        public void PrintDivide()
        {
            BoardState board = FenParser.Parse(KiwiPete, out Team side);
            Dictionary<string, long> divide = Perft.Divide(board, side, 2);
            foreach (KeyValuePair<string, long> entry in divide.OrderBy(e => e.Key))
            {
                TestContext.WriteLine($"{entry.Key}: {entry.Value}");
            }
            TestContext.WriteLine($"Total: {divide.Values.Sum()}");
        }
    }
}