using System.Collections.Generic;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;
using static ManaChess.Tests.EditMode.MoveTestHelpers;

namespace ManaChess.Tests.EditMode
{
    public class SlidePatternTests
    {
        [Test]
        public void Rook_EmptyBoard_FourteenMoves()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.D4);
            var pattern = new SlidePattern(Directions.Orthogonal, SlidePattern.Unlimited);

            List<Move> moves = GenerateMoves(pattern, board, Squares.D4, Team.White);

            Assert.AreEqual(14, moves.Count);
        }

        [Test]
        public void Bishop_EmptyBoard_ThirteenMoves()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Bishop, Team.White, Squares.D4);
            var pattern = new SlidePattern(Directions.Diagonal, SlidePattern.Unlimited);

            List<Move> moves = GenerateMoves(pattern, board, Squares.D4, Team.White);

            Assert.AreEqual(13, moves.Count);
        }

        [Test]
        public void Rook_InCorner_FourteenMoves()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            var pattern = new SlidePattern(Directions.Orthogonal, SlidePattern.Unlimited);

            List<Move> moves = GenerateMoves(pattern, board, Squares.A1, Team.White);

            Assert.AreEqual(14, moves.Count);
        }

        [Test]
        public void King_EmptyBoard_EightMoves()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.D4);
            var pattern = new SlidePattern(Directions.OrthogonalAndDiagonal, 1);

            List<Move> moves = GenerateMoves(pattern, board, Squares.D4, Team.White);

            Assert.AreEqual(8, moves.Count);
        }

        [Test]
        public void Queen_EmptyBoard_TwentySevenMoves()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Queen, Team.White, Squares.D4);
            var pattern = new SlidePattern(Directions.OrthogonalAndDiagonal, SlidePattern.Unlimited);

            List<Move> moves = GenerateMoves(pattern, board, Squares.D4, Team.White);

            Assert.AreEqual(27, moves.Count);
        }

        [Test]
        public void Rook_BlockedByOwnPiece_StopsBefore()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.D1);
            board.AddPiece(PieceType.Pawn, Team.White, Squares.D3);
            var pattern = new SlidePattern(Directions.Orthogonal, SlidePattern.Unlimited);

            List<Move> moves = GenerateMoves(pattern, board, Squares.D1, Team.White);

            Assert.AreEqual(8, moves.Count);

            Move toD2 = GetMoveTo(moves, Squares.D2);
            Assert.AreEqual(MoveKind.Normal, toD2.Kind);

            Assert.IsFalse(HasMoveTo(moves, Squares.D3));
            Assert.IsFalse(HasMoveTo(moves, Squares.D4));
        }

        [Test]
        public void Rook_EnemyInPath_CapturesAndStops()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.D1);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.D5);
            var pattern = new SlidePattern(Directions.Orthogonal, SlidePattern.Unlimited);

            List<Move> moves = GenerateMoves(pattern, board, Squares.D1, Team.White);

            Move toD4 = GetMoveTo(moves, Squares.D4);
            Assert.AreEqual(MoveKind.Normal, toD4.Kind);

            Move toD5 = GetMoveTo(moves, Squares.D5);
            Assert.AreEqual(MoveKind.Capture, toD5.Kind);

            Assert.IsFalse(HasMoveTo(moves, Squares.D6));
        }

        [Test]
        public void Generate_AllMovesStartFromOrigin()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.D4);

            var pattern = new SlidePattern(Directions.Orthogonal, SlidePattern.Unlimited);

            List<Move> moves = GenerateMoves(pattern, board, Squares.D4, Team.White);
            foreach (Move move in moves)
            {
                Assert.AreEqual(Squares.D4, move.From);
            }
        }

        [Test]
        public void Rook_SurroundedByOwnPieces_NoMoves()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            board.AddPiece(PieceType.Pawn, Team.White, Squares.A2);
            board.AddPiece(PieceType.Knight, Team.White, Squares.B1);

            var pattern = new SlidePattern(Directions.Orthogonal, SlidePattern.Unlimited);

            List<Move> moves = GenerateMoves(pattern, board, Squares.A1, Team.White);
            CollectionAssert.IsEmpty(moves);
        }
    }
}