namespace ManaChess.Core
{
    public readonly struct CheckGiven
    {
        /// <summary>
        /// Published when a move puts the enemy king in check, once per checking piece.
        /// 走完一步后对方国王被将军时发出，每颗将军的棋子各发一次。
        /// </summary>

        public Team CheckedTeam { get; }
        public PieceId CheckingPieceId { get; }

        public CheckGiven(Team checkedTeam, PieceId checkingPieceId)
        {
            CheckedTeam = checkedTeam;
            CheckingPieceId = checkingPieceId;
        }
    }
}