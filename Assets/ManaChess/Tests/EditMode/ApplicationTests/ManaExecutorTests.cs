using ManaChess.Application;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that CommandExecutor gives mana to the moving piece after each move.
    /// 测试 CommandExecutor 在每步棋之后，把 mana 加给走的那颗棋子。
    /// </summary>
    public class ManaExecutorTests
    {
        [Test]
        public void Execute_NormalMove_MoverGainsOne()
        {
            BoardState board = StandardSetup.Create();
            var bus = new EventBus();
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            Assert.IsTrue(board.TryGetPieceAt(Squares.G1, out PieceState knight));
            int manaSeenByListener = -1;
            bus.Subscribe<MoveExecuted>(_ => manaSeenByListener = knight.Mana);

            executor.Execute(new MoveCommand(Team.White, knight.Id, Squares.F3));

            Assert.AreEqual(1, manaSeenByListener);
            Assert.AreEqual(1, knight.Mana);
        }

        [Test]
        public void Execute_Capture_MoverGainsTwo()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            board.AddPiece(PieceType.King, Team.White, Squares.H1);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.A5);
            board.AddPiece(PieceType.King, Team.Black, Squares.H8);
            var bus = new EventBus();
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            
            Assert.IsTrue(board.TryGetPieceAt(Squares.A1, out PieceState rook));
            
            executor.Execute(new MoveCommand(Team.White, rook.Id, Squares.A5));
            
            Assert.AreEqual(2, rook.Mana);
        }

        [Test]
        public void Execute_GivesCheck_MoverGainsTwo()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            board.AddPiece(PieceType.King, Team.White, Squares.H1);
            board.AddPiece(PieceType.King, Team.Black, Squares.E8);
            var bus = new EventBus();
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            
            Assert.IsTrue(board.TryGetPieceAt(Squares.A1, out PieceState rook));
            
            executor.Execute(new MoveCommand(Team.White, rook.Id, Squares.E1));
            
            Assert.AreEqual(2, rook.Mana);
        }

        [Test]
        public void Execute_DiscoveredCheck_MoverGainsCheckMana()
        {
            var board = new BoardState();
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.E1);
            board.AddPiece(PieceType.Knight, Team.White, Squares.E4);
            board.AddPiece(PieceType.King, Team.White, Squares.H1);
            board.AddPiece(PieceType.King, Team.Black, Squares.E8);
            var bus = new EventBus();
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            
            Assert.IsTrue(board.TryGetPieceAt(Squares.E4, out PieceState knight));
            
            executor.Execute(new MoveCommand(Team.White, knight.Id, Squares.C3));
            
            Assert.AreEqual(2, knight.Mana);
            Assert.AreEqual(0, rook.Mana);
        }

        [Test]
        public void Execute_Castle_OnlyKingGains()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.H1);
            board.AddPiece(PieceType.King, Team.Black, Squares.E8);
            var bus = new EventBus();
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            
            Assert.IsTrue(board.TryGetPieceAt(Squares.E1, out PieceState whiteKing));
            
            executor.Execute(new MoveCommand(Team.White, whiteKing.Id, Squares.G1));
            
            Assert.AreEqual(1, whiteKing.Mana);
            Assert.AreEqual(0, rook.Mana);
        }

        [Test]
        public void Execute_IllegalMove_NoMana()
        {
            BoardState board = StandardSetup.Create();
            var bus = new EventBus();
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            Assert.IsTrue(board.TryGetPieceAt(Squares.E2, out PieceState pawn));

            executor.Execute(new MoveCommand(Team.White, pawn.Id, Squares.E5));
            
            Assert.AreEqual(0, pawn.Mana);
        }
    }
}