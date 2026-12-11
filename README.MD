# AdventureGame

COMP2400 semester project developed incrementally through Lessons 1–10.

## Current checkpoint

Lesson 04 — Command Refactoring.

The game supports movement, inventory transfers, darkness, and the Grue.
Gameplay commands now use separate classes implementing ICommand.

Program selects a command, validates its arguments, checks the Grue
hazard, and then calls the command's Execute method.

QUIT remains in Program because it ends the game session.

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
- INVENTORY
- QUIT

Commands and item matching are case-insensitive.
Item names may contain multiple words.
End-of-input closes the game normally.

## Starting world

| Room | Lighting | Items |
|---|---|---|
| Entrance | Lit | None |
| Gallery | Lit | Old Coin, Copper Ring |
| Archive | Dark | Brass Token, concealed by darkness |

## Darkness rules

Entering Archive displays a darkness warning without revealing its
normal description or contents.

A well-formed gameplay command begun in darkness causes Grue defeat
unless it follows the actual entry route back. QUIT is also safe.

Unknown commands and malformed input are rejected safely.
The Lamp has not been implemented yet.

## Safe demonstration

Start a fresh game and enter:

```text
INVENTORY
GO EAST
TAKE OLD COIN
INVENTORY
DROP OLD COIN
LOOK
GO NORTH
LOOK EXTRA
FLY NORTH
GO SOUTH
QUIT
```

This demonstrates inventory transfers, dark-room visibility,
safe rejection of invalid input, and safe retreat.

## Grue demonstration

Start another fresh game:

```text
GO EAST
GO NORTH
TAKE BRASS TOKEN
```

The Grue interrupts the TAKE command before the token is transferred.

## Project structure

- AdventureGame.sln — solution
- Room.cs — connections, room items, and lighting
- Player.cs — movement, return direction, and inventory transfers
- Item.cs — collectible names and descriptions
- ICommand.cs — shared gameplay-command contract
- GoCommand.cs — movement command
- LookCommand.cs — room inspection command
- TakeCommand.cs — item collection command
- DropCommand.cs — item dropping command
- InventoryCommand.cs — inventory display command
- Program.cs — setup, input, command selection, hazard checks, and quitting
- tests/AdventureGame.Tests — automated tests
- Lesson03-Exercises.md — Lesson 3 exercise notes
- RTM.MD — requirement progress and verification evidence

Game source files are in src/AdventureGame.

## OOP demonstrated in Lesson 4

Each command class implements ICommand.

Program stores the commands as ICommand references. Calling
selected.Execute(player, target) runs the selected object's implementation.
This demonstrates interface-based polymorphism.

Player and Room continue to control their own state changes.

## Verification

- Build succeeded.
- All 39 automated tests passed.
- Earlier movement, inventory, darkness, and Grue tests still passed.
- Manual checks confirmed all five gameplay commands work.
- Malformed and unknown commands remained safe in darkness.
- Safe retreat and QUIT worked.
- Interrupted TAKE produced Grue narration without a successful transfer.
- Lesson 4 exercises completed: DROP validation repair, interface
  execution and narration traces, and hazard-ordering debugger checks.
- Correct DROP validation was restored before the final passing test run.

A separate clean-clone check remains pending before final submission.

## Lesson history

Completed lessons are committed and preserved on lesson branches.
The main branch is updated with completed checkpoints.

## Remaining development

Lessons 5–10 add Lamp behavior, Doors and Keys, Levers, Goblins,
Potions, Weapons, and Treasure.

Final GDD demonstrations, clean-clone verification, and videos remain pending.