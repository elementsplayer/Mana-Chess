using ManaChess.Application;
using ManaChess.Core;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests square names and coordinate notation text for every move kind.
    /// 测试格子名称，以及各种走法的坐标记谱文字。
    /// </summary>
    public class MoveNotationTests
    {
        [TestCase(0, 0, "a1")]
        [TestCase(7, 7, "h8")]
        [TestCase(3, 4, "e4")]
        [TestCase(0, 7, "h1")]
        public void SquareName_Position_ReturnsFileAndRank(int row, int col, string expected)
        {
            var at = new Position(row, col);

            string actual = MoveNotation.SquareName(at);

            Assert.AreEqual(expected, actual);
        }

        [Test]
        public void ToText_NormalMove_FromThenTo()
        {
            var move = new Move(Squares.E2, Squares.E4, MoveKind.Normal);

            string actual = MoveNotation.ToText(move);

            Assert.AreEqual("e2e4", actual);
        }

        [Test]
        public void ToText_Capture_HasX()
        {
            var move = new Move(Squares.E4, Squares.D5, MoveKind.Capture);

            string actual = MoveNotation.ToText(move);

            Assert.AreEqual("e4xd5", actual);
        }

        [Test]
        public void ToText_EnPassant_HasX()
        {
            var move = new Move(Squares.E5, Squares.D6, MoveKind.EnPassant);

            string actual = MoveNotation.ToText(move);

            Assert.AreEqual("e5xd6", actual);
        }

        [Test]
        public void ToText_Castle_ShowsKingSquares()
        {
            var move = new Move(Squares.E1, Squares.G1, MoveKind.Castle);

            string actual = MoveNotation.ToText(move);

            Assert.AreEqual("e1g1", actual);
        }

        [Test]
        public void ToText_Promotion_HasEqualsAndLetter()
        {
            var move = new Move(Squares.E7, Squares.E8, MoveKind.Normal, PieceType.Queen);

            string actual = MoveNotation.ToText(move);

            Assert.AreEqual("e7e8=Q", actual);
        }

        [Test]
        public void ToText_CapturePromotion_HasXAndLetter()
        {
            var move = new Move(Squares.D7, Squares.E8, MoveKind.Capture, PieceType.Knight);

            string actual = MoveNotation.ToText(move);

            Assert.AreEqual("d7xe8=N", actual);
        }

        [TestCase(PieceType.Knight, "a7a8=N")]
        [TestCase(PieceType.Bishop, "a7a8=B")]
        [TestCase(PieceType.Rook, "a7a8=R")]
        [TestCase(PieceType.Queen, "a7a8=Q")]
        public void ToText_EachPromotionType_UsesCorrectLetter(PieceType type, string expected)
        {
            var move = new Move(Squares.A7, Squares.A8, MoveKind.Normal,  type);

            string actual = MoveNotation.ToText(move);

            Assert.AreEqual(expected, actual);
        }
    }
}