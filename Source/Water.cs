using System;
using System.Collections.Generic;
using System.Linq;

#nullable enable

namespace CanalKeeper;

// Water connectivity simulation using flood-fill from the source.
// Connected channels are wet; disconnected channels are dry.
// Leaks are source-connected channels with unmatched (open) ports.
// A bed is supplied when water reaches its inlet port.
public static class Water
{
    public static Direction OppositeOf(Direction d) => d switch
    {
        Direction.North => Direction.South,
        Direction.South => Direction.North,
        Direction.East  => Direction.West,
        Direction.West  => Direction.East,
        _               => Direction.None,
    };

    // Run flood-fill from the source across the grid.
    // Returns the set of wet tiles and whether every bed is supplied.
    public static WaterResult Simulate(Grid grid)
    {
        // Reset water state on all tiles.
        foreach (var t in grid.WaterTiles())
        {
            t.IsWet = false;
            t.HasLeak = false;
        }

        // Find the source tile.
        Tile? source = null;
        foreach (var t in grid.WaterTiles())
        {
            if (t.Type == TileType.Source) { source = t; break; }
        }
        if (source is null)
            return new WaterResult(Array.Empty<Tile>(), false, false);

        // Flood-fill: water flows from a tile's port to a neighbour's matching port.
        var wet = new HashSet<Tile> { source };
        source.IsWet = true;
        var queue = new Queue<Tile>();
        queue.Enqueue(source);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            // Water cannot flow out of a closed gate.
            if (current.Type == TileType.Source || current.IsOpen || current.IsMovable)
            {
                foreach (Direction dir in Enum.GetValues(typeof(Direction)))
                {
                    if (dir == Direction.None || !current.HasPort(dir)) continue;

                    int nx = current.X, ny = current.Y;
                    switch (dir)
                    {
                        case Direction.North: ny--; break;
                        case Direction.South: ny++; break;
                        case Direction.East:  nx++; break;
                        case Direction.West:  nx--; break;
                    }

                    if (!grid.InBounds(nx, ny)) continue;
                    var neighbour = grid[nx, ny];

                    // Water can only enter a tile that has the matching opposite port.
                    Direction inDir = OppositeOf(dir);
                    if (!neighbour.HasPort(inDir)) continue;

                    // Gates block water when closed.
                    if (neighbour.Type != TileType.Source && !neighbour.IsOpen && !neighbour.IsMovable)
                        continue;

                    if (wet.Add(neighbour))
                    {
                        neighbour.IsWet = true;
                        queue.Enqueue(neighbour);
                    }
                }
            }
        }

        // Detect leaks: source-connected (wet) channels with unmatched ports.
        bool anyLeak = false;
        foreach (var t in wet)
        {
            if (t.Type == TileType.Source || t.Type == TileType.Bed) continue;
            foreach (Direction dir in Enum.GetValues(typeof(Direction)))
            {
                if (dir == Direction.None || !t.HasPort(dir)) continue;
                int nx = t.X, ny = t.Y;
                switch (dir)
                {
                    case Direction.North: ny--; break;
                    case Direction.South: ny++; break;
                    case Direction.East:  nx++; break;
                    case Direction.West:  nx--; break;
                }
                // A port is unmatched if it points off-grid or to a tile without a matching port.
                bool unmatched = !grid.InBounds(nx, ny);
                if (!unmatched)
                {
                    var nb = grid[nx, ny];
                    unmatched = !nb.HasPort(OppositeOf(dir)) || !wet.Contains(nb);
                }
                if (unmatched)
                {
                    t.HasLeak = true;
                    anyLeak = true;
                }
            }
        }

        // Check if all beds are supplied (wet).
        bool allBedsSupplied = true;
        foreach (var t in grid.WaterTiles())
        {
            if (t.Type == TileType.Bed && !t.IsWet)
                allBedsSupplied = false;
        }

        return new WaterResult(wet.ToArray(), allBedsSupplied, anyLeak);
    }
}

public sealed record WaterResult(Tile[] WetTiles, bool AllBedsSupplied, bool AnyLeak);