# Canal Keeper
Top-down grid puzzle. MonoGame 3.8, DesktopGL (Windows), .NET 10, C#.

## Commands
- Build: dotnet build -warnaserror
- Test:  dotnet test
- Run:   dotnet run --project Platforms/DesktopGL

## Map
- Source/Game1.cs      game loop, input handling, drawing
- Source/Tuning.cs     all game numbers (pixels and seconds, Y points down)
- Source/Tile.cs       tile types, ports, orientation, water state
- Source/Grid.cs       10x8 grid, Level 1 layout, tile access
- Source/Water.cs      flood-fill connectivity, leak detection, bed supply
- Source/Keeper.cs     keeper position, facing, movement, action history
- Source/Level1.cs     game state controller, win condition, undo/reset
- Tests/               xUnit tests, run with dotnet test
- Content/Assets/      raw art and sound; register each file in Content/Builder/Builder.cs
- Platforms/DesktopGL/ entry point only, no game logic

## Rules
- All game numbers live in Source/Tuning.cs.
- Never edit a test to make it pass.
- Keep changes small. Touch only files named in the task. Ask before adding a package.
- After every change: build, then test.
- UK English in documentation and comments.
- Gameplay rules: arrows/WASD move one cell (path cells only; blocked move turns keeper); E rotates movable channel ahead 90° clockwise; Z undoes latest action; R resets level; complete when bed is supplied and no leaks.

## Not now
No menus, no save system, no multiplayer. No later-level content beyond Level 1 slice.
