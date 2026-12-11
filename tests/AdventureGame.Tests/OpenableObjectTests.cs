using Xunit;

namespace AdventureGame.Tests;

public class OpenableObjectTests
{
  [Fact]
  public void BaseReferences_OpenDoorAndReleaseChestTreasure()
  {
    Room room = new Room("Test Room", "A room for testing.");
    Player player = new Player(room);

    Item key = new Item("Chest Key", "The compatible key.");
    Item treasure = new Item("Treasure", "The original treasure.");

    room.PlaceItem(key);
    Assert.True(player.TryTake("Chest Key", out _));

    OpenableObject door = new Door("Wooden Door");
    OpenableObject chest =
        new TreasureChest("Treasure Chest", key, treasure);

    Assert.False(door.IsLocked);
    Assert.True(chest.IsLocked);
    Assert.False(door.IsOpen);
    Assert.False(chest.IsOpen);

    // The same base-class call invokes each object's override.
    foreach (OpenableObject openable in new[] { door, chest })
    {
      Assert.True(openable.TryOpen(player, out _));
      Assert.True(openable.IsOpen);
      Assert.False(openable.IsLocked);
    }

    // Door opening adds nothing; Chest opening releases its Treasure.
    Assert.Single(room.Items);
    Assert.Same(treasure, room.Items[0]);
    Assert.True(player.Carries(key));
    Assert.False(player.Carries(treasure));

    Assert.False(door.TryOpen(player, out _));
    Assert.False(chest.TryOpen(player, out _));

    Assert.Single(room.Items);
    Assert.Same(treasure, room.Items[0]);
  }
}