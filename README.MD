# AdventureGame

COMP2400 semester project developed incrementally through Lessons 1–10.

## Current checkpoint

Lesson 10 — Treasure Chests and Victory.

The game supports movement, inventory, darkness, Lamps, Grue hazards,
doors, keys, Levers, Goblins, Potions, Weapons, Treasure Chests, and victory.

Opening Treasure Chest releases its original Treasure into the room.
Taking that designated Treasure wins the game. Opening alone does not win.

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
OPEN IRON DOOR
OPEN TREASURE CHEST
INTERACT LEVER
```

Lamp and Potion reject targets. Weapon requires a Goblin target.
The standalone word ON separates item and target names.

Commands and name matching are case-insensitive.
Names may contain multiple words.
End-of-input closes the game normally.

## Starting world

| Room | Normal lighting | Loose items | Mechanisms or creatures |
|---|---|---|---|
| Entrance | Lit | None | None |
| Gallery | Lit | Old Coin, Copper Ring, Lamp | Iron Door on EAST passage |
| Archive | Dark | Brass Token, Iron Key | None |
| Storage | Lit | Weapon | Shared Iron Door on WEST passage; Lever |
| Workshop | Lit | Potion | Goblin guarding EAST |
| Inner Hall | Lit | Chest Key | Locked Treasure Chest containing Treasure |

Initial connections:

- Entrance EAST connects to Gallery WEST.
- Gallery NORTH connects to Archive SOUTH.
- Gallery EAST connects to Storage WEST through the Iron Door.
- Workshop EAST connects to Inner Hall WEST.
- Storage and Workshop are initially disconnected.

Activating the Lever connects Storage NORTH to Workshop SOUTH.

The player starts Healthy. Lamp starts off.
Iron Door and Treasure Chest start locked and closed.
Their compatible Keys are separate objects and remain carried after opening.

## Gameplay rules

An active Lamp illuminates its room whether carried or dropped.
The player must carry it to switch it on or off.

In darkness, safe actions are returning through the actual entry route,
untargeted use of a carried switched-off Lamp, and QUIT.
Other well-formed unsafe attempts trigger the Grue before normal execution.
Unknown commands and malformed input are rejected safely.

The Goblin attacks only when its guarded EAST exit is attempted.
The first attack wounds the player without moving them.
Another attack while Wounded causes defeat.
LOOK, INVENTORY, and unguarded movement do not trigger the Goblin.

Potion heals a Wounded player and is consumed.
A Healthy player keeps the Potion.
Weapon removes a named local Goblin without being consumed or healing
the player. The previously guarded exit then becomes traversable.

Treasure remains inaccessible inside the locked Chest.
The exact compatible Chest Key permits opening.
Opening releases the original Treasure once; repeated opening changes nothing.
TAKE TREASURE transfers it into inventory and triggers victory.

Grue defeat, fatal Goblin attacks, victory, and QUIT end the session.

## Winning demonstration route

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
TAKE WEAPON
INTERACT LEVER
GO NORTH
GO EAST
TAKE POTION
USE POTION
INVENTORY
USE WEAPON ON GOBLIN
GO EAST
OPEN TREASURE CHEST
TAKE TREASURE
TAKE CHEST KEY
OPEN TREASURE CHEST
LOOK
OPEN TREASURE CHEST
INVENTORY
TAKE TREASURE
```

The route demonstrates a Goblin wound, healing and Potion consumption,
Weapon use, failed Chest opening without its Key, inaccessible Treasure,
successful opening, repeated opening, retained Keys, and victory.

The final output includes:

```text
You take the Treasure.
You recovered the Treasure. Victory!
```

Opening the Chest without taking Treasure does not win.
QUIT can end such a session normally.

## OOP structure

- Item.TryUse is virtual.
- Lamp, Potion, and Weapon override TryUse with different effects.
- ICommand lets Program dispatch gameplay commands through one contract.
- IOpenable lets OpenCommand work with both Door and TreasureChest.
- IInteractable lets InteractCommand and room display work with mechanisms.
- Lever implements IInteractable and retains its guarded activation method.
- Player controls inventory and health changes.
- Room controls collections and reciprocal connections.
- Program controls session termination.

Abstract-class coverage and differences from the original submitted
design still need reconciliation before the final walkthrough.

## Project structure

Game source files are in src/AdventureGame:

- Room.cs — connections, items, doors, interactables, Goblins, and Chest
- Player.cs — movement, inventory, health, and Potion recovery
- PlayerHealth.cs — Healthy, Wounded, and Defeated states
- Item.cs — shared identity and virtual item-use behavior
- Lamp.cs, Potion.cs, Weapon.cs — specialized item effects
- Door.cs — passage opening and compatible-key checks
- TreasureChest.cs — guarded opening and original Treasure release
- Lever.cs — persistent passage activation
- Goblin.cs — registered guard behavior
- ICommand.cs — gameplay-command interface
- IOpenable.cs — shared opening interface
- IInteractable.cs — shared interaction interface
- Command classes — input validation, execution requests, and narration
- Program.cs — setup, dispatch, display, hazards, and victory/defeat checks

Other files:

- AdventureGame.sln — solution
- tests/AdventureGame.Tests — automated tests
- Lesson03-Exercises.md — Lesson 3 notes
- Lesson05-Exercises.md — Lesson 5 notes
- Lesson06-Exercises.md — Lesson 6 notes
- Lesson07-Exercises.md — Lesson 7 notes
- Lesson08-Exercises.md — Lesson 8 notes
- Lesson09-Exercises.md — Lesson 9 notes
- Lesson10-Exercises.md — Treasure identity and victory explanations
- RTM.MD — requirement progress and evidence

## Verification

- Local build succeeded.
- All 101 automated tests passed.
- All 10 selected Chest, victory, and OPEN-darkness tests passed again.
- Earlier Lever tests were migrated to the IInteractable collection API.
- InteractableTests verifies dispatch for Lever and another test mechanism.
- TreasureChestTests verifies compatible-key identity, one-time release,
  retained Key, original Treasure identity, local lookup, placement,
  darkness concealment, and rejection of a same-name victory substitute.
- Console tests verify ordered opening and taking, victory termination,
  opening without victory, and Grue precedence.
- The manual winning route matched expectations and ended in Victory.
- Lesson 10 exercises are recorded in Lesson10-Exercises.md.

## Lesson history

Completed lessons are committed and preserved on lesson branches.
The main branch is updated with completed checkpoints.

## Remaining final work

- Add an initially unlocked, closed Door to the actual dungeon.
  The unlocked Wooden Door currently exists only in tests.
- Reconcile the original design with the final implementation and
  prepare the required OOP walkthrough, including abstract classes.
- Verify the complete GDD baseline demonstration.
- Verify a fresh clone, restore, build, test, and run.
- Finish the final RTM review.
- Record and upload the demo and code-walkthrough videos.
- Review captions and verify the submission links.