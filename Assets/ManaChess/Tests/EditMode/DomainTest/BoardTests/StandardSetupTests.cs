using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    public class StandardSetupTests
    {
        [Test]
        public void Create_HasThirtyTwoPieces()
        {
            BoardState board = StandardSetup.Create();
            Assert.AreEqual(32, board.GetAllPieces().Count);
        }

        [Test]
        public void Create_EachTeamHasSixteen()
        {
            BoardState board = StandardSetup.Create();
            Assert.AreEqual(16, board.GetPieces(Team.Black).Count);
            Assert.AreEqual(16, board.GetPieces(Team.White).Count);
        }

        [Test]
        public void Create_KingsOnEFile()
        {
            BoardState board = StandardSetup.Create();
            
            Assert.IsTrue(board.TryGetPieceAt(Squares.E1, out PieceState whiteKing));
            Assert.AreEqual(PieceType.King, whiteKing.Type);
            Assert.AreEqual(Team.White, whiteKing.Team);
            
            Assert.IsTrue(board.TryGetPieceAt(Squares.E8, out PieceState blackKing));
            Assert.AreEqual(PieceType.King, blackKing.Type);
            Assert.AreEqual(Team.Black, blackKing.Team);
        }

        [Test]
        public void Create_QueensOnDFile()
        {
            BoardState board = StandardSetup.Create();
            Assert.IsTrue(board.TryGetPieceAt(Squares.D1, out PieceState whiteQueen));
            Assert.AreEqual(PieceType.Queen, whiteQueen.Type);
            Assert.AreEqual(Team.White, whiteQueen.Team);
            
            Assert.IsTrue(board.TryGetPieceAt(Squares.D8, out PieceState blackQueen));
            Assert.AreEqual(PieceType.Queen, blackQueen.Type);
            Assert.AreEqual(Team.Black, blackQueen.Team);
        }

        [Test]
        public void Create_IdsFollowFixedOrder()
        {
            BoardState board = StandardSetup.Create();
            AssertIdAt(board, Squares.A1, 1);
            AssertIdAt(board, Squares.H1, 8);
            AssertIdAt(board, Squares.A2, 9);
            AssertIdAt(board, Squares.A7, 17);
            AssertIdAt(board, Squares.H8, 32);
        }

        [Test]
        public void Create_NoPieceHasMoved()
        {
            BoardState board = StandardSetup.Create();
            foreach (PieceState piece in board.GetAllPieces())
            { 
                Assert.IsFalse(piece.HasMoved, $"{piece.Id} should not have moved");
            }
        }

        private static void AssertIdAt(BoardState board, Position square, int expectedId)
        {
            Assert.IsTrue(board.TryGetPieceAt(square, out PieceState piece));
            Assert.AreEqual(new PieceId(expectedId), piece.Id);
        }
    }
}