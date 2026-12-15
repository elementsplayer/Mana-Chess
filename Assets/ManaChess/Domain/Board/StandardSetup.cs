using ManaChess.Core;

namespace ManaChess.Domain
{
    
    /// <summary>
    /// Builds a board with the standard chess opening. Pieces get Ids in a fixed order.
    /// 建立标准开局的棋盘，棋子按固定顺序发放 Id。
    /// </summary>
    public class StandardSetup
    {
        private const int WhiteBackRow = 0;
        private const int WhitePawnRow = 1;
        private const int BlackPawnRow = 6;
        private const int BlackBackRow = 7;

        private static readonly PieceType[] BackRankOrder =
        {
            PieceType.Rook, PieceType.Knight, PieceType.Bishop, PieceType.Queen,
            PieceType.King, PieceType.Bishop, PieceType.Knight, PieceType.Rook
        };

        public static BoardState Create()
        {
            var board = new BoardState();
                
            PlaceBackRank(board, Team.White, WhiteBackRow);
            PlacePawnRow(board, Team.White, WhitePawnRow);
                
            PlacePawnRow(board, Team.Black, BlackPawnRow);
            PlaceBackRank(board, Team.Black, BlackBackRow);
            return board;
        }

        private static void PlaceBackRank(BoardState board, Team team, int row)
        {
            for (int col = 0; col <= BoardState.Size - 1; col++)
            {
                board.AddPiece(BackRankOrder[col], team, new Position(row, col));
            }
        }

        private static void PlacePawnRow(BoardState board, Team team, int row)
        {
            for (int col = 0; col <= BoardState.Size - 1; col++)
            {
                board.AddPiece(PieceType.Pawn, team, new Position(row, col));
            }
        }
    }
}   