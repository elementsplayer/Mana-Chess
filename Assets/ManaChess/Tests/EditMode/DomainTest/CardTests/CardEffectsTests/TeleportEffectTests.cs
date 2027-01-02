using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests where the teleport card can send a piece.
    /// 测试传送卡可以把棋子送去哪里。
    /// </summary>
    public class TeleportEffectTests
    {
        [Test]
        public void CanUse_EmptySquareTwoAway_ReturnsTrue()
        {
            var board = new BoardState();
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.D4);
            var teleport = new TeleportEffect();

            bool canUse = teleport.CanUse(board, Team.White, rook, Squares.F6);

            Assert.IsTrue(canUse);
        }
        
        [Test]
        public void CanUse_ThreeSquaresAway_ReturnsFalse()
        {
            var board = new BoardState();
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.D4);
            var teleport = new TeleportEffect();

            bool canUse = teleport.CanUse(board, Team.White, rook, Squares.D7);

            Assert.IsFalse(canUse);
        }

        [Test]
        public void CanUse_KnightShape_ReturnsTrue()
        {
            var board = new BoardState();
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.D4);
            var teleport = new TeleportEffect();

            bool canUse = teleport.CanUse(board, Team.White, rook, Squares.E6);

            Assert.IsTrue(canUse);
        }

        [Test]
        public void CanUse_PieceInBetween_ReturnsTrue()
        {
            var board = new BoardState();
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.D4);
            board.AddPiece(PieceType.Pawn, Team.White, Squares.D5);
            var teleport = new TeleportEffect();

            bool canUse = teleport.CanUse(board, Team.White, rook, Squares.D6);

            Assert.IsTrue(canUse);
        }

        [Test]
        public void CanUse_OccupiedTarget_ReturnsFalse()
        {
            var board = new BoardState();
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.D4);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.D5);
            var teleport = new TeleportEffect();

            bool canUse = teleport.CanUse(board, Team.White, rook, Squares.D5);

            Assert.IsFalse(canUse);
        }

        [Test]
        public void CanUse_NoTarget_ReturnsFalse()
        {
            var board = new BoardState();
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.D4);
            var teleport = new TeleportEffect();

            bool canUse = teleport.CanUse(board, Team.White, rook, null);

            Assert.IsFalse(canUse);
        }
        
        [Test]
        public void CanUse_King_ReturnsFalse()
        {
            var board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.D4);
            var teleport = new TeleportEffect();

            bool canUse = teleport.CanUse(board, Team.White, king, Squares.D5);

            Assert.IsFalse(canUse);
        }
        
        [Test]
        public void CanUse_PawnToLastRow_ReturnsFalse()
        {
            var board = new BoardState();
            PieceState pawn = board.AddPiece(PieceType.Pawn, Team.White, Squares.D7);
            var teleport = new TeleportEffect();

            bool canUse = teleport.CanUse(board, Team.White, pawn, Squares.D8);

            Assert.IsFalse(canUse);
        }

        [Test]
        public void Apply_EmptySquare_MovesPiece()
        {
            var board = new BoardState();
            PieceState rook = board.AddPiece(PieceType.Pawn, Team.White, Squares.D5);
            var teleport = new TeleportEffect();

            teleport.Apply(board, Team.White, rook, Squares.D6);
            
            Assert.IsTrue(board.TryGetPieceAt(Squares.D6, out PieceState pieceAtD6));
            Assert.AreSame(rook, pieceAtD6);
            Assert.IsFalse(board.TryGetPieceAt(Squares.D5, out _));
        }
    }
}