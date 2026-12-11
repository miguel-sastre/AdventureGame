# AdventureGame

COMP2400 semester project developed incrementally through Lessons 1–10.

## Current checkpoint

Lesson 07 — Levers and World-State.

The game supports movement, inventory, darkness, the Lamp, the Grue,
doors, keys, and Lever interaction.

The Iron Door controls the passage between Gallery and Storage.
Its compatible Iron Key is in Archive. Both sides reference the same
Door object, and opening it does not consume the key.

A Lever in Storage opens a passage to Workshop. Workshop exists from
the start but is disconnected until activation. Repeated interaction
leaves the passage unchanged.

## Requirements

- .NET 9 SDK
- Git

## Clone, build, test, and run

Run these commands one at a time:

```shell
git clone https://github.com/miguel-sastre/AdventureGame.git
cd AdventureGame
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

The game runs locally in the terminal. No server deployment is required.

## Commands

- GO NORTH, GO SOUTH, GO EAST, GO WEST
- LOOK
- TAKE <item name>
- DROP <item name>
- USE <item name>
- OPEN <object name>
- INTERACT <object name>
- INVENTORY
- QUIT

Commands and name matching are case-insensitive.
Names may contain multiple words.
End-of-input closes the game normally.

## Starting world

| Room | Normal lighting | Items |
|---|---|---|
| Entrance | Lit | None |
| Gallery | Lit | Old Coin, Copper Ring, Lamp |
| Archive | Dark | Brass Token, Iron Key |
| Storage | Lit | None |
| Workshop | Lit | None |

Initial connections:

- Entrance EAST connects to Gallery WEST.
- Gallery NORTH connects to Archive SOUTH.
- Gallery EAST connects to Storage WEST through the Iron Door.
- Workshop starts disconnected.

The Lamp starts off. The Iron Door starts locked and closed.

Storage contains a noncollectible Lever in its separate Levers collection.
Activating it connects Storage NORTH to Workshop SOUTH.

## Lamp and darkness

An active Lamp illuminates its own room whether carried or dropped.
Using it requires possession. TAKE and DROP preserve its switch state.

In darkness, safe actions are returning through the actual entry route,
switching on a carried Lamp, and QUIT.

Other well-formed gameplay attempts cause Grue defeat before their normal
effects. Unknown commands and malformed input are rejected safely.
This also applies to INTERACT: a missing target is rejected safely,
but a well-formed unsafe attempt is interrupted before target lookup.

## Door and Lever demonstration

Start a fresh game and enter:

```text
GO EAST
GO EAST
OPEN IRON DOOR
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
OPEN IRON DOOR
INVENTORY
GO EAST
GO NORTH
TAKE LEVER
INTERACT LEVER
LOOK
GO NORTH
GO SOUTH
INTERACT LEVER
GO WEST
OPEN IRON DOOR
QUIT
```

The closed door initially blocks movement, and opening without its key
fails. After collecting Iron Key, opening succeeds and the key remains
carried.

Storage initially has no northern exit. TAKE LEVER fails because the
Lever is not an Item. INTERACT LEVER connects the existing Storage and
Workshop objects in both directions.

LOOK shows the new exit and activated mechanism. The player can travel
to Workshop and return. Repeated interaction changes nothing.
The Iron Door remains open.

## Project structure

Game source files are in src/AdventureGame:

- Room.cs — connections, items, lighting, doors, and Lever collections
- Player.cs — movement, return direction, and inventory operations
- Item.cs — collectible names and descriptions
- Lamp.cs — specialized Item with switch state
- Door.cs — locked/open state and compatible-key checks
- Lever.cs — guarded passage activation using existing Room references
- ICommand.cs — shared gameplay-command contract
- Command classes — GO, LOOK, TAKE, DROP, INVENTORY, USE, OPEN, and INTERACT
- Program.cs — setup, input, dispatch, visibility, and hazard checks

Other files:

- AdventureGame.sln — solution
- tests/AdventureGame.Tests — automated tests
- Lesson03-Exercises.md — Lesson 3 notes
- Lesson05-Exercises.md — Lesson 5 notes
- Lesson06-Exercises.md — Lesson 6 notes
- Lesson07-Exercises.md — Lesson 7 diagrams, explanations, and checks
- RTM.MD — requirement progress and evidence

## Verification

- Local build succeeded.
- All 67 automated tests passed.
- Lever tests checked original Room identities, reciprocal connections,
  repeated activation, remote placement, multiple mechanisms,
  guarded placement, command grammar, and display.
- An occupied-exit test confirmed rejected activation preserves the
  existing connection and does not falsely report activation.
- Console tests checked the complete Lever route and Grue precedence.
- The manual Lever route and all six exercise cases matched expectations.
- Earlier movement, inventory, Lamp, darkness, and Door tests still pass.
- Lesson 7 exercises are recorded in Lesson07-Exercises.md.

The unlocked Wooden Door exists in tests only. An initially unlocked,
closed door still needs to be placed in the actual dungeon to complete
that final GDD requirement.

A clean-clone check remains pending before final submission.

## Lesson history

Completed lessons are committed and preserved on lesson branches.
The main branch is updated with completed checkpoints.

## Remaining development

Lessons 8–10 add Goblins, Potions, Weapons, and Treasure.

Final GDD demonstrations, an initially unlocked dungeon door,
clean-clone verification, and videos remain pending.