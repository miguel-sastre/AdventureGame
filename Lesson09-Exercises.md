# Lesson 09 Exercises

## 1. Trace four virtual calls

Starting setup: a Wounded player carries an off Lamp, Old Coin,
Potion, and Weapon in lit Workshop. A Goblin guards EAST.

Every selected variable has the declared type Item.
The calls run in this order: Lamp, Old Coin, Potion, Weapon.

| Selected object | Runtime class | TryUse implementation | Next operation | Return | State change |
| --- | --- | --- | --- | --- | --- |
| Lamp | Lamp | Lamp.TryUse | Lamp.Toggle | true | Lamp switches on; player remains Wounded |
| Old Coin | Item | Item.TryUse | None; unsupported-use feedback | false | Nothing changes |
| Potion | Potion | Potion.TryUse | Player.TryRecoverWithPotion | true | Player becomes Healthy; exact Potion leaves inventory |
| Weapon | Weapon | Weapon.TryUse | Room.FindGoblin and Room.RemoveGoblin | true | Named Goblin leaves Workshop.Goblins; Weapon stays carried |

By the time Weapon is used, Potion has already been consumed.
Lamp, Old Coin, and Weapon remain in inventory.

UseCommand selects an Item and calls its virtual TryUse method.
The actual object's class determines which implementation runs.
Therefore, UseCommand does not need a separate type check for each
specialized item.

Verification: Exercise_FourItemReferencesDispatchAndOnlyPotionIsConsumed
passed. The same Item-typed call selected each expected implementation.
Only Potion was consumed, and the original Inner Hall remained reachable.
All 90 tests passed.

## 2. Diagnose a broken Potion transition

The incorrect example has several problems:

1. It changes health before checking whether the Potion is carried.
   An uncarried Potion could therefore heal the player.
2. It does not require Wounded health, so it could waste a Potion
   while the player is already Healthy.
3. TryDrop searches by name. With matching names, it might select
   a different item instead of the exact Potion being used.
4. DROP puts the item in the room. That transfers the Potion
   instead of consuming it, allowing it to be taken again.
5. It ignores whether TryDrop succeeds and always reports success.

Expected corrected behavior:

| Starting state | Result | Health afterward | Potion afterward |
| --- | --- | --- | --- |
| Wounded and exact Potion carried | true | Healthy | Removed from inventory; not placed in a room |
| Healthy and Potion carried | false | Healthy | Still carried |
| Wounded and Potion not carried | false | Wounded | Stays wherever it was |

Correct sequence:

1. Reject a null Potion.
2. Find the exact Potion reference in the inventory.
3. If absent, return false without changing anything.
4. Check that health is Wounded.
5. If it is not Wounded, return false without consuming the Potion.
6. Remove the exact Potion from inventory.
7. Change health to Healthy.
8. Return true with recovery feedback.

Player owns both health and inventory, so it performs both changes.
Potion requests the operation through Player.TryRecoverWithPotion.

Verification: The existing Potion tests passed for Wounded-and-carried,
Healthy-and-carried, and Wounded-but-uncarried cases. The manual route
also confirmed healthy use retains the Potion and successful healing
consumes it.

## 3. Traversal after defeating the Goblin

### Before USE WEAPON ON GOBLIN

```text
Player.CurrentRoom -------> Workshop
Player.Inventory --------> Weapon

Workshop.East -----------> Inner Hall
Inner Hall.West ---------> Workshop

Workshop.Goblins --------> Goblin
Goblin.GuardedDirection -> "EAST"
Workshop.FindGuard(EAST) -> Goblin
```

### After USE WEAPON ON GOBLIN

```text
Player.CurrentRoom -------> Workshop
Player.Inventory --------> Same Weapon

Workshop.East -----------> Same Inner Hall
Inner Hall.West ---------> Same Workshop

Workshop.Goblins --------> Empty
Workshop.FindGuard(EAST) -> null
```

UseCommand selects the carried Weapon and calls TryUse. Weapon finds
the named Goblin in the current room and asks Room to remove it.
Room owns the collection and performs the removal. Player health
does not change, Weapon is not consumed, and the player does not move.

The passage already exists, so defeating the Goblin does not call
Room.Connect or create another Inner Hall. A second Weapon use finds
no matching Goblin and reports that nothing happens. The removed
Goblin no longer guards the exit because it is no longer registered
in Workshop.Goblins.

GO EAST then follows this sequence:

1. Program validates the command and checks darkness.
2. GoCommand calls Player.TryMove.
3. Player validates EAST and finds the existing Inner Hall neighbor.
4. No closed Door blocks this passage.
5. Room.FindGuard(EAST) returns null.
6. Player sets ReturnDirection to WEST.
7. Player sets CurrentRoom to the existing Inner Hall object.
8. GoCommand prints successful movement and displays the room.

Verification: The existing Weapon movement test passed, including
Assert.Same for the original Inner Hall object. The manual route
confirmed successful defeat, no effect from repeated use, disappearance
from LOOK, and travel through the previously guarded passage.