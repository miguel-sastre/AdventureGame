# Lesson 08 Exercises

## 1. State after unsuccessful movement

Starting setup: Workshop has an eastern exit to Inner Hall.
A Goblin guards EAST. The healthy player entered Workshop from
Storage, so ReturnDirection is SOUTH.

| Step | TryMove result | Feedback | Health | IsDefeated | CurrentRoom | ReturnDirection |
| --- | --- | --- | --- | --- | --- | --- |
| Before either attack | Not called | None | Healthy | false | Workshop | SOUTH |
| First EAST attempt | false | Goblin blocks and wounds the player | Wounded | false | Workshop | SOUTH |
| Second EAST attempt | false | Goblin attacks again and defeats the player | Defeated | true | Workshop | SOUTH |

Separate retreat case: stop after the first attack and choose SOUTH.

| Step | TryMove result | Feedback | Health | IsDefeated | CurrentRoom | ReturnDirection |
| --- | --- | --- | --- | --- | --- | --- |
| After first EAST attack | false | Player is wounded | Wounded | false | Workshop | SOUTH |
| Then SOUTH | true | You move SOUTH to Storage. | Wounded | false | Storage | NORTH |

A false movement result means the player did not move. It does not
mean every part of the player's state stayed unchanged.

Both blocked EAST attempts preserve CurrentRoom and ReturnDirection.
Health changes because the Goblin attacks. Successful SOUTH movement
changes the room and return direction without healing the player.

Verification:
GuardedMovement_WoundsThenDefeatsWithoutMoving checks both attacks
and the unchanged room and return direction.
WoundedPlayer_CanLeaveThroughUnguardedExit checks successful retreat
while health remains Wounded. Both tests passed.

The retreat test starts directly in Workshop with a null return
direction. The table above instead starts after entering from Storage.
Both cases produce Storage and NORTH after successful SOUTH movement.

## 2. Repair a misplaced guard check

The incorrect example changes CurrentRoom before looking for a guard.
It therefore searches the destination room instead of the room the
player is leaving. This can bypass the original room's Goblin.

It also changes ReturnDirection too early and always assigns WEST,
even when a different direction was requested.

The guard must be checked before either movement property changes.

Corrected fragment, after validating the direction, destination,
and Door:

```csharp
Goblin? guard = CurrentRoom.FindGuard(direction);

if (guard is not null &&
    guard.TryBlockPassage(
        this, direction, out message, out fatalEncounter))
{
    return false;
}

ReturnDirection = Room.GetReciprocalDirection(direction);
CurrentRoom = destination;

message = $"You move {direction} to {CurrentRoom.Name}.";
return true;
```

This fragment belongs inside the TryMove overload that has the
fatalEncounter output parameter.

The lookup uses the originating room. If its Goblin blocks the exit,
the method returns before changing location or return direction.
The working implementation already follows this order.

Verification: The focused movement test passed again. Both blocked
attempts preserved CurrentRoom and ReturnDirection.

## 3. Different outcomes from the same condition

Each row starts independently with a Wounded, not-defeated player
in lit Workshop. The Goblin guards EAST, and SOUTH leads to Storage.

| Command | Goblin responds? | Movement succeeds? | Resulting health | IsDefeated | Loop continues? |
| --- | --- | --- | --- | --- | --- |
| GO SOUTH | No | Yes, to Storage | Wounded | false | Yes |
| GO EAST | Yes | No, remains in Workshop | Defeated | true | No |
| LOOK | No | Not a movement command | Wounded | false | Yes |
| INVENTORY | No | Not a movement command | Wounded | false | Yes |

Responsibility trace:

1. Program identifies the command, validates syntax, and checks darkness.
2. For GO, GoCommand calls Player.TryMove.
3. Player checks the direction, neighboring room, and Door.
4. Room.FindGuard identifies a Goblin guarding the requested exit.
5. If a guard blocks the exit, Goblin asks Player.ReceiveGoblinAttack
   to change health. The movement fails without changing location.
6. If no guard blocks movement, Player updates its room and return direction.
7. GoCommand prints the outcome. It omits normal "You remain" feedback
   after a fatal encounter.
8. Program checks IsDefeated and ends the loop when it is true.

LOOK calls the room display, and INVENTORY calls the inventory display.
Neither calls the Goblin attack operation, so neither changes health.

Verification:
The earlier separate manual runs confirmed wounded SOUTH retreat
and defeat from a second EAST attempt.
The wounded LOOK and INVENTORY check passed: both commands worked
without another attack, followed by successful SOUTH retreat and QUIT.