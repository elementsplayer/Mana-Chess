using System.Collections.Generic;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;
using static ManaChess.Tests.EditMode.MoveTestHelpers;

namespace ManaChess.Tests.EditMode
{
    public class CastlePatternTests
    {
        [Test]
        public void Kingside_AllConditionsMet_AddsCastle()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.White, Squares.H1);

            List<Move> moves = CastlePattern.Generate(board, king);

            Move toG1 = GetMoveTo(moves, Squares.G1);
            Assert.AreEqual(MoveKind.Castle, toG1.Kind);
            Assert.AreEqual(1, moves.Count);
        }

        [Test]
        public void Queenside_AllConditionsMet_AddsCastle()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.White, Squares.A1);

            List<Move> moves = CastlePattern.Generate(board, king);

            Move toC1 = GetMoveTo(moves, Squares.C1);
            Assert.AreEqual(MoveKind.Castle, toC1.Kind);
            Assert.AreEqual(1, moves.Count);
        }

        [Test]
        public void Black_Kingside_AddsCastle()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.Black, Squares.E8);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.H8);

            List<Move> moves = CastlePattern.Generate(board, king);

            Move toG8 = GetMoveTo(moves, Squares.G8);
            Assert.AreEqual(MoveKind.Castle, toG8.Kind);
        }

        [Test]
        public void KingHasMoved_NoCastle()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.White, Squares.H1);

            board.MovePiece(king, Squares.E2);
            board.MovePiece(king, Squares.E1);

            CollectionAssert.IsEmpty(CastlePattern.Generate(board, king));
        }

        [Test]
        public void RookHasMoved_NoCastle()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.H1);

            board.MovePiece(rook, Squares.H2);
            board.MovePiece(rook, Squares.H1);

            CollectionAssert.IsEmpty(CastlePattern.Generate(board, king));
        }

        [Test]
        public void KingNotOnStartSquare_NoCastle()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.D1);
            board.AddPiece(PieceType.Rook, Team.White, Squares.H1);

            CollectionAssert.IsEmpty(CastlePattern.Generate(board, king));
        }

        [Test]
        public void PieceBetween_NoCastle()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.White, Squares.H1);
            board.AddPiece(PieceType.Knight, Team.White, Squares.G1);

            List<Move> moves = CastlePattern.Generate(board, king);

            Assert.IsFalse(HasMoveTo(moves, Squares.G1));
        }

        [Test]
        public void KingInCheck_NoCastle()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.White, Squares.H1);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.E8);

            CollectionAssert.IsEmpty(CastlePattern.Generate(board, king));
        }

        [Test]
        public void PassThroughSquareAttacked_NoCastle()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.White, Squares.H1);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.F8);

            List<Move> moves = CastlePattern.Generate(board, king);

            Assert.IsFalse(HasMoveTo(moves, Squares.G1));
        }

        [Test]
        public void LandingSquareAttacked_NoCastle()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.White, Squares.H1);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.G8);

            List<Move> moves = CastlePattern.Generate(board, king);

            Assert.IsFalse(HasMoveTo(moves, Squares.G1));
        }

        [Test]
        public void Queenside_B1Attacked_StillCastles()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.B8);

            List<Move> moves = CastlePattern.Generate(board, king);

            Move toC1 = GetMoveTo(moves, Squares.C1);
            Assert.AreEqual(MoveKind.Castle, toC1.Kind);
        }
    }
}