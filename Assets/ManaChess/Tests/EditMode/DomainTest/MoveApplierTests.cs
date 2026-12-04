using System;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    public class MoveApplierTests
    {
        [Test]
        public void Apply_NormalMove_PieceAtNewSquare()
        {
            var board = new BoardState();
            PieceState whitePawn = board.AddPiece(PieceType.Pawn, Team.White, Squares.E2);
            var move = new Move(Squares.E2, Squares.E4, MoveKind.Normal);
            
            MoveApplier.Apply(board, move);

            Assert.IsFalse(board.TryGetPieceAt(Squares.E2, out _));
            Assert.IsTrue(board.TryGetPieceAt(Squares.E4, out PieceState pieceAtE4));
            Assert.AreSame(whitePawn, pieceAtE4);
            Assert.IsTrue(whitePawn.HasMoved);
        }

        [Test]
        public void Apply_NormalMove_NothingCaptured()
        {
            var board = new BoardState();
            PieceState whitePawn = board.AddPiece(PieceType.Pawn, Team.White, Squares.E2);
            var move = new Move(Squares.E2, Squares.E4, MoveKind.Normal);

            MoveOutcome outcome = MoveApplier.Apply(board, move);

            Assert.IsFalse(outcome.Captured.HasValue);
            Assert.AreEqual(whitePawn.Id, outcome.MovedPieceId);
        }

        [Test]
        public void Apply_Capture_RemovesEnemyAndMoves()
        {
            var board = new BoardState();
            PieceState whiteRook = board.AddPiece(PieceType.Rook, Team.White, Squares.D1);
            PieceState blackPawn = board.AddPiece(PieceType.Pawn, Team.Black, Squares.D5);
            var move = new Move(Squares.D1, Squares.D5, MoveKind.Capture);

            MoveApplier.Apply(board, move);

            Assert.IsFalse(board.TryGetPieceAt(Squares.D1, out _));
            Assert.IsTrue(board.TryGetPieceAt(Squares.D5, out PieceState pieceAtE5));
            Assert.AreSame(whiteRook, pieceAtE5);
            Assert.IsFalse(board.TryGetPieceById(blackPawn.Id, out _));
            Assert.IsTrue(whiteRook.HasMoved);
            Assert.AreEqual(1, board.GetAllPieces().Count);
        }

        [Test]
        public void Apply_Capture_ReportsCapturedPiece()
        {
            var board = new BoardState();
            PieceState whiteRook = board.AddPiece(PieceType.Rook, Team.White, Squares.D1);
            PieceState blackPawn = board.AddPiece(PieceType.Pawn, Team.Black, Squares.D5);
            var move = new Move(Squares.D1, Squares.D5, MoveKind.Capture);

            MoveOutcome outcome = MoveApplier.Apply(board, move);

            Assert.IsTrue(outcome.Captured.HasValue);
            Assert.AreEqual(blackPawn.Id, outcome.Captured.Value.Id);
            Assert.AreEqual(blackPawn.Team, outcome.Captured.Value.Team);
            Assert.AreEqual(blackPawn.Type, outcome.Captured.Value.Type);
            Assert.AreEqual(Squares.D5, outcome.Captured.Value.Position);
        }

        [Test]
        public void Apply_NoPieceAtFrom_Throws()
        {
            var board = new BoardState();
            var move = new Move(Squares.D1, Squares.D5, MoveKind.Normal);

            Assert.Throws<InvalidOperationException>(() => MoveApplier.Apply(board, move));
        }

        [Test]
        public void Apply_CaptureOnEmptySquare_Throws()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.D1);
            var move = new Move(Squares.D1, Squares.D5, MoveKind.Capture);

            Assert.Throws<InvalidOperationException>(() => MoveApplier.Apply(board, move));
        }

        [Test]
        public void Apply_CaptureOwnPiece_Throws()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.D1);
            board.AddPiece(PieceType.Pawn, Team.White, Squares.D5);
            var move = new Move(Squares.D1, Squares.D5, MoveKind.Capture);

            Assert.Throws<InvalidOperationException>(() => MoveApplier.Apply(board, move));
        }

        [Test]
        public void Apply_UnsupportedKind_Throws()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);
            var move = new Move(Squares.E1, Squares.G1, MoveKind.Castle);

            Assert.Throws<NotSupportedException>(() => MoveApplier.Apply(board, move));
        }
    }
}