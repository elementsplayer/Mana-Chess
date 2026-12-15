using System.Collections.Generic;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    public class MoveQueryTests
    {
        [Test]
        public void GetLegalMoves_OpeningKnight_TwoMoves()
        {
            MoveQuery query = new MoveQuery(StandardSetup.Create());
            Assert.AreEqual(2, query.GetLegalMoves(new PieceId(7)).Count);
        }

        [Test]
        public void GetLegalMoves_UnknownId_ReturnsEmpty()
        {
            MoveQuery query = new MoveQuery(StandardSetup.Create());
            CollectionAssert.IsEmpty(query.GetLegalMoves(new PieceId(999)));
        }

        [Test]
        public void GetLegalMoves_AfterPieceMoves_UsesNewPosition()
        {
            BoardState board = StandardSetup.Create();
            MoveQuery query = new MoveQuery(board);
            Assert.IsTrue(board.TryGetPieceAt(Squares.G1, out PieceState knight));
            board.MovePiece(knight, Squares.D4);

            Assert.AreEqual(6, query.GetLegalMoves(knight.Id).Count);
        }
    }
}