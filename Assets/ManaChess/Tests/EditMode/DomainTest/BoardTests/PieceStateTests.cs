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
                new PieceId(1), PieceType.Pawn, Team.White, Squares.A2, false, 0);

            whitePawn.MoveTo(Squares.A4);
            Assert.AreEqual(Squares.A4, whitePawn.Position);
            Assert.IsTrue(whitePawn.HasMoved);
        }

        [Test]
        public void Promote_Pawn_ChangesType()
        {
            var whitePawn = new PieceState(
                new PieceId(1), PieceType.Pawn, Team.White, Squares.A8, false, 0);

            whitePawn.Promote(PieceType.Queen);
            Assert.AreEqual(PieceType.Queen, whitePawn.Type);
        }

        [Test]
        public void Promote_NonPawn_Throws()
        {
            var whiteBishop = new PieceState(
                new PieceId(1), PieceType.Bishop, Team.White, Squares.A6, false, 0);

            Assert.Throws<InvalidOperationException>(() => whiteBishop.Promote(PieceType.Queen));
        }

        [Test]
        public void Promote_ToKing_Throws()
        {
            var whitePawn = new PieceState(
                new PieceId(1), PieceType.Pawn, Team.White, Squares.E8, false, 0);

            Assert.Throws<ArgumentException>(() => whitePawn.Promote(PieceType.King));
        }

        [Test]
        public void Copy_MovedPiece_KeepsHasMoved()
        {
            var whitePawn = new PieceState(
                new PieceId(1), PieceType.Pawn, Team.White, Squares.A2, false, 0);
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
                new PieceId(1), PieceType.Pawn, Team.White, Squares.G1, false, 0);
                
            PieceState whitePawnCopy = whiteKnight.Copy();
            whitePawnCopy.MoveTo(Squares.F3);
            
            Assert.AreEqual(Squares.G1, whiteKnight.Position);
            Assert.IsFalse(whiteKnight.HasMoved);

        }
        
        [Test]
        public void AddMana_Twice_Accumulates()
        {
            var whiteKnight = new PieceState(
                new PieceId(1), PieceType.Knight, Team.White, Squares.G1, false, 0);

            whiteKnight.AddMana(1);
            whiteKnight.AddMana(2);

            Assert.AreEqual(3, whiteKnight.Mana);
        }

        [Test]
        public void AddMana_ExactlyMax_ReachesMax()
        {
            var whiteKnight = new PieceState(
                new PieceId(1), PieceType.Knight, Team.White, Squares.G1, false, 0);

            whiteKnight.AddMana(2);
            whiteKnight.AddMana(2);

            Assert.AreEqual(4, whiteKnight.Mana);
        }
        
        [Test]
        public void AddMana_OverMax_StopsAtMax()
        {
            var whiteKnight = new PieceState(
                new PieceId(1), PieceType.Knight, Team.White, Squares.G1, false, 0);

            whiteKnight.AddMana(2);
            whiteKnight.AddMana(3);

            Assert.AreEqual(4, whiteKnight.Mana);
        }
        
        [Test]
        public void AddMana_Negative_Throws()
        {
            var whiteKnight = new PieceState(
                new PieceId(1), PieceType.Knight, Team.White, Squares.G1, false, 0);

            Assert.Throws<ArgumentOutOfRangeException>(() => whiteKnight.AddMana(-1));
        }
        
        [Test]
        public void Promote_PawnWithMana_KeepsMana()
        {
            var whitePawn = new PieceState(
                new PieceId(1), PieceType.Pawn, Team.White, Squares.G8, false, 0);

            whitePawn.AddMana(3);
            whitePawn.Promote(PieceType.Queen);
            
            Assert.AreEqual(3, whitePawn.Mana);
        }
        
        [Test]
        public void Copy_PieceWithMana_KeepsMana()
        {
            var whitePawn = new PieceState(
                new PieceId(1), PieceType.Pawn, Team.White, Squares.G2, false, 0);

            whitePawn.AddMana(3);
            PieceState cloneWhitePawn = whitePawn.Copy();
            
            Assert.AreEqual(3, cloneWhitePawn.Mana);
        }
        
        [Test]
        public void Copy_AddManaToCopy_OriginalUnchanged()
        {
            var whitePawn = new PieceState(
                new PieceId(1), PieceType.Pawn, Team.White, Squares.G2, false, 0);

            PieceState cloneWhitePawn = whitePawn.Copy();
            cloneWhitePawn.AddMana(3);

            Assert.AreEqual(3, cloneWhitePawn.Mana);
            Assert.AreEqual(0, whitePawn.Mana);
        }
        
        [Test]
        public void ToInfo_PieceWithMana_CarriesMana()
        {
            var whitePawn = new PieceState(
                new PieceId(1), PieceType.Pawn, Team.White, Squares.G2, false, 0);

            whitePawn.AddMana(3);
            PieceInfo whitePawnInfo = whitePawn.ToInfo();
            
            Assert.AreEqual(3, whitePawnInfo.Mana);
        }

        [Test]
        public void ClearMana_FullMana_BecomesZero()
        {
            var whiteRook = new PieceState(
                new PieceId(1), PieceType.Rook, Team.White, Squares.G2, false, 0);
            
            whiteRook.AddMana(4);
            Assert.AreEqual(4, whiteRook.Mana);
            
            whiteRook.ClearMana();
            Assert.AreEqual(0, whiteRook.Mana);
        }
    }
    
}