# AdventureGame

COMP2400 semester project developed incrementally through Lessons 1–10.

## Current checkpoint

Lesson 02 — Items, Take, Drop, and Inventory.

The player starts in Entrance and can explore Gallery and Archive,
collect items, carry multiple items, and drop them in another room.

Taking and dropping transfer the same item object between the room
and inventory. Dropped items remain in their room after the player leaves.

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
Item names may contain multiple words, such as Old Coin.
Invalid requests produce feedback without changing gameplay state.
End-of-input closes the game normally.

## Starting items

| Room | Items |
|---|---|
| Entrance | None |
| Gallery | Old Coin, Copper Ring |
| Archive | Brass Token |

## Example route

Start a fresh game and enter:

```text
INVENTORY
GO EAST
TAKE OLD COIN
LOOK
GO NORTH
TAKE BRASS TOKEN
INVENTORY
DROP OLD COIN
LOOK
GO SOUTH
GO NORTH
TAKE OLD COIN
INVENTORY
QUIT
```

The final inventory contains Brass Token followed by Old Coin.
Copper Ring remains in Gallery.

## Project structure

- AdventureGame.sln — solution
- src/AdventureGame/Room.cs — rooms, connections, and room items
- src/AdventureGame/Player.cs — location, movement, and inventory transfers
- src/AdventureGame/Item.cs — collectible item names and descriptions
- src/AdventureGame/Program.cs — dungeon setup, commands, and display
- tests/AdventureGame.Tests — automated tests
- RTM.MD — requirement progress and verification evidence

## Verification

Lesson 1:
- Movement, room connections, LOOK, invalid input, and quitting checked.
- Temporary Workshop and mixed movement exercises completed.

Lesson 2:
- Build succeeded.
- All 32 automated tests passed, including the Lesson 1 tests.
- Multiple items could be taken and displayed in inventory.
- Dropped items persisted after leaving and returning.
- Invalid requests preserved the current location and item collections.
- Mixed-case commands and multiword item names worked.
- Item-transfer exercise completed.
- Both deliberately broken transfer versions were removed.
- Correct transfer code was restored and all 32 tests passed again.

The setup instructions still need a separate clean-clone check before
final submission.

## Lesson history

Each completed lesson is committed and preserved on a lesson branch.
The main branch is updated with completed checkpoints.

## Remaining development

Lessons 3–10 add darkness, command objects, a Lamp, Doors and Keys,
Levers, Goblins, Potions, Weapons, and Treasure.

Final GDD demonstration checks, clean-clone verification, and video
deliverables remain pending.