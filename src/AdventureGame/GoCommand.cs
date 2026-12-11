namespace AdventureGame;

public class GoCommand : ICommand
{
  public string Verb => ICommand.GO;

  public bool HasValidArguments(
      string[] words,
      out string message)
  {
    if (words.Length != 2)
    {
      message = "Use GO followed by one direction.";
      return false;
    }

    message = string.Empty;
    return true;
  }

  public void Execute(Player player, string target)
  {
    bool moved = player.TryMove(
        target,
        out string message,
        out bool fatalEncounter);

    Console.WriteLine(message);

    if (moved)
    {
      Program.ShowRoom(player);
    }
    else if (!fatalEncounter)
    {
      Console.WriteLine(
          $"You remain in {player.CurrentRoom.Name}.");
    }
  }

  public string DescribeInterruptedAttempt()
  {
    return "You rush blindly ahead and stumble upon an angry woken-up beast.";
  }
}