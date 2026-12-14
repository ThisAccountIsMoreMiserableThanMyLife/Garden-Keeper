using Xunit;
using CanalKeeper;

namespace CanalKeeper.Tests;

public class Level1Tests
{
    // --- Water propagation tests ---

    [Fact]
    public void DisconnectedChannelStaysDry()
    {
        var level = new Level1();
        // The straight channel at (5,3) is not connected to source (source at 2,3, gap at 3,3).
        var straight = level.Grid[5, 3];
        Assert.False(straight.IsWet);
    }

    [Fact]
    public void BedNotSuppliedInitially()
    {
        var level = new Level1();
        var bed = level.Grid[6, 3];
        Assert.False(bed.IsWet);
        Assert.False(level.WaterState.AllBedsSupplied);
    }

    [Fact]
    public void NoLeaksInitially()
    {
        var level = new Level1();
        Assert.False(level.WaterState.AnyLeak);
    }

    [Fact]
    public void SourceIsWet()
    {
        var level = new Level1();
        var source = level.Grid[2, 3];
        Assert.True(source.IsWet);
    }

    // --- Undo tests ---

    [Fact]
    public void UndoRevertsMovement()
    {
        var level = new Level1();
        int startX = level.Keeper.X;
        int startY = level.Keeper.Y;
        Direction startFacing = level.Keeper.Facing;

        // Move South (keeper at (2,1), S is walkable path).
        level.Move(Direction.South);
        Assert.NotEqual((startX, startY), (level.Keeper.X, level.Keeper.Y));

        level.Undo();
        Assert.Equal(startX, level.Keeper.X);
        Assert.Equal(startY, level.Keeper.Y);
        Assert.Equal(startFacing, level.Keeper.Facing);
    }

    [Fact]
    public void BlockedMoveChangesFacingWithoutMoving()
    {
        var level = new Level1();
        int startX = level.Keeper.X;
        int startY = level.Keeper.Y;
        // Keeper at (2,1) facing South. Move North -> (2,0) off-grid -> blocked.
        level.Move(Direction.North);
        Assert.Equal(startX, level.Keeper.X);
        Assert.Equal(startY, level.Keeper.Y);
        Assert.Equal(Direction.North, level.Keeper.Facing);
    }

    [Fact]
    public void UndoRevertsRotation()
    {
        var level = new Level1();
        // Move keeper to (3,3) facing East so that tile ahead is the elbow at (4,3).
        level.Move(Direction.South); // (2,2)
        level.Move(Direction.South); // (2,3) source tile
        level.Move(Direction.East);  // (3,3)
        // Now facing East, ahead is (4,3) = elbow.
        var elbow = level.Grid[4, 3];
        var initialPorts = elbow.Ports;
        Assert.True(elbow.IsMovable);

        level.Interact(); // Rotate elbow clockwise
        Assert.NotEqual(initialPorts, elbow.Ports);

        level.Undo();
        Assert.Equal(initialPorts, elbow.Ports);
    }

    [Fact]
    public void ResetRestoresInitialState()
    {
        var level = new Level1();
        int startX = level.Keeper.X;
        int startY = level.Keeper.Y;
        Direction startFacing = level.Keeper.Facing;

        level.Move(Direction.South);
        level.Interact();
        level.Reset();

        Assert.Equal(startX, level.Keeper.X);
        Assert.Equal(startY, level.Keeper.Y);
        Assert.Equal(startFacing, level.Keeper.Facing);
        Assert.False(level.WaterState.AllBedsSupplied);
    }

    // --- Win condition tests ---

    [Fact]
    public void NotCompleteInitially()
    {
        var level = new Level1();
        Assert.False(level.IsComplete);
    }
}