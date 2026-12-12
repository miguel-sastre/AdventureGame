# Requirement Traceability Matrix

## Current checkpoint

Final integration — Lessons 1–10 and bonus Dungeon Map feature.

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
| AGB-FR-001 | Interconnected dungeon rooms | VERIFIED | Program creates seven Rooms. Archive connects EAST to Side Chamber; Lever activation connects Storage and Workshop. Connection tests and manual routes passed. |
| AGB-FR-002 | Describe visible rooms | VERIFIED | ShowRoom displays descriptions, exits, loose items, Door states, interactive mechanisms, Goblins, and Chest state after checking illumination. Automated display checks and the manual winning route passed. |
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
| AGB-FR-014 | Locked objects and initial door states | VERIFIED | Wooden Door starts unlocked and closed in the actual dungeon. Iron Door and Treasure Chest start locked and closed. Automated and manual checks confirm blocked movement, compatible-key requirements, and keyless opening of Wooden Door. |
| AGB-FR-015 | Compatible keys | VERIFIED | Door and TreasureChest require their exact compatible carried Key references. Same-name lookalikes are rejected, and successful opening retains the Keys. Automated checks and manual opening passed. |
| AGB-FR-016 | Openable objects | VERIFIED | Door and TreasureChest inherit OpenableObject and implement its abstract TryOpen operation. OpenCommand dispatches through IOpenable. Tests confirm distinct effects, shared opening state, and unchanged repeated opening. |
| AGB-FR-017 | Lever interaction | VERIFIED | Lever implements IInteractable. Room stores interactive objects through guarded placement and lookup. InteractCommand calls TryInteract; display reads Status. Migrated Lever tests and a second test mechanism verify interface dispatch. |
| AGB-FR-018 | Room creatures | VERIFIED | Room exposes a read-only Goblins collection with guarded placement and name/direction lookup. Tests cover empty rooms, multiple distinct guards, invalid placement, and concealed creatures in darkness. |
| AGB-FR-019 | Different creature behavior | VERIFIED | Goblin guards one registered exit while Grue interrupts unsafe commands in darkness. Weapon removal prevents the defeated Goblin from guarding or attacking again. Automated and manual checks passed. |
| AGB-FR-020 | Goblin consequences | VERIFIED | A Healthy player attempting the guarded exit becomes Wounded without moving. A Wounded player attempting it is Defeated. Tests and separate manual runs confirmed both outcomes and safe retreat. |
| AGB-FR-021 | Locked treasure chest | VERIFIED | TreasureChest starts locked and closed with the designated Treasure contained. Missing and lookalike Keys fail without releasing it. Placement, opening, and manual checks passed. |
| AGB-FR-022 | Treasure access | VERIFIED | Treasure cannot be taken while contained. Successful OPEN releases the original reference into Room.Items once. TAKE transfers it into inventory. Identity tests and the manual route passed. |
| AGB-FR-023 | Victory | VERIFIED | Program checks Player.Carries against the designated Treasure reference after the defeat check. Opening alone does not win; successful collection prints Victory and ends the loop. Automated and manual checks passed. |
| AGB-FR-024 | Defeat | VERIFIED | Grue calls Player.Defeat; repeated Goblin attacks reach PlayerHealth.Defeated. Program ends the loop through IsDefeated. Tests verify terminal health, suppressed normal movement feedback after fatal attacks, and no processing of later input. |
| AGB-FR-025 | Quit | VERIFIED | QUIT exits normally in lit rooms and unlit Archive. Manual checks passed. |

## Game rules

| ID | Requirement | Status | Implementation and evidence |
|---|---|---|---|
| AGB-RULE-001 | Unique object location | VERIFIED | Final setup inspection places each loose Item in one Room, Treasure only in its Chest, Lever in Storage, and Goblin in Workshop. Each Door is one shared object associated with both sides of its passage. Transfer, consumption, and Chest-release tests preserve original references. |
| AGB-RULE-002 | Inventory transfers | VERIFIED | TAKE and DROP transfer original references. Successful Potion recovery removes only the exact consumed Potion without placing it in a room; healthy use retains it. Transfer and consumption tests passed. |
| AGB-RULE-003 | Persistent world state | VERIFIED | Item locations, Lamp state, Door state, Lever passages, health, Potion consumption, Goblin removal, and Chest opening persist during a session. Repeated opening cannot release extra Treasure. Automated checks and the winning route passed. |
| AGB-RULE-004 | Capability differences | VERIFIED | TAKE selects Items, USE delegates Item-specific effects, OPEN selects IOpenable objects, and INTERACT selects IInteractable objects. Unsupported requests receive feedback when normal execution is reached. Tests passed. |
| AGB-RULE-005 | Distinct object behavior | VERIFIED | Item overrides supply different USE effects. Door and TreasureChest share IOpenable but perform different opening effects. IInteractable supports Lever and another test mechanism. Dispatch tests passed. |

## Non-functional requirements

| ID | Requirement | Status | Implementation and evidence |
|---|---|---|---|
| AGB-NFR-001 | Text interface | VERIFIED | Current game runs through terminal commands. Manual play passed. |
| AGB-NFR-002 | Clear feedback | VERIFIED | Feedback covers malformed requests, missing objects, blocked actions, item effects, repeated operations, Chest release, defeat, and victory. Automated checks and the manual winning route passed. |
| AGB-NFR-003 | Robust input handling | VERIFIED | Normalization, syntax validation, multiword names, USE targeting, MAP argument validation, EOF handling, and hazard precedence are covered by the complete 110-test suite and manual rejection checks. |
| AGB-NFR-004 | Repeatable demonstration paths | VERIFIED | Manual checks covered all six GDD baseline sections: successful adventure, darkness and Grue defeat, Goblin defeat, command/object interaction, persistent state, and voluntary termination. Side Chamber and Spare Lamp make the additional darkness scenarios reachable. Video recording remains pending. |
| AGB-NFR-005 | Buildability | VERIFIED | Fresh clone of commit 0e5bc91 restored and built successfully, passed all 106 tests, and ran successfully. Wooden Door opening, movement, LOOK, and QUIT worked; the cloned working tree remained clean. |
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

## Lesson 10 evidence

- Local build succeeded.
- All 101 automated tests passed, including the 90 earlier cases.
- The 10 selected Chest, victory, and OPEN-darkness tests passed again.
- Door and TreasureChest implement IOpenable.
- Room.FindOpenable selects a local Door or Chest without replacing
  the existing passage-door associations.
- OpenCommand calls TryOpen through IOpenable.
- Lever implements IInteractable and delegates TryInteract to TryActivate.
- Room.Interactables replaces the former Lever-only collection.
- InteractCommand and mechanism display use the interface.
- Earlier Lever tests were migrated to the new collection API.
- InteractableTests verifies a Lever and a second test mechanism.
- Program places Chest Key and locked Treasure Chest in Inner Hall.
- Treasure begins inside the Chest, outside Room.Items.
- Opening validates compatible-key possession and releases the original
  Treasure reference once while retaining the Key.
- TAKE transfers that reference into inventory through existing code.
- Program checks defeat first, then exact Treasure possession for victory.
- TreasureChestTests covers initial state, lookalike-key rejection,
  one-time release, retained Key, original-reference transfers,
  remote-command rejection, placement, Door/Chest lookup,
  same-name victory substitutes, and hidden-room display.
- Console tests verify ordered failure, opening, taking, and victory.
- Opening without taking does not win, and victory prevents later input.
- OPEN syntax errors remain safe in darkness; well-formed unsafe
  attempts encounter the Grue before lookup.
- The manual winning route matched all expected results and ended
  with "You recovered the Treasure. Victory!"
- Lesson10-Exercises.md records the three Treasure locations,
  corrected Chest opening, and comparison of victory designs.

  ## Final integration evidence

- All 106 automated tests passed locally.
- Wooden Door was added between Entrance and Gallery, initially
  unlocked and closed.
- Existing full-game test routes open Wooden Door before continuing.
  A dedicated test starts with it closed and checks its complete behavior.
- OpenableObject provides shared protected opening behavior and an
  abstract TryOpen contract.
- Door and TreasureChest inherit the base class and override TryOpen.
- Abstract-base dispatch tests verify distinct effects and original
  Treasure identity without repeated release.
- Side Chamber was added EAST of Archive.
- Tests verify that this available exit is unsafe in darkness when it
  is not the actual entry route, and safe when it is the actual retreat.
- Spare Lamp was added to Gallery.
- Manual and automated checks verify that TAKE and USE on a dropped,
  switched-off Lamp in darkness encounter the Grue before normal effects.
- Manual routes covered all six GDD baseline demonstration sections.
- The winning route ended in Victory; separate runs checked terminal
  defeat and voluntary quitting.
- Final setup inspection found unique initial placement of physical
  objects, with shared Door references representing one passage object.
- DESIGN-RECONCILIATION.MD records architecture differences, newer GDD
  behavior, and examples of all five required OOP concepts.

## Final verification still pending

## Final verification still pending

- Commit and push the final integration.
- Verify fresh clone, restore, build, test, and run.
- Record and upload the demo and code-walkthrough videos.
- Review and correct captions on both videos.
- Verify all submission links in a signed-out browser.

## Bonus Feature — Dungeon Map

The following feature extends the baseline GDD requirements.

| ID | Requirement | Status | Implementation and evidence |
|---|---|---|---|
| BONUS-MAP-001 | Dungeon Map command | VERIFIED | MapCommand implements ICommand and displays connected Rooms, directional exits, current location, Door states, and guarded exits. Four automated tests and manual checks passed. |

### Implementation

- MapCommand.cs implements the MAP command.
- Program.cs registers MapCommand through ICommand.
- Queue<Room> supports breadth-first traversal.
- HashSet<Room> prevents repeated processing of connected Rooms.
- Room.GetNeighbor retrieves directional connections.
- Room.GetDoor retrieves current Door states.
- Room.FindGuard identifies guarded exits.
- ReferenceEquals identifies the player's current Room.
- The existing darkness hazard prevents unsafe MAP execution.

### Automated verification

- Map_DisplaysCurrentLocationAndInitialDoorStates
- Map_UpdatesAfterMovementAndDoorOpening
- Map_ReflectsLeverActivationAndGuardedExit
- Map_ValidatesArgumentsAndRespectsDarkness

### Manual verification

- MAP displayed the starting location correctly.
- Movement updated the current-location marker.
- Wooden Door and Iron Door displayed their changing states.
- Activating the Lever revealed Workshop and Inner Hall.
- The guarded exit displayed its guard indicator.
- MAP EXTRA was rejected.
- MAP in unlit darkness triggered Grue defeat before displaying the map.

### Test results

- Build succeeded.
- Total automated tests: 110.
- Passed: 110.
- Failed: 0.