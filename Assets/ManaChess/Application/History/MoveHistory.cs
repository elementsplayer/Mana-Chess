using System;
using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Application
{
    /// <summary>
    /// Records every executed move by listening to MoveExecuted; read-only to the outside.
    /// 监听 MoveExecuted 记录每一步已执行的棋；对外只读。
    /// </summary>
    public sealed class MoveHistory : IDisposable
    {
        private readonly IEventBus eventBus;
        private readonly List<MoveRecord> records = new List<MoveRecord>();

        public IReadOnlyList<MoveRecord> Records => records;

        public MoveHistory(IEventBus eventBus)
        {
            this.eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
            eventBus.Subscribe<MoveExecuted>(OnMoveExecuted);
        }

        private void OnMoveExecuted(MoveExecuted moveExecuted)
        {
            int moveRecord = records.Count + 1;
            var record = new MoveRecord(moveRecord, moveExecuted.Mover, moveExecuted.PieceId, moveExecuted.Move);
            records.Add(record);
        }

        public void Dispose()
        {
            eventBus.Unsubscribe<MoveExecuted>(OnMoveExecuted);
        }
    }
}