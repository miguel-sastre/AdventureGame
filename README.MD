# AdventureGame

COMP2400 semester project developed incrementally through Lessons 1–10.

## Current checkpoint

Final integration — Lessons 1–10 complete, including the bonus Dungeon Map feature.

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
- MAP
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
| Entrance | Lit | None | Wooden Door on EAST passage |
| Gallery | Lit | Old Coin, Copper Ring, Lamp, Spare Lamp | Wooden Door WEST; Iron Door EAST |
| Archive | Dark | Brass Token, Iron Key | None |
| Side Chamber | Lit | None | None |
| Storage | Lit | Weapon | Iron Door WEST; Lever |
| Workshop | Lit | Potion | Goblin guarding EAST |
| Inner Hall | Lit | Chest Key | Locked Treasure Chest containing Treasure |

Initial connections:

- Entrance EAST connects to Gallery WEST through Wooden Door.
- Gallery NORTH connects to Archive SOUTH.
- Archive EAST connects to Side Chamber WEST.
- Gallery EAST connects to Storage WEST through Iron Door.
- Workshop EAST connects to Inner Hall WEST.
- Storage and Workshop are initially disconnected.

Activating Lever connects Storage NORTH to Workshop SOUTH.

The player starts Healthy. Both Lamps start off.
Wooden Door starts unlocked but closed.
Iron Door and Treasure Chest start locked and closed.
Compatible Keys remain carried after opening.

Side Chamber provides a second Archive exit for demonstrating the
difference between an available exit and the actual entry route.

Spare Lamp allows demonstration of unsafe TAKE and USE attempts on
a dropped, switched-off Lamp after the remaining light is switched off.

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

```
OPEN WOODEN DOOR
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

```
You take the Treasure.
You recovered the Treasure. Victory!
```

Opening the Chest without taking Treasure does not win.
QUIT can end such a session normally.

## Bonus Feature — Dungeon Map

The MAP command dynamically displays the dungeon's connected rooms,
directional exits, current player location, Door states, and guarded
passages.

The map uses a queue and a HashSet to perform breadth-first traversal.
Each connected Room is processed once, preventing infinite loops
through reciprocal connections.

### Map indicators

- [YOU] — current player location.
- OPEN — an opened Door.
- CLOSED — an unlocked but closed Door.
- LOCKED — a locked Door.
- [GUARDED] — an exit currently guarded by a Goblin.

The map reflects changes to the world during gameplay. Activating
the Lever makes Workshop and Inner Hall appear on the map.
Opening Doors updates their displayed states.

MAP takes no arguments. Attempting MAP in unlit darkness triggers
the Grue before the map can be displayed.

### Map demonstration

Start a fresh game and enter:

```text
MAP
OPEN WOODEN DOOR
GO EAST
MAP
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
OPEN IRON DOOR
GO EAST
MAP
INTERACT LEVER
MAP
QUIT
```

The player marker changes after movement. Door states update after
opening, and previously disconnected rooms appear after Lever activation.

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

OpenableObject is an abstract class implementing IOpenable.
It owns shared name, locked state, and open state.
Door and TreasureChest inherit these members and override TryOpen.
CompleteOpening provides the protected operation that updates shared state.

DESIGN-RECONCILIATION.MD explains changes from the original design,
including behavior updated to match GDD revision 2026.11.30.8.

## Project structure

Game source files are in src/AdventureGame:

- Room.cs — connections, items, doors, interactables, Goblins, and Chest
- Player.cs — movement, inventory, health, and Potion recovery
- PlayerHealth.cs — Healthy, Wounded, and Defeated states
- Item.cs — shared identity and virtual item-use behavior
- Lamp.cs, Potion.cs, Weapon.cs — specialized item effects
- OpenableObject.cs — abstract base for Door and TreasureChest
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
- MapCommand.cs — dynamic dungeon map using breadth-first traversal

## Verification

- Local build succeeded during final integration.
- Wooden Door checks confirm initial blocking, keyless opening,
  shared state, repeated-opening feedback, and two-way traversal.
- OpenableObject tests exercise Door and TreasureChest overrides through
  abstract-base references and verify one-time Treasure release.
- Side Chamber checks cover unsafe non-entry movement in darkness and
  safe retreat after entering Archive from Side Chamber.
- Two tests verify Grue interruption of TAKE and USE attempts on a
  dropped, switched-off Lamp.
- Manual GDD demonstration checks passed for the successful adventure,
  Lamp and darkness behavior, Grue and Goblin defeat, command and object
  rejection, persistent world changes, and voluntary termination.
- The successful route ended in Victory.
- Historical lesson checks remain documented in RTM.MD and exercise notes.
- The latest complete automated test run passed all 110 tests.
- Four additional automated tests verify MAP behavior, including
  location markers, Door states, Lever activation, guarded exits,
  case-insensitive commands, argument validation, and Grue precedence.
- Manual MAP demonstrations passed in illuminated rooms and darkness.

### Final fresh-clone verification

A fresh clone of commit 3436a6a was independently verified.

- Git clone succeeded.
- Package restoration succeeded.
- Build succeeded.
- All 110 automated tests passed.
- The game launched successfully.
- MAP displayed the correct player location and updated Door states.
- Movement and QUIT worked correctly.
- The cloned working tree remained clean.

## Lesson history

Completed lessons are committed and preserved on lesson branches.
The main branch is updated with completed checkpoints.

## Remaining final work

- Record and upload the demo and code-walkthrough videos.
- Review and correct captions on both videos.
- Verify the GitHub and YouTube submission links in a signed-out browser.