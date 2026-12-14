# Canal Keeper

Top-down grid puzzle game for Windows PC, built with C# and MonoGame (DesktopGL), .NET 10.

## Project origin

This repository was originally "Lantern Hollow" (a 2D platformer prototype). It has been adapted
for **Canal Keeper**, a Level 1 vertical slice of a canal-watering puzzle game. The existing
project structure was preserved where practical; no files were deleted or replaced to fit a
preferred template.

## Specification sources

- **Instructions.pdf** — working direction, constraints, controls, quality criteria.
- **Sources.pdf** — project brief (A), reference evidence (B), design notes including draft
  layouts and abstract checks (C). Level 1 layout is specified in Sources C.3.

## Build and run

```bash
# Build (warnings are errors)
dotnet build -warnaserror

# Run the game (Windows, DesktopGL)
dotnet run --project Platforms/DesktopGL

# Run automated tests
dotnet test
```

## Controls

| Key | Action |
|-----|--------|
| Arrow keys / WASD | Move one orthogonal cell (keeper walks only on path cells; blocked move changes facing only) |
| E | Rotate the movable channel directly ahead by 90° clockwise |
| Z | Undo the latest movement, turn or interaction |
| R | Reset the level |
| Escape | Exit the game |

## Project structure

```
Source/
  Game1.cs      Game loop, input handling, drawing
  Tuning.cs     All game numbers (pixels and seconds, Y points down)
  Tile.cs       Tile types, ports, orientation, water/leak state
  Grid.cs       10×8 grid, Level 1 layout, tile access
  Water.cs      Flood-fill connectivity, leak detection, bed-supplied check
  Keeper.cs     Keeper position, facing, movement, action history
  Level1.cs     Game state controller, win condition, undo/reset
Tests/
  Level1Tests.cs xUnit tests for water propagation, leaks, undo, reset
Content/Assets/  Raw art and sound (registered in Content/Builder/Builder.cs)
Platforms/DesktopGL/ Entry point only (no game logic)
```

## Placeholders

All visuals are simple geometric placeholders (coloured squares, port markers, text labels).
Tile states are communicated by colour **and** shape/symbol/text — never by colour alone.
No finished art or audio is used. No content pipeline assets are registered for this slice.

## Starting point

The game begins on Level 1 only. The grid is a fixed 10×8 overhead view on a 1920×1080 logical
canvas. The Level 1 draft layout (source, outlet, elbow orientation, bed inlet, keeper position
and facing) follows Sources C.3. Complete Level 1 by supplying the bed with water and eliminating
all leaks.

## Constraints

- C#, MonoGame 3.8, DesktopGL (Windows), .NET 10
- No menus, no save system, no multiplayer
- No later-level content beyond this Level 1 slice
- UK English in documentation and comments


