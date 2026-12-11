namespace AdventureGame;

public class Door : OpenableObject
{
  private readonly Item? _requiredKey;

  public Door(string name, Item? requiredKey = null)
      : base(name, requiredKey is not null)
  {
    _requiredKey = requiredKey;
  }

  public override bool TryOpen(Player player, out string message)
  {
    ArgumentNullException.ThrowIfNull(player);

    if (IsOpen)
    {
      message = $"The {Name} is already open.";
      return false;
    }

    if (IsLocked)
    {
      if (_requiredKey is null || !player.Carries(_requiredKey))
      {
        message = $"The {Name} is locked. You need its key.";
        return false;
      }

      CompleteOpening();
      message = $"You unlock and open the {Name}.";
      return true;
    }

    CompleteOpening();
    message = $"You open the {Name}.";
    return true;
  }
}