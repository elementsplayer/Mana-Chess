using System.Collections.Generic;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Tests that AttackDetector finds attacks by each piece type on an empty board.
    /// 在空棋盘上测试 AttackDetector 能正确判断每种棋子的攻击范围。
    /// </summary>
    public class AttackDetectorTests
    {
        [Test]
        public void Rook_AttacksAlongFile()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.A1);

            bool a8Attacked = AttackDetector.IsSquareAttacked(board, Squares.A8, Team.White);
            
            Assert.IsTrue(a8Attacked);
        }

        [Test]
        public void Rook_DoesNotAttackOffLine()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.A1);

            bool b2Attacked = AttackDetector.IsSquareAttacked(board, Squares.B2, Team.White);
            
            Assert.IsFalse(b2Attacked);
        }

        [Test]
        public void Rook_BlockedByPiece_DoesNotAttackBeyond()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.A1);
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.A4);

            bool a4Attacked = AttackDetector.IsSquareAttacked(board, Squares.A4, Team.White);
            bool a5Attacked = AttackDetector.IsSquareAttacked(board, Squares.A5, Team.White);
            
            Assert.IsTrue(a4Attacked);
            Assert.IsFalse(a5Attacked);
        }

        [Test]
        public void Knight_AttacksLShape()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Knight, Team.White, Squares.G1);

            bool f3Attacked = AttackDetector.IsSquareAttacked(board, Squares.F3, Team.White);
            bool g3Attacked = AttackDetector.IsSquareAttacked(board, Squares.G3, Team.White);
            
            Assert.IsTrue(f3Attacked);
            Assert.IsFalse(g3Attacked);
        }

        [Test]
        public void WhitePawn_AttacksDiagonals_NotForward()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.White, Squares.E4);

            bool d5Attacked = AttackDetector.IsSquareAttacked(board, Squares.D5, Team.White);
            bool f5Attacked = AttackDetector.IsSquareAttacked(board, Squares.F5, Team.White);
            bool e5Attacked = AttackDetector.IsSquareAttacked(board, Squares.E5, Team.White);
            
            Assert.IsTrue(d5Attacked);
            Assert.IsTrue(f5Attacked);
            Assert.IsFalse(e5Attacked);
        }

        [Test]
        public void BlackPawn_AttacksDownward()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Pawn, Team.Black, Squares.E5);

            bool d4Attacked = AttackDetector.IsSquareAttacked(board, Squares.D4, Team.Black);
            bool f4Attacked = AttackDetector.IsSquareAttacked(board, Squares.F4, Team.Black);
            bool d6Attacked = AttackDetector.IsSquareAttacked(board, Squares.D6, Team.Black);
            
            Assert.IsTrue(d4Attacked);
            Assert.IsTrue(f4Attacked);
            Assert.IsFalse(d6Attacked);
        }

        [Test]
        public void King_AttacksAdjacent()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);

            bool d2Attacked = AttackDetector.IsSquareAttacked(board, Squares.D2, Team.White);
            bool e3Attacked = AttackDetector.IsSquareAttacked(board, Squares.E3, Team.White);
            
            Assert.IsTrue(d2Attacked);
            Assert.IsFalse(e3Attacked);
        }

        [Test]
        public void OtherTeam_NotCounted()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.Rook, Team.White, Squares.A1);

            bool a8AttackedByBlack = AttackDetector.IsSquareAttacked(board, Squares.A8, Team.Black);
            
            Assert.IsFalse(a8AttackedByBlack);
        }

        [Test]
        public void PawnCheck_AtBoardEdge_DoesNotThrow()
        {
            var board = new BoardState();

            bool a1AttackedByBlack = AttackDetector.IsSquareAttacked(board, Squares.A1, Team.Black);
            
            Assert.IsFalse(a1AttackedByBlack);
        }

        [Test]
        public void GetAttackers_TwoAttackers_ReturnsBoth()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);
            PieceState rook = board.AddPiece(PieceType.Rook, Team.Black, Squares.E8);
            PieceState knight = board.AddPiece(PieceType.Knight, Team.Black, Squares.D3);

            List<PieceState> attackers = AttackDetector.GetAttackers(board, Squares.E1, Team.Black);

            CollectionAssert.AreEquivalent(new[] {rook, knight}, attackers);
        }
        
        [Test]
        public void GetAttackers_NoAttack_Empty()
        {
            var board = new BoardState();
            board.AddPiece(PieceType.King, Team.White, Squares.E1);
            board.AddPiece(PieceType.Rook, Team.Black, Squares.D8);

            List<PieceState> attackers = AttackDetector.GetAttackers(board, Squares.E1, Team.Black);

            CollectionAssert.IsEmpty(attackers);
        }
    }
}