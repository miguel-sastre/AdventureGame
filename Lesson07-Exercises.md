# Lesson 07 Exercises

## 1. Persistent Room references

### Before activation

```text
Lever.Source --------> Storage
Lever.Destination ---> Workshop
Lever.Direction -----> "NORTH"

Storage.North -------> null
Workshop.South ------> null
```

### After activation

```text
Lever.Source --------> Storage
Lever.Destination ---> Workshop
Lever.Direction -----> "NORTH"

Storage.North -------> Workshop
Workshop.South ------> Storage
```

| Property | Before | After |
| --- | --- | --- |
| Lever.Source | Original Storage object | Same Storage object |
| Lever.Destination | Original Workshop object | Same Workshop object |
| Lever.Direction | NORTH | NORTH |
| Storage.North | null | Original Workshop object |
| Workshop.South | null | Original Storage object |

Storage and Workshop already exist before activation. The Lever calls
Room.Connect to link those same objects. It does not create replacement
rooms or move the player.

The Lever is a separate mechanism, not a Room or an Item. It is stored
in Room.Levers, so TAKE cannot transfer it into the player's inventory.

Verification: Activation_ConnectsOriginalRoomsOnceAndAllowsRoundTrip
checks that both exits initially contain null and uses Assert.Same
to confirm that activation connects the original rooms. It also
checks repeated activation and movement in both directions.

## 2. Inconsistent activation state

The incorrect example sets _activated to true before calling
Room.Connect. If an exit is occupied, Connect throws an exception.
The flag stays true even though the intended passage never opened.

The corrected approach does not store a separate activation flag.
It checks whether the source room actually connects to the intended
destination.

Corrected operation in pseudocode:

1. Check whether Source.GetNeighbor(Direction) is Destination.
2. If it is, return false with an already-open message.
3. Otherwise, call Source.Connect(Direction, Destination).
4. Only after Connect succeeds, return true with the success message.

This keeps activation status tied to the actual room connections.
If Connect rejects a conflicting exit, the Lever cannot falsely
report that its intended passage is active.

Verification: OccupiedExit_DoesNotFalselyActivateLever passed.
The occupied exit kept its original connection, Workshop remained
disconnected, and the Lever remained inactive. The existing activation
test also verified successful activation and unchanged repeated activation.

## 3. Syntax versus interaction validity

These are the expected results. Record the actual results after
running the console checks.

| Request | Starting condition | Stage reached | Expected feedback | Room links change? |
| --- | --- | --- | --- | --- |
| INTERACT | Unlit Archive without Lamp | Syntax validation | Missing object name | No |
| INTERACT LEVER | Unlit Archive without Lamp | Grue check | Defeat before object lookup | No |
| INTERACT MICROPHONE | Unlit Archive without Lamp | Grue check | Defeat before object lookup | No |
| INTERACT IRON DOOR | Lit Gallery | Ordinary execution | Unsupported interaction | No |
| INTERACT LEVER | Lit Storage before activation | Ordinary execution | Passage opens | Yes: Storage.NORTH and Workshop.SOUTH |
| INTERACT LEVER | Lit Storage after activation | Ordinary execution | Passage already open | No additional changes |

A command can have correct syntax even when its target is absent or
unsupported. The game checks syntax first, darkness second, and
the target during ordinary execution.

Console verification: All six cases matched the expected results.
The Storage cases were checked during the manual Lever route.
The remaining cases were checked in fresh console runs.