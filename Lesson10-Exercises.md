# Lesson 10 Exercises

## 1. Treasure across three locations

These diagrams begin after the player has collected the compatible
Chest Key. T represents the same Treasure object in every diagram.
K represents the same compatible Key.

### Before OPEN

```text
Chest.ContainedTreasure ---> T
Inner Hall.Items ----------> No Treasure
Player.Inventory ---------> K

Player.Carries(T) = false
Player.Carries(K) = true
```

### After successful OPEN

```text
Chest.ContainedTreasure ---> null
Inner Hall.Items ----------> T
Player.Inventory ---------> K

Player.Carries(T) = false
Player.Carries(K) = true
```

### After TAKE TREASURE

```text
Chest.ContainedTreasure ---> null
Inner Hall.Items ----------> No Treasure
Player.Inventory ---------> K and T

Player.Carries(T) = true
Player.Carries(K) = true
```

OPEN moves the original Treasure reference from the Chest into the
room. TAKE then transfers that reference from the room into inventory.
The compatible Key remains carried throughout opening and collection.

Creating new Item("Treasure", ...) during OPEN would produce a different
object. Matching names do not mean matching identities. Program checks
for the designated Treasure reference, so a replacement would not satisfy
the intended victory condition.

Verification:
The existing Chest opening test checks the original contained reference,
its release into Room.Items, and its transfer into Player.Inventory.
It also verifies that the compatible Key remains carried.
The focused rerun passed all 10 selected tests.

## 2. A Chest that releases Treasure twice

The flawed example violates several rules:

1. It never checks whether the player carries the compatible Key.
2. It never checks whether the Chest is already open.
3. It creates a replacement Treasure instead of releasing the original.
4. It leaves the original contained Treasure reference unchanged.
5. Every call creates another item and reports success.

The correct implementation validates first and releases the original
Treasure only once.

### Corrected method

```csharp
public bool TryOpen(Player player, out string message)
{
    ArgumentNullException.ThrowIfNull(player);

    if (IsOpen)
    {
        message = $"The {Name} is already open.";
        return false;
    }

    if (IsLocked && !player.Carries(_requiredKey))
    {
        message = $"The {Name} is locked. You need its key.";
        return false;
    }

    if (_containedTreasure is null)
    {
        message = $"The {Name} has nothing to release.";
        return false;
    }

    player.CurrentRoom.PlaceItem(_containedTreasure);
    _containedTreasure = null;
    IsLocked = false;
    IsOpen = true;

    message =
        $"You unlock and open the {Name}. The Treasure is now in {player.CurrentRoom.Name}.";

    return true;
}
```

This is the existing correct method, recorded here for comparison.
It does not need to be pasted into the game again.

Normal command execution first finds the Chest in the player's current
room through OpenCommand and Room.FindOpenable.

| Initial state | OPEN attempt | Return | Resulting Treasure location |
| --- | --- | --- | --- |
| Locked, Treasure contained | Player has no compatible Key | false | Still in Chest |
| Locked, Treasure contained | Player carries a different Key with the same name | false | Still in Chest |
| Locked, Treasure contained | Player carries the exact compatible Key | true | Original Treasure enters current Room.Items |
| Already open, Treasure released | Player opens it again | false | Original Treasure stays where it is; no additional item |

Verification:
Existing Chest tests cover missing Key, lookalike Key, successful opening,
repeated opening, and original-reference identity.
The manual winning route also confirmed failed opening without the Key,
successful opening with it, and unchanged repeated opening.
The focused rerun passed all 10 selected tests.

## 3. Two ways to recognize Victory

### Option A: Writable HasWon flag on Player

TakeCommand would need to recognize the designated Treasure and update
HasWon after a successful transfer. This gives the command an additional
responsibility beyond taking items.

The flag could disagree with inventory if it were set after a failed
transfer, set for a different item with the same name, or changed by
another caller. An interrupted command must never set it.

This approach can work if carefully controlled, but adds another value
that must stay synchronized with the actual game state.

### Option B: Program checks Player.Carries(treasure)

TakeCommand transfers items without knowing the game's objective.
Program checks whether the exact designated Treasure reference is carried.

The inventory is the source of truth, so no separate victory flag needs
to be maintained. A same-name replica does not satisfy Carries(treasure).

| Situation | Carries designated Treasure? | Victory? |
| --- | --- | --- |
| Chest remains locked | false | No |
| Chest opened; Treasure remains in room | false | No |
| TAKE fails | false | No |
| Player carries a different item named Treasure | false | No |
| Successful TAKE transfers the designated Treasure | true | Yes |
| Grue interrupts the attempt | TAKE is skipped | No; defeat ends the loop first |

### Recommendation

Use Option B for this game. Player owns inventory, TakeCommand requests
the transfer, and Program owns session termination.

Program checks defeat before victory. After a successful TAKE puts the
designated Treasure into inventory, Program prints Victory and ends
the loop. Opening the Chest alone does not win.

Verification:
Existing tests confirm that opening without taking does not win,
a same-name replica does not satisfy the identity check, and successful
Treasure collection ends the session before later input is processed.
The manual winning route produced Victory only after TAKE TREASURE.
The focused rerun passed all 10 selected tests.