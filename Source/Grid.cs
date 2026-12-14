using System.Collections.Generic;

namespace CanalKeeper;

// The 10 x 8 grid for Level 1. Coordinates are x = 1..10 (left to right),
// y = 1..8 (top to bottom), matching Sources C.3.
//
// NOTE: The Level 1 layout below is a placeholder draft based on the patterns
// seen in Levels 3 and 4 of Sources.pdf. The exact Level 1 layout from Sources
// C.3 (source position/outlet, elbow starting orientation, bed inlet, keeper
// starting position and facing) could not be extracted from the PDF and must be
// confirmed before this slice is considered final.
public sealed class Grid
{
    public int Width => Tuning.GridWidth;
    public int Height => Tuning.GridHeight;

    private readonly Tile[,] _tiles;

    public Grid()
    {
        _tiles = new Tile[Width, Height];
        InitialiseEmpty();
        InitialiseLevel1();
    }

    public Tile this[int x, int y] => _tiles[x - 1, y - 1];
    public Tile this[(int x, int y) p] => _tiles[p.x - 1, p.y - 1];

    public bool InBounds(int x, int y) => x >= 1 && x <= Width && y >= 1 && y <= Height;

    private void InitialiseEmpty()
    {
        for (int y = 1; y <= Height; y++)
        for (int x = 1; x <= Width; x++)
            _tiles[x - 1, y - 1] = new Tile(x, y, TileType.Path, Direction.None);
    }

    private void InitialiseLevel1()
    {
        // --- Level 1 draft layout (placeholder; confirm against Sources C.3) ---
        //
        // Source at (2, 3) with outlet facing East.
        // Movable elbow at (4, 3) starting EN (needs rotation to connect source to bed).
        // Straight channel at (5, 3) EW.
        // Bed at (6, 3) with inlet West.
        // Keeper at (2, 1) facing South.
        //
        // Grid diagram (row y = 1..8, col x = 1..10):
        //   y=1: . K . . . . . . . .
        //   y=2: . . . . . . . . . .
        //   y=3: . S . E - B . . . .
        //   y=4: . . . . . . . . . .
        //   y=5: . . . . . . . . . .
        //   y=6: . . . . . . . . . .
        //   y=7: . . . . . . . . . .
        //   y=8: . . . . . . . . . .
        // Symbols: S=source, E=elbow(movable), -=straight, B=bed, K=keeper, .=empty(path)

        // Source: permanent water source at (2, 3), outlet facing East.
        SetTile(2, 3, TileType.Source, Direction.East);

        // Movable elbow at (4, 3), starting orientation EN (North+East).
        SetTile(4, 3, TileType.Path, Direction.North | Direction.East, ChannelType.Elbow);

        // Straight channel at (5, 3), EW.
        SetTile(5, 3, TileType.Path, Direction.East | Direction.West, ChannelType.Straight);

        // Bed at (6, 3), inlet West.
        SetTile(6, 3, TileType.Bed, Direction.West);

        // Keeper starting position and facing.
        KeeperStart = (2, 1);
        KeeperStartFacing = Direction.South;
    }

    private void SetTile(int x, int y, TileType type, Direction ports, ChannelType? channel = null)
    {
        _tiles[x - 1, y - 1] = new Tile(x, y, type, ports, channel);
    }

    // Keeper starting data
    public (int x, int y) KeeperStart { get; private set; } = (1, 1);
    public Direction KeeperStartFacing { get; private set; } = Direction.South;

    // Returns all movable (channel) tiles on the grid.
    public IEnumerable<Tile> MovableTiles()
    {
        for (int y = 1; y <= Height; y++)
        for (int x = 1; x <= Width; x++)
        {
            var t = _tiles[x - 1, y - 1];
            if (t.IsMovable)
                yield return t;
        }
    }

    // Returns all tiles that can hold water (source, channels, beds, outlets).
    public IEnumerable<Tile> WaterTiles()
    {
        for (int y = 1; y <= Height; y++)
        for (int x = 1; x <= Width; x++)
        {
            var t = _tiles[x - 1, y - 1];
            if (t.Type == TileType.Source || t.IsMovable || t.Type == TileType.Bed || t.Type == TileType.Outlet)
                yield return t;
        }
    }

    // Reset all tiles to their initial state (ports, wet, leak).
    public void Reset()
    {
        for (int y = 1; y <= Height; y++)
        for (int x = 1; x <= Width; x++)
        {
            var t = _tiles[x - 1, y - 1];
            t.ResetPorts();
            t.IsWet = false;
            t.HasLeak = false;
            t.IsOpen = true;
        }
    }
}