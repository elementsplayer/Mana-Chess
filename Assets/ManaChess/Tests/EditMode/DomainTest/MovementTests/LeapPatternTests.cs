using System.Collections.Generic;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;
using static ManaChess.Tests.EditMode.MoveTestHelpers;

namespace ManaChess.Tests.EditMode
{
    public class LeapPatternTests
    {
        [Test]
        public void Knight_Center_EightMoves()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Knight, Team.White, Squares.D4);
            var pattern = new LeapPattern(Directions.KnightJumps);

            List<Move> moves = GenerateMoves(pattern, board, Squares.D4, Team.White);

            Assert.AreEqual(8, moves.Count);
        }

        [Test]
        public void Knight_InCorner_TwoMoves()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Knight, Team.White, Squares.A1);
            var pattern = new LeapPattern(Directions.KnightJumps);
            
            List<Move> moves = GenerateMoves(pattern, board, Squares.A1, Team.White);
            
            Move toB3 = GetMoveTo(moves, Squares.B3);
            Assert.AreEqual(MoveKind.Normal, toB3.Kind);
            
            Move toC2 = GetMoveTo(moves, Squares.C2);
            Assert.AreEqual(MoveKind.Normal, toC2.Kind);
            
            Assert.AreEqual(2, moves.Count);
        }

        [Test]
        public void Knight_SurroundedByPieces_StillJumps()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Knight, Team.White, Squares.G1);
            board.AddPiece(PieceType.Pawn, Team.White, Squares.F2);
            board.AddPiece(PieceType.Pawn, Team.White, Squares.G2);
            board.AddPiece(PieceType.Pawn, Team.White, Squares.H2);
            
            var pattern = new LeapPattern(Directions.KnightJumps);
            
            List<Move> moves = GenerateMoves(pattern, board, Squares.G1, Team.White);
            
            Move toE2 = GetMoveTo(moves, Squares.E2);
            Assert.AreEqual(MoveKind.Normal, toE2.Kind);
            
            Move toF3 = GetMoveTo(moves, Squares.F3);
            Assert.AreEqual(MoveKind.Normal, toF3.Kind);
            
            Move toH3 = GetMoveTo(moves, Squares.H3);
            Assert.AreEqual(MoveKind.Normal, toH3.Kind);
            
            Assert.AreEqual(3, moves.Count);
        }

        [Test]
        public void Knight_OwnPieceOnTarget_Excluded()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Knight, Team.White, Squares.D4);
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E6);
            
            var pattern = new LeapPattern(Directions.KnightJumps);
            
            List<Move> moves = GenerateMoves(pattern, board, Squares.D4, Team.White);
            
            Assert.AreEqual(7, moves.Count);
            Assert.IsFalse(HasMoveTo(moves, Squares.E6));
        }

        [Test]
        public void Knight_EnemyOnTarget_Capture()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Knight, Team.White, Squares.D4);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.E6);
            
            var pattern = new LeapPattern(Directions.KnightJumps);
            
            List<Move> moves = GenerateMoves(pattern, board, Squares.D4, Team.White);
            
            Move toE6 = GetMoveTo(moves, Squares.E6);
            Assert.AreEqual(MoveKind.Capture, toE6.Kind);
            
            Assert.AreEqual(8, moves.Count);
        }

        [Test]
        public void Knight_AllTargetsBlocked_NoMoves()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Knight, Team.White, Squares.A1);
            board.AddPiece(PieceType.Pawn, Team.White, Squares.B3);
            board.AddPiece(PieceType.Pawn, Team.White, Squares.C2);
            
            var pattern = new LeapPattern(Directions.KnightJumps);
            
            List<Move> moves = GenerateMoves(pattern, board, Squares.A1, Team.White);
            
            Assert.AreEqual(0, moves.Count);
        }
    }
}