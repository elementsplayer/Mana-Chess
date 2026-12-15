using System;
using System.Collections.Generic;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;
using static ManaChess.Tests.EditMode.MoveTestHelpers;

namespace ManaChess.Tests.EditMode
{
    public class MovementTableTests
    {
        [TestCase(PieceType.Rook, 14)]
        [TestCase(PieceType.Bishop, 13)]
        [TestCase(PieceType.Queen, 27)]
        [TestCase(PieceType.King, 8)]
        [TestCase(PieceType.Knight, 8)]
        [TestCase(PieceType.Pawn, 1)]
        public void EmptyBoardCenter_MoveCount(PieceType type, int expectedCount)
        {
            BoardState board = new BoardState();
            PieceState piece = board.AddPiece(type, Team.White, Squares.D4);
            List<Move> moves = MovementTable.GeneratePseudoLegalMoves(board, piece);
            
            Assert.AreEqual(expectedCount, moves.Count);
        }

        [Test]
        public void GetPatterns_EveryPieceType_IsRegistered()
        {
            foreach (PieceType type in Enum.GetValues(typeof(PieceType)))
            {
                Assert.DoesNotThrow(() => MovementTable.GetPatterns(type));
            }
        }

        [Test]
        public void Opening_Knight_JumpsToF3AndH3()
        {
            BoardState board = StandardSetup.Create();
            Assert.IsTrue(board.TryGetPieceAt(Squares.G1, out PieceState knight));
            List<Move> moves = MovementTable.GeneratePseudoLegalMoves(board, knight);
            
            Move toF3 = GetMoveTo(moves, Squares.F3);
            Assert.AreEqual(MoveKind.Normal, toF3.Kind);
            
            Move toH3 = GetMoveTo(moves, Squares.H3);
            Assert.AreEqual(MoveKind.Normal, toH3.Kind);
            
            Assert.AreEqual(2, moves.Count);
        }

        [Test]
        public void Opening_Rook_NoMoves()
        {
            BoardState board = StandardSetup.Create();
            Assert.IsTrue(board.TryGetPieceAt(Squares.A1, out PieceState rook));
            List<Move> moves = MovementTable.GeneratePseudoLegalMoves(board, rook);
            
            CollectionAssert.IsEmpty(moves);
        }

        [Test]
        public void Opening_WhiteSide_TwentyMoves()
        {
            BoardState board = StandardSetup.Create();
            int totalMoves = 0;
            
            foreach (PieceState piece in board.GetPieces(Team.White))
            {
                totalMoves += MovementTable.GeneratePseudoLegalMoves(board, piece).Count;
            }
            Assert.AreEqual(20, totalMoves);
        }

        [Test]
        public void Generate_UsesPieceTeamForCaptures()
        {
            BoardState board = new BoardState();
            PieceState blackRook = board.AddPiece(PieceType.Rook, Team.Black, Squares.D4);
            board.AddPiece(PieceType.Bishop, Team.White, Squares.D6);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.D2);
            
            List<Move> moves = MovementTable.GeneratePseudoLegalMoves(board, blackRook);

            Move toD6 = GetMoveTo(moves, Squares.D6);
            Assert.AreEqual(MoveKind.Capture, toD6.Kind);

            Assert.IsFalse(HasMoveTo(moves, Squares.D2));
        }
    }
}