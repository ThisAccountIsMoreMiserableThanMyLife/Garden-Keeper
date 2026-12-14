namespace CanalKeeper;

// All game numbers live here. Units: pixels and seconds. Y points down.
// Platformer values retained for compatibility; new grid values below.
public static class Tuning
{
    // Platformer physics (retained, unused by this slice)
    public const float MoveSpeed = 220f;   // pixels per second
    public const float Gravity = 1800f;    // pixels per second, per second
    public const float JumpSpeed = 588f;   // pixels per second, upwards

    // Grid and canvas (Canal Keeper Level 1 slice)
    public const int GridWidth = 10;       // cells, x = 1..10 left to right
    public const int GridHeight = 8;       // cells, y = 1..8 top to bottom
    public const int TileSize = 135;       // pixels (1080 / 8 = 135, grid fills height)
    public const int CanvasWidth = 1920;   // logical canvas width
    public const int CanvasHeight = 1080;  // logical canvas height
    public const int GridOffsetX = (CanvasWidth - GridWidth * TileSize) / 2;  // side borders
    public const int GridOffsetY = 0;      // grid fills height, no top/bottom border
}
