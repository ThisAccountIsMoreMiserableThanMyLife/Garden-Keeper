using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CanalKeeper;

public class Game1 : Microsoft.Xna.Framework.Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Level1 _level = null!;
    private SpriteFont _font = null!;
    private KeyboardState _prevKeyboard;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        _graphics.PreferredBackBufferWidth = Tuning.CanvasWidth;
        _graphics.PreferredBackBufferHeight = Tuning.CanvasHeight;
        _graphics.ApplyChanges();
    }

    protected override void Initialize()
    {
        _level = new Level1();
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _font = Content.Load<SpriteFont>("DefaultFont");
    }

    protected override void Update(GameTime gameTime)
    {
#if !__IOS__
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
#endif
        HandleInput();
        base.Update(gameTime);
    }

    private void HandleInput()
    {
        var keyboard = Keyboard.GetState();
        if (WasKeyPressed(Keys.Z, _prevKeyboard, keyboard)) _level.Undo();
        if (WasKeyPressed(Keys.R, _prevKeyboard, keyboard)) _level.Reset();
        if (WasKeyPressed(Keys.E, _prevKeyboard, keyboard)) _level.Interact();
        if (WasKeyPressed(Keys.Up, _prevKeyboard, keyboard) || WasKeyPressed(Keys.W, _prevKeyboard, keyboard))
            _level.Move(Direction.North);
        if (WasKeyPressed(Keys.Down, _prevKeyboard, keyboard) || WasKeyPressed(Keys.S, _prevKeyboard, keyboard))
            _level.Move(Direction.South);
        if (WasKeyPressed(Keys.Left, _prevKeyboard, keyboard) || WasKeyPressed(Keys.A, _prevKeyboard, keyboard))
            _level.Move(Direction.West);
        if (WasKeyPressed(Keys.Right, _prevKeyboard, keyboard) || WasKeyPressed(Keys.D, _prevKeyboard, keyboard))
            _level.Move(Direction.East);
        _prevKeyboard = keyboard;
    }

    private static bool WasKeyPressed(Keys key, KeyboardState prev, KeyboardState curr) =>
        curr.IsKeyDown(key) && !prev.IsKeyDown(key);

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        DrawGrid();
        DrawKeeper();
        DrawUI();
        _spriteBatch.End();
        base.Draw(gameTime);
    }

    private void DrawGrid()
    {
        for (int y = 1; y <= Tuning.GridHeight; y++)
        for (int x = 1; x <= Tuning.GridWidth; x++)
            DrawTile(_level.Grid[x, y]);

        var ahead = _level.TileAhead;
        if (ahead is not null && _level.Grid.InBounds(ahead.X, ahead.Y))
        {
            var rect = new Rectangle(
                Tuning.GridOffsetX + (ahead.X - 1) * Tuning.TileSize,
                Tuning.GridOffsetY + (ahead.Y - 1) * Tuning.TileSize,
                Tuning.TileSize, Tuning.TileSize);
            DrawRectOutline(rect, Color.Yellow, 3);
        }
    }

    private void DrawTile(Tile t)
    {
        var rect = new Rectangle(
            Tuning.GridOffsetX + (t.X - 1) * Tuning.TileSize,
            Tuning.GridOffsetY + (t.Y - 1) * Tuning.TileSize,
            Tuning.TileSize, Tuning.TileSize);
        Color baseColour = t.Type switch
        {
            TileType.Empty => Color.DarkSlateGray,
            TileType.Path => Color.SlateGray,
            TileType.Source => Color.Gold,
            TileType.Outlet => Color.Orange,
            TileType.Bed => Color.SeaGreen,
            TileType.Wall => Color.DimGray,
            _ => Color.Black,
        };
        if (t.IsWet) baseColour = Color.Lerp(baseColour, Color.LightBlue, 0.5f);
        if (t.HasLeak) baseColour = Color.Red;
        DrawRect(rect, baseColour);
        DrawPorts(t);
        string label = t.Type switch
        {
            TileType.Source => "S",
            TileType.Bed => "B",
            TileType.Wall => "W",
            TileType.Outlet => "O",
            _ => t.IsMovable ? "C" : ".",
        };
        DrawText(label, rect, Color.Black);
        if (t.HasLeak) DrawText("!", rect, Color.White);
    }

    private void DrawPorts(Tile t)
    {
        var cx = Tuning.GridOffsetX + (t.X - 1) * Tuning.TileSize + Tuning.TileSize / 2;
        var cy = Tuning.GridOffsetY + (t.Y - 1) * Tuning.TileSize + Tuning.TileSize / 2;
        if (t.HasPort(Direction.North))
            DrawRect(new Rectangle(cx - 3, Tuning.GridOffsetY + (t.Y - 1) * Tuning.TileSize + 3, 6, 6), Color.Black);
        if (t.HasPort(Direction.South))
            DrawRect(new Rectangle(cx - 3, Tuning.GridOffsetY + t.Y * Tuning.TileSize - 9, 6, 6), Color.Black);
        if (t.HasPort(Direction.West))
            DrawRect(new Rectangle(Tuning.GridOffsetX + (t.X - 1) * Tuning.TileSize + 3, cy - 3, 6, 6), Color.Black);
        if (t.HasPort(Direction.East))
            DrawRect(new Rectangle(Tuning.GridOffsetX + t.X * Tuning.TileSize - 9, cy - 3, 6, 6), Color.Black);
    }

    private void DrawKeeper()
    {
        var rect = new Rectangle(
            Tuning.GridOffsetX + (_level.Keeper.X - 1) * Tuning.TileSize,
            Tuning.GridOffsetY + (_level.Keeper.Y - 1) * Tuning.TileSize,
            Tuning.TileSize, Tuning.TileSize);
        var centre = new Vector2(rect.Center.X, rect.Center.Y);
        DrawCircle(centre, Tuning.TileSize / 3, Color.DodgerBlue);
        var facingOffset = _level.Keeper.Facing switch
        {
            Direction.North => new Vector2(0, -Tuning.TileSize / 4),
            Direction.South => new Vector2(0, Tuning.TileSize / 4),
            Direction.East => new Vector2(Tuning.TileSize / 4, 0),
            Direction.West => new Vector2(-Tuning.TileSize / 4, 0),
            _ => Vector2.Zero,
        };
        DrawCircle(centre + facingOffset, 5, Color.Yellow);
        DrawText("K", rect, Color.White);
    }

    private void DrawUI()
    {
        string status = _level.IsComplete
            ? "LEVEL COMPLETE - Bed supplied, no leaks!"
            : _level.WaterState.AnyLeak
                ? "LEAK DETECTED - fix unmatched ports"
                : _level.WaterState.AllBedsSupplied
                    ? "Bed supplied - check for leaks"
                    : "Bed not supplied";
        DrawText(status, new Rectangle(20, 20, 900, 40), Color.Black, 0.6f);
        string controls = "Arrows/WASD: move   E: rotate ahead   Z: undo   R: reset   Escape: exit";
        DrawText(controls, new Rectangle(20, Tuning.CanvasHeight - 40, 1100, 30), Color.Black, 0.5f);
        var ahead = _level.TileAhead;
        string action = ahead is null || !ahead.IsMovable
            ? "No rotatable tile ahead"
            : "E: rotate channel ahead";
        DrawText(action, new Rectangle(20, 60, 500, 30), Color.Black, 0.5f);
    }

    private void DrawRect(Rectangle rect, Color color)
    {
        var tex = new Texture2D(GraphicsDevice, 1, 1);
        tex.SetData(new[] { color });
        _spriteBatch.Draw(tex, rect, Color.White);
        tex.Dispose();
    }

    private void DrawRectOutline(Rectangle rect, Color color, float thickness)
    {
        var tex = new Texture2D(GraphicsDevice, 1, 1);
        tex.SetData(new[] { color });
        _spriteBatch.Draw(tex, new Rectangle(rect.Left, rect.Top, rect.Width, (int)thickness), Color.White);
        _spriteBatch.Draw(tex, new Rectangle(rect.Left, rect.Bottom - (int)thickness, rect.Width, (int)thickness), Color.White);
        _spriteBatch.Draw(tex, new Rectangle(rect.Left, rect.Top, (int)thickness, rect.Height), Color.White);
        _spriteBatch.Draw(tex, new Rectangle(rect.Right - (int)thickness, rect.Top, (int)thickness, rect.Height), Color.White);
        tex.Dispose();
    }

    private void DrawCircle(Vector2 centre, float radius, Color color)
    {
        var tex = new Texture2D(GraphicsDevice, 1, 1);
        tex.SetData(new[] { color });
        var rect = new Rectangle((int)(centre.X - radius), (int)(centre.Y - radius),
            (int)(radius * 2), (int)(radius * 2));
        _spriteBatch.Draw(tex, rect, color);
        tex.Dispose();
    }

    private void DrawText(string text, Rectangle rect, Color color, float scale = 1f)
    {
        if (_font == null) return;
        var size = _font.MeasureString(text) * scale;
        var pos = new Vector2(rect.X + (rect.Width - size.X) / 2, rect.Y + (rect.Height - size.Y) / 2);
        _spriteBatch.DrawString(_font, text, pos, color, 0, Vector2.Zero, scale, SpriteEffects.None, 0);
    }
}
