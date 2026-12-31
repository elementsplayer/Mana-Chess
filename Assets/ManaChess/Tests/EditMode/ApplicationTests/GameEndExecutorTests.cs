using System.Collections.Generic;
using ManaChess.Application;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests how CommandExecutor ends the game and rejects commands afterwards.
    /// 测试 CommandExecutor 怎么结束比赛，以及结束后拒绝指令。
    /// </summary>
    public class GameEndExecutorTests
    {
        [Test]
        public void Execute_WhiteResigns_BlackWins()
        {
            var bus = new EventBus();
            var executor = new CommandExecutor(StandardSetup.Create(), new FakeTurn(), bus);
            var ended = new List<GameEnded>();
            bus.Subscribe<GameEnded>(ended.Add);

            CommandResult result = executor.Execute(new ResignCommand(Team.White));

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(GameResult.BlackWins, executor.Result);
            Assert.AreEqual(1, ended.Count);
            Assert.AreEqual(GameResult.BlackWins, ended[0].Result);
            Assert.AreEqual(GameEndReason.Resign, ended[0].Reason);
        }

        [Test]
        public void Execute_BlackResignsOnWhiteTurn_WhiteWins()
        {
            var bus = new EventBus();
            var executor = new CommandExecutor(StandardSetup.Create(), new FakeTurn(), bus);
            var ended = new List<GameEnded>();
            bus.Subscribe<GameEnded>(ended.Add);
            
            CommandResult result = executor.Execute(new ResignCommand(Team.Black));
            
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(1, ended.Count);
            Assert.AreEqual(GameResult.WhiteWins, executor.Result);
            Assert.AreEqual(GameEndReason.Resign, ended[0].Reason);
        }

        [Test]
        public void Execute_AfterGameEnded_GameOver()
        {
            BoardState board = StandardSetup.Create();
            var bus = new EventBus();
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            var ended = new List<GameEnded>();
            bus.Subscribe<GameEnded>(ended.Add);
            
            executor.Execute(new ResignCommand(Team.White));
            Assert.IsTrue(board.TryGetPieceAt(Squares.E2, out PieceState pieceAtE2));
            CommandResult result = 
                executor.Execute(new MoveCommand(Team.White, pieceAtE2.Id, Squares.E4));
            
            Assert.AreEqual(FailureReason.GameOver, result.Reason);
            Assert.AreEqual(1, ended.Count);
        }

        [Test]
        public void Execute_FreeKingCaptured_MoverWins()
        {
            BoardState board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.A1);
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.E1);
            board.AddPiece(PieceType.King, Team.Black, Squares.E8);
            var bus = new EventBus();
            var executor = new CommandExecutor(board, new FakeTurn(), bus, mode: MoveMode.Free);
            var ended = new List<GameEnded>();
            bus.Subscribe<GameEnded>(ended.Add);
            
            executor.Execute(new MoveCommand(Team.White, rook.Id, Squares.E8));
            
            Assert.AreEqual(1, ended.Count);
            Assert.AreEqual(GameResult.WhiteWins, executor.Result);
            Assert.AreEqual(GameEndReason.KingCaptured, ended[0].Reason);
        }

        [Test]
        public void Execute_StandardCheckmate_MoverWins()
        {
            BoardState board = BoardBeforeCheckmate(out PieceState rook);
            var bus = new EventBus();
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            var ended = new List<GameEnded>();
            bus.Subscribe<GameEnded>(ended.Add);
            
            executor.Execute(new MoveCommand(Team.White, rook.Id, Squares.B8));
            
            Assert.AreEqual(GameResult.WhiteWins, executor.Result);
            Assert.AreEqual(1, ended.Count);
            Assert.AreEqual(GameEndReason.Checkmate, ended[0].Reason);
        }

        [Test]
        public void Execute_FreeCheckmate_GameContinues()
        {
            BoardState board = BoardBeforeCheckmate(out PieceState rook);
            var bus = new EventBus();
            var executor = new CommandExecutor(board, new FakeTurn(), bus, mode: MoveMode.Free);
            var ended = new List<GameEnded>();
            bus.Subscribe<GameEnded>(ended.Add);
            
            CommandResult result = executor.Execute(new MoveCommand(Team.White, rook.Id, Squares.B8));
            
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(GameResult.Ongoing, executor.Result);
            Assert.AreEqual(0, ended.Count);
        }

        [Test]
        public void Execute_StandardStalemate_Draw()
        {
            BoardState board = BoardBeforeStalemate(out PieceState queen);
            var bus = new EventBus();
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            var ended = new List<GameEnded>();
            bus.Subscribe<GameEnded>(ended.Add);
            
            executor.Execute(new MoveCommand(Team.White, queen.Id, Squares.G6));
            
            Assert.AreEqual(1, ended.Count);
            Assert.AreEqual(GameResult.Draw, executor.Result);
            Assert.AreEqual(GameEndReason.Stalemate, ended[0].Reason);
            
        }

        [Test]
        public void Execute_FreeStalemateClaimDraw_Draw()
        {
            BoardState board = BoardBeforeStalemate(out PieceState queen);
            var bus = new EventBus();
            var turn = new FakeTurn();
            var executor = new CommandExecutor(board, turn, bus, mode: MoveMode.Free);
            var ended = new List<GameEnded>();
            bus.Subscribe<GameEnded>(ended.Add);
            
            executor.Execute(new MoveCommand(Team.White, queen.Id, Squares.G6));
            turn.CurrentTeam = Team.Black;
            CommandResult result = executor.Execute(new ClaimDrawCommand(Team.Black));
            
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(1, ended.Count);
            Assert.AreEqual(GameResult.Draw, executor.Result);
            Assert.AreEqual(GameEndReason.Stalemate, ended[0].Reason);
        }

        [Test]
        public void Execute_ClaimDrawWithoutStalemate_NotStalemate()
        {
            var bus = new EventBus();
            var executor = new CommandExecutor(StandardSetup.Create(), new FakeTurn(), bus);
            var ended = new List<GameEnded>();
            bus.Subscribe<GameEnded>(ended.Add);

            CommandResult result = executor.Execute(new ClaimDrawCommand(Team.White));
            
            Assert.AreEqual(FailureReason.NotStalemate, result.Reason);
            Assert.AreEqual(0, ended.Count);
        }
        
        private static BoardState BoardBeforeCheckmate(out PieceState rook)
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.White, Squares.A7);
            rook = board.AddPiece(PieceType.Rook, Team.White, Squares.B6);
            board.AddPiece(PieceType.King, Team.Black, Squares.H8);
            return board;
        }
        
        private static BoardState BoardBeforeStalemate(out PieceState queen)
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.F7);
            queen = board.AddPiece(PieceType.Queen, Team.White, Squares.G5);
            board.AddPiece(PieceType.King, Team.Black, Squares.H8);
            return board;
        }
    }
}