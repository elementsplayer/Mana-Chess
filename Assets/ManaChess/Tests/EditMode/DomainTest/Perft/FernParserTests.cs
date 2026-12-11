using System;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that FEN strings are turned into the right board, side to move, castling state and en passant target.
    /// 测试 FEN 字串能正确转成棋盘、轮到谁、易位状态与吃过路兵格。
    /// </summary>
    public class FenParserTests
    {
        [Test]
        public void Parse_StartPosition_MatchesStandardSetup()
        {
            BoardState parsed = FenParser.Parse(FenParser.StartPosition, out Team side);
            BoardState expected = StandardSetup.Create();

            Assert.AreEqual(Team.White, side);
            for (int row = 0; row < BoardState.Size; row++)
            {
                for (int col = 0; col < BoardState.Size; col++)
                {
                    var at = new Position(row, col);
                    bool expectedHasPiece = expected.TryGetPieceAt(at, out PieceState expectedPiece);
                    bool parsedHasPiece = parsed.TryGetPieceAt(at, out PieceState parsedPiece);

                    Assert.AreEqual(expectedHasPiece, parsedHasPiece, $"{at}");
                    if (expectedHasPiece)
                    {
                        Assert.AreEqual(expectedPiece.Type, parsedPiece.Type, $"{at}");
                        Assert.AreEqual(expectedPiece.Team, parsedPiece.Team, $"{at}");
                    }
                }
            }
        }

        [Test]
        public void Parse_BlackToMove()
        {
            FenParser.Parse(
                "4k3/8/8/8/8/8/8/4K3 b - - 0 1", out Team side);

            Assert.AreEqual(Team.Black, side);
        }

        [Test]
        public void Parse_EnPassantField_SetsTarget()
        {
            BoardState parsed = FenParser.Parse(
                "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq e3 0 1", out _);

            Assert.AreEqual(Squares.E3, parsed.EnPassantTarget);
        }

        [Test]
        public void Parse_NoKingsideRight_RookMarkedMoved()
        {
            BoardState board = FenParser.Parse(
                "r3k2r/p1ppqpb1/bn2pnp1/3PN3/1p2P3/2N2Q1p/PPPBBPPP/R3K2R w Qkq - 0 1", out _);

            Assert.IsTrue(board.TryGetPieceAt(Squares.H1, out PieceState kingsideRook));
            Assert.IsTrue(board.TryGetPieceAt(Squares.A1, out PieceState queensideRook));
            Assert.IsTrue(board.TryGetPieceAt(Squares.E1, out PieceState king));

            Assert.IsTrue(kingsideRook.HasMoved);
            Assert.IsFalse(queensideRook.HasMoved);
            Assert.IsFalse(king.HasMoved);
        }

        [Test]
        public void Parse_TooFewFields_Throws()
        {
            Assert.Throws<ArgumentException>(() => FenParser.Parse("8/8/8/8/8/8/8/8", out _));
        }
    }
}