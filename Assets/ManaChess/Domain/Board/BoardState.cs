using System;
using System.Collections.Generic;
using ManaChess.Core;

namespace ManaChess.Domain
{
    /// <summary>
    /// The 8x8 board and its pieces. Accepts any position; the opening is placed by StandardSetup.
    /// 8x8 棋盘及其上的棋子。可接受任意局面，开局由 StandardSetup 摆放。
    /// </summary>
    public sealed class BoardState
    {
        public const int Size = 8;
        private const int FirstPieceId = 1;
        private const int InitialMana = 0;

        private readonly PieceState[,] squares = new PieceState[Size, Size];
        private readonly Dictionary<PieceId, PieceState> piecesById = new Dictionary<PieceId, PieceState>();
        private int nextId = FirstPieceId;

        public Position? EnPassantTarget { get; set; }

        public static bool IsInside(Position position)
        {
            return position.Row >= 0 && position.Row <= Size - 1
                                     && position.Col >= 0 && position.Col <= Size - 1;
        }

        public PieceState AddPiece(PieceType type, Team team, Position at, bool hasMoved = false)
        {
            if (!IsInside(at))
            {
                throw new ArgumentOutOfRangeException(nameof(at));
            }

            if (squares[at.Row, at.Col] != null)
            {
                throw new InvalidOperationException($"{at} is already occupied");
            }

            var pieceId = new PieceId(nextId++);
            var state = new PieceState(pieceId, type, team, at, hasMoved, InitialMana);
            squares[at.Row, at.Col] = state;
            piecesById.Add(pieceId, state);
            return state;
        }

        public bool TryGetPieceAt(Position at, out PieceState piece)
        {
            if (!IsInside(at))
            {
                piece = null;
                return false;
            }

            piece = squares[at.Row, at.Col];
            return piece != null;
        }

        public bool TryGetPieceById(PieceId id, out PieceState piece)
        {
            return piecesById.TryGetValue(id, out piece);
        }

        public IReadOnlyList<PieceState> GetPieces(Team team)
        {
            List<PieceState> result = new List<PieceState>();

            foreach (PieceState piece in GetAllPieces())
            {
                if (piece.Team == team)
                {
                    result.Add(piece);
                }
            }

            return result;
        }

        public IReadOnlyList<PieceState> GetAllPieces()
        {
            List<PieceState> pieces = new List<PieceState>();
            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    if (squares[row, col] != null)
                    {
                        pieces.Add(squares[row, col]);
                    }
                }
            }

            return pieces;
        }

        public void MovePiece(PieceState piece, Position to)
        {
            if (!IsOnThisBoard(piece))
            {
                throw new InvalidOperationException($"{piece.Id} is not on this board");
            }

            if (!IsInside(to))
            {
                throw new ArgumentOutOfRangeException(nameof(to));
            }

            if (squares[to.Row, to.Col] != null)
            {
                throw new InvalidOperationException($"{to} is already occupied");
            }

            ClearPosition(piece);
            piece.MoveTo(to);
            squares[to.Row, to.Col] = piece;
        }


        public void RemovePiece(PieceState piece)
        {
            if (!IsOnThisBoard(piece))
            {
                throw new InvalidOperationException($"{piece.Id} is not on this board");
            }

            ClearPosition(piece);
            piecesById.Remove(piece.Id);
        }

        private void ClearPosition(PieceState piece)
        {
            squares[piece.Position.Row, piece.Position.Col] = null;
        }

        private bool IsOnThisBoard(PieceState piece)
        {
            return piecesById.TryGetValue(piece.Id, out PieceState stored)
                   && ReferenceEquals(piece, stored);
        }

        public BoardState Clone()
        {
            var clone = new BoardState();
            foreach (PieceState originalPiece in GetAllPieces())
            {
                PieceState copy = originalPiece.Copy();
                clone.squares[copy.Position.Row, copy.Position.Col] = copy;
                clone.piecesById.Add(copy.Id, copy);
            }

            clone.nextId = nextId;
            clone.EnPassantTarget = EnPassantTarget;
            return clone;
        }
    }
}