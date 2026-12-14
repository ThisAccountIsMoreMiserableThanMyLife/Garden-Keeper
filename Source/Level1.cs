using System;
using System.Collections.Generic;

#nullable enable

namespace CanalKeeper;

// Level 1 game state controller. Holds grid, keeper, command history and win condition.
// Processes movement, rotation, undo and reset. Recalculates water after each interaction.
public sealed class Level1
{
    public Grid Grid { get; }
    public Keeper Keeper { get; }
    public WaterResult WaterState { get; private set; }

    private readonly List<KeeperAction> _history = new();

    public Level1()
    {
        Grid = new Grid();
        Keeper = new Keeper(Grid.KeeperStart.x, Grid.KeeperStart.y, Grid.KeeperStartFacing);
        WaterState = Water.Simulate(Grid);
    }

    // Current tile directly ahead of the keeper.
    public Tile? TileAhead => Grid.InBounds(Keeper.Ahead().x, Keeper.Ahead().y)
        ? Grid[Keeper.Ahead().x, Keeper.Ahead().y]
        : null;

    // Is the level complete? Bed supplied AND no leaks.
    public bool IsComplete => WaterState.AllBedsSupplied && !WaterState.AnyLeak;

    // Recalculate water connectivity immediately.
    public void RecalculateWater() => WaterState = Water.Simulate(Grid);

    // Move keeper one cell in the given direction (arrow/WASD).
    // Records the pre-move state for undo. Blocked moves change facing only.
    public void Move(Direction dir)
    {
        // Record state before the move so Undo can restore it.
        _history.Add(new KeeperAction("move", Keeper.X, Keeper.Y, Keeper.Facing));
        Keeper.Move(dir, Grid);
        // Movement doesn't change water, but we record it for undo.
    }

    // Rotate the movable channel directly ahead by 90 degrees clockwise.
    // Records the action for undo. Recalculates water immediately.
    public void Interact()
    {
        var ahead = TileAhead;
        if (ahead is null || !ahead.IsMovable) return;

        _history.Add(new KeeperAction("rotate", Keeper.X, Keeper.Y, Keeper.Facing,
            ahead.X, ahead.Y, ahead.Ports, null));
        ahead.RotateClockwise();
        RecalculateWater();
    }

    // Undo the latest action (movement or interaction).
    public void Undo()
    {
        if (_history.Count == 0) return;

        var last = _history[_history.Count - 1];
        _history.RemoveAt(_history.Count - 1);

        if (last.Kind == "rotate" && last.TileX is int tx && last.TileY is int ty)
        {
            // Undo rotation: restore previous ports.
            var tile = Grid[tx, ty];
            tile.Ports = last.PortsBefore ?? tile.InitialPorts;
            RecalculateWater();
        }
        else if (last.Kind == "move")
        {
            // Undo move: restore keeper position and facing to pre-move state.
            Keeper.ResetTo(last.KeeperX, last.KeeperY, last.KeeperFacing);
        }
    }

    // Reset the level to its initial state.
    public void Reset()
    {
        Grid.Reset();
        Keeper.ResetTo(Grid.KeeperStart.x, Grid.KeeperStart.y, Grid.KeeperStartFacing);
        _history.Clear();
        WaterState = Water.Simulate(Grid);
    }
}