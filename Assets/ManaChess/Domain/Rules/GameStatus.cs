using System;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// Answers check, checkmate and stalemate for the current board.
    /// 回答目前棋盘上的将军、将死、逼和状态。
    /// </summary>
    public sealed class GameStatus : IGameStatusQuery
    {
        private readonly BoardState board;

        public GameStatus(BoardState board)
        {
            this.board = board ?? throw new ArgumentNullException(nameof(board));
        }

        public bool IsInCheck(Team team)
        {
            return LegalMoveFilter.IsInCheck(board, team);
        }

        public bool IsCheckmate(Team team)
        {
            return IsInCheck(team) && !HasAnyLegalMove(team);
        }

        public bool IsStalemate(Team team)
        {
            return !IsInCheck(team) && !HasAnyLegalMove(team);
        }

        private bool HasAnyLegalMove(Team team)
        {
            foreach (PieceState pieces in board.GetPieces(team))
            {
                if (LegalMoveFilter.GetLegalMoves(board, pieces).Count > 0)
                {
                    return true;
                }
            }
            return false;
        }
    }
}