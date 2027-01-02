using System.Collections.Generic;
using System.Linq;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;
using static ManaChess.Tests.EditMode.MoveTestHelpers;

namespace ManaChess.Tests.EditMode
{
    public class PawnPatternTests
    {
        [Test]
        public void WhitePawn_OnStartRow_OneOrTwoSteps()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E2);
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.E2, Team.White);

            Move toE3 = GetMoveTo(moves, Squares.E3);
            Assert.AreEqual(MoveKind.Normal, toE3.Kind);

            Move toE4 = GetMoveTo(moves, Squares.E4);
            Assert.AreEqual(MoveKind.Normal, toE4.Kind);

            Assert.IsFalse(HasMoveTo(moves, Squares.E5));
            Assert.AreEqual(2, moves.Count);
        }

        [Test]
        public void WhitePawn_NotOnStartRow_OneStep()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E3);
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.E3, Team.White);

            Move toE4 = GetMoveTo(moves, Squares.E4);
            Assert.AreEqual(MoveKind.Normal, toE4.Kind);

            Assert.IsFalse(HasMoveTo(moves, Squares.E5));
            Assert.AreEqual(1, moves.Count);
        }

        [Test]
        public void BlackPawn_OnStartRow_MovesDown()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.E7);
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.E7, Team.Black);

            Move toE6 = GetMoveTo(moves, Squares.E6);
            Assert.AreEqual(MoveKind.Normal, toE6.Kind);

            Move toE5 = GetMoveTo(moves, Squares.E5);
            Assert.AreEqual(MoveKind.Normal, toE5.Kind);

            Assert.IsFalse(HasMoveTo(moves, Squares.E4));
            Assert.AreEqual(2, moves.Count);
        }

        [Test]
        public void Pawn_BlockedAhead_NoForwardMoves()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E2);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.E3);
            var pattern = new PawnPattern();

            List<Move> whitePieceMoves = GenerateMoves(pattern, board, Squares.E2, Team.White);
            List<Move> blackPieceMoves = GenerateMoves(pattern, board, Squares.E3, Team.Black);

            CollectionAssert.IsEmpty(whitePieceMoves);
            CollectionAssert.IsEmpty(blackPieceMoves);
        }

        [Test]
        public void Pawn_TwoStepsBlocked_OnlyOneStep()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E2);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.E4);
            var pattern = new PawnPattern();

            List<Move> whitePieceMoves = GenerateMoves(pattern, board, Squares.E2, Team.White);
            List<Move> blackPieceMoves = GenerateMoves(pattern, board, Squares.E4, Team.Black);

            Move whitePieceToE3 = GetMoveTo(whitePieceMoves, Squares.E3);
            Assert.AreEqual(MoveKind.Normal, whitePieceToE3.Kind);

            Move blackPieceToE3 = GetMoveTo(blackPieceMoves, Squares.E3);
            Assert.AreEqual(MoveKind.Normal, blackPieceToE3.Kind);

            Assert.AreEqual(1, blackPieceMoves.Count);
            Assert.AreEqual(1, whitePieceMoves.Count);
        }

        [Test]
        public void Pawn_EnemiesOnDiagonals_CapturesBoth()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E4);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.D5);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.F5);
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.E4, Team.White);

            Move toE5 = GetMoveTo(moves, Squares.E5);
            Assert.AreEqual(MoveKind.Normal, toE5.Kind);

            Move toD5 = GetMoveTo(moves, Squares.D5);
            Assert.AreEqual(MoveKind.Capture, toD5.Kind);

            Move toF5 = GetMoveTo(moves, Squares.F5);
            Assert.AreEqual(MoveKind.Capture, toF5.Kind);

            Assert.AreEqual(3, moves.Count);
        }

        [Test]
        public void Pawn_EnemyAhead_CannotCapture()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E4);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.E5);
            var pattern = new PawnPattern();

            List<Move> whitePieceMoves = GenerateMoves(pattern, board, Squares.E4, Team.White);
            List<Move> blackPieceMoves = GenerateMoves(pattern, board, Squares.E5, Team.Black);

            CollectionAssert.IsEmpty(blackPieceMoves);
            CollectionAssert.IsEmpty(whitePieceMoves);
        }

        [Test]
        public void Pawn_OwnPieceOnDiagonal_NoCapture()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E4);
            board.AddPiece(PieceType.Pawn, Team.White, Squares.D5);
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.E4, Team.White);

            Move toE5 = GetMoveTo(moves, Squares.E5);
            Assert.AreEqual(MoveKind.Normal, toE5.Kind);
            Assert.AreEqual(1, moves.Count);
        }

        [Test]
        public void Pawn_OnEdgeFile_StaysOnBoard()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.A2);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.B3);
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.A2, Team.White);

            Move toA3 = GetMoveTo(moves, Squares.A3);
            Assert.AreEqual(MoveKind.Normal, toA3.Kind);

            Move toA4 = GetMoveTo(moves, Squares.A4);
            Assert.AreEqual(MoveKind.Normal, toA4.Kind);

            Move toB3 = GetMoveTo(moves, Squares.B3);
            Assert.AreEqual(MoveKind.Capture, toB3.Kind);

            Assert.AreEqual(3, moves.Count);
        }

        [Test]
        public void WhitePawn_ReachesLastRow_FourPromotions()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E7);
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.E7, Team.White);

            Assert.AreEqual(4, moves.Count);

            List<Move> toE8 = moves.Where(move => move.To == Squares.E8).ToList();
            CollectionAssert.AreEquivalent(
                new PieceType?[] { PieceType.Queen, PieceType.Rook, PieceType.Bishop, PieceType.Knight },
                toE8.Select(move => move.PromoteTo));
        }

        [Test]
        public void BlackPawn_ReachesFirstRow_FourPromotions()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.E2);
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.E2, Team.Black);

            Assert.AreEqual(4, moves.Count);

            List<Move> toE1 = moves.Where(move => move.To == Squares.E1).ToList();
            CollectionAssert.AreEquivalent(
                new PieceType?[] { PieceType.Queen, PieceType.Rook, PieceType.Bishop, PieceType.Knight },
                toE1.Select(move => move.PromoteTo));
        }

        [Test]
        public void Pawn_CaptureOnLastRow_FourCapturePromotions()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E7);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.D8);
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.E7, Team.White);
            
            Assert.AreEqual(8, moves.Count);
            
            List<Move> toE8 = moves.Where(move => move.To == Squares.E8).ToList();
            Assert.IsTrue(toE8.All(move => move.Kind == MoveKind.Normal));
            Assert.AreEqual(4, toE8.Count);
            
            List<Move> toD8 = moves.Where(move => move.To == Squares.D8).ToList();
            Assert.IsTrue(toD8.All(move => move.Kind == MoveKind.Capture));
            Assert.AreEqual(4, toD8.Count);
            
            CollectionAssert.AreEquivalent(
                new PieceType?[] { PieceType.Queen, PieceType.Rook, PieceType.Bishop, PieceType.Knight },
                toE8.Select(move => move.PromoteTo));
            
            CollectionAssert.AreEquivalent(
                new PieceType?[] { PieceType.Queen, PieceType.Rook, PieceType.Bishop, PieceType.Knight },
                toD8.Select(move => move.PromoteTo));
        }

        [Test]
        public void Pawn_NotOnLastRow_NoPromotion()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E2);
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.E2, Team.White);

            moves.Where(move => move.To == Squares.E8).ToList();
            Assert.AreEqual(2, moves.Count);
            foreach (Move move in moves)
            {
                Assert.IsFalse(move.IsPromotion);
            }
        }

        [Test]
        public void WhitePawn_EnPassantAvailable_GeneratesMove()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E5);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.D5);
            board.EnPassantTarget = Squares.D6;
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.E5, Team.White);

            Move toD6 = GetMoveTo(moves, Squares.D6);
            Assert.AreEqual(MoveKind.EnPassant, toD6.Kind);
        }
        
        [Test]
        public void BlackPawn_EnPassantAvailable_GeneratesMove()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.D4);
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E4);
            board.EnPassantTarget = Squares.E3;
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.D4, Team.Black);

            Move toE3 = GetMoveTo(moves, Squares.E3);
            Assert.AreEqual(MoveKind.EnPassant, toE3.Kind);
        }
        
        [Test]
        public void Pawn_NoEnPassantTarget_NoEnPassant()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E5);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.D5);
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.E5, Team.White);

            Assert.IsFalse(moves.Any(move => move.Kind == MoveKind.EnPassant));
        }
        
        [Test]
        public void Pawn_EnPassantTargetWithoutEnemyPawn_NoEnPassant()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E5);
            board.EnPassantTarget = Squares.D6;
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.E5, Team.White);

            Assert.IsFalse(HasMoveTo(moves, Squares.D6));
        }
        
        [Test]
        public void Pawn_EnPassantTargetOnWrongRank_NoEnPassant()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.D7);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.E7);
            board.EnPassantTarget = Squares.E8;
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.D7, Team.White);
            
            Assert.IsFalse(HasMoveTo(moves, Squares.E8));
            Assert.AreEqual(4, moves.Count);
        }

        [Test]
        public void Pawn_EnPassantTargetOccupied_NoEnPassant()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E5);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.D5);
            board.AddPiece(PieceType.Rook, Team.White, Squares.D6);
            board.EnPassantTarget = Squares.D6;
            var pattern = new PawnPattern();

            List<Move> moves = GenerateMoves(pattern, board, Squares.E5, Team.White);
            
            Assert.IsFalse(moves.Any(move => move.Kind == MoveKind.EnPassant));
        }
    }
}