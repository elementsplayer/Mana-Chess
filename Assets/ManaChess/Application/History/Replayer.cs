using System;
using System.Collections.Generic;
using ManaChess.Core;
using ManaChess.Domain;

namespace ManaChess.Application
{
    /// <summary>
    /// Rebuilds a board by re-executing recorded moves from a starting position.
    /// 从起始局面依序重新执行纪录中的走法，重建棋盘。
    /// </summary>
    public static class Replayer
    {
        public static BoardState Replay(BoardState start, IReadOnlyList<MoveRecord> records, MoveMode mode = MoveMode.Standard)
        {
            if (start == null)
            {
                throw new ArgumentNullException(nameof(start));
            }

            if (records == null)
            {
                throw new ArgumentNullException(nameof(records));
            }
            
            BoardState board = start.Clone();
            var turn = new ReplayTurn();
            var executor = new CommandExecutor(board, turn, new EventBus(), mode: mode);
            foreach (MoveRecord record in records)
            {
                turn.CurrentTeam = record.Mover;
                CommandResult result = executor.Execute(record.ToCommand());
                if (!result.IsSuccess)
                {
                    throw new InvalidOperationException($"Replay failed at ply {record.Ply}: {result.Reason}");
                }
            }
            return board;
        }

        /// <summary>
        /// Turn source that the replayer sets to each record's mover before executing it.
        /// 回放时在执行每一步之前，设定成该纪录走棋方的回合来源。
        /// </summary>
        private sealed class ReplayTurn : ITurnQuery
        {
            public Team CurrentTeam { get; set; }
        }
    }
}