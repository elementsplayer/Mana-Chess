using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    public class ManaRulesTests
    {
        [Test]
        public void GainFor_NormalMove_ReturnsOne()
        {
            var move = new Move(Squares.G1, Squares.F3, MoveKind.Normal);

            int gain = ManaRules.GainFor(move, false);

            Assert.AreEqual(1, gain);
        }
        
        [Test]
        public void GainFor_Capture_ReturnsTwo()
        {
            var move = new Move(Squares.E4, Squares.D5, MoveKind.Capture);

            int gain = ManaRules.GainFor(move, false);

            Assert.AreEqual(2, gain);
        }
        
        [Test]
        public void GainFor_EnPassant_ReturnsTwo()
        {
            var move = new Move(Squares.E5, Squares.D6, MoveKind.EnPassant);

            int gain = ManaRules.GainFor(move, false);

            Assert.AreEqual(2, gain);
        }
        
        [Test]
        public void GainFor_Castle_ReturnsOne()
        {
            var move = new Move(Squares.E1, Squares.G1, MoveKind.Castle);

            int gain = ManaRules.GainFor(move, false);

            Assert.AreEqual(1, gain);
        }
        
        [Test]
        public void GainFor_Promotion_ReturnsOne()
        {
            var move = new Move(Squares.E7, Squares.E8, MoveKind.Normal, PieceType.Queen);

            int gain = ManaRules.GainFor(move, false);

            Assert.AreEqual(1, gain);
        }
        
        [Test]
        public void GainFor_MoveWithCheck_ReturnsTwo()
        {
            var move = new Move(Squares.F3, Squares.E5, MoveKind.Normal);

            int gain = ManaRules.GainFor(move, true);

            Assert.AreEqual(2, gain);
        }
        
        [Test]
        public void GainFor_CaptureWithCheck_ReturnsThree()
        {
            var move = new Move(Squares.E5, Squares.F7, MoveKind.Capture);

            int gain = ManaRules.GainFor(move, true);

            Assert.AreEqual(3, gain);
        }
        
    }
}