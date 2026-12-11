# AdventureGame

COMP2400 semester project developed incrementally through Lessons 1–10.

## Current checkpoint

Lesson 08 — Goblins.

The game supports movement, inventory, darkness, the Lamp, the Grue,
doors, keys, Lever interaction, and Goblin encounters.

The Iron Door controls the passage between Gallery and Storage.
Its compatible Iron Key is in Archive. Opening retains the key.

The Lever in Storage connects Storage NORTH to Workshop SOUTH.
Repeated interaction leaves the passage unchanged.

Workshop contains a Goblin guarding EAST toward Inner Hall.
The first guarded attempt wounds the player without moving them.
Another guarded attempt while wounded causes defeat.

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

| Room | Normal lighting | Items | Mechanisms or creatures |
|---|---|---|---|
| Entrance | Lit | None | None |
| Gallery | Lit | Old Coin, Copper Ring, Lamp | Iron Door on EAST passage |
| Archive | Dark | Brass Token, Iron Key | None |
| Storage | Lit | None | Shared Iron Door on WEST passage; Lever |
| Workshop | Lit | None | Goblin guarding EAST |
| Inner Hall | Lit | None | None |

Initial connections:

- Entrance EAST connects to Gallery WEST.
- Gallery NORTH connects to Archive SOUTH.
- Gallery EAST connects to Storage WEST through the Iron Door.
- Workshop EAST connects to Inner Hall WEST.
- Storage and Workshop are initially disconnected.

Activating the Lever connects Storage NORTH to Workshop SOUTH.

The Lamp starts off. The Iron Door starts locked and closed.
The player starts Healthy.

## Lamp and darkness

An active Lamp illuminates its own room whether carried or dropped.
Using it requires possession. TAKE and DROP preserve its switch state.

In darkness, safe actions are returning through the actual entry route,
switching on a carried Lamp, and QUIT.

Other well-formed gameplay attempts cause Grue defeat before their normal
effects. Unknown commands and malformed input are rejected safely.

## Goblin behavior

The Goblin attacks only when the player attempts Workshop EAST.
Entering Workshop, LOOK, INVENTORY, and leaving SOUTH do not trigger it.

Player health has three states: Healthy, Wounded, and Defeated.
A guarded attempt changes Healthy to Wounded or Wounded to Defeated.
Blocked attempts preserve CurrentRoom and ReturnDirection.

A wounded player can continue ordinary actions and leave through
unguarded exits. Both Grue defeat and Goblin defeat end the game.

Defeating the Goblin with a Weapon is added in Lesson 9.
Inner Hall is therefore blocked by the Goblin at this checkpoint.

## Demonstration route

Start a fresh game and enter:

```text
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
OPEN IRON DOOR
GO EAST
INTERACT LEVER
GO NORTH
LOOK
INVENTORY
GO EAST
LOOK
INVENTORY
GO SOUTH
QUIT
```

The route uses the Lamp to retrieve Iron Key, opens Iron Door,
activates the Lever, and enters Workshop.

LOOK shows the Goblin. LOOK and INVENTORY do not trigger an attack.
GO EAST wounds the player and leaves them in Workshop.
The player can still inspect the room and inventory, retreat SOUTH,
and quit normally.

For the fatal scenario, start a fresh game, follow the same route
to Workshop, and enter GO EAST twice. The second attack ends play.

## Project structure

Game source files are in src/AdventureGame:

- Room.cs — connections, items, lighting, doors, Levers, and Goblins
- Player.cs — movement, inventory, and controlled health changes
- PlayerHealth.cs — Healthy, Wounded, and Defeated states
- Item.cs — collectible names and descriptions
- Lamp.cs — specialized Item with switch state
- Door.cs — locked/open state and compatible-key checks
- Lever.cs — guarded passage activation using existing Room references
- Goblin.cs — registered guard behavior for one exit
- ICommand.cs — shared gameplay-command contract
- Command classes — GO, LOOK, TAKE, DROP, INVENTORY, USE, OPEN, and INTERACT
- Program.cs — setup, input, dispatch, visibility, hazards, and termination

Other files:

- AdventureGame.sln — solution
- tests/AdventureGame.Tests — automated tests
- Lesson03-Exercises.md — Lesson 3 notes
- Lesson05-Exercises.md — Lesson 5 notes
- Lesson06-Exercises.md — Lesson 6 notes
- Lesson07-Exercises.md — Lesson 7 notes
- Lesson08-Exercises.md — Lesson 8 state tables and explanations
- RTM.MD — requirement progress and evidence

## Verification

- Local build succeeded.
- All 78 automated tests passed.
- Goblin tests checked health transitions, blocked movement,
  unchanged return direction, wounded retreat, registration,
  placement validation, multiple guards, and hidden-room display.
- Console tests checked fatal termination, safe retreat,
  and LOOK and INVENTORY without attacks.
- Both manual Goblin routes passed.
- LOOK and INVENTORY also worked after the player became wounded.
- The focused guarded-movement test passed again for the exercises.
- Earlier movement, inventory, Lamp, Grue, Door, and Lever tests still pass.
- Lesson 8 exercises are recorded in Lesson08-Exercises.md.

The unlocked Wooden Door exists in tests only. An initially unlocked,
closed door still needs to be placed in the actual dungeon.

A clean-clone check remains pending before final submission.

## Lesson history

Completed lessons are committed and preserved on lesson branches.
The main branch is updated with completed checkpoints.

## Remaining development

Lessons 9–10 add Potions, Weapons, Treasure Chests, and victory.

Before the final walkthrough, reconcile differences between the original
solution design and the newer lesson implementation, including abstract
classes and the final OOP examples.

Final GDD demonstrations, an initially unlocked dungeon door,
clean-clone verification, and videos remain pending.