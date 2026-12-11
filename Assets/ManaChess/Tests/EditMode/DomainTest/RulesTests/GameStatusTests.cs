using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests check, checkmate and stalemate detection.
    /// 测试将军、将死、逼和的判断。
    /// </summary>
    public class GameStatusTests
    {
        [Test]
        public void IsCheckmate_BackRankMate_True()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.Black, Squares.G8);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.F7);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.G7);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.H7);
            board.AddPiece(PieceType.Rook, Team.White, Squares.A8);
            board.AddPiece(PieceType.King, Team.White, Squares.G1);
            var status = new GameStatus(board);

            Assert.IsTrue(status.IsCheckmate(Team.Black));
        }

        [Test]
        public void IsCheckmate_KingCanEscape_False()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.Black, Squares.G8);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.F7);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.G7);
            board.AddPiece(PieceType.Rook, Team.White, Squares.A8);
            board.AddPiece(PieceType.King, Team.White, Squares.G1);
            var status = new GameStatus(board);

            Assert.IsFalse(status.IsCheckmate(Team.Black));
        }

        [Test]
        public void IsCheckmate_CanBlock_False()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.Black, Squares.G8);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.F7);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.G7);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.H7);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.D6);
            board.AddPiece(PieceType.Rook, Team.White, Squares.A8);
            board.AddPiece(PieceType.King, Team.White, Squares.G1);
            var status = new GameStatus(board);

            Assert.IsFalse(status.IsCheckmate(Team.Black));
        }

        [Test]
        public void IsCheckmate_OpeningPosition_False()
        {
            BoardState board = StandardSetup.Create();
            var status = new GameStatus(board);
            
            Assert.IsFalse(status.IsCheckmate(Team.White));
            Assert.IsFalse(status.IsCheckmate(Team.Black));
        }

        [Test]
        public void IsStalemate_NoMovesNotInCheck_True()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.Black, Squares.A8);
            board.AddPiece(PieceType.Queen, Team.White, Squares.C7);
            board.AddPiece(PieceType.King, Team.White, Squares.B6);
            var status = new GameStatus(board);

            Assert.IsTrue(status.IsStalemate(Team.Black));
        }

        [Test]
        public void IsStalemate_WhenCheckmated_False()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.Black, Squares.G8);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.F7);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.G7);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.H7);
            board.AddPiece(PieceType.Rook, Team.White, Squares.A8);
            board.AddPiece(PieceType.King, Team.White, Squares.G1);
            var status = new GameStatus(board);

            Assert.IsFalse(status.IsStalemate(Team.Black));
        }

        [Test]
        public void IsStalemate_OpeningPosition_False()
        {
            BoardState board = StandardSetup.Create();
            var status = new GameStatus(board);
            
            Assert.IsFalse(status.IsStalemate(Team.White));
            Assert.IsFalse(status.IsStalemate(Team.Black));
        }

        [Test]
        public void Status_SeesBoardChanges()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);
            var status = new GameStatus(board);
            Assert.IsFalse(status.IsInCheck(Team.White));
            
            board.AddPiece(PieceType.Rook, Team.Black, Squares.E8);
            Assert.IsTrue(status.IsInCheck(Team.White));
            
        }
    }
}