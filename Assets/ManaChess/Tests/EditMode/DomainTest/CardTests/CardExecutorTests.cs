using System.Collections.Generic;
using ManaChess.Application;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that executing a move gives cards to the right player.
    /// 测试执行一步棋后，卡牌会给到正确的玩家。
    /// </summary>
    public class CardExecutorTests
    {
        [Test]
        public void Execute_ManaBecomesFull_MoverDrawsAbility()
        {
            BoardState board = BoardWithKings();
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            rook.AddMana(3);
            CardTable cards = NewTable(50, 0);
            var executor = new CommandExecutor(board, new FakeTurn(), new EventBus(), cards);

            executor.Execute(new MoveCommand(Team.White, rook.Id, Squares.A2));

            Assert.AreEqual(4, rook.Mana);
            Assert.AreEqual(1, cards.AbilityHandOf(Team.White).Cards.Count);
            Assert.AreEqual(0, cards.AbilityHandOf(Team.Black).Cards.Count);
        }

        [Test]
        public void Execute_ManaAlreadyFull_DrawsNothing()
        {
            BoardState board = BoardWithKings();
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            rook.AddMana(4);
            CardTable cards = NewTable();
            var executor = new CommandExecutor(board, new FakeTurn(), new EventBus(), cards);
            
            executor.Execute(new MoveCommand(Team.White, rook.Id, Squares.A2));
            
            Assert.AreEqual(0, cards.AbilityHandOf(Team.White).Cards.Count);
        }

        [Test]
        public void Execute_ManaNotFull_DrawsNothing()
        {
            BoardState board = BoardWithKings();
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            CardTable cards = NewTable();
            var executor = new CommandExecutor(board, new FakeTurn(), new EventBus(), cards);
            
            executor.Execute(new MoveCommand(Team.White, rook.Id, Squares.A2));
            
            Assert.AreEqual(1, rook.Mana);
            Assert.AreEqual(0, cards.AbilityHandOf(Team.White).Cards.Count);
        }
        
        [Test]
        public void Execute_Capture_LoserGetsTactic()
        {
            BoardState board = BoardWithKings();
            board.AddPiece(PieceType.Knight, Team.Black, Squares.A5);
            PieceState whiteRook = board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            CardTable cards = NewTable(0);
            var executor = new CommandExecutor(board, new FakeTurn(), new EventBus(), cards);
            
            executor.Execute(new MoveCommand(Team.White, whiteRook.Id, Squares.A5));

            IReadOnlyList<CardData> blackCards = cards.TacticHandOf(Team.Black).Cards;
            
            Assert.AreEqual(1, blackCards.Count);
            Assert.AreEqual(Rarity.Rare, blackCards[0].Rarity);
            Assert.AreEqual(0, cards.TacticHandOf(Team.White).Cards.Count);
        }
        
        [Test]
        public void Execute_CaptureFillsMana_BothPlayersGetCard()
        {
            BoardState board = BoardWithKings();
            board.AddPiece(PieceType.Knight, Team.Black, Squares.A5);
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            rook.AddMana(2);
            CardTable cards = NewTable(50, 0, 0);
            var executor = new CommandExecutor(board, new FakeTurn(), new EventBus(), cards);
            
            executor.Execute(new MoveCommand(Team.White, rook.Id, Squares.A5));
            
            Assert.AreEqual(1, cards.TacticHandOf(Team.Black).Cards.Count);
            Assert.AreEqual(1, cards.AbilityHandOf(Team.White).Cards.Count);
        }
        
        [Test]
        public void Execute_IllegalMove_GivesNoCards()
        {
            BoardState board = BoardWithKings();
            PieceState rook = board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            rook.AddMana(3);
            CardTable cards = NewTable();
            var executor = new CommandExecutor(board, new FakeTurn(), new EventBus(), cards);

            Assert.IsFalse(executor.Execute(
                new MoveCommand(Team.White, rook.Id, Squares.B3)).IsSuccess);
            Assert.AreEqual(0, cards.AbilityHandOf(Team.White).Cards.Count);
        }

        private static BoardState BoardWithKings()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.H1);
            board.AddPiece(PieceType.King, Team.Black, Squares.H8);
            return board;
        }

        private static CardTable NewTable(params int[] numbers)
        {
            return new CardTable(new CardDrawService(new FakeRandom(numbers)));
        }
    }
}