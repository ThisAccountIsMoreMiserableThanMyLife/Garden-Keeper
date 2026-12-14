namespace CanalKeeper;

// The keeper: position, facing, movement and interaction history for undo/reset.
// Movement is one orthogonal cell per key press, only onto path/interactive cells.
// A blocked move changes facing without moving.
// E rotates the movable channel directly ahead by 90 degrees clockwise.
public sealed class Keeper
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public Direction Facing { get; private set; }

    public Keeper(int startX, int startY, Direction startFacing)
    {
        X = startX;
        Y = startY;
        Facing = startFacing;
    }

    // Move one cell in the given direction. Returns true if the move succeeded.
    public bool Move(Direction dir, Grid grid)
    {
        // A blocked move still changes facing.
        Facing = dir;

        int nx = X, ny = Y;
        switch (dir)
        {
            case Direction.North: ny--; break;
            case Direction.South: ny++; break;
            case Direction.East:  nx++; break;
            case Direction.West:  nx--; break;
        }

        if (!grid.InBounds(nx, ny)) return false;
        var target = grid[nx, ny];

        // Keeper can walk only on path cells and interactive tiles; walls block.
        bool walkable = target.Type == TileType.Path ||
                        target.Type == TileType.Source ||
                        target.Type == TileType.Bed ||
                        target.IsMovable;

        if (!walkable) return false;

        X = nx;
        Y = ny;
        return true;
    }

    // Turn to face the given direction without moving.
    public void Turn(Direction dir) => Facing = dir;

    // Return the cell directly ahead of the keeper.
    public (int x, int y) Ahead()
    {
        int nx = X, ny = Y;
        switch (Facing)
        {
            case Direction.North: ny--; break;
            case Direction.South: ny++; break;
            case Direction.East:  nx++; break;
            case Direction.West:  nx--; break;
        }
        return (nx, ny);
    }

    // Reset keeper to starting position and facing.
    public void ResetTo(int startX, int startY, Direction startFacing)
    {
        X = startX;
        Y = startY;
        Facing = startFacing;
    }
}

// A recorded action for undo support.
public sealed record KeeperAction(string Kind, int KeeperX, int KeeperY, Direction KeeperFacing,
    int? TileX = null, int? TileY = null, Direction? PortsBefore = null, Direction? PortsAfter = null);