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
        public void Apply_CastleWithoutRook_Throws()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);
            var move = new Move(Squares.E1, Squares.G1, MoveKind.Castle);

            Assert.Throws<InvalidOperationException>(() => MoveApplier.Apply(board, move));
        }

        [Test]
        public void Apply_Promotion_PawnBecomesQueen()
        {
            var board = new BoardState();
            PieceState whitePawn = board.AddPiece(PieceType.Pawn, Team.White, Squares.E7);
            var move = new Move(Squares.E7, Squares.E8, MoveKind.Normal, PieceType.Queen);

            MoveApplier.Apply(board, move);

            Assert.IsTrue(board.TryGetPieceAt(Squares.E8, out PieceState pieceAtE8));
            Assert.AreSame(whitePawn, pieceAtE8);
            Assert.AreEqual(PieceType.Queen, pieceAtE8.Type);
            Assert.AreEqual(whitePawn.Id, pieceAtE8.Id);
        }

        [Test]
        public void Apply_CapturePromotion_CapturesAndPromotes()
        {
            var board = new BoardState();
            PieceState whitePawn = board.AddPiece(PieceType.Pawn, Team.White, Squares.E7);
            PieceState blackRook = board.AddPiece(PieceType.Rook, Team.Black, Squares.D8);
            var move = new Move(Squares.E7, Squares.D8, MoveKind.Capture, PieceType.Knight);

            MoveApplier.Apply(board, move);

            Assert.IsTrue(board.TryGetPieceAt(Squares.D8, out PieceState pieceAtD8));
            Assert.AreSame(whitePawn, pieceAtD8);
            Assert.AreEqual(PieceType.Knight, pieceAtD8.Type);
            Assert.IsFalse(board.TryGetPieceById(blackRook.Id, out _));
        }

        [Test]
        public void Apply_PromotionOnNonPawn_Throws()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.E7);
            var move = new Move(Squares.E7, Squares.E8, MoveKind.Normal, PieceType.Queen);

            Assert.Throws<InvalidOperationException>(() => MoveApplier.Apply(board, move));
        }

        [Test]
        public void Apply_PawnDoubleStep_SetsEnPassantTarget()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E2);
            var move = new Move(Squares.E2, Squares.E4, MoveKind.Normal);

            MoveApplier.Apply(board, move);

            Assert.AreEqual(Squares.E3, board.EnPassantTarget);
        }

        [Test]
        public void Apply_PawnSingleStep_NoEnPassantTarget()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E2);
            var move = new Move(Squares.E2, Squares.E3, MoveKind.Normal);

            MoveApplier.Apply(board, move);

            Assert.IsNull(board.EnPassantTarget);
        }

        [Test]
        public void Apply_AnyOtherMove_ClearsEnPassantTarget()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Knight, Team.White, Squares.G1);
            board.EnPassantTarget = Squares.E6;
            var move = new Move(Squares.G1, Squares.F3, MoveKind.Normal);

            MoveApplier.Apply(board, move);

            Assert.IsNull(board.EnPassantTarget);
        }

        [Test]
        public void Apply_RookMovesTwoRows_NoEnPassantTarget()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            var move = new Move(Squares.A1, Squares.A3, MoveKind.Normal);

            MoveApplier.Apply(board, move);

            Assert.IsNull(board.EnPassantTarget);
        }

        [Test]
        public void Apply_EnPassant_RemovesPawnBehind()
        {
            var board = new BoardState();
            PieceState whitePawn = board.AddPiece(PieceType.Pawn, Team.White, Squares.E5);
            PieceState blackPawn = board.AddPiece(PieceType.Pawn, Team.Black, Squares.D5);
            board.EnPassantTarget = Squares.D6;
            var move = new Move(Squares.E5, Squares.D6, MoveKind.EnPassant);

            MoveOutcome outcome = MoveApplier.Apply(board, move);

            Assert.IsTrue(board.TryGetPieceAt(Squares.D6, out PieceState pieceAtD6));
            Assert.AreSame(whitePawn, pieceAtD6);
            Assert.IsFalse(board.TryGetPieceById(blackPawn.Id, out PieceState _));
            Assert.AreEqual(Squares.D5, outcome.Captured.Value.Position);
        }

        [Test]
        public void Castle_Kingside_MovesKingAndRook()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.H1);

            var move = new Move(Squares.E1, Squares.G1, MoveKind.Castle);

            MoveApplier.Apply(board, move);

            Assert.IsTrue(board.TryGetPieceAt(Squares.G1, out PieceState pieceAtG1));
            Assert.IsTrue(board.TryGetPieceAt(Squares.F1, out PieceState pieceAtF1));
            Assert.IsFalse(board.TryGetPieceAt(Squares.H1, out _));
            Assert.AreSame(rook, pieceAtF1);
            Assert.AreSame(king, pieceAtG1);
        }

        [Test]
        public void Castle_Queenside_MovesKingAndRook()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.A1);

            var move = new Move(Squares.E1, Squares.C1, MoveKind.Castle);

            MoveOutcome outcome = MoveApplier.Apply(board, move);

            Assert.IsTrue(board.TryGetPieceAt(Squares.C1, out PieceState pieceAtC1));
            Assert.IsTrue(board.TryGetPieceAt(Squares.D1, out PieceState pieceAtD1));
            Assert.IsFalse(board.TryGetPieceAt(Squares.A1, out _));
            Assert.AreSame(rook, pieceAtD1);
            Assert.AreSame(king, pieceAtC1);
            Assert.IsNull(outcome.Captured);
        }
    }
}