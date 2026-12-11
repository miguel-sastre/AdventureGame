# Requirement Traceability Matrix

## Current checkpoint

Lesson 09 — Potions and Weapons.

This document tracks the requirements in the updated Game Design
Document, revision 2026.11.30.8.

## Status meanings

- VERIFIED: The requirement is implemented and checked at this checkpoint.
- PARTIAL: The current lesson covers part of the full requirement.
- NOT IMPLEMENTED: Scheduled for later lessons.
- PENDING: Final verification or submission work remains.

## Functional requirements

| ID | Requirement | Status | Implementation and evidence |
|---|---|---|---|
| AGB-FR-001 | Interconnected dungeon rooms | VERIFIED | Program creates six rooms, including Inner Hall east of Workshop. Lever activation connects Storage and Workshop. Connection tests and manual routes passed. |
| AGB-FR-002 | Describe visible rooms | PARTIAL | ShowRoom displays visible descriptions, exits, items, doors, Levers, and Goblins after checking illumination. Display tests and manual LOOK passed. Treasure Chest display comes later. |
| AGB-FR-003 | Movement through available exits | VERIFIED | Player.TryMove checks direction, neighbor, Door, and registered Goblin before updating location. Unguarded movement and wounded retreat passed automated and manual checks. |
| AGB-FR-004 | Reject invalid movement | VERIFIED | Unsupported directions, missing exits, closed doors, and Goblin blocking preserve location and return direction. Goblin attacks may change health despite movement failure. Automated and manual checks passed. |
| AGB-FR-005 | Dark-room visibility | VERIFIED | HasLight checks normal room lighting and active Lamps carried or placed in the current room. ShowRoom conceals unlit contents. Automated and manual checks passed, including a Lamp in another room providing no light. |
| AGB-FR-006 | Grue hazard | VERIFIED | Syntax validation precedes the centralized illumination check. Safe retreat, QUIT, and untargeted carried switched-off Lamp use remain safe. Targeted Lamp attempts and other well-formed unsafe USE requests are interrupted before normal effects. Automated checks passed. |
| AGB-FR-007 | Lamp behavior | VERIFIED | Lamp.Toggle changes switch state through inventory-validated UseCommand. Carried and dropped active Lamps illuminate their room. Transfers preserve state; activation requires LOOK for redisplay. Automated and manual checks passed. |
| AGB-FR-008 | Room items | VERIFIED | Room.Items stores multiple items. ItemTests passed; manual LOOK displayed the starting items. |
| AGB-FR-009 | Take items | VERIFIED | Player.TryTake transfers the original item from the current room into inventory. Automated and manual checks passed. |
| AGB-FR-010 | Inventory | VERIFIED | Player.Inventory holds multiple items; ShowInventory displays empty and populated inventories. Automated and manual checks passed. |
| AGB-FR-011 | Drop items | VERIFIED | Player.TryDrop transfers a carried item into the current room. Drop, travel, and retake checks passed. |
| AGB-FR-012 | Use items | VERIFIED | UseCommand parses USE with an optional ON target, selects a carried Item, and calls virtual TryUse. Missing items, unsupported items, invalid targets, and malformed syntax receive the appropriate feedback. Automated and manual checks passed. |
| AGB-FR-013 | Different item effects | VERIFIED | Lamp toggles light; Potion heals a Wounded player and consumes the exact carried instance; Weapon removes a named local Goblin and remains carried. Item-typed dispatch tests and the manual route passed. |
| AGB-FR-014 | Locked objects and initial door states | PARTIAL | Actual dungeon contains the initially locked, closed Iron Door. Unlocked closed doors are tested but not yet placed in the actual dungeon. Locked Treasure Chest comes later. |
| AGB-FR-015 | Compatible keys | PARTIAL | Door.TryOpen checks exact carried-key identity and retains the key after opening. Wrong-key and correct-key tests passed. Chest support comes later. |
| AGB-FR-016 | Openable objects | PARTIAL | OPEN supports doors. Unlocked closed doors open; repeated opening reports no change. Tests passed. Treasure Chest support comes later. |
| AGB-FR-017 | Lever interaction | VERIFIED | InteractCommand selects a local Lever. Activation creates Storage NORTH and Workshop SOUTH once through Room.Connect. Repeated interaction leaves connections unchanged. Automated tests, the manual route, and exercise checks passed. |
| AGB-FR-018 | Room creatures | VERIFIED | Room exposes a read-only Goblins collection with guarded placement and name/direction lookup. Tests cover empty rooms, multiple distinct guards, invalid placement, and concealed creatures in darkness. |
| AGB-FR-019 | Different creature behavior | VERIFIED | Goblin guards one registered exit while Grue interrupts unsafe commands in darkness. Weapon removal prevents the defeated Goblin from guarding or attacking again. Automated and manual checks passed. |
| AGB-FR-020 | Goblin consequences | VERIFIED | A Healthy player attempting the guarded exit becomes Wounded without moving. A Wounded player attempting it is Defeated. Tests and separate manual runs confirmed both outcomes and safe retreat. |
| AGB-FR-021 | Locked treasure chest | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-022 | Treasure access | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-023 | Victory | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-024 | Defeat | VERIFIED | Grue calls Player.Defeat; repeated Goblin attacks reach PlayerHealth.Defeated. Program ends the loop through IsDefeated. Tests verify terminal health, suppressed normal movement feedback after fatal attacks, and no processing of later input. |
| AGB-FR-025 | Quit | VERIFIED | QUIT exits normally in lit rooms and unlit Archive. Manual checks passed. |

## Game rules

| ID | Requirement | Status | Implementation and evidence |
|---|---|---|---|
| AGB-RULE-001 | Unique object location | PARTIAL | Starting collectibles are placed once. Tests verify transfers preserve one location per item. Unique initial placement is the dungeon designer's responsibility; later objects remain. |
| AGB-RULE-002 | Inventory transfers | VERIFIED | TAKE and DROP transfer original references. Successful Potion recovery removes only the exact consumed Potion without placing it in a room; healthy use retains it. Transfer and consumption tests passed. |
| AGB-RULE-003 | Persistent world state | PARTIAL | Items, Lamp state, Door state, Lever passages, health changes, Potion consumption, and Goblin removal persist. Repeated Weapon use and traversal checks passed. Treasure Chest state comes later. |
| AGB-RULE-004 | Capability differences | PARTIAL | USE dispatches to Item-specific behavior. Lamp and Potion reject targets; Weapon requires a local named Goblin. OPEN, INTERACT, and TAKE retain separate object lookups. Treasure Chest support comes later. |
| AGB-RULE-005 | Distinct object behavior | PARTIAL | Item.TryUse provides a virtual default, and Lamp, Potion, and Weapon override it. The four-call exercise test verifies runtime dispatch. Shared Door and TreasureChest opening behavior comes in Lesson 10. |

## Non-functional requirements

| ID | Requirement | Status | Implementation and evidence |
|---|---|---|---|
| AGB-NFR-001 | Text interface | VERIFIED | Current game runs through terminal commands. Manual play passed. |
| AGB-NFR-002 | Clear feedback | PARTIAL | Item-use messages distinguish unsupported use, missing possession, unnecessary healing, successful recovery, defeated Goblins, and unavailable targets. Automated and manual checks passed. Chest and victory feedback remain. |
| AGB-NFR-003 | Robust input handling | PARTIAL | USE supports multiword item and target names with one standalone ON separator. Missing names and repeated separators are rejected safely before hazards. Targeted darkness checks passed. Final Chest integration remains. |
| AGB-NFR-004 | Repeatable demonstration paths | PARTIAL | The cumulative route now includes healthy Potion retention, wounding, healing, consumption, Goblin defeat, repeated Weapon use, and Inner Hall traversal. Final Treasure and victory scenarios remain. |
| AGB-NFR-005 | Buildability | PARTIAL | Local build succeeded and all 90 tests passed. README contains setup commands. Clean-clone verification and final delivery remain pending. |
| AGB-NFR-006 | Context-sensitive Grue narration | VERIFIED | Each command implements DescribeInterruptedAttempt. Program requests narration through ICommand when the centralized hazard interrupts an action. Narration and interrupted-action tests passed. |

## Lesson 1 evidence

- dotnet build: succeeded.
- dotnet test: 21 passed, 0 failed.
- RoomTests: room identity, shared references, reciprocal links,
  missing exits, and unchanged connections when inspected.
- PlayerTests: starting location, successful movement, rejected
  movement, round trips, and reading without changing location.
- RoomConnectionTests: occupied exits, self-links, unsupported
  directions, and null neighbors are rejected.
- InputTests: casing, surrounding whitespace, blank input,
  and null input normalization.
- Manual navigation, LOOK, invalid commands, QUIT, and EOF checks passed.
- Temporary Workshop exercise passed; Workshop was removed afterward.
- Mixed movement exercise passed and ended in Entrance.

These results describe local checks completed at Lesson 1.
They do not claim that later gameplay requirements are finished.


## Lesson 2 evidence

- dotnet build: succeeded.
- dotnet test: 32 passed, 0 failed, including the 21 Lesson 1 cases.
- ItemTests: distinct item identities, blank-name rejection,
  original references, duplicate placement rejection, and read-only views.
- TakeTests: transfers from multiple rooms, selection among matching
  names, persistent drops, retaking, rejected requests, and live read-only views.
- Manual checks confirmed empty and populated inventory displays.
- LOOK displayed items remaining in the current room.
- Taking and dropping worked with mixed-case, multiword names.
- Missing items, uncarried items, missing arguments, extra arguments,
  and unsupported directions produced feedback without changing state.
- Item-transfer exercise completed:
  - Skipping the inventory addition made the coin disappear from both collections.
  - Skipping room removal left the same coin in both collections.
  - Both transfer lines were restored.
  - All 32 tests passed after restoration.

These results describe completed local checks.
Later gameplay requirements and final clean-clone verification remain pending.


## Lesson 3 evidence

- dotnet build: succeeded.
- dotnet test: 35 passed, 0 failed, including the 32 earlier cases.
- DarknessStateTests checks default lighting, explicit darkness,
  item preservation, and return-direction updates.
- GrueCommandTests runs the actual command loop and checks unsafe
  movement, interrupted TAKE, malformed input, and safe retreat.
- Manual checks confirmed concealed Archive contents.
- LOOK EXTRA, FLY NORTH, and incomplete GO, TAKE, and DROP were
  rejected safely in darkness.
- GO SOUTH safely returned from Archive to Gallery.
- QUIT ended the game normally in darkness.
- GO UP, DROP MICROPHONE, and INVENTORY caused Grue defeat before
  their normal effects or failure messages.
- Debugger inspection before the Grue branch's break showed:
  - archive.Items.Count: 1
  - archive.Items[0].Name: Brass Token
  - player.Inventory.Count: 0
- This confirmed that interrupted TAKE did not transfer Brass Token.
- Command classification, movement tracing, and hazard-ordering
  explanations are recorded in Lesson03-Exercises.md.

These results describe local verification at Lesson 3.
Lamp behavior, later gameplay, and final clean-clone checks remain pending.


## Lesson 4 evidence

- dotnet build: succeeded.
- dotnet test: 39 passed, 0 failed, including the 35 earlier cases.
- ICommand defines the shared command contract.
- GoCommand, LookCommand, TakeCommand, DropCommand, and InventoryCommand
  implement command-specific validation, execution, and narration.
- CommandDispatchTests verifies movement and item transfer through
  ICommand references.
- Added GrueCommandTests verify interrupted-attempt narration,
  suppression of normal effects, and safe unknown-command rejection.
- Manual checks confirmed movement, LOOK, TAKE, DROP, and INVENTORY.
- Malformed and unknown commands remained safe in darkness.
- Safe retreat and QUIT worked.
- Interrupted TAKE ended in Grue defeat without transferring Brass Token.
- DROP validation exercise completed; the correct words.Length >= 2
  condition was restored.
- Interface execution and narration traces completed.
- Successful and interrupted command paths were checked in the debugger.
- Hazard-ordering inspection confirmed the interrupted token stayed in
  Archive and did not enter inventory.
- All 39 tests passed after completing the exercises.

Lesson 4 reorganizes command handling while preserving existing gameplay.
Later features and final clean-clone verification remain pending.


## Lesson 5 evidence

- dotnet build: succeeded.
- dotnet test: 48 passed, 0 failed, including the 39 earlier cases.
- Lamp inherits Item and adds privately controlled switch state.
- Player.FindItem searches carried items by name without changing state.
- UseCommand implements ICommand and selects from inventory before
  normal Lamp use.
- Program.HasLight derives illumination from normal room lighting,
  active carried Lamps, and active Lamps in the current room.
- ShowRoom now receives Player so display uses actual illumination.
- LampTests checks identity, switch-state preservation, possession,
  active dropped illumination, multiple lights, and USE dispatch.
- GrueCommandTests checks reactivation without automatic redisplay,
  active DROP and recovery, uncarried USE, malformed USE, and retreat.
- Manual checks confirmed safe reactivation followed by explicit LOOK.
- Dropping an active Lamp kept Archive illuminated.
- Using the dropped Lamp failed normally; taking it succeeded.
- An active Lamp left in Gallery did not illuminate Archive.
- Turning off the only Lamp completed normally; a subsequent LOOK
  caused Grue defeat.
- USE OLD COIN and USE LAMP without carrying them caused Grue defeat
  in unlit Archive before ordinary possession failure feedback.
- Lesson05-Exercises.md records Lamp transfer states, reference
  diagrams, unsafe USE ordering, and light-loss timing.

These results describe local verification at Lesson 5.
Later gameplay features and final clean-clone checks remain pending.


## Lesson 6 evidence

- Local build succeeded.
- All 58 automated tests passed, including earlier regression tests.
- Door tracks locked/open state and the exact compatible Item reference.
- Room.AttachDoor assigns one Door to both sides of a reciprocal passage.
- Player.TryMove checks closed doors before changing location or
  ReturnDirection.
- OpenCommand implements ICommand and selects a local door by name.
- Program adds lit Storage, Iron Key in Archive, and the shared Iron Door.
- DoorTests checks wrong and correct keys, key retention, unlocked
  opening, repeated opening, shared references, attachment conflicts,
  blocked movement, OPEN grammar, and visibility.
- SharedUnlockedDoor_OpeningUpdatesBothSides confirms one opening is
  visible from both rooms without requiring a key.
- GrueCommandTests checks the full door route and OPEN hazard precedence.
- Manual route confirmed blocked movement, missing-key rejection,
  unlocking, retained key, two-way traversal, and persistent open state.
- Lesson06-Exercises.md records shared-door identity, correct movement
  ordering, and compatible-key versus lookalike behavior.

The unlocked Wooden Door currently exists only in tests.
An initially unlocked, closed door must still be added to the actual
dungeon. Treasure Chest behavior and final clean-clone checks remain pending.

## Lesson 7 evidence

- Local build succeeded.
- All 67 automated tests passed, including the 58 earlier cases.
- Lever stores references to existing source and destination Rooms.
- IsActivated is derived from the actual Room connection.
- TryActivate uses Room.Connect to establish reciprocal links once.
- Room.Levers separates mechanisms from collectible Items.
- Lever placement rejects null, blank names, and duplicate local names.
- InteractCommand implements ICommand with syntax-only validation.
- Program creates Workshop without an initial connection and places
  the Lever in Storage.
- ShowRoom displays inactive and activated Lever states when illuminated.
- LeverTests verifies original Room identities, reciprocal travel,
  repeated activation, remote placement, independent mechanisms,
  guarded placement, command grammar, and noncollectibility.
- OccupiedExit_DoesNotFalselyActivateLever verifies that a rejected
  connection preserves the original passage and leaves the Lever inactive.
- GrueCommandTests verifies the complete Lever route, retained Iron Key,
  persistent open Iron Door, and INTERACT hazard precedence.
- The manual route confirmed no northern Storage exit before activation,
  failed TAKE LEVER, successful activation, Workshop travel, and
  unchanged repeated interaction.
- All six exercise command cases matched their expected results.
- Lesson07-Exercises.md records before/after reference diagrams,
  a reference table, the activation-state explanation, and the
  syntax-versus-interaction decision table.

These results describe local verification at Lesson 7.
Later gameplay, the initially unlocked dungeon door, and final
clean-clone verification remain pending.

## Lesson 8 evidence

- Local build succeeded.
- All 78 automated tests passed, including the 67 earlier cases.
- PlayerHealth defines Healthy, Wounded, and Defeated.
- Player protects Health through controlled methods and derives IsDefeated.
- Room stores Goblins separately from collectible Items.
- Placement requires an existing exit, a nonblank unique local name,
  and an exit without another guard.
- Goblin checks its actual Room registration before attacking.
- Player.TryMove checks the guard after direction, neighbor, and Door
  validation, but before changing location or return direction.
- Program places one Goblin in Workshop guarding EAST to Inner Hall.
- GoCommand omits normal remaining-in-room feedback after fatal attacks.
- Program ends both Grue and Goblin defeat through IsDefeated.
- ShowRoom displays Goblins only after the illumination check.
- GoblinTests verifies health transitions, unchanged movement state
  during attacks, wounded retreat, placement, multiple guards,
  rejection of unplaced encounters, and darkness concealment.
- GrueCommandTests verifies fatal termination, wounded retreat,
  and LOOK and INVENTORY without attacks.
- Manual runs confirmed the first attack wounds, a second attack
  defeats, and SOUTH retreat remains available while wounded.
- LOOK and INVENTORY worked after the player became wounded,
  followed by successful SOUTH retreat and QUIT.
- The focused GuardedMovement_WoundsThenDefeatsWithoutMoving test
  passed again for the misplaced-guard exercise.
- Lesson08-Exercises.md records movement and health state tables,
  corrected guard ordering, and command responsibility explanations.

Weapon-based Goblin defeat and healing come in Lesson 9.
Treasure Chest behavior, victory, the initially unlocked dungeon door,
design reconciliation, and final clean-clone checks remain pending.

## Lesson 9 evidence

- Local build succeeded.
- All 90 automated tests passed, including the 78 earlier cases.
- Item.TryUse is virtual; Lamp, Potion, and Weapon override it.
- UseCommand selects a carried Item and invokes its virtual operation.
- USE parsing supports multiword names and an optional ON target.
- Missing names and repeated ON separators are rejected before execution.
- Safe Lamp reactivation requires untargeted use of a carried off Lamp.
- Player.Carries compares exact object references.
- Player.TryRecoverWithPotion validates possession and Wounded health
  before consuming the exact Potion and restoring Healthy.
- Room.RemoveGoblin removes the selected registered Goblin.
- Weapon resolves only a named local Goblin and is not consumed.
- Program places Weapon in Storage and Potion in Workshop.
- ItemUseTests verifies dispatch, Lamp behavior, guarded recovery,
  consumption, healthy retention, uncarried Potion rejection,
  named Goblin removal, independent targets, and Weapon retention.
- GrueCommandTests verifies the complete healing and Weapon route,
  unavailable targets, healthy Potion retention, USE parsing,
  targeted Lamp danger, and unsafe-use interception.
- The manual route confirmed unsupported Old Coin use, missing-item
  feedback, no remote Goblin effect, healthy Potion retention,
  wounding, recovery, consumption, Goblin defeat, repeated-use feedback,
  and movement to the original Inner Hall and back.
- Exercise_FourItemReferencesDispatchAndOnlyPotionIsConsumed verifies
  Lamp, Old Coin, Potion, and Weapon through the same Item-typed call.
- Lesson09-Exercises.md records the virtual-call table, corrected
  Potion transition sequence, before/after object diagrams,
  and movement after Goblin removal.

Treasure Chest behavior, victory, the initially unlocked dungeon door,
design reconciliation, and final clean-clone checks remain pending.