# AdventureGame

COMP2400 semester project developed incrementally through Lessons 1–10.

## Current checkpoint

Lesson 01: Classes, Objects, and Object Relationships.

This version is a room inspector. It creates Entrance, Gallery, and
Archive and previews connections from Gallery. It does not move a player yet.

## Requirements

- .NET 9 SDK
- Git

## Clone and run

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

## Room connections

- Entrance EAST connects to Gallery.
- Gallery WEST connects to Entrance.
- Gallery NORTH connects to Archive.
- Archive SOUTH connects to Gallery.
- All other connections are absent.

## Using the inspector

Enter NORTH, SOUTH, EAST, WEST, or QUIT.

Every preview starts from Gallery:
- NORTH shows Archive.
- WEST shows Entrance.
- EAST and SOUTH report no connected room.
- Unsupported directions such as UP produce an explanatory message.
- Input ignores capitalization and surrounding spaces.
- QUIT or the end of input closes the inspector.

## Verification

Five automated tests check:
1. The three rooms are separate objects.
2. Entrance and Gallery connect both ways.
3. Gallery and Archive connect both ways.
4. Gallery's east and south connections are absent.
5. Previewing a connection does not change it.

Manual checks covered directions, invalid input, capitalization,
surrounding spaces, quitting, and end-of-input handling.

The shared-reference, missing-return-connection, and Workshop exercises
were performed temporarily. The final code restores the three-room
baseline with Gallery as the preview origin.

## Project structure

- src/AdventureGame: console program and Room class.
- tests/AdventureGame.Tests: automated room tests.
- RTM.MD: requirement implementation and verification status.