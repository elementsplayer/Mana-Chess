using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that a placeholder card can always be played and changes nothing.
    /// 测试空白卡永远可以打出去，而且什么都不会改变。
    /// </summary>
    public class PlaceholderEffectTests
    {
        [Test]
        public void CanUse_NothingChosen_ReturnsTrue()
        {
            BoardState board = new BoardState();
            var effect = new PlaceholderEffect("freeze");
            
            Assert.IsTrue(effect.CanUse(board, Team.White, null, null));
        }
        
        [Test]
        public void Apply_AnyPiece_ChangesNothing()
        {
            BoardState board = new BoardState();
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.D4);
            var effect = new PlaceholderEffect("teleport");
            effect.Apply(board, Team.White, rook, Squares.D6);
            
            Assert.IsTrue(board.TryGetPieceAt(Squares.D4, out PieceState pieceAtD4));
            Assert.AreSame(rook, pieceAtD4);
            Assert.IsFalse(board.TryGetPieceAt(Squares.D6, out _));
        }
    }
}