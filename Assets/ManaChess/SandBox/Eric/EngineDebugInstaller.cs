using System;
using ManaChess.Application;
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
        private SandboxTurn turn;
        private EventBus eventBus;
        private CommandExecutor executor;
        private GameStatus status;

        private void Start()
        {
            board = useStandardSetup ? StandardSetup.Create() : new BoardState();
            foreach (PiecePlacement placement in placements)
            {
                board.AddPiece(placement.Type, placement.Team,ParseSquare(placement.Square));
            }
            
            turn = new SandboxTurn();
            eventBus = new EventBus();
            executor = new CommandExecutor(board, turn, eventBus);
            status = new GameStatus(board);
            
            view.Initialize(new BoardQuery(board), new MoveQuery(board), OnMoveChosen);
            if (!string.IsNullOrEmpty(expectation))
            {
                view.ShowMessage(expectation);
            } 
            else
            {
                view.ShowMessage(DebugMessages.ToMove(turn.CurrentTeam));
            }
            
            eventBus.Subscribe<MoveExecuted>(e => 
                Debug.Log($"MoveExecuted {e.Mover} {e.Move}"));
            
            eventBus.Subscribe<PieceMoved>(e => 
                Debug.Log($"PieceMoved {e.PieceId} {e.From} -> {e.To}"));
            
            eventBus.Subscribe<PieceCaptured>(e => 
                Debug.Log($"PieceCaptured {e.PieceId} at {e.At}"));
            
            eventBus.Subscribe<PiecePromoted>(e => 
                Debug.Log($"PiecePromoted {e.PieceId} to {e.NewType}"));
            
            eventBus.Subscribe<CheckGiven>(e => 
                Debug.Log($"CheckGiven to {e.CheckedTeam} by {e.CheckingPieceId}"));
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
            
            CommandResult result = executor.Execute(
                new MoveCommand(turn.CurrentTeam, mover.Id, move.To, move.PromoteTo));
            
            if (!result.IsSuccess)
            {
                view.ShowMessage(DebugMessages.Failure(result.Reason.Value));
                return;
            }
            
            turn.CurrentTeam = Teams.OpponentOf(turn.CurrentTeam);
            view.Redraw();
            ShowStatus();
        }
        
        public void ShowStatus()
        {
            Team side = turn.CurrentTeam;
                
            if (status.IsCheckmate(side))
            {
                view.ShowMessage(DebugMessages.Checkmate(Teams.OpponentOf(side)));
                return;
            }

            if (status.IsStalemate(side))
            {
                view.ShowMessage(DebugMessages.Stalemate());
                return;
            }

            if (status.IsInCheck(side))
            {
                view.ShowMessage(DebugMessages.Check(side));
                return;
            }
                
            view.ShowMessage(DebugMessages.ToMove(side));
        }
    }
}