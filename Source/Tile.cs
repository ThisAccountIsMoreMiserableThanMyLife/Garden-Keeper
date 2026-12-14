using System;

namespace CanalKeeper;

// Direction flags for tile ports. Y points down.
[Flags]
public enum Direction
{
    None = 0,
    North = 1,   // up
    East = 2,    // right
    South = 4,   // down
    West = 8,    // left
    All = North | East | South | West,
}

// Fixed tile types that never rotate.
public enum TileType
{
    Empty,       // no tile, walkable but no water
    Path,        // walkable ground, no water
    Source,      // permanent water source, never rotates
    Outlet,      // water exit point (fixed, non-rotating)
    Bed,         // flower bed that needs water supplied
    Wall,        // blocks movement and water
}

// Movable channel types that can be rotated clockwise 90°.
public enum ChannelType
{
    Straight,    // two opposite ports (NS or EW)
    Elbow,       // two adjacent ports
    Junction,    // three ports (T-shape)
}

// A single tile on the grid. Holds type, orientation, ports and water state.
public sealed class Tile
{
    public int X { get; }
    public int Y { get; }
    public TileType Type { get; }
    public ChannelType? Channel { get; }
    public Direction Ports { get; set; }   // current port directions
    public Direction InitialPorts { get; }         // ports at level start
    public bool IsMovable => Channel is not null;
    public bool IsWet { get; set; }
    public bool HasLeak { get; set; }

    // Gate state: only relevant for fixed gates that can be toggled open/closed.
    public bool IsOpen { get; set; } = true;

    public Tile(int x, int y, TileType type, Direction ports, ChannelType? channel = null)
    {
        X = x;
        Y = y;
        Type = type;
        Channel = channel;
        Ports = ports;
        InitialPorts = ports;
    }

    // Rotate the channel clockwise by 90 degrees. Returns the new port directions.
    public Direction RotateClockwise()
    {
        if (!IsMovable)
            return Ports;

        Ports = RotateDirectionSet(Ports);
        return Ports;
    }

    // Restore ports to their initial (unsolved) state. Used by reset.
    public void ResetPorts()
    {
        Ports = InitialPorts;
    }

    private static Direction RotateDirectionSet(Direction dirs)
    {
        var result = Direction.None;
        if (dirs.HasFlag(Direction.North)) result |= Direction.East;
        if (dirs.HasFlag(Direction.East))   result |= Direction.South;
        if (dirs.HasFlag(Direction.South))  result |= Direction.West;
        if (dirs.HasFlag(Direction.West))   result |= Direction.North;
        return result;
    }

    public bool HasPort(Direction d) => Ports.HasFlag(d);
}