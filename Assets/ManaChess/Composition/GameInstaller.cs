using UnityEngine;
using System;
using ManaChess.Application;
using ManaChess.Core;
using ManaChess.Domain;

namespace ManaChess.Composition
{
public sealed class GameInstaller : MonoBehaviour, IGameNetworkHandler
    {
        [SerializeField] private BoardView view;
        [SerializeField] private NetworkGameManager networkGameManager;
        [SerializeField] private bool useStandardSetup = true;
        [SerializeField] private PiecePlacement[] placements = Array.Empty<PiecePlacement>();
        [SerializeField, TextArea] private string expectation;

        private BoardState board;
        private TurnManager turn;
        private EventBus eventBus;
        private CommandExecutor executor;
        private GameStatus status;

        private void Start()
        {
            board = useStandardSetup ? StandardSetup.Create() : new BoardState();
            foreach (PiecePlacement placement in placements)
            {
                board.AddPiece(placement.Type, placement.Team, FenParser.ParseSquare(placement.Square));
            }

            turn = new TurnManager();
            eventBus = new EventBus();
            executor = new CommandExecutor(board, turn, eventBus);
            status = new GameStatus(board);

            view.Initialize(new BoardQuery(board), new MoveQuery(board), turn, OnMoveChosen);
            if (!string.IsNullOrEmpty(expectation))
            {
                view.ShowMessage(expectation);
            }
            else
            {
                view.ShowMessage(DebugMessages.ToMove(turn.CurrentTeam));
            }

            networkGameManager.Initialize(this);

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

        private void OnMoveChosen(Move move)
        {
            if (!board.TryGetPieceAt(move.From, out PieceState mover))
            {
                return;
            }

            MoveCommand command = new MoveCommand(turn.GetLocalTeam(), mover.Id, move.To, move.PromoteTo);
            networkGameManager.RequestMove(command);
        }

        public void ApplyMove(MoveCommand command)
        {
            CommandResult result = executor.Execute(command);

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
