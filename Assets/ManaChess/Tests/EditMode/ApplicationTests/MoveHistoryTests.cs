using System;
using ManaChess.Application;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that MoveHistory records executed moves in order and stops after Dispose.
    /// 测试 MoveHistory 按顺序记录已执行的走法，以及 Dispose 后停止记录。
    /// </summary>
    public class MoveHistoryTests
    {
        [Test]
        public void Constructor_NullBus_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new MoveHistory(null));
        }

        [Test]
        public void NewHistory_IsEmpty()
        {
            var bus = new EventBus(); 
            var history = new MoveHistory(bus);
            
            Assert.AreEqual(0, history.Records.Count);
        }

        [Test]
        public void Execute_OneMove_RecordsPlyMoverPieceAndMove()
        {
            BoardState board = StandardSetup.Create();
            var bus = new EventBus();
            var history = new MoveHistory(bus);
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            Assert.IsTrue(board.TryGetPieceAt(Squares.E2, out PieceState pawn));

            executor.Execute(new MoveCommand(Team.White, pawn.Id, Squares.E4));
            Assert.AreEqual(1, history.Records.Count);
            
            MoveRecord record = history.Records[0];
            Assert.AreEqual(1, record.Ply);
            Assert.AreEqual(Team.White, record.Mover);
            Assert.AreEqual(pawn.Id, record.PieceId);
            Assert.AreEqual(Squares.E4, record.Move.To);
        }

        [Test]
        public void Execute_TwoMoves_KeepsOrderAndPly()
        {
            BoardState board = StandardSetup.Create();
            var bus = new EventBus();
            var history = new MoveHistory(bus);
            var turn = new FakeTurn();
            var executor = new CommandExecutor(board, turn, bus);
            Assert.IsTrue(board.TryGetPieceAt(Squares.E2, out PieceState whitePawn));
            Assert.IsTrue(board.TryGetPieceAt(Squares.E7, out PieceState blackPawn));
            
            executor.Execute(new MoveCommand(Team.White, whitePawn.Id, Squares.E4));
            turn.CurrentTeam = Team.Black;
            executor.Execute(new MoveCommand(Team.Black, blackPawn.Id, Squares.E5));
            Assert.AreEqual(2, history.Records.Count);
            
            MoveRecord whiteRecord = history.Records[0];
            MoveRecord blackRecord = history.Records[1];
            Assert.AreEqual(1, whiteRecord.Ply);
            Assert.AreEqual(2, blackRecord.Ply);
            Assert.AreEqual(Team.Black, blackRecord.Mover);
            Assert.AreEqual(Squares.E5, blackRecord.Move.To);
        }

        [Test]
        public void Execute_IllegalMove_NotRecorded()
        {
            BoardState board = StandardSetup.Create();
            var bus = new EventBus();
            var history = new MoveHistory(bus);
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            Assert.IsTrue(board.TryGetPieceAt(Squares.E2, out PieceState pawn));

            executor.Execute(new MoveCommand(Team.White, pawn.Id, Squares.E5));
            
            Assert.AreEqual(0, history.Records.Count);
        }

        [Test]
        public void Execute_Castle_RecordsOneEntry()
        {
            BoardState board = new BoardState();
            PieceState whiteKing = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.White, Squares.H1);
            board.AddPiece(PieceType.King, Team.Black, Squares.A8);
            var turn = new FakeTurn();
            var bus = new EventBus();
            var executor = new CommandExecutor(board, turn, bus);
            var history = new MoveHistory(bus);
            
            executor.Execute(new MoveCommand(Team.White, whiteKing.Id, Squares.G1));
            Assert.AreEqual(1, history.Records.Count);
            
            MoveRecord record = history.Records[0]; 
            Assert.AreEqual(MoveKind.Castle, record.Move.Kind);
        }

        [Test]
        public void Dispose_ThenExecute_NotRecorded()
        {
            BoardState board = StandardSetup.Create();
            var bus = new EventBus();
            var history = new MoveHistory(bus);
            var executor = new CommandExecutor(board, new FakeTurn(), bus);
            Assert.IsTrue(board.TryGetPieceAt(Squares.E2, out PieceState pawn));

            history.Dispose();
            executor.Execute(new MoveCommand(Team.White, pawn.Id, Squares.E4));
            
            Assert.AreEqual(0, history.Records.Count);
        }
    }
}