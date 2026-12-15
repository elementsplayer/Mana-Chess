using System.Collections.Generic;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;
using static ManaChess.Tests.EditMode.MoveTestHelpers;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that illegal moves (leaving own king attacked) are removed by trying each move on a clone.
    /// 测试会让自己的王被攻击的走法会被排除（在复制的棋盘上试走）。
    /// </summary>
    public class LegalMoveFilterTests
    {
        [Test]
        public void PinnedRook_CanOnlyMoveAlongPin()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.E2);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.E8);

            List<Move> moves = LegalMoveFilter.GetLegalMoves(board, rook);

            Assert.IsFalse(HasMoveTo(moves, Squares.D2));
            Move toE8 = GetMoveTo(moves, Squares.E8);
            Assert.AreEqual(MoveKind.Capture, toE8.Kind);
            Assert.AreEqual(6, moves.Count);
        }

        [Test]
        public void King_CannotMoveIntoAttack()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.D8);

            List<Move> moves = LegalMoveFilter.GetLegalMoves(board, king);

            Assert.IsFalse(HasMoveTo(moves, Squares.D1));
            Assert.IsFalse(HasMoveTo(moves, Squares.D2));
            Assert.IsTrue(HasMoveTo(moves, Squares.E2));
        }

        [Test]
        public void InCheck_OnlyBlockingMoveAllowed()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);
            PieceState whiteRook = board.AddPiece(PieceType.Rook, Team.White, Squares.A3);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.E8);

            List<Move> moves = LegalMoveFilter.GetLegalMoves(board, whiteRook);

            Assert.AreEqual(1, moves.Count);
            Assert.IsTrue(HasMoveTo(moves, Squares.E3));
        }

        [Test]
        public void InCheck_CaptureCheckingPiece_Allowed()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);
            PieceState bishop = board.AddPiece(PieceType.Bishop, Team.White, Squares.B2);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.E5);

            List<Move> moves = LegalMoveFilter.GetLegalMoves(board, bishop);

            Move toE5 = GetMoveTo(moves, Squares.E5);
            Assert.AreEqual(MoveKind.Capture, toE5.Kind);
        }

        [Test]
        public void King_CannotCaptureDefendedPiece()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.E2);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.E8);

            List<Move> moves = LegalMoveFilter.GetLegalMoves(board, king);

            Assert.IsFalse(HasMoveTo(moves, Squares.E2));
        }

        [Test]
        public void EnPassant_ExposingKing_NotAllowed()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.A5);
            PieceState pawn = board.AddPiece(PieceType.Pawn, Team.White, Squares.D5);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.E5);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.H5);
            board.EnPassantTarget = Squares.E6;

            List<Move> moves = LegalMoveFilter.GetLegalMoves(board, pawn);

            Assert.IsFalse(HasMoveTo(moves, Squares.E6));
        }

        [Test]
        public void NoKingOnBoard_AllPseudoMovesLegal()
        {
            var board = new BoardState();
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.A1);

            List<Move> moves = LegalMoveFilter.GetLegalMoves(board, rook);

            Assert.AreEqual(14, moves.Count);
        }

        [Test]
        public void GetLegalMoves_DoesNotChangeOriginalBoard()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.E2);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.E8);

            LegalMoveFilter.GetLegalMoves(board, rook);

            Assert.IsTrue(board.TryGetPieceAt(Squares.E2, out PieceState pieceAtE2));
            Assert.AreSame(rook, pieceAtE2);
            Assert.IsFalse(board.TryGetPieceAt(Squares.E3, out _));
        }

        [Test]
        public void IsInCheck_KingAttacked_True()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.E8);

            Assert.IsTrue(LegalMoveFilter.IsInCheck(board, Team.White));
        }

        [Test]
        public void IsInCheck_KingSafe_False()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.D8);

            Assert.IsFalse(LegalMoveFilter.IsInCheck(board, Team.White));
        }

        [Test]
        public void GetAllLegalMoves_Opening_Twenty()
        {
            BoardState board = StandardSetup.Create();
            List<Move> moves = LegalMoveFilter.GetAllLegalMoves(board, Team.White);

            Assert.AreEqual(20, moves.Count);
        }
    }
}