namespace AdventureGame;

public class TreasureChest : OpenableObject
{
  private readonly Item _requiredKey;
  private Item? _containedTreasure;

  public Item? ContainedTreasure => _containedTreasure;

  public TreasureChest(
      string name,
      Item requiredKey,
      Item treasure)
      : base(name, true)
  {
    ArgumentNullException.ThrowIfNull(requiredKey);
    ArgumentNullException.ThrowIfNull(treasure);

    _requiredKey = requiredKey;
    _containedTreasure = treasure;
  }

  public override bool TryOpen(Player player, out string message)
  {
    ArgumentNullException.ThrowIfNull(player);

    if (IsOpen)
    {
      message = $"The {Name} is already open.";
      return false;
    }

    if (IsLocked && !player.Carries(_requiredKey))
    {
      message = $"The {Name} is locked. You need its key.";
      return false;
    }

    if (_containedTreasure is null)
    {
      message = $"The {Name} has nothing to release.";
      return false;
    }

    player.CurrentRoom.PlaceItem(_containedTreasure);
    _containedTreasure = null;

    CompleteOpening();

    message =
        $"You unlock and open the {Name}. " +
        $"The Treasure is now in {player.CurrentRoom.Name}.";

    return true;
  }
}