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
        [SerializeField] private PiecePlacement[] placements = Array.Empty<PiecePlacement>();
        [SerializeField, TextArea] private string expectation;
        [SerializeField] private HistoryDebugView historyView;

        [SerializeField] private MoveMode mode = MoveMode.Standard;
        [SerializeField] private GameEndPanel gameEndPanel;
        [Header("Cards")] [SerializeField] private bool useCards;
        [SerializeField] private int seed = 42;
        [SerializeField] private HandDebugView myAbilityView;
        [SerializeField] private HandDebugView myTacticView;
        [SerializeField] private HandDebugView opponentAbilityView;
        [SerializeField] private HandDebugView opponentTacticView;

        private BoardState board;
        private SandboxTurn turn;
        private EventBus eventBus;
        private CommandExecutor executor;
        private GameStatus status;

        private MoveHistory history;
        private BoardState start;

        private CardTable cards;

        private void Start()
        {
            if (gameEndPanel != null)
            {
                gameEndPanel.Initialize(
                team => Send(new ResignCommand(team)),
                () => Send(new ClaimDrawCommand(turn.CurrentTeam)),
                StartGame);
            }

            StartGame();
        }

        private void StartGame()
        {
            // auto create a new board with full piece or a new empty board
            board = useStandardSetup ? StandardSetup.Create() : new BoardState();
            foreach (PiecePlacement placement in placements)
            {
                board.AddPiece(placement.Type, placement.Team, FenParser.ParseSquare(placement.Square));
            }

            // for run the command when u move the piece
            turn = new SandboxTurn();
            eventBus = new EventBus();
            if (useCards)
            {
                cards = new CardTable(new CardDrawService(new SandboxRandom(seed)));
                cards.DealOpeningHands();
            }

            executor = new CommandExecutor(board, turn, eventBus, cards, mode);
            status = new GameStatus(board);
            view.Initialize(new BoardQuery(board), new MoveQuery(board, mode), turn, OnMoveChosen);

            // downward at piece board to show the messages
            if (!string.IsNullOrEmpty(expectation))
            {
                view.ShowMessage(expectation);
            }
            else
            {
                view.ShowMessage(DebugMessages.ToMove(turn.CurrentTeam));
            }

            // copy the board which distinct from the actual game board
            // used to review the history
            start = board.Clone();
            history = new MoveHistory(eventBus);
            if (historyView != null)
            {
                historyView.Show(history.Records);
            }

            // print every engine event to the Console
            // not need in the real game, use for debug only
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

            eventBus.Subscribe<GameEnded>(OnGameEnded);
            RefreshDrawButton();

            ShowHands();
        }

        private void OnMoveChosen(Move move)
        {
            if (!board.TryGetPieceAt(move.From, out PieceState mover))
            {
                return;
            }

            // a core to ask the engine to validate and apply the move
            CommandResult result = executor.Execute(
                new MoveCommand(turn.CurrentTeam, mover.Id, move.To, move.PromoteTo));

            if (!result.IsSuccess)
            {
                view.ShowMessage(DebugMessages.Failure(result.Reason.Value));
                return;
            }

            turn.CurrentTeam = Teams.OpponentOf(turn.CurrentTeam);
            view.Redraw();
            ShowHands();
            ShowStatus();
            if (historyView != null)
            {
                historyView.Show(history.Records);
            }
        }

        public void ShowStatus()
        {
            Team side = turn.CurrentTeam;

            if (executor.Result != GameResult.Ongoing)
            {
                return;
            }
            
            RefreshDrawButton();
            
            if (status.IsInCheck(Teams.OpponentOf(side)))
            {
                view.ShowMessage(DebugMessages.KingCanBeCaptured(side));
                return;
            }
            
            if (status.IsCheckmate(side))
            {
                view.ShowMessage(DebugMessages.CheckmateHint(side));
                return;
            }

            if (status.IsStalemate(side))
            {
                view.ShowMessage(DebugMessages.StalemateHint(side));
                return;
            }

            if (status.IsInCheck(side))
            {
                view.ShowMessage(DebugMessages.Check(side));
                return;
            }

            view.ShowMessage(DebugMessages.ToMove(side));
        }

        public void OnReplayClicked()
        {
            BoardState replayed = Replayer.Replay(start, history.Records, mode);
            if (SameBoard(board, replayed))
            {
                Debug.Log("Replay OK");
            }
            else
            {
                Debug.Log("Replay MISMATCH");
            }
        }

        private bool SameBoard(BoardState a, BoardState b)
        {
            if (a.GetAllPieces().Count != b.GetAllPieces().Count)
            {
                return false;
            }

            if (a.EnPassantTarget != b.EnPassantTarget)
            {
                return false;
            }

            foreach (PieceState boardPiece in a.GetAllPieces())
            {
                if (!b.TryGetPieceById(boardPiece.Id, out PieceState replayPiece)
                    || boardPiece.Position != replayPiece.Position
                    || boardPiece.Type != replayPiece.Type
                    || boardPiece.Mana != replayPiece.Mana
                    || boardPiece.HasMoved != replayPiece.HasMoved)
                {
                    return false;
                }
            }

            return true;
        }

        private void ShowHands()
        {
            if (cards == null)
            {
                return;
            }

            myAbilityView.Show(cards.AbilityHandOf(Team.White).Cards);
            myTacticView.Show(cards.TacticHandOf(Team.White).Cards);
            opponentAbilityView.Show(cards.AbilityHandOf(Team.Black).Cards);
            opponentTacticView.Show(cards.TacticHandOf(Team.Black).Cards);
        }

        private void Send(IGameCommand command)
        {
            CommandResult result = executor.Execute(command);
            if (!result.IsSuccess)
            {
                view.ShowMessage(DebugMessages.Failure(result.Reason.Value));
            }
        }

        private void OnGameEnded(GameEnded ended)
        {
            view.Redraw();
            view.ShowMessage(DebugMessages.Ended(ended));
            Debug.Log(DebugMessages.Ended(ended));
            RefreshDrawButton();
        }

        private void RefreshDrawButton()
        {
            if (gameEndPanel == null)
            {
                return;
            }

            bool result = executor.Result == GameResult.Ongoing
                          && mode == MoveMode.Free
                          && status.IsStalemate(turn.CurrentTeam);
            
            gameEndPanel.ShowDraw(result);
        }
    }
}