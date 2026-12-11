# AdventureGame

COMP2400 semester project developed incrementally through Lessons 1–10.

## Current checkpoint

Lesson 01 — Dungeon and Player.

The game starts in Entrance. The player can move between Entrance,
Gallery, and Archive using GO commands, inspect the current room
using LOOK, and exit using QUIT.

Room.Connect creates reciprocal connections and rejects invalid links.
Player.TryMove changes the player's location only when movement succeeds.

## Requirements

- .NET 9 SDK
- Git

## Clone, build, test, and run

Open a terminal in the folder where you want to download the project.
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

- GO NORTH
- GO SOUTH
- GO EAST
- GO WEST
- LOOK
- QUIT

Commands are case-insensitive. Invalid commands and unavailable exits
produce feedback without changing the player's location.
End-of-input closes the game normally.

## Example route

Start a fresh game and enter:

```text
GO EAST
GO NORTH
LOOK
GO SOUTH
GO WEST
QUIT
```

This visits Gallery and Archive, returns to Entrance, and exits.

## Project structure

- AdventureGame.sln — solution
- src/AdventureGame/Room.cs — room information and validated connections
- src/AdventureGame/Player.cs — player location and movement
- src/AdventureGame/Program.cs — dungeon setup, commands, and display
- tests/AdventureGame.Tests — automated tests
- RTM.MD — requirement progress and verification evidence

## Lesson 1 verification

Completed locally:

- Build succeeded.
- All 21 automated tests passed.
- Valid movement and round trips worked.
- Missing exits and unsupported directions preserved location.
- Missing arguments, extra arguments, and unknown commands were rejected.
- Lowercase commands worked.
- LOOK displayed the current room without moving.
- QUIT and redirected end-of-input exited normally.
- Temporary Workshop movement exercise completed and removed.
- Mixed movement exercise finished back in Entrance.

The clone instructions above still need a separate clean-clone check
before final submission.

## Remaining development

Lessons 2–10 add inventory, darkness, command objects, a Lamp,
Doors and Keys, Levers, Goblins, Potions, Weapons, and Treasure.
The final demonstration and video deliverables remain pending.