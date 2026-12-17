using System;
using System.Collections.Generic;
using ManaChess.Application;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that replaying recorded moves rebuilds the same board without touching the start board.
    /// 测试重放纪录能重建相同的棋盘，而且不会改动起始棋盘。
    /// </summary>
    public class ReplayerTests
    {
        [Test]
        public void Replay_NullStart_Throws()
        {
            var records = new List<MoveRecord>();
            Assert.Throws<ArgumentNullException>(() => Replayer.Replay(null, records));
        }

        [Test]
        public void Replay_NullRecords_Throws()
        {
            BoardState start = StandardSetup.Create();
            Assert.Throws<ArgumentNullException>(() => Replayer.Replay(start, null));
        }

        [Test]
        public void Replay_NoRecords_ReturnsEqualButNewBoard()
        {
            BoardState start = StandardSetup.Create();

            BoardState replayed = Replayer.Replay(start, new List<MoveRecord>());

            Assert.AreNotSame(start, replayed);
            Assert.AreEqual(BoardPrinter.ToIdText(start), BoardPrinter.ToIdText(replayed));
        }

        [Test]
        public void Replay_OpeningMoves_MatchesLiveBoard()
        {
            BoardState live = StandardSetup.Create();
            BoardState start = live.Clone();
            var turn = new FakeTurn();
            var bus = new EventBus();
            var history = new MoveHistory(bus);
            var executor = new CommandExecutor(live, turn, bus);

            GameTestHelpers.Play(live, executor, turn, "e2e4", "e7e5", "g1f3");
            BoardState replayed = Replayer.Replay(start, history.Records);

            Assert.AreEqual(3, history.Records.Count);
            Assert.AreEqual(BoardPrinter.ToIdText(live), BoardPrinter.ToIdText(replayed));
            Assert.AreEqual(live.EnPassantTarget, replayed.EnPassantTarget);
        }

        [Test]
        public void Replay_DoesNotModifyStartBoard()
        {
            BoardState start = StandardSetup.Create();
            BoardState live = start.Clone();
            var turn = new FakeTurn();
            var bus = new EventBus();
            var history = new MoveHistory(bus);
            var executor = new CommandExecutor(live, turn, bus);
            GameTestHelpers.Play(live, executor, turn, "e2e4", "e7e5");
            string before = BoardPrinter.ToIdText(start);

            Replayer.Replay(start, history.Records);

            Assert.AreEqual(before, BoardPrinter.ToIdText(start));
            Assert.IsNull(start.EnPassantTarget);
        }

        [Test]
        public void Replay_CaptureCastleAndPromotion_MatchesLiveBoard()
        {
            var live = new BoardState();
            live.AddPiece(PieceType.King, Team.White, Squares.E1);
            live.AddPiece(PieceType.Rook, Team.White, Squares.H1);
            live.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            live.AddPiece(PieceType.Pawn, Team.White, Squares.B7);
            live.AddPiece(PieceType.King, Team.Black, Squares.E8);
            live.AddPiece(PieceType.Pawn, Team.Black, Squares.A5);
            BoardState start = live.Clone();
            var turn = new FakeTurn();
            var bus = new EventBus();
            var history = new MoveHistory(bus);
            var executor = new CommandExecutor(live, turn, bus);

            GameTestHelpers.Play(live, executor, turn, "a1a5", "e8d8", "e1g1", "d8d7", "b7b8q");
            BoardState replayed = Replayer.Replay(start, history.Records);

            Assert.AreEqual(5, history.Records.Count);
            Assert.AreEqual(BoardPrinter.ToIdText(live), BoardPrinter.ToIdText(replayed));
            Assert.AreEqual(BoardPrinter.ToText(live), BoardPrinter.ToText(replayed));
        }

        [Test]
        public void Replay_IllegalRecord_ThrowsInvalidOperation()
        {
            BoardState start = StandardSetup.Create();
            Assert.IsTrue(start.TryGetPieceAt(Squares.E2, out PieceState pawn));
            var records = new List<MoveRecord>
            {
                new MoveRecord(1, Team.White, pawn.Id, new Move(Squares.E2, Squares.E5, MoveKind.Normal))
            };

            Assert.Throws<InvalidOperationException>(() => Replayer.Replay(start, records));
        }
        
        [Test]
        public void Replay_MoveAndCapture_ManaMatchesLiveBoard()
        {
            BoardState live = StandardSetup.Create();
            BoardState start = live.Clone();
            Assert.IsTrue(live.TryGetPieceAt(Squares.G1, out PieceState knight));
            var turn = new FakeTurn();
            var bus = new EventBus();
            var history = new MoveHistory(bus);
            var executor = new CommandExecutor(live, turn, bus);

            GameTestHelpers.Play(live, executor, turn, "g1f3", "e7e5", "f3e5");
            BoardState replayed = Replayer.Replay(start, history.Records);

            Assert.IsTrue(replayed.TryGetPieceById(knight.Id, out PieceState replayedKnight));
            Assert.AreEqual(3, knight.Mana);
            Assert.AreEqual(3, replayedKnight.Mana);
        }
        
        [Test]
        public void Replay_StartWithMana_KeepsMana()
        {
            BoardState live = StandardSetup.Create();
            Assert.IsTrue(live.TryGetPieceAt(Squares.G1, out PieceState knight));
            knight.AddMana(2);
            BoardState start = live.Clone();
            var turn = new FakeTurn();
            var bus = new EventBus();
            var history = new MoveHistory(bus);
            var executor = new CommandExecutor(live, turn, bus);

            GameTestHelpers.Play(live, executor, turn, "g1f3");
            BoardState replayed = Replayer.Replay(start, history.Records);

            Assert.IsTrue(replayed.TryGetPieceById(knight.Id, out PieceState replayedKnight));
            Assert.AreEqual(3, knight.Mana);
            Assert.AreEqual(3, replayedKnight.Mana);
        }
    }
}