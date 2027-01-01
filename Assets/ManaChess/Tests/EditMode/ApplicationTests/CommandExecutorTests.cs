using System.Collections.Generic;
using ManaChess.Application;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests command validation, board changes and published events of CommandExecutor.
    /// 测试 CommandExecutor 的指令检查、棋盘变化与发出的 event。
    /// </summary>
    public class CommandExecutorTests
    {
        [Test]
        public void Execute_LegalMove_SucceedsAndMovesPiece()
        {
            BoardState board = StandardSetup.Create();
            var turn = new FakeTurn();
            var bus = new EventBus();
            var executor = new CommandExecutor(board, turn, bus);
            Assert.IsTrue(board.TryGetPieceAt(Squares.E2, out PieceState pawn));

            CommandResult result = executor.Execute(new MoveCommand(Team.White, pawn.Id, Squares.E4));
            Assert.IsTrue(result.IsSuccess);
            Assert.IsTrue(board.TryGetPieceAt(Squares.E4, out PieceState pieceAtE4));
            Assert.AreSame(pawn, pieceAtE4);
        }

        [Test]
        public void Execute_UnknownPiece_PieceNotFound()
        {
            BoardState board = StandardSetup.Create();
            var turn = new FakeTurn();
            var bus = new EventBus();
            var executor = new CommandExecutor(board, turn, bus);

            CommandResult result = executor.Execute(new MoveCommand(Team.White, new PieceId(999), Squares.E4));
            Assert.AreEqual(FailureReason.PieceNotFound, result.Reason);
        }

        [Test]
        public void Execute_OpponentsPiece_NotYourPiece()
        {
            BoardState board = StandardSetup.Create();
            var turn = new FakeTurn();
            var bus = new EventBus();
            var executor = new CommandExecutor(board, turn, bus);
            Assert.IsTrue(board.TryGetPieceAt(Squares.E7, out PieceState blackPawn));

            CommandResult result = executor.Execute(new MoveCommand(Team.White, blackPawn.Id, Squares.E4));
            Assert.AreEqual(FailureReason.NotYourPiece, result.Reason);
        }

        [Test]
        public void Execute_WrongTurn_NotYourTurn()
        {
            BoardState board = StandardSetup.Create();
            var turn = new FakeTurn();
            var bus = new EventBus();
            turn.CurrentTeam = Team.Black;
            var executor = new CommandExecutor(board, turn, bus);
            Assert.IsTrue(board.TryGetPieceAt(Squares.E2, out PieceState pawn));

            CommandResult result = executor.Execute(new MoveCommand(Team.White, pawn.Id, Squares.E4));
            Assert.AreEqual(FailureReason.NotYourTurn, result.Reason);
        }

        [Test]
        public void Execute_IllegalTarget_IllegalMove()
        {
            BoardState board = StandardSetup.Create();
            var turn = new FakeTurn();
            var bus = new EventBus();
            var executor = new CommandExecutor(board, turn, bus);
            Assert.IsTrue(board.TryGetPieceAt(Squares.E2, out PieceState pawn));
            
            CommandResult result = executor.Execute(new MoveCommand(Team.White, pawn.Id, Squares.E5));
            Assert.AreEqual(FailureReason.IllegalMove, result.Reason);
        }

        [Test]
        public void Execute_Failure_BoardUnchangedAndNoEvents()
        {
            BoardState board = StandardSetup.Create();
            var bus = new EventBus();
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            Assert.IsTrue(board.TryGetPieceAt(Squares.E2, out PieceState pawn));
            var executed = new List<MoveExecuted>();
            bus.Subscribe<MoveExecuted>(executed.Add);

            CommandResult result = executor.Execute(new MoveCommand(Team.White, pawn.Id, Squares.E5));

            Assert.IsFalse(result.IsSuccess);
            Assert.IsTrue(board.TryGetPieceAt(Squares.E2, out PieceState pieceAtE2));
            Assert.AreSame(pawn, pieceAtE2);
            Assert.AreEqual(0, executed.Count);
            
        }

        [Test]
        public void Execute_Capture_PublishesPieceCaptured()
        {
            BoardState board = new BoardState();
            PieceState whiteRook = board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            PieceState blackPawn = board.AddPiece(PieceType.Pawn, Team.Black, Squares.A5);
            board.AddPiece(PieceType.King, Team.Black, Squares.H1);
            board.AddPiece(PieceType.King, Team.White, Squares.H8);
            var turn = new FakeTurn();
            var bus = new EventBus();
            var executor = new CommandExecutor(board, turn, bus);
            var captured = new List<PieceCaptured>();
            bus.Subscribe<PieceCaptured>(captured.Add);
            
            executor.Execute(new MoveCommand(Team.White, whiteRook.Id, Squares.A5));
            
            Assert.AreEqual(1, captured.Count);
            Assert.AreEqual(blackPawn.Id, captured[0].PieceId);
            Assert.AreEqual(Squares.A5, captured[0].At);

        }

        [Test]
        public void Execute_Castle_PublishesTwoPieceMoved()
        {
            BoardState board = new BoardState();
            PieceState king = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.H1);
            board.AddPiece(PieceType.King, Team.Black, Squares.A8);
            var turn = new FakeTurn();
            var bus = new EventBus();
            var executor = new CommandExecutor(board, turn, bus);
            var moved = new List<PieceMoved>();
            bus.Subscribe<PieceMoved>(moved.Add);
            
            executor.Execute(new MoveCommand(Team.White, king.Id, Squares.G1));
            
            Assert.AreEqual(2, moved.Count);
            Assert.AreEqual(rook.Id, moved[1].PieceId);
            Assert.AreEqual(Squares.H1, moved[1].From);
            Assert.AreEqual(Squares.F1, moved[1].To);
        }

        [Test]
        public void Execute_PromotionWithoutChoice_IllegalMove()
        {
            var board = new BoardState();
            PieceState pawn = board.AddPiece(PieceType.Pawn, Team.White, Squares.A7);
            board.AddPiece(PieceType.King, Team.White, Squares.H1);
            board.AddPiece(PieceType.King, Team.Black, Squares.H8);
            var executor = new CommandExecutor(board, new FakeTurn(), new EventBus());

            CommandResult result = executor.Execute(new MoveCommand(Team.White, pawn.Id, Squares.A8));

            Assert.AreEqual(FailureReason.IllegalMove, result.Reason);
        }

        [Test]
        public void Execute_Promotion_PublishesPiecePromoted()
        {
            var board = new BoardState();
            PieceState pawn = board.AddPiece(PieceType.Pawn, Team.White, Squares.A7);
            board.AddPiece(PieceType.King, Team.White, Squares.H1);
            board.AddPiece(PieceType.King, Team.Black, Squares.H8);
            var bus = new EventBus();
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            var promoted = new List<PiecePromoted>();
            bus.Subscribe<PiecePromoted>(promoted.Add);

            executor.Execute(new MoveCommand(Team.White, pawn.Id, Squares.A8, PieceType.Knight));

            Assert.AreEqual(1, promoted.Count);
            Assert.AreEqual(PieceType.Knight, promoted[0].NewType);
        }

        [Test]
        public void Execute_GivesCheck_PublishesCheckGiven()
        {
            var board = new BoardState();
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            board.AddPiece(PieceType.King, Team.White, Squares.H1);
            board.AddPiece(PieceType.King, Team.Black, Squares.E8);
            var bus = new EventBus();
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            var checks = new List<CheckGiven>();
            bus.Subscribe<CheckGiven>(checks.Add);

            executor.Execute(new MoveCommand(Team.White, rook.Id, Squares.E1));

            Assert.AreEqual(1, checks.Count);
            Assert.AreEqual(Team.Black, checks[0].CheckedTeam);
            Assert.AreEqual(rook.Id, checks[0].CheckingPieceId);
        }
    }
    
    public sealed class FakeTurn : ITurnQuery
    {
        public Team CurrentTeam { get; set; } = Team.White;

        public Team GetLocalTeam()
        {
            return Team.White;
        }
    }
}