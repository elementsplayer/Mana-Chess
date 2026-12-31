using ManaChess.Core;

namespace ManaChess.Sandbox
{
    /// <summary>
    /// Builds the text shown by the engine debug scenes.
    /// 产生引擎测试场景上显示的文字。
    /// </summary>
    public static class DebugMessages
    {
        public static string ToMove(Team side)
        {
            return $"{side} to move";
        }

        public static string Check(Team side)
        {
            return $"{side} to move - Check!";
        }

        public static string Checkmate(Team winner)
        {
            return $"Checkmate! {winner} wins";
        }

        public static string Stalemate()
        {
            return "Stalemate - draw";
        }

        public static string KingCanBeCaptured(Team side)
        {
            return $"{side} can capture the king!";
        }

        public static string CheckmateHint(Team side)
        {
            return $"{side} is checkmated - can still move";
        }

        public static string StalemateHint(Team side)
        {
            return $"{side} is in stalemate - can still move";
        }

        public static string Ended(GameEnded end)
        {
            string result;
            string reason;

            switch (end.Result)
            {
                case GameResult.BlackWins:
                    result = "Black wins!";
                    break;

                case GameResult.WhiteWins:
                    result = "White wins!";
                    break;

                default:
                    result = "Draw, no one wins!";
                    break;
            }

            switch (end.Reason)
            {
                case GameEndReason.Checkmate:
                    reason = "Checkmate";
                    break;

                case GameEndReason.KingCaptured:
                    reason = "King captured";
                    break;

                case GameEndReason.Stalemate:
                    reason = "Stalemate";
                    break;

                case GameEndReason.Resign:
                    reason = "Resign";
                    break;

                default:
                    reason = end.Reason.ToString();
                    break;
            }

            return $"{result} - {reason}";
        }

        public static string Failure(FailureReason reason)
        {
            switch (reason)
            {
                case FailureReason.PieceNotFound:
                    return "Piece not found";

                case FailureReason.NotYourPiece:
                    return "Not your piece";

                case FailureReason.NotYourTurn:
                    return "Not your turn";

                case FailureReason.IllegalMove:
                    return "That move is not legal";

                case FailureReason.GameOver:
                    return "Game over - press Restart";

                case FailureReason.NotStalemate:
                    return "Not in stalemate";

                default:
                    return reason.ToString();
            }
        }
    }
}