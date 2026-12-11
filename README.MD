# AdventureGame

COMP2400 semester project developed incrementally through Lessons 1–10.

## Current checkpoint

Lesson 05 — Lamp.

The game supports movement, inventory transfers, darkness, and the Grue.
A collectible Lamp now provides light while switched on, whether carried
or dropped in the player's current room.

Lamp inherits Item. UseCommand implements ICommand and toggles a Lamp
only after selecting it from the player's inventory.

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
- INVENTORY
- QUIT

Commands and item matching are case-insensitive.
Item names may contain multiple words.
End-of-input closes the game normally.

## Starting world

| Room | Normal lighting | Items |
|---|---|---|
| Entrance | Lit | None |
| Gallery | Lit | Old Coin, Copper Ring, Lamp |
| Archive | Dark | Brass Token |

The Lamp starts switched off.

## Lamp and darkness rules

- USE LAMP requires the Lamp to be carried.
- USE LAMP switches it on or off.
- An active Lamp illuminates its own room, including when dropped.
- A Lamp in another room does not provide light.
- TAKE and DROP preserve the Lamp's switch state.
- Turning on the Lamp does not automatically display the room; use LOOK.
- Turning off the only light source completes normally.
- The next command is evaluated using the resulting darkness.

In unlit darkness, safe actions are returning through the actual entry
route, switching on a carried Lamp, and QUIT.

Other well-formed gameplay attempts cause Grue defeat before their normal
effects. Unknown commands and malformed input are rejected safely.

## Lamp demonstration

Start a fresh game and enter:

```text
GO EAST
USE LAMP
TAKE LAMP
USE LAMP
GO NORTH
USE LAMP
USE LAMP
LOOK
DROP LAMP
LOOK
USE LAMP
TAKE LAMP
GO SOUTH
QUIT
```

The initial USE fails because the Lamp is not carried.
The active Lamp reveals Archive. Switching it off and back on is safe.
Dropping it while active preserves illumination.
Using the dropped Lamp fails normally; taking it succeeds.

## Grue demonstration

Start a fresh game:

```text
GO EAST
GO NORTH
USE LAMP
```

The Lamp remains in Gallery, so the attempted USE does not qualify
for safe reactivation. The Grue defeats the player before normal lookup.

## Project structure

Game source files are in src/AdventureGame:

- Room.cs — connections, room items, and normal lighting
- Player.cs — movement, return direction, and inventory operations
- Item.cs — collectible names and descriptions
- Lamp.cs — specialized Item with switch state
- ICommand.cs — shared gameplay-command contract
- GoCommand.cs, LookCommand.cs, TakeCommand.cs, DropCommand.cs,
  InventoryCommand.cs, UseCommand.cs — command implementations
- Program.cs — setup, input, dispatch, illumination, and hazard checks

Other project files:

- AdventureGame.sln — solution
- tests/AdventureGame.Tests — automated tests
- Lesson03-Exercises.md — Lesson 3 notes
- Lesson05-Exercises.md — Lesson 5 notes
- RTM.MD — requirement progress and evidence

## Verification

- Build succeeded.
- All 48 automated tests passed, including earlier lesson tests.
- Lamp tests checked inheritance, identity, switch state, possession,
  room illumination, multiple lights, and interface-based USE.
- Command tests checked safe reactivation, explicit LOOK, active DROP,
  recovery, uncarried USE, malformed USE, and safe retreat.
- Manual checks confirmed the Lamp demonstration above.
- An active Lamp left in Gallery did not illuminate Archive.
- Turning off the Lamp completed safely; a subsequent LOOK caused defeat.
- USE OLD COIN and USE LAMP without carrying them caused Grue defeat
  in unlit Archive.
- Lesson 5 exercise notes cover transfers, unsafe USE ordering,
  and light-loss timing.

A separate clean-clone check remains pending before final submission.

## Lesson history

Completed lessons are committed and preserved on lesson branches.
The main branch is updated with completed checkpoints.

## Remaining development

Lessons 6–10 add Doors and Keys, Levers, Goblins, Potions, Weapons,
and Treasure.

Final GDD demonstrations, clean-clone verification, and videos remain pending.