# AdventureGame

COMP2400 semester project developed incrementally through Lessons 1–10.

## Current checkpoint

Lesson 09 — Potions and Weapons.

The game supports movement, inventory, darkness, the Lamp, the Grue,
doors, keys, Levers, Goblin encounters, healing, and Weapon use.

Item.TryUse is virtual. Lamp, Potion, and Weapon override it with
different effects. UseCommand selects a carried Item and calls TryUse.

Potion heals a Wounded player and is consumed after successful recovery.
A Healthy player keeps the Potion.

Weapon defeats a named local Goblin without being consumed.
The defeated Goblin no longer blocks its exit.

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
- USE <item name> [ON <target name>]
- OPEN <object name>
- INTERACT <object name>
- INVENTORY
- QUIT

Square brackets mean the ON clause is optional; do not type the brackets.

Examples:

```text
USE LAMP
USE POTION
USE WEAPON ON GOBLIN
```

Lamp and Potion reject targets. Weapon requires a Goblin target.
The standalone word ON separates the item and target names.

Commands and name matching are case-insensitive.
Names may contain multiple words.
End-of-input closes the game normally.

## Starting world

| Room | Normal lighting | Items | Mechanisms or creatures |
|---|---|---|---|
| Entrance | Lit | None | None |
| Gallery | Lit | Old Coin, Copper Ring, Lamp | Iron Door on EAST passage |
| Archive | Dark | Brass Token, Iron Key | None |
| Storage | Lit | Weapon | Shared Iron Door on WEST passage; Lever |
| Workshop | Lit | Potion | Goblin guarding EAST |
| Inner Hall | Lit | None | None |

Initial connections:

- Entrance EAST connects to Gallery WEST.
- Gallery NORTH connects to Archive SOUTH.
- Gallery EAST connects to Storage WEST through the Iron Door.
- Workshop EAST connects to Inner Hall WEST.
- Storage and Workshop are initially disconnected.

Activating the Lever connects Storage NORTH to Workshop SOUTH.

The Lamp starts off. The Iron Door starts locked and closed.
The player starts Healthy. Iron Key opens Iron Door and remains carried.

## Lamp and darkness

An active Lamp illuminates its own room whether carried or dropped.
Using it requires possession. TAKE and DROP preserve its switch state.

In darkness, safe actions are returning through the actual entry route,
untargeted use of a carried switched-off Lamp, and QUIT.

Other well-formed gameplay attempts cause Grue defeat before their normal
effects. Unknown commands and malformed input are rejected safely.

USE LAMP ON GOBLIN is not safe Lamp reactivation.
Malformed USE requests are rejected before the Grue check.

## Goblins, Potion, and Weapon

The Goblin attacks only when the player attempts Workshop EAST.
Entering Workshop, LOOK, INVENTORY, and leaving SOUTH do not trigger it.

A guarded attempt changes Healthy to Wounded or Wounded to Defeated.
Blocked attempts preserve CurrentRoom and ReturnDirection.

USE POTION restores a Wounded player to Healthy and removes the exact
Potion from inventory. It does not drop the consumed Potion into a room.
Using it while Healthy leaves it carried.

USE WEAPON ON GOBLIN removes the named Goblin from the current room.
Player health stays unchanged, and Weapon remains carried.
The existing movement code then permits the previously guarded exit.
Repeated Weapon use reports no matching Goblin.

Both Grue defeat and fatal Goblin attacks end the game.

## Demonstration route

Start a fresh game and enter:

```text
GO EAST
TAKE OLD COIN
USE OLD COIN
USE MICROPHONE
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
OPEN IRON DOOR
GO EAST
TAKE WEAPON
USE WEAPON ON GOBLIN
INTERACT LEVER
GO NORTH
TAKE POTION
USE POTION
INVENTORY
GO EAST
USE POTION
INVENTORY
USE WEAPON ON GOBLIN
USE WEAPON ON GOBLIN
LOOK
GO EAST
GO WEST
QUIT
```

The route demonstrates unsupported and missing items, unavailable targets,
healthy Potion retention, a Goblin wound, healing and consumption,
Goblin defeat, retained Weapon, repeated-use feedback, and passage access.

## Project structure

Game source files are in src/AdventureGame:

- Room.cs — connections, items, lighting, doors, Levers, and Goblins
- Player.cs — movement, inventory, health, and guarded Potion recovery
- PlayerHealth.cs — Healthy, Wounded, and Defeated states
- Item.cs — shared identity and virtual TryUse behavior
- Lamp.cs — light-switch behavior
- Potion.cs — requests healing and consumption through Player
- Weapon.cs — requests removal of a named local Goblin through Room
- Door.cs — locked/open state and compatible-key checks
- Lever.cs — guarded passage activation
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
- Lesson08-Exercises.md — Lesson 8 notes
- Lesson09-Exercises.md — virtual-call traces and state-change explanations
- RTM.MD — requirement progress and evidence

## Verification

- Local build succeeded.
- All 90 automated tests passed.
- ItemUseTests checks virtual dispatch, Lamp behavior, Potion recovery,
  consumption, healthy retention, uncarried rejection, named Goblin
  removal, multiple guards, and Weapon retention.
- Console tests check the full healing and Weapon route, targeted USE
  syntax, and Grue precedence.
- The manual route confirmed healing, consumption, repeated-use feedback,
  Goblin disappearance, and travel to Inner Hall and back.
- The four-call exercise test confirms the same Item-typed call selects
  the expected behavior and consumes only Potion.
- Earlier movement, inventory, Lamp, Grue, Door, Lever, and Goblin tests pass.
- Lesson 9 exercises are recorded in Lesson09-Exercises.md.

The unlocked Wooden Door exists in tests only. An initially unlocked,
closed door still needs to be placed in the actual dungeon.

A clean-clone check remains pending before final submission.

## Lesson history

Completed lessons are committed and preserved on lesson branches.
The main branch is updated with completed checkpoints.

## Remaining development

Lesson 10 adds Treasure Chests, Treasure access, and victory.

Before the final walkthrough, reconcile differences between the original
solution design and the newer lesson implementation, including abstract
classes and the final OOP examples.

Final GDD demonstrations, an initially unlocked dungeon door,
clean-clone verification, and videos remain pending.