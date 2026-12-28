using ManaChess.Core;
using NUnit.Framework;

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
                
                default:
                    return reason.ToString();
            }
        }
    }
}