# Requirement Traceability Matrix

## Current checkpoint

Lesson 01 — Dungeon and Player.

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
| AGB-FR-002 | Describe visible rooms | PARTIAL | ShowRoom displays descriptions and exits after movement and LOOK. Manual checks passed. Items and darkness come later. |
| AGB-FR-003 | Movement through available exits | PARTIAL | Player.TryMove follows existing room references. Movement tests and manual round trips passed. Door blocking comes later. |
| AGB-FR-004 | Reject invalid movement | PARTIAL | Missing exits and unsupported directions preserve location. Automated and manual checks passed. Later blockers and darkness remain. |
| AGB-FR-005 | Dark-room visibility | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-006 | Grue hazard | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-007 | Lamp behavior | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-008 | Room items | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-009 | Take items | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-010 | Inventory | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-011 | Drop items | NOT IMPLEMENTED | Later lesson. |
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
| AGB-FR-024 | Defeat | NOT IMPLEMENTED | Later lesson. |
| AGB-FR-025 | Quit | PARTIAL | QUIT ends the current game normally. Manual check passed. Safe quitting in darkness remains to be checked later. |

## Game rules

| ID | Requirement | Status | Implementation and evidence |
|---|---|---|---|
| AGB-RULE-001 | Unique object location | NOT IMPLEMENTED | Item and object placement comes later. |
| AGB-RULE-002 | Inventory transfers | NOT IMPLEMENTED | Later lesson. |
| AGB-RULE-003 | Persistent world state | PARTIAL | Player location and room connections persist across commands. Identity tests and manual movement checks passed. Other world state comes later. |
| AGB-RULE-004 | Capability differences | NOT IMPLEMENTED | Object actions come later. |
| AGB-RULE-005 | Distinct object behavior | NOT IMPLEMENTED | Later lesson. |

## Non-functional requirements

| ID | Requirement | Status | Implementation and evidence |
|---|---|---|---|
| AGB-NFR-001 | Text interface | VERIFIED | Current game runs through terminal commands. Manual play passed. |
| AGB-NFR-002 | Clear feedback | PARTIAL | Movement, LOOK, QUIT, and rejected input provide feedback. Later commands remain. |
| AGB-NFR-003 | Robust input handling | PARTIAL | Input tests passed. Manual checks covered unknown commands, missing and extra arguments, unsupported directions, lowercase input, and end-of-input. Later command grammar remains. |
| AGB-NFR-004 | Repeatable demonstration paths | PARTIAL | Lesson 1 movement routes were reproduced. Full GDD demonstration scenarios remain. |
| AGB-NFR-005 | Buildability | PARTIAL | Local build and 21 tests passed. README contains setup commands. Clean-clone verification and final delivery remain pending. |
| AGB-NFR-006 | Context-sensitive Grue narration | NOT IMPLEMENTED | Later lesson. |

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