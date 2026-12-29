using System;
using ManaChess.Core;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests the data carried by GameEnded and the commands that end the game.
    /// 测试 GameEnded 和结束比赛的指令所带的资料。
    /// </summary>
    public class GameEndTests
    {
        [Test]
        public void GameEnded_Constructor_StoresEachField()
        {
            var ended = new GameEnded(GameResult.BlackWins, GameEndReason.Resign);

            Assert.AreEqual(GameResult.BlackWins, ended.Result);
            Assert.AreEqual(GameEndReason.Resign, ended.Reason);
        }

        [Test]
        public void GameEnded_Ongoing_Throws()
        {
            Assert.Throws<ArgumentException>(() => 
                new GameEnded(GameResult.Ongoing, GameEndReason.Resign));
        }

        [Test]
        public void ResignCommand_Constructor_StoresIssuer()
        {
            var command = new ResignCommand(Team.Black);
            
            Assert.AreEqual(Team.Black, command.Issuer);
        }

        [Test]
        public void ClaimDrawCommand_Constructor_StoresIssuer()
        {
            var command = new ClaimDrawCommand(Team.Black);
            
            Assert.AreEqual(Team.Black, command.Issuer);
        }
    }
}