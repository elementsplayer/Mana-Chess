# ManaChess.Core — How to use

Core holds the shared contracts. Other modules only use what is here:
queries (read-only), commands (actions) and events (notifications).

## Rules
- `using ManaChess.Core;` is all you need. Every Core type is in this namespace.
- Create results only with `CommandResult.Success()` / `Failure(...)`. Never `new CommandResult()`.
- Coordinates: `Position(0, 0)` = a1 = White's bottom-left (dark square).

## 1. Draw the board (Chen Jay)
```csharp
foreach (PieceInfo piece in boardQuery.GetAllPieces())
{
    // spawn the sprite for piece.Type and piece.Team at piece.Position
}
```

## 2. Player selects a piece and sends a move

```csharp
IReadOnlyList<Move> moves = moveQuery.GetLegalMoves(piece.Id);
// highlight every move.To

// player clicked a target square:
bool isLegal = moves.Any(m => m.To == target);   // needs using System.Linq;
if (isLegal)
{
    var command = new MoveCommand(myTeam, piece.Id, target);
    // pawn reaching the last rank: pass the chosen piece, e.g. PieceType.Queen
    // hand the command to the networking / local sender
}
```
- 选到棋子 → 调用 `moveQuery.GetLegalMoves(piece.Id)` → 高亮每个 `move.To`
- 点了目的地 → 检查它是不是在合法走法里 → `new MoveCommand(team, piece.Id, target)`
- 交给 Jin Fong 的送出函数

## 3. Run a move received from the network (Jin Fong)
```csharp
CommandResult result = executor.Execute(command);
if (!result.IsSuccess)
{
    // result.Reason tells why (NotYourTurn, IllegalMove, ...). Board is unchanged → resync.
    return;
}

Team opponent = command.Issuer == Team.White ? Team.Black : Team.White;
if (statusQuery.IsCheckmate(opponent)) { /* command.Issuer wins */ }
else if (statusQuery.IsStalemate(opponent)) { /* draw */ }
```
- `CommandResult result = executor.Execute(command);`
- 失败时看 `result.Reason`，触发重新同步
- 成功后用 `statusQuery.IsCheckmate(...)` 等判断胜负

## Events you can subscribe to
| Event | When it is published | Typical listener |
|---|---|---|
| `MoveExecuted` | Once per completed move | History, mana |
| `PieceMoved` | Once per piece that physically moves (castling = 2) | Move animation |
| `PieceCaptured` | A piece is removed. `At` can differ from the move target (en passant) | Capture animation, tactic cards |
| `PiecePromoted` | A pawn becomes `NewType` | Swap the sprite |
| `CheckGiven` | A king is put in check | Check warning UI, mana |

```csharp
eventBus.Subscribe<PieceMoved>(moved => { /* animate moved.From → moved.To */ });
```
一个表格，每个 event 一行：什么时候发出、通常谁会听

## Who implements what
| Interface | Implemented by |
|---|---|
| `IRandomSource` | Jin Fong (host-seeded online, `System.Random` locally) |
| `ITurnQuery` | Jin Fong (TurnManager) |
| `IBoardQuery`, `IMoveQuery`, `ICommandExecutor`, `IGameStatusQuery` | Eric (Phase 2–3) |
| `IEventBus` | `EventBus` in Core, created once in GameInstaller |`IRandomSource`、`ITurnQuery` → Jin Fong；其他 interface → Eric