using System;
using System.Collections.Generic;

namespace AdventureGame;

public class MapCommand : ICommand
{
  public string Verb => "MAP";

  public bool HasValidArguments(
      string[] words,
      out string message)
  {
    if (words.Length == 1)
    {
      message = string.Empty;
      return true;
    }

    message = "MAP takes no arguments.";
    return false;
  }

  public void Execute(Player player, string target)
  {
    Console.WriteLine();
    Console.WriteLine("========================================");
    Console.WriteLine("            DUNGEON MAP");
    Console.WriteLine("========================================");
    Console.WriteLine($"Current location: {player.CurrentRoom.Name}");
    Console.WriteLine();
    Console.WriteLine("[YOU] = Your current room");
    Console.WriteLine();

    HashSet<Room> visited = new HashSet<Room>();
    Queue<Room> pending = new Queue<Room>();

    pending.Enqueue(player.CurrentRoom);
    visited.Add(player.CurrentRoom);

    string[] directions =
    {
            Room.NORTH,
            Room.SOUTH,
            Room.EAST,
            Room.WEST
        };

    while (pending.Count > 0)
    {
      Room room = pending.Dequeue();

      string marker = ReferenceEquals(
          room, player.CurrentRoom) ? " [YOU]" : "";

      Console.WriteLine($"[{room.Name}]{marker}");

      foreach (string direction in directions)
      {
        Room? neighbor = room.GetNeighbor(direction);

        if (neighbor is null)
        {
          continue;
        }

        Door? door = room.GetDoor(direction);

        string doorInfo = "";

        if (door is not null)
        {
          string state = door.IsOpen
              ? "OPEN"
              : door.IsLocked ? "LOCKED" : "CLOSED";

          doorInfo = $" ({door.Name}: {state})";
        }

        string guardInfo = room.FindGuard(direction) is not null
            ? " [GUARDED]"
            : "";

        Console.WriteLine(
            $"  {direction} -> {neighbor.Name}" +
            $"{doorInfo}{guardInfo}");

        if (visited.Add(neighbor))
        {
          pending.Enqueue(neighbor);
        }
      }

      Console.WriteLine();
    }

    Console.WriteLine("========================================");
  }

  public string DescribeInterruptedAttempt()
  {
    return "You unfold your map in the darkness. " +
           "Something begins breathing behind you.";
  }
}