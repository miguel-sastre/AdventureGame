# Requirement Traceability Matrix

## Lesson 01 checkpoint

Verification: the restored three-room version builds successfully,
and all five automated tests pass.

"Partial" means this lesson implements only part of the full game requirement.

| Requirement | Implementation | Verification evidence | Status |
|---|---|---|---|
| AGB-FR-001: Multiple interconnected rooms | Program.Main creates Entrance, Gallery, and Archive with four directional links. Room stores neighboring room references. | Automated tests confirm separate instances, both reciprocal connections, and missing Gallery exits. | Verified |
| AGB-FR-002: Display visible room descriptions and contents | ShowRoom and PreviewExit display room names and descriptions. | Manual NORTH and WEST previews show Archive and Entrance descriptions. Full contents and visibility rules come later. | Partial |
| AGB-RULE-003: World changes persist | Existing Room instances retain their descriptions and connections during the run. | Shared-reference experiment confirmed alias changes affect Gallery. Automated preview test confirms inspection does not change the connection. | Partial |
| AGB-NFR-001: Text interface | Program reads directions and prints room information. | Inspector ran successfully in the terminal. Full gameplay commands come later. | Partial |
| AGB-NFR-002: Clear feedback | Inspector explains connected rooms, missing connections, unsupported directions, and quitting. | Manual checks covered NORTH, WEST, EAST, SOUTH, UP, and QUIT. | Partial |
| AGB-NFR-003: Robust input handling | NormalizeInput handles capitalization, spaces, and end of input. PreviewExit checks missing neighbors. | Lowercase and whitespace checks worked. Piped NORTH input previewed Archive and closed cleanly. | Partial |

## Remaining requirements

Other Game Bible requirements are not implemented at this checkpoint.
This matrix will be expanded as Lessons 02–10 are completed.