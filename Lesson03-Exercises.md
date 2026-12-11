# Lesson 3 Exercises

## 1. Command classification

Each command starts in unlit Archive after entering from Gallery.

| Command | Syntax accepted? | Grue attacks? | Normal action runs? |
|---|---|---|---|
| GO SOUTH | Yes | No | Yes — returns to Gallery |
| GO WEST | Yes | Yes | No — stopped before movement |
| GO UP | Yes | Yes | No — stopped before direction validation |
| TAKE BRASS TOKEN | Yes | Yes | No — token stays in Archive |
| TAKE MICROPHONE | Yes | Yes | No — stopped before item lookup |
| DROP MICROPHONE | Yes | Yes | No — stopped before inventory lookup |
| INVENTORY EXTRA | No | No | No — unexpected argument rejected |
| INVENTORY | Yes | Yes | No — inventory is not displayed |
| FLY NORTH | No | No | No — unknown command rejected |

## 2. Movement and return direction

These are direct TryMove calls, without the console's Grue check.

| Attempt | Success? | CurrentRoom afterward | ReturnDirection afterward |
|---|---|---|---|
| EAST from Entrance | Yes | Gallery | WEST |
| NORTH from Gallery | Yes | Archive | SOUTH |
| WEST from Archive | No | Archive | SOUTH |
| SOUTH from Archive | Yes | Gallery | NORTH |

ReturnDirection records the opposite of the last successful movement.
A failed move changes neither the player's location nor the return
direction. This preserves the actual route back.

The passing Movement_RecordsReturnAndRejectsChangesAfterFailure test
checks these results. It also checks that an unsupported UP attempt
preserves the location and return direction.

The console applies the Grue rule before calling TryMove. In dark
Archive, GO WEST causes defeat before TryMove runs because WEST is not
the actual return route. GO SOUTH is safe because SOUTH matches the
recorded return direction.

## 3. Hazard ordering and narration

### Correct order

1. Check that the command is recognized and has the correct arguments.
2. Check the Grue hazard and its safe exceptions.
3. Perform the normal action only if the hazard did not end the game.

### Expected state trace

This scenario starts in dark Archive with an empty inventory.

| Checkpoint | Brass Token location | Player inventory |
|---|---|---|
| Before TAKE BRASS TOKEN | Archive.Items | Empty |
| After the Grue interrupts | Archive.Items | Empty |

The Grue ends the game before TryTake executes. The original Brass Token
should remain in Archive, and the player should not receive it.

Verified in the debugger before the Grue branch's break:
archive.Items.Count was 1, archive.Items[0].Name was "Brass Token",
and player.Inventory.Count was 0. The token remained in Archive,
and the interrupted TAKE did not change inventory.

### What premature execution would break

If TryTake ran before the hazard check, it would remove Brass Token
from Archive and add it to the player's inventory. The Grue would then
defeat the player after the transfer had already happened.

That violates the rule that an interrupted action must not change
the game world. Checking the hazard first prevents this unwanted transfer.

### Proposed narration for LOOK

"You strain to see through the darkness, but something finds you first."

This describes the attempted LOOK without identifying hidden objects,
revealing exits, or claiming that an item transfer or movement succeeded.