# AdventureGame

COMP2400 semester project developed incrementally through Lessons 1–10.

## Current checkpoint

Lesson 03 — Darkness and Grue.

The player explores interconnected rooms and transfers collectible items
between rooms and inventory. Archive is now dark.

Entering Archive displays a darkness warning instead of its description
and contents. Once there, a correctly structured gameplay command causes
Grue defeat unless it returns through the actual entry route.
QUIT is also safe.

Unknown commands and malformed input are rejected without triggering
the Grue. The Lamp will be introduced in a later lesson.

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

## Safe demonstration

Start a fresh game and enter:

```text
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

This demonstrates item transfers, concealed room contents, safe rejection
of malformed and unknown commands, and retreat through the entry route.

## Grue demonstration

Start another fresh game:

```text
GO EAST
GO NORTH
GO UP
```

GO UP has valid command structure, even though UP is unsupported.
The Grue defeats the player before normal direction validation runs.

LOOK, INVENTORY, and item attempts are also unsafe in unlit Archive.
QUIT and GO SOUTH are safe after entering Archive from Gallery.

## Project structure

- AdventureGame.sln — solution
- src/AdventureGame/Room.cs — connections, room items, and lighting
- src/AdventureGame/Player.cs — movement, return direction, and inventory
- src/AdventureGame/Item.cs — collectible names and descriptions
- src/AdventureGame/Program.cs — commands, visibility, and Grue checks
- tests/AdventureGame.Tests — automated tests
- Lesson03-Exercises.md — command classification and state explanations
- RTM.MD — requirement progress and evidence

## Verification

- Lesson 1: movement, connections, input handling, and exercises completed.
- Lesson 2: inventory transfers, persistence, and transfer exercise completed.
- Lesson 3 build succeeded and all 35 automated tests passed.
- Entering Archive concealed its normal description and contents.
- Safe retreat and quitting in darkness worked.
- Unknown commands and malformed input were rejected safely.
- Unsafe movement, DROP, and INVENTORY attempts caused Grue defeat.
- Debugger inspection before the Grue branch's break confirmed:
  - Archive contained one item.
  - That item was Brass Token.
  - Player inventory contained zero items.
- The interrupted TAKE therefore did not transfer the token.

The setup instructions still need a clean-clone check before final submission.

## Lesson history

Completed lessons are committed and preserved on lesson branches.
The main branch is updated with completed checkpoints.

## Remaining development

Lessons 4–10 add command objects, Lamp behavior, Doors and Keys,
Levers, Goblins, Potions, Weapons, and Treasure.

Final GDD demonstrations, clean-clone verification, and videos remain pending.