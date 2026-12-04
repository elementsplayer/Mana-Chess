using System;
using ManaChess.Core;
using ManaChess.Domain;
using UnityEngine;

namespace ManaChess.Sandbox
{
    /// <summary>
    /// Sets up the debug board from the Inspector, wires the view, and runs a simple two-player turn loop.
    /// 照 Inspector 的设定摆出除错棋盘、接上画面，并处理简单的两人轮流下棋。
    /// </summary>
    public sealed class EngineDebugInstaller : MonoBehaviour
    {
        [SerializeField] private EngineDebugView view;
        [SerializeField] private bool useStandardSetup = true;
        [SerializeField] private PiecePlacement[] placements;
        [SerializeField, TextArea] private string expectation;

        private BoardState board;
        private Team currentTurn = Team.White;

        private void Start()
        {
            board = useStandardSetup ? StandardSetup.Create() : new BoardState();
            foreach (PiecePlacement placement in placements)
            {
                board.AddPiece(placement.Type, placement.Team,ParseSquare(placement.Square));
            }
            
            view.Initialize(new BoardQuery(board), new MoveQuery(board), OnMoveChosen);
            if (!string.IsNullOrEmpty(expectation))
            {
                view.ShowMessage(expectation);
            } 
            else
            {
                view.ShowMessage($"{currentTurn} to move");
            }
        }
        
        private static Position ParseSquare(string square)
        {
            if (string.IsNullOrEmpty(square) || square.Length != 2)
            {
                throw new ArgumentException($"Invalid square: {square}");
            }
            
            square = square.ToLowerInvariant();
            int row = square[1] - '1';
            int col = square[0] - 'a';

            if (!BoardState.IsInside(new Position(row, col)))
            {
                throw new ArgumentException($"Invalid square: {square}");
            }
            return new Position(row, col);
        }
        
        private void OnMoveChosen(Move move)
        {
            if (!board.TryGetPieceAt(move.From, out PieceState mover))
            {
                return;
            } 
            
            if (mover.Team != currentTurn)
            {
                view.ShowMessage($"It is {currentTurn}'s turn");
                return;
            }
            
            MoveApplier.Apply(board, move);
            currentTurn = currentTurn == Team.White ? Team.Black : Team.White;
            view.Redraw();
            view.ShowMessage($"{currentTurn} to move");
        }
    }
}