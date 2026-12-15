using System;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    public class PieceStateTests
    {
        [Test]
        public void MoveTo_NewSquare_UpdatesPositionAndHasMoved()
        {
            var whitePawn = new PieceState(
                new PieceId(1), PieceType.Pawn, Team.White, Squares.A2, false);

            whitePawn.MoveTo(Squares.A4);
            Assert.AreEqual(Squares.A4, whitePawn.Position);
            Assert.IsTrue(whitePawn.HasMoved);
        }

        [Test]
        public void Promote_Pawn_ChangesType()
        {
            var whitePawn = new PieceState(
                new PieceId(1), PieceType.Pawn, Team.White, Squares.A8, false);

            whitePawn.Promote(PieceType.Queen);
            Assert.AreEqual(PieceType.Queen, whitePawn.Type);
        }

        [Test]
        public void Promote_NonPawn_Throws()
        {
            var whiteBishop = new PieceState(
                new PieceId(1), PieceType.Bishop, Team.White, Squares.A6, false);

            Assert.Throws<InvalidOperationException>(() => whiteBishop.Promote(PieceType.Queen));
        }

        [Test]
        public void Promote_ToKing_Throws()
        {
            var whitePawn = new PieceState(
                new PieceId(1), PieceType.Pawn, Team.White, Squares.E8, false);

            Assert.Throws<ArgumentException>(() => whitePawn.Promote(PieceType.King));
        }

        [Test]
        public void Copy_MovedPiece_KeepsHasMoved()
        {
            var whitePawn = new PieceState(
                new PieceId(1), PieceType.Pawn, Team.White, Squares.A2, false);
            whitePawn.MoveTo(Squares.A4);

            PieceState whitePawnCopy = whitePawn.Copy();
            Assert.AreEqual(whitePawn.Id, whitePawnCopy.Id);
            Assert.AreEqual(whitePawn.Type, whitePawnCopy.Type);
            Assert.AreEqual(whitePawn.Team, whitePawnCopy.Team);
            Assert.AreEqual(whitePawn.Position, whitePawnCopy.Position);
            Assert.AreEqual(whitePawn.HasMoved, whitePawnCopy.HasMoved);
            Assert.IsTrue(whitePawnCopy.HasMoved);
        }

        [Test]
        public void Copy_MoveTheCopy_OriginalUnchanged()
        {
            var whiteKnight = new PieceState(
                new PieceId(1), PieceType.Pawn, Team.White, Squares.G1, false);
                
            PieceState whitePawnCopy = whiteKnight.Copy();
            whitePawnCopy.MoveTo(Squares.F3);
            
            Assert.AreEqual(Squares.G1, whiteKnight.Position);
            Assert.IsFalse(whiteKnight.HasMoved);

        }
    }
}