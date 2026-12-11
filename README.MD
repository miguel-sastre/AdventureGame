# AdventureGame

COMP2400 semester project developed incrementally through Lessons 1–10.

## Current checkpoint

Lesson 06 — Doors, Keys, and Locks.

The game supports movement, inventory, darkness, the Lamp, and the Grue.
A locked Iron Door now controls the passage between Gallery and Storage.
Its compatible Iron Key is in Archive.

Both sides of the passage reference the same Door object.
Opening the door requires its exact key, which remains in inventory.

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

Connections:

- Entrance EAST connects to Gallery WEST.
- Gallery NORTH connects to Archive SOUTH.
- Gallery EAST connects to Storage WEST through the Iron Door.

The Lamp starts off. The Iron Door starts locked and closed.

## Lamp and darkness

An active Lamp illuminates its own room whether carried or dropped.
Using it requires possession. TAKE and DROP preserve its switch state.

In darkness, safe actions are returning through the actual entry route,
switching on a carried Lamp, and QUIT.

Other well-formed gameplay attempts cause Grue defeat before their normal
effects. Unknown commands and malformed input are rejected safely.

## Door demonstration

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
GO WEST
OPEN IRON DOOR
QUIT
```

The closed door initially blocks movement.
Opening without its key fails.
After collecting Iron Key, opening succeeds and the key remains carried.
The open passage works in both directions and stays open.

## Project structure

Game source files are in src/AdventureGame:

- Room.cs — connections, items, lighting, and door associations
- Player.cs — movement, return direction, and inventory operations
- Item.cs — collectible names and descriptions
- Lamp.cs — specialized Item with switch state
- Door.cs — locked/open state and compatible-key checks
- ICommand.cs — shared gameplay-command contract
- Command classes — GO, LOOK, TAKE, DROP, INVENTORY, USE, and OPEN
- Program.cs — setup, input, dispatch, visibility, and hazard checks

Other files:

- AdventureGame.sln — solution
- tests/AdventureGame.Tests — automated tests
- Lesson03-Exercises.md — Lesson 3 notes
- Lesson05-Exercises.md — Lesson 5 notes
- Lesson06-Exercises.md — Lesson 6 notes
- RTM.MD — requirement progress and evidence

## Verification

- Build succeeded.
- All 58 automated tests passed.
- Door tests checked exact-key identity, key retention, unlocked doors,
  repeated opening, shared references, attachment rejection, blocked
  movement, command grammar, and visibility.
- Console tests checked the complete Iron Door route and Grue precedence.
- The manual Iron Door route passed.
- Lesson 6 exercises are documented with supporting automated tests.
- Earlier movement, inventory, Lamp, and darkness tests still pass.

The unlocked Wooden Door exists in tests only. An initially unlocked,
closed door still needs to be placed in the actual dungeon to complete
that final GDD requirement.

A clean-clone check remains pending before final submission.

## Lesson history

Completed lessons are committed and preserved on lesson branches.
The main branch is updated with completed checkpoints.

## Remaining development

Lessons 7–10 add Levers, Goblins, Potions, Weapons, and Treasure.

Final GDD demonstrations, an initially unlocked dungeon door,
clean-clone verification, and videos remain pending.