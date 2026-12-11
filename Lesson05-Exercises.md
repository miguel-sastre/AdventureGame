# Lesson 5 Exercises

## 1. Lamp identity and transfers

| Checkpoint | Current room | Room.IsLit | Lamp location | Lamp.IsOn | HasLight |
|---|---|---|---|---|---|
| Before TAKE | Gallery | true | Gallery.Items | false | true |
| After TAKE LAMP | Gallery | true | Player.Inventory | false | true |
| After USE LAMP | Gallery | true | Player.Inventory | true | true |
| After GO NORTH | Archive | false | Player.Inventory | true | true |
| After DROP LAMP | Archive | false | Archive.Items | true | true |
| After LOOK | Archive | false | Archive.Items | true | true |
| After TAKE LAMP | Archive | false | Player.Inventory | true | true |

TAKE:
Gallery.Items → same Lamp → Player.Inventory

DROP:
Player.Inventory → same Lamp → Archive.Items

Player.TryTake calls Room.RemoveItem and adds the existing item to
inventory. Player.TryDrop calls Room.PlaceItem and removes the item
from inventory. Neither operation creates a replacement Lamp.

The passing LampTests check that the same object survives transfers
and that dropping it preserves its switch state.

## 2. Unsafe USE ordering

| Attempt in unlit Archive | Incorrect early-check output | Correct behavior |
|---|---|---|
| USE OLD COIN without carrying it | You are not carrying OLD COIN. | Grue defeat before normal item lookup |
| USE LAMP without carrying it | You are not carrying LAMP. | Grue defeat before normal item lookup |

The incorrect continue statement skips the hazard check. It lets the
player survive a well-formed unsafe action simply because the item
is not carried.

Correct flow:
Recognize command → validate syntax → check hazard → execute normally.

In darkness, using a carried, switched-off Lamp is a safe exception.
An uncarried Lamp does not qualify. USE without an item name is
malformed and is rejected before the hazard.

In a lit room, an uncarried item still produces the ordinary
"You are not carrying..." response.

## 3. Light loss and the next command

Both scenarios begin in Archive with one carried, active Lamp.

| Scenario | Command | Light at start? | Exception needed? | Result |
|---|---|---|---|---|
| Switch off/reactivate | USE LAMP | Yes | No | Executes; Lamp switches off and room becomes dark |
| Switch off/reactivate | USE LAMP | No | Safe carried-Lamp reactivation | Executes; Lamp switches on and restores light |
| Drop/recover | DROP LAMP | Yes | No | Executes; active Lamp moves into Archive.Items and keeps lighting the room |
| Drop/recover | LOOK | Yes | No | Displays Archive and its contents |
| Drop/recover | TAKE LAMP | Yes | No | Moves the same active Lamp back into inventory |

The hazard checks lighting at the start of each command.
Turning off a Lamp can finish because the command began with light.
The next command begins in darkness, but carried-Lamp reactivation
is explicitly safe.

Dropping an active Lamp does not remove illumination from its room,
so LOOK and TAKE remain safe.