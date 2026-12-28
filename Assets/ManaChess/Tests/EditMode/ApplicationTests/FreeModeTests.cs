using System.Collections.Generic;
using ManaChess.Application;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that free mode allows moves that leave the own king in check, and standard mode does not.
    /// 测试自由模式允许让自己的王被将军的走法，普通模式不允许。
    /// </summary>
    public class FreeMoveTests
    {
        [Test]
        public void GetLegalMoves_FreePinnedRook_CanLeaveTheLine()
        {
            BoardState board = BoardWithPinnedRook(out PieceState rook);
            var query = new MoveQuery(board, MoveMode.Free);

            Assert.AreEqual(13, query.GetLegalMoves(rook.Id).Count);
        }

        [Test]
        public void GetLegalMoves_DefaultPinnedRook_StaysOnTheLine()
        {
            BoardState board = BoardWithPinnedRook(out PieceState rook);
            var query = new MoveQuery(board);
            
            Assert.AreEqual(6, query.GetLegalMoves(rook.Id).Count);
        }

        [Test]
        public void Execute_FreePinnedRook_Succeeds()
        {
            BoardState board = BoardWithPinnedRook(out PieceState rook);
            
            var executor = new CommandExecutor(
                board, new FakeTurn(), new EventBus(), mode: MoveMode.Free);
            
            CommandResult result = executor.Execute(
                new MoveCommand(Team.White, rook.Id, Squares.A2));
                
            Assert.IsTrue(result.IsSuccess);
            Assert.IsTrue(board.TryGetPieceAt(Squares.A2, out PieceState pieceAtA2));
            Assert.AreSame(rook, pieceAtA2);
        }

        [Test]
        public void Execute_DefaultPinnedRook_IllegalMove()
        {
            BoardState board = BoardWithPinnedRook(out PieceState rook);
            
            var executor = new CommandExecutor(
                board, new FakeTurn(), new EventBus());
            
            CommandResult result = executor.Execute(
                new MoveCommand(Team.White, rook.Id, Squares.A2));
                
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual(FailureReason.IllegalMove, result.Reason);
        }

        [Test]
        public void Execute_FreeWrongShape_IllegalMove()
        {
            BoardState board = BoardWithPinnedRook(out PieceState rook);
            
            var executor = new CommandExecutor(
                board, new FakeTurn(), new EventBus(), mode: MoveMode.Free);
            
            CommandResult result = executor.Execute(
                new MoveCommand(Team.White, rook.Id, Squares.A3));
                
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual(FailureReason.IllegalMove, result.Reason);
        }

        [Test]
        public void Replay_FreeMove_KeepsMode()
        {
            BoardState board = BoardWithPinnedRook(out PieceState rook);
            BoardState start = board.Clone();
            
            var bus = new EventBus();
            var history = new MoveHistory(bus);
            
            var executor = new CommandExecutor(
                board, new FakeTurn(), bus, mode: MoveMode.Free);
            
            CommandResult result = executor.Execute(
                new MoveCommand(Team.White, rook.Id, Squares.A2));
            
            BoardState replayed = Replayer.Replay(start, history.Records, MoveMode.Free);
                
            Assert.IsTrue(result.IsSuccess);
            Assert.IsTrue(replayed.TryGetPieceAt(Squares.A2, out PieceState pieceAtA2));
            Assert.AreEqual(rook.Id, pieceAtA2.Id);
        }
        
        
        [Test]
        public void Execute_FreeCapturesKing_RemovesKingAndGivesNoCard()
        {
            BoardState board = new BoardState();
            PieceState whiteKing = board.AddPiece(PieceType.King, Team.White, Squares.E1);
            PieceState rook = board.AddPiece(PieceType.Rook, Team.Black, Squares.E8);
            board.AddPiece(PieceType.King, Team.Black, Squares.H8);
            
            var bus = new EventBus();
            var turn = new FakeTurn();
            var cards = new CardTable(new CardDrawService(new FakeRandom()));
            turn.CurrentTeam = Team.Black;
            var executor = new CommandExecutor(board, turn, bus, cards, MoveMode.Free);
            
            CommandResult result = executor.Execute(
                new MoveCommand(Team.Black, rook.Id, Squares.E1));
            
            Assert.IsTrue(result.IsSuccess);
            Assert.IsFalse(board.TryGetPieceById(whiteKing.Id, out _));
            Assert.AreEqual(0, cards.TacticHandOf(Team.White).Cards.Count);
        }

        private static BoardState BoardWithPinnedRook(out PieceState rook)
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);
            rook = board.AddPiece(PieceType.Rook, Team.White, Squares.E2);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.E8);
            board.AddPiece(PieceType.King, Team.Black, Squares.H8);
            return board;
        }
    }
}