# Design Reconciliation

The original solution design was a planning document. Implementation
evolved through Lessons 1–10 and follows the newer Game Design Document,
revision 2026.11.30.8.

The GDD specifies gameplay behavior without prescribing class names
or inheritance hierarchies.

## Architecture changes

| Original proposal | Final implementation |
|---|---|
| Separate Game class | Program owns setup, input processing, hazard checks, and session termination. Command classes handle individual actions. |
| Separate Inventory class | Player owns a private item collection and exposes a read-only view with controlled transfer methods. |
| Separate Exit class | Room stores directional Room references and shared Door associations. Player records the return direction. |
| Abstract Item and IUsable | Item provides virtual TryUse. Lamp, Potion, and Weapon override it. Ordinary items retain the default unsupported-use response. |
| Abstract OpenableObject | Implemented. Door and TreasureChest inherit shared name and state, and override TryOpen. |
| Abstract Creature with Goblin and Grue subclasses | Goblin handles guarded-exit encounters. Program applies the centralized Grue hazard before command execution. |
| Key codes | Door and TreasureChest check possession of their exact compatible key objects. |
| Separate Treasure class | The designated Treasure is an Item. Victory requires possession of that exact reference. |
| Lever enables Exit objects | Lever connects existing Rooms through Room.Connect. Its activation state derives from the connection. |

IOpenable provides a shared opening contract.
IInteractable provides a shared mechanism-interaction contract.
ICommand provides command validation, execution, and interruption narration.

## Gameplay updates required by the newer GDD

- An active Lamp illuminates its room whether carried or dropped.
- A Lamp in another room does not illuminate the player's room.
- Unknown commands and malformed syntax are rejected before hazards.
- Well-formed unsafe attempts in unlit darkness trigger the Grue before
  normal target lookup or effects, even when the requested action would fail.
- Safe darkness actions include actual-entry retreat, untargeted activation
  of a carried switched-off Lamp, and QUIT.
- Health has three states: Healthy, Wounded, and Defeated.
- Weapon use names a local Goblin with USE <weapon> ON <goblin>.
- Defeating a Goblin removes it from the room.
- Opening the Chest releases its original Treasure; taking it wins.

These rules supersede conflicting behavior described in the original design.

## Final world additions

- Wooden Door connects Entrance and Gallery. It starts unlocked but closed.
- Iron Door connects Gallery and Storage. It starts locked and closed.
- Side Chamber is a lit dead end EAST of Archive.
- The second Archive exit allows demonstration of an available exit that
  is unsafe in darkness when it is not the actual entry route.
- Returning from Side Chamber changes Archive's safe retreat to EAST.
- Spare Lamp starts in Gallery. It allows the player to place the original
  switched-off Lamp in Archive while another light remains active, then
  demonstrate unsafe TAKE and USE attempts after switching off that light.

## Five OOP concepts in the final code

| Concept | Concrete example |
|---|---|
| Encapsulation | Player protects inventory and health; OpenableObject protects opening state through private setters. |
| Inheritance | Lamp, Potion, and Weapon inherit Item. Door and TreasureChest inherit OpenableObject. |
| Abstract classes | OpenableObject cannot be instantiated and requires subclasses to implement TryOpen. |
| Interfaces | ICommand, IOpenable, and IInteractable define shared contracts used by callers. |
| Polymorphism | Item.TryUse and OpenableObject.TryOpen invoke different overrides according to the actual object. Command dispatch uses ICommand. |

## Verification at this checkpoint

- All 106 automated tests passed locally.
- Manual Wooden Door checks confirmed blocked movement, keyless opening,
  two-way traversal, and persistent open state.
- Manual Side Chamber checks confirmed unsafe movement in darkness and
  successful movement with an active Lamp.
- Automated checks also confirm that EAST becomes a safe darkness retreat
  after entering Archive from Side Chamber.
- Abstract-base dispatch tests confirm distinct Door and Chest effects.

The manual GDD demonstration checks passed, including the successful
adventure, darkness and Lamp scenarios, Grue and Goblin defeat,
command rejection, persistent world changes, and voluntary termination.

Two additional automated tests confirm that TAKE and USE attempts on
a dropped, switched-off Lamp in unlit darkness are interrupted by the Grue.

Fresh-clone verification passed for commit 0e5bc91: restore, build,
all 110 tests, and a gameplay smoke check succeeded with a clean working tree.
Submission videos, captions, and final link checks remain pending.

## Bonus — Dungeon Map

The final implementation adds MapCommand as an additional ICommand
implementation.

The command uses breadth-first traversal to inspect existing Room
connections dynamically. A Queue manages Rooms awaiting inspection,
while a HashSet prevents repeated processing.

This design reuses existing Room, Door, and Goblin information without
duplicating the dungeon structure or modifying gameplay state.

The feature demonstrates interface-based command dispatch, collection
usage, reference identity, and graph traversal.