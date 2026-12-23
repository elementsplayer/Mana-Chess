using System;
using ManaChess.Application;
using ManaChess.Core;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests MoveRecord field storage, move number and conversion back to a command.
    /// 测试 MoveRecord 的栏位保存、回合数，以及还原成指令。
    /// </summary>
    public class MoveRecordTests
    {
        [Test]
        public void Constructor_ValidArguments_StoresAllFields()
        {
            var move = new Move(Squares.E2, Squares.E4, MoveKind.Normal);
            var id = new PieceId(13);
            var record = new MoveRecord(1, Team.White, id, move);
            
            Assert.AreEqual(1, record.Ply);
            Assert.AreEqual(id, record.PieceId);
            Assert.AreEqual(Team.White, record.Mover);
            Assert.AreEqual(move, record.Move);
        }

        [Test]
        public void Constructor_PlyZero_Throws()
        {
            var move = new Move(Squares.E2, Squares.E4, MoveKind.Normal);
            var id = new PieceId(13);
            
            Assert.Throws<ArgumentOutOfRangeException>(() => 
                new MoveRecord(0, Team.White, id, move));
        }

        [TestCase(1, 1)]
        [TestCase(2, 1)]
        [TestCase(3, 2)]
        [TestCase(4, 2)]
        public void MoveNumber_FromPly_MatchesFullMoveCount(int ply, int expected)
        {
            var move = new Move(Squares.E2, Squares.E4, MoveKind.Normal);
            var record = new MoveRecord(ply, Team.White, new PieceId(13), move);

            int actual = record.MoveNumber;

            Assert.AreEqual(expected, actual);
        }

        [Test]
        public void ToCommand_NormalMove_CopiesMoverPieceIdAndTo()
        {
            var move = new Move(Squares.E2, Squares.E4, MoveKind.Normal);
            var id = new PieceId(13);
            var record = new MoveRecord(1, Team.White, id, move);

            MoveCommand command = record.ToCommand();
            
            Assert.IsNull(command.PromoteTo);
            Assert.AreEqual(Team.White, command.Issuer);
            Assert.AreEqual(id, command.PieceId);
            Assert.AreEqual(Squares.E4, command.To);
        } 

        [Test]
        public void ToCommand_Promotion_KeepsPromoteTo()
        {
            var move = new Move(Squares.E2, Squares.E1, MoveKind.Normal, PieceType.Queen);
            var record = new MoveRecord(2, Team.Black, new PieceId(13), move);

            MoveCommand command = record.ToCommand();

            Assert.AreEqual(PieceType.Queen, command.PromoteTo);
        }
    }
}