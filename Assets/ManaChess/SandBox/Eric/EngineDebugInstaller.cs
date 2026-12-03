using System;
using ManaChess.Core;
using ManaChess.Domain;
using UnityEngine;

namespace ManaChess.Sandbox
{
    /// <summary>
    /// Wires the debug scene: creates the engine objects and hands the view its query.
    /// 负责除错场景的接线：建立引擎物件，再把 query 交给画面。
    /// </summary>
    public sealed class EngineDebugInstaller : MonoBehaviour
    {
        [SerializeField] private EngineDebugView view;
        [SerializeField] private bool useStandardSetup = true;
        [SerializeField] private PiecePlacement[] placements;
        [SerializeField, TextArea] private string expectation;

        private BoardState board;

        private void Start()
        {
            board = useStandardSetup ? StandardSetup.Create() : new BoardState();
            foreach (PiecePlacement placement in placements)
            {
                board.AddPiece(placement.Type, placement.Team,ParseSquare(placement.Square));
            }
            
            view.Initialize(new BoardQuery(board), new MoveQuery(board));
            if (!string.IsNullOrEmpty(expectation))
            {
                view.ShowMessage(expectation);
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
    }
}