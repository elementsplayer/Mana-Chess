namespace ManaChess.Core
{
    public readonly struct MoveExecuted
    {
        
       /// <summary>
       /// Published once after a player's move is completed. Carries the full Move. For captures, subscribe to PieceCaptured.
       /// 玩家的一步棋执行完毕后发出一次。带着完整的 Move。要处理吃子请订阅 PieceCaptured。
       /// </summary>
        public Team Mover { get; }
        public PieceId PieceId { get; }
        public Move Move { get; }

        public MoveExecuted(Team mover, PieceId pieceId, Move move)
        {
            Mover = mover;
            PieceId = pieceId;
            Move = move;
        }
    }
}