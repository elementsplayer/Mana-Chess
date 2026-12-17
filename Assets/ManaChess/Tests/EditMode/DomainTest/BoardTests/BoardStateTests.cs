using System;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    public class BoardStateTests
    {
        [Test]
        public void IsInside_Corner_ReturnsTrue()
        {
            Assert.IsTrue(BoardState.IsInside(Squares.A1));
            Assert.IsTrue(BoardState.IsInside(Squares.H8));
        }

        [Test]
        public void IsInside_ColumnEight_ReturnsFalse()
        {
            Assert.IsFalse(BoardState.IsInside(new Position(1,8)));
            Assert.IsFalse(BoardState.IsInside(new Position(8,1)));
            Assert.IsFalse(BoardState.IsInside(new Position(-1,0)));
            Assert.IsFalse(BoardState.IsInside(new Position(0,-1)));
        }

        [Test]
        public void AddPiece_ThreeTimes_IssuesIdsOneTwoThree()
        {
            var board = new BoardState();
            PieceState piece1 = board.AddPiece(PieceType.Pawn, Team.White, Squares.A2);
            PieceState piece2 = board.AddPiece(PieceType.Pawn, Team.White, Squares.B2);
            PieceState piece3 = board.AddPiece(PieceType.Pawn, Team.White, Squares.C2);
            Assert.AreEqual(new PieceId(1), piece1.Id);
            Assert.AreEqual(new PieceId(2), piece2.Id);
            Assert.AreEqual(new PieceId(3), piece3.Id);

        }

        [Test]
        public void AddPiece_OccupiedSquare_Throws()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.A2);
            Assert.Throws<InvalidOperationException>(() => 
                board.AddPiece(PieceType.Pawn, Team.White, Squares.A2));
        }

        [Test]
        public void GetAllPieces_EmptyBoard_ReturnsEmpty()
        {
            var board = new BoardState();
            Assert.AreEqual(0, board.GetAllPieces().Count);
        }

        [Test]
        public void MovePiece_NewSquare_UpdatesBothLookups()
        {
            var board = new BoardState();
            PieceState whitePawn = board.AddPiece(PieceType.Pawn, Team.White, Squares.E2);
            board.MovePiece(whitePawn, Squares.E4);
            
            Assert.IsTrue(board.TryGetPieceById(whitePawn.Id, out PieceState pawn));
            
            Assert.IsFalse(board.TryGetPieceAt(Squares.E2, out PieceState _));
            Assert.IsTrue(board.TryGetPieceAt(Squares.E4, out PieceState pawnState));
            Assert.AreSame(whitePawn,pawnState);
            
            Assert.AreEqual(Squares.E4, pawn.Position);
            Assert.IsTrue(pawn.HasMoved);
        }

        [Test]
        public void RemovePiece_ThenTryGetPiece_ReturnsFalse()
        {
            var board = new BoardState();
            PieceState blackPawn = board.AddPiece(PieceType.Pawn, Team.Black, Squares.D5);
            board.RemovePiece(blackPawn);
            Assert.IsFalse(board.TryGetPieceById(blackPawn.Id, out PieceState _));
            Assert.IsFalse(board.TryGetPieceAt(Squares.D5, out PieceState _));
        }
        
        [Test]
        public void MovePiece_PieceFromAnotherBoard_Throws() 
        {
            var board = new BoardState();
            PieceState whiteKnight = board.AddPiece(PieceType.Knight, Team.White, Squares.G1);
            BoardState clonedBoard = board.Clone();
            Assert.Throws<InvalidOperationException>(() => clonedBoard.MovePiece(whiteKnight, Squares.F3));
        }
        
        [Test]
        public void Clone_MovePieceInClone_OriginalUnchanged() 
        {
            var board = new BoardState();
            PieceState whiteKnight = board.AddPiece(PieceType.Knight, Team.White, Squares.G1);
            BoardState clonedBoard = board.Clone();
            Assert.IsTrue(clonedBoard.TryGetPieceById(whiteKnight.Id, out PieceState knight));
            clonedBoard.MovePiece(knight, Squares.F3);
            
            Assert.IsTrue(board.TryGetPieceAt(Squares.G1, out PieceState _));
            Assert.IsFalse(board.TryGetPieceAt(Squares.F3, out PieceState _));
            Assert.IsFalse(whiteKnight.HasMoved);
        }
        
        [Test]
        public void Clone_PieceWithMana_KeepsMana()
        {
            var board = new BoardState();
            PieceState whitePawn = board.AddPiece(PieceType.Pawn, Team.White, Squares.G2);
            
            whitePawn.AddMana(3);
            BoardState clonedBoard = board.Clone();
            
            Assert.IsTrue(clonedBoard.TryGetPieceById(whitePawn.Id, out PieceState pawn));
            Assert.AreEqual(3, pawn.Mana);
        }
    }
}