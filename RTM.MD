# Requirement Traceability Matrix

## Current checkpoint

Lesson 03 — Darkness and Grue.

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
| AGB-FR-001 | Interconnected dungeon rooms | VERIFIED | Program creates Entrance, Gallery, and Archive. Room.Connect creates reciprocal links. Room and connection tests passed. |
| AGB-FR-002 | Describe visible rooms | PARTIAL | ShowRoom displays lit-room descriptions, exits, and items while concealing dark-room details. Manual checks passed. Later visible objects remain. |
| AGB-FR-003 | Movement through available exits | PARTIAL | Player.TryMove follows existing room references. Movement tests and manual round trips passed. Door blocking comes later. |
| AGB-FR-004 | Reject invalid movement | PARTIAL | Invalid movement in lit rooms preserves location. In darkness, the Grue interrupts unsafe well-formed movement attempts before normal failure feedback. Automated and manual checks passed. Later blockers remain. |
| AGB-FR-005 | Dark-room visibility | PARTIAL | Room.IsLit identifies ordinary lighting. Archive conceals its normal description and contents. Tests and manual checks passed. Lamp illumination comes later. |
| AGB-FR-006 | Grue hazard | PARTIAL | Program validates syntax, then checks the hazard before normal execution. Actual entry-route retreat and QUIT are safe. Automated, manual, and debugger checks passed. Lamp exceptions and later commands remain. |
| AGB-FR-007 | Lamp behavior | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-008 | Room items | VERIFIED | Room.Items stores multiple items. ItemTests passed; manual LOOK displayed the starting items. |
| AGB-FR-009 | Take items | VERIFIED | Player.TryTake transfers the original item from the current room into inventory. Automated and manual checks passed. |
| AGB-FR-010 | Inventory | VERIFIED | Player.Inventory holds multiple items; ShowInventory displays empty and populated inventories. Automated and manual checks passed. |
| AGB-FR-011 | Drop items | VERIFIED | Player.TryDrop transfers a carried item into the current room. Drop, travel, and retake checks passed. |
| AGB-FR-012 | Use items | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-013 | Different item effects | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-014 | Locked objects and initial door states | NOT IMPLEMENTED | Final dungeon needs a locked chest, a locked door, and an unlocked closed door. |
| AGB-FR-015 | Compatible keys | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-016 | Openable objects | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-017 | Lever interaction | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-018 | Room creatures | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-019 | Different creature behavior | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-020 | Goblin consequences | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-021 | Locked treasure chest | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-022 | Treasure access | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-023 | Victory | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-024 | Defeat | PARTIAL | Grue defeat ends the command loop before the attempted action executes. Automated and manual checks passed. Shared health states and Goblin defeat come later. |
| AGB-FR-025 | Quit | VERIFIED | QUIT exits normally in lit rooms and unlit Archive. Manual checks passed. |

## Game rules

| ID | Requirement | Status | Implementation and evidence |
|---|---|---|---|
| AGB-RULE-001 | Unique object location | PARTIAL | Starting collectibles are placed once. Tests verify transfers preserve one location per item. Unique initial placement is the dungeon designer's responsibility; later objects remain. |
| AGB-RULE-002 | Inventory transfers | VERIFIED | TAKE and DROP move the original reference between room and inventory. Tests inspect both collections and verify rejected transfers preserve state. |
| AGB-RULE-003 | Persistent world state | PARTIAL | Location, connections, and item placement persist across commands. Travel and retake checks passed. Doors, creatures, and other later state remain. |
| AGB-RULE-004 | Capability differences | NOT IMPLEMENTED | Object actions come later. |
| AGB-RULE-005 | Distinct object behavior | NOT IMPLEMENTED | Later lesson. |

## Non-functional requirements

| ID | Requirement | Status | Implementation and evidence |
|---|---|---|---|
| AGB-NFR-001 | Text interface | VERIFIED | Current game runs through terminal commands. Manual play passed. |
| AGB-NFR-002 | Clear feedback | PARTIAL | Current commands report results, malformed input receives feedback, and darkness and Grue defeat are clearly reported. Manual checks passed. Later commands remain. |
| AGB-NFR-003 | Robust input handling | PARTIAL | Unknown and malformed commands are rejected safely, including in darkness. Well-formed unsafe attempts cause intentional Grue defeat before target validation. Automated and manual checks passed. Later grammar remains. |
| AGB-NFR-004 | Repeatable demonstration paths | PARTIAL | Movement, inventory, safe retreat, and Grue routes were reproduced. Full-game demonstration scenarios remain. |
| AGB-NFR-005 | Buildability | PARTIAL | Local build and all 35 tests passed. README contains setup commands. Clean-clone verification and final delivery remain pending. |
| AGB-NFR-006 | Context-sensitive Grue narration | VERIFIED | DescribeGrueEncounter provides different messages for movement, inventory, taking, dropping, and looking. Narration does not reveal hidden contents or claim a prevented item transfer succeeded. |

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