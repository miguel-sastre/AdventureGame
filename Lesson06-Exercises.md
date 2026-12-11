# Lesson 6 Exercises

## 1. Shared Door reference

```text
Gallery.GetDoor(EAST) ──┐
                       ├── One Wooden Door object
Storage.GetDoor(WEST) ──┘
```

| Checkpoint | Gallery EAST door | Storage WEST door | IsLocked | IsOpen |
|---|---|---|---|---|
| Before OPEN | Same Wooden Door | Same Wooden Door | false | false |
| After OPEN | Same Wooden Door | Same Wooden Door | false | true |

Both rooms reference one Door object. They do not keep separate copies
of its locked or open state. Opening that object changes the state
observed from either room.

Verified by SharedUnlockedDoor_OpeningUpdatesBothSides, which passed.
The test checks shared identity and confirms both sides report open
after one successful opening without a key.

## 2. Movement that changes state too early

The incorrect example changes CurrentRoom before checking the door.
It therefore searches for the door from the destination room instead
of the room the player is leaving. It could also return false after
already moving the player and changing ReturnDirection.

Its EAST/WEST-only expression does not handle NORTH and SOUTH correctly.

The correct ordering, after validating the direction and destination, is:

```csharp
Door? door = CurrentRoom.GetDoor(direction);

if (door is not null && !door.IsOpen)
{
    message = $"The {door.Name} is closed. You cannot pass.";
    return false;
}

ReturnDirection = Room.GetReciprocalDirection(direction);
CurrentRoom = destination;

message = $"You move {direction} to {CurrentRoom.Name}.";
return true;
```

Validate the move first. Change location and return direction only after
every blocking check passes.

Verified by TryMove_RejectsClosedDoorWithoutChangingReturnDirection.
A blocked EAST attempt leaves the player in Gallery with WEST as the
return direction.

## 3. Compatible Key versus lookalike

```text
Door._requiredKey ──→ Key A, named "Iron Key"

Player initially carries:
Key B, also named "Iron Key"
```

| Inventory | OPEN result | Door state |
|---|---|---|
| Only Key B | Rejected | Locked and closed |
| Key B and Key A | Accepted | Unlocked and open |

The keys have equal names but are different objects.
Door.TryOpen uses ReferenceEquals to find its exact required key.

Neither key is consumed. After successful opening, both remain in
inventory.

Verified by TryOpen_RequiresExactCarriedKeyAndDoesNotConsumeIt,
which passed.

## Verification

All 58 automated tests passed after adding the shared unlocked-door test.
The manual Iron Door route also passed.