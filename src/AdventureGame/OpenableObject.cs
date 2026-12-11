namespace AdventureGame;

public abstract class OpenableObject : IOpenable
{
  public string Name { get; }
  public bool IsLocked { get; private set; }
  public bool IsOpen { get; private set; }

  protected OpenableObject(string name, bool isLocked)
  {
    ArgumentNullException.ThrowIfNull(name);

    Name = name;
    IsLocked = isLocked;
    IsOpen = false;
  }

  protected void CompleteOpening()
  {
    IsLocked = false;
    IsOpen = true;
  }

  public abstract bool TryOpen(Player player, out string message);
}