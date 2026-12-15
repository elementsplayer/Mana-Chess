using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    public class BoardQueryTests
    {
        [Test]
        public void TryGetPieceAt_OccupiedSquare_ReturnsPieceInfo()
        {
            BoardState board = StandardSetup.Create();
            var query = new BoardQuery(board);
            Assert.IsTrue(query.TryGetPieceAt(Squares.E1, out PieceInfo whiteKIng));
            Assert.AreEqual(new PieceId(5), whiteKIng.Id);
            Assert.AreEqual(PieceType.King, whiteKIng.Type);
            Assert.AreEqual(Team.White, whiteKIng.Team);
            Assert.AreEqual(Squares.E1, whiteKIng.Position);
        }

        [Test]
        public void TryGetPieceAt_EmptySquare_ReturnsFalse()
        {
            BoardState board = StandardSetup.Create();
            var query = new BoardQuery(board);
            Assert.IsFalse(query.TryGetPieceAt(Squares.E4, out _));
        }

        [Test]
        public void TryGetPieceAt_OffBoard_ReturnsFalse()
        {
            BoardState board = StandardSetup.Create();
            var query = new BoardQuery(board);
            Assert.IsFalse(query.TryGetPieceAt(new Position(8, 0), out _));
            Assert.IsFalse(query.TryGetPieceAt(new Position(-1, 3), out _));
        }

        [Test]
        public void GetAllPieces_StandardSetup_ReturnsThirtyTwo()
        {
            BoardState board = StandardSetup.Create();
            var query = new BoardQuery(board);
            Assert.AreEqual(32, query.GetAllPieces().Count);
        }

        [Test]
        public void Query_AfterBoardChanges_SeesNewState()
        {
            BoardState board = StandardSetup.Create();
            var query = new BoardQuery(board);
            Assert.IsTrue(board.TryGetPieceAt(Squares.E2, out PieceState whitePawn));
            board.MovePiece(whitePawn, Squares.E4);
            
            Assert.IsTrue(query.TryGetPieceAt(Squares.E4, out PieceInfo _));
            Assert.IsFalse(query.TryGetPieceAt(Squares.E2, out PieceInfo _));
        }

        [Test]
        public void PieceInfo_AfterBoardChanges_KeepsOldValues()
        {
            BoardState board = StandardSetup.Create();
            var query = new BoardQuery(board);
            Assert.IsTrue(board.TryGetPieceAt(Squares.E2, out PieceState whitePawn));
            Assert.IsTrue(query.TryGetPieceAt(Squares.E2, out PieceInfo before));
            board.MovePiece(whitePawn, Squares.E4);
            Assert.AreEqual(Squares.E2, before.Position);
        }
    }
}