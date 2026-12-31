using System;
using ManaChess.Core;
using ManaChess.Domain;

namespace ManaChess.Application
{
    /// <summary>
    /// Validates game commands, applies them to the board and publishes the resulting events.
    /// 检查游戏指令、执行到棋盘上，并发出相应的 event。
    /// </summary>
    public sealed class CommandExecutor : ICommandExecutor
    {
        private readonly BoardState board;
        private readonly ITurnQuery turn;
        private readonly IEventBus eventBus;
        private readonly CardTable cards;
        private readonly MoveMode mode;
        private readonly GameStatus status;

        public GameResult Result { get; private set; } = GameResult.Ongoing;

        public CommandExecutor(BoardState board, ITurnQuery turn, IEventBus eventBus, CardTable cards = null, MoveMode mode = MoveMode.Standard)
        {
            this.board = board ?? throw new ArgumentNullException(nameof(board));
            this.turn = turn ?? throw new ArgumentNullException(nameof(turn));
            this.eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
            this.cards = cards;
            this.mode = mode;
            status = new GameStatus(board);
        }

        public CommandResult Execute(IGameCommand command)
        {
            if (Result != GameResult.Ongoing)
            {
                return CommandResult.Failure(FailureReason.GameOver);
            }
            
            switch (command)
            {
                case MoveCommand move:
                    return ExecuteMove(move);
                
                case ResignCommand resign:
                    return ExecuteResign(resign);
                
                case ClaimDrawCommand claimDraw:
                    return ExecuteClaimDraw(claimDraw);
                
                default:
                    throw new NotSupportedException("Unknown command");
            }
        }

        private CommandResult ExecuteMove(MoveCommand command)
        {
            if (!board.TryGetPieceById(command.PieceId, out PieceState piece))
            {
                return CommandResult.Failure(FailureReason.PieceNotFound);
            }

            if (piece.Team != command.Issuer)
            {
                return CommandResult.Failure(FailureReason.NotYourPiece);
            }

            if (turn.CurrentTeam != command.Issuer)
            {
                return CommandResult.Failure(FailureReason.NotYourTurn);
            }

            if (!TryFindLegalMove(board, piece, command, out Move move))
            {
                return CommandResult.Failure(FailureReason.IllegalMove);
            }
            
            MoveOutcome outcome = MoveApplier.Apply(board, move);
            bool manaBecameFull = GrantMana(piece, move);
            GiveCards(command.Issuer, outcome, manaBecameFull);
            PublishMoveEvents(command.Issuer, outcome);
            PublishCheckEvents(Teams.OpponentOf(command.Issuer));
            EndGameIfDecided(command.Issuer, outcome);
            return CommandResult.Success();
        }
        
        private bool GrantMana(PieceState mover, Move move)
        {
            bool wasFull = mover.Mana == PieceState.MaxMana;
            
            bool givesCheck = LegalMoveFilter.IsInCheck(board, Teams.OpponentOf(mover.Team));
            int gain = ManaRules.GainFor(move, givesCheck);
            mover.AddMana(gain);
            
            return !wasFull && mover.Mana == PieceState.MaxMana;
        }
        
        private void GiveCards(Team mover, MoveOutcome outcome, bool manaBecameFull)
        {
            if (cards == null)
            {
                return;
            }
            
            if (manaBecameFull)
            {
                cards.TryDrawAbility(mover, out _);
            }

            if (outcome.Captured.HasValue && outcome.Captured.Value.Type != PieceType.King)
            {
                cards.TryGiveTactic(outcome.Captured.Value.Team, outcome.Captured.Value.Type, out _);
            }
        }

        private bool TryFindLegalMove(BoardState board, PieceState piece, MoveCommand command, out Move move)
        {
            foreach (Move candidate in MoveProvider.GetMoves(board, piece, mode))
            {
                if (candidate.To == command.To && candidate.PromoteTo == command.PromoteTo)
                {
                    move = candidate;
                    return true;
                }
            }

            move = default;
            return false;
        }

        private void PublishMoveEvents(Team mover, MoveOutcome outcome)
        {
            Move move = outcome.Move;
            PieceId moverId = outcome.MovedPieceId;
            
            eventBus.Publish(new MoveExecuted(mover, moverId, move));
            eventBus.Publish(new PieceMoved(moverId, move.From, move.To));

            if (move.Kind == MoveKind.Castle)
            { 
                (Position rookFrom, Position rookTo) = CastlePattern.RookMoveFor(move);
                if (board.TryGetPieceAt(rookTo, out PieceState rook))
                {
                    eventBus.Publish(new PieceMoved(rook.Id ,rookFrom, rookTo));
                }
            }
            
            if (outcome.Captured.HasValue)
            {
                PieceInfo piece = outcome.Captured.Value;
                eventBus.Publish(new PieceCaptured(piece.Id, piece.Type, piece.Team, piece.Position));
            }
            
            if (move.IsPromotion)
            {
                eventBus.Publish(new PiecePromoted(moverId, move.PromoteTo.Value));
            }
        }

        private void PublishCheckEvents(Team checkedTeam)
        {
            PieceState king = null;
            foreach(PieceState piece in board.GetPieces(checkedTeam))
            {
                if (piece.Type == PieceType.King)
                {
                    king = piece;
                    break;
                }
            }
            
            if (king == null)
            {
                return;
            }
            
            foreach (PieceState attacker in AttackDetector.GetAttackers(board, king.Position, Teams.OpponentOf(checkedTeam)))
            {
                eventBus.Publish(new CheckGiven(checkedTeam, attacker.Id)); 
            }
        }

        private CommandResult ExecuteResign(ResignCommand command)
        {
            Team winner = Teams.OpponentOf(command.Issuer);
            EndGame(WinFor(winner), GameEndReason.Resign);
            return CommandResult.Success();
        }

        private CommandResult ExecuteClaimDraw(ClaimDrawCommand command)
        {
            if (turn.CurrentTeam != command.Issuer)
            {
                return CommandResult.Failure(FailureReason.NotYourTurn);
            }

            if (!status.IsStalemate(turn.CurrentTeam))
            {
                return CommandResult.Failure(FailureReason.NotStalemate);
            }
            
            EndGame(GameResult.Draw, GameEndReason.Stalemate);
            return CommandResult.Success();
        }

        private void EndGameIfDecided(Team mover, MoveOutcome outcome)
        {
            
            if (outcome.Captured.HasValue && outcome.Captured.Value.Type == PieceType.King)
            {
                EndGame(WinFor(mover), GameEndReason.KingCaptured);
                return;
            }

            if (mode == MoveMode.Free)
            {
                return;
            }

            Team opponent = Teams.OpponentOf(mover);
            if (status.IsCheckmate(opponent))
            {
                EndGame(WinFor(mover), GameEndReason.Checkmate);
                return;
            }

            if (status.IsStalemate(opponent))
            {
                EndGame(GameResult.Draw, GameEndReason.Stalemate);
            }
        }

        private void EndGame(GameResult result, GameEndReason reason)
        {
            Result = result;
            eventBus.Publish(new GameEnded(result, reason));
        }
        
        private static GameResult WinFor(Team winner)
        {
            if (winner == Team.White)
            {
                return GameResult.WhiteWins;
            }

            if (winner == Team.Black)
            {
                return GameResult.BlackWins;
            }
            
            throw new Exception("Invalid winner.");
        }
    }
}