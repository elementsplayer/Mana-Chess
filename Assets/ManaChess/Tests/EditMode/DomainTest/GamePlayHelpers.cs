using System;
using System.Collections.Generic;
using ManaChess.Application;
using ManaChess.Core;
using ManaChess.Domain;
using NUnit.Framework;

namespace ManaChess.Tests.EditMode
{
    /// <summary>
    /// Test helpers that play moves through CommandExecutor using square text like "e2e4".
    /// 测试用工具：用 "e2e4" 这种文字，透过 CommandExecutor 走棋。
    /// </summary>
    public static class GameTestHelpers
    {
        public static void Play(BoardState board, CommandExecutor executor, FakeTurn turn, params string[] moves)
        {
            foreach (String move in moves)
            {
                ParseMove(move, out Position from, out Position to, out PieceType? promoteTo);
                if (!board.TryGetPieceAt(from, out PieceState piece))
                {
                    Assert.Fail($"{move}: no piece at {from}");
                }
                turn.CurrentTeam = piece.Team;
                CommandResult result = executor.Execute(new MoveCommand(piece.Team, piece.Id, to, promoteTo));
                
                if (!result.IsSuccess)
                {
                    Assert.Fail($"{move} failed: {result.Reason}");
                }
            }
        }

        private static void ParseMove (string text, out Position from, out Position to, out PieceType? promoteTo)
        {
            text = text.Replace("x", "");
            text = text.Replace("=", "");

            if (text.Length != 4 && text.Length != 5)
            {
                throw new ArgumentException($"Invalid move: {text}", nameof(text));
            }

            from = FenParser.ParseSquare(text.Substring(0, 2));
            to = FenParser.ParseSquare(text.Substring(2, 2));
            
            promoteTo = null;

            if (text.Length == 5)
            {
                promoteTo = char.ToUpper(text[4]) switch
                {
                    'Q' => PieceType.Queen,
                    'R' => PieceType.Rook,
                    'B' => PieceType.Bishop,
                    'N' => PieceType.Knight,
                    _ => throw new ArgumentException(nameof(text))
                };
            }
        }
    }
}