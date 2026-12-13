# MonoGame Component Engine + Skyline Premier

A reusable 3D game engine library written in C# on top of [MonoGame](https://www.monogame.net/), plus **Skyline Premier**, a city-builder game built with it.

The engine follows a Unity-style entity-component model: games create `GameObject`s, attach components to them, and the engine forwards update and draw calls through the component tree. It was built from scratch for ASU's CPI 311 Game Engine Development course (Fall 2024), where each lab added a new engine system and the final project shipped a complete game on top of the result.

<!-- Add a screenshot or GIF of Skyline Premier here. One image at the top does more than any paragraph. -->

## Engine features

- **Entity-component core**
  - `GameObject` and `Component` model with lifecycle hooks
  - `IUpdateable`, `IRenderable`, and `IDrawable` contracts
  - Generic add/get component access
- **Rendering**
  - Model rendering with a custom `Material` system
  - Shader effect plus lighting parameters, with a BasicEffect fallback
  - Heightmap `TerrainRenderer`
  - `Camera` with view and projection
  - Point lights
  - 2D sprites
- **Physics**
  - `Transform` for position, rotation, scale, and world matrix
  - `Rigidbody` with velocity and force integration
  - Box and sphere colliders
- **GUI toolkit**
  - `GUIElement` base with hover and click state and event callbacks
  - `Button`, `CheckBox`, and `Slider` controls
- **AI**
  - A* pathfinding over a grid
  - `AStarSearch` and `AStarNode`
- **Animation**
  - Sprite-sheet animation: `Animation` slices a sheet into frame rows with timed playback
  - State-keyed `AnimationManager<TKey>` for switching between idle, walk, and run style states
- **Managers**
  - `InputManager`: keyboard and mouse with pressed/released edge detection
  - `ScreenManager`: resolution and fullscreen setup
  - `Time`: delta and total time

The engine builds to `GameEngine.dll`. A game references the DLL, subclasses MonoGame's `Game`, sets up the screen and managers, then builds its world out of GameObjects and components.

## Skyline Premier

The final project: a city-builder where the player buys and places buildings, manages currency over in-game days, and moves between menu, play, pause, and help scenes. It exercises most of the engine. The GUI toolkit drives the menus and HUD, and the renderer draws the 3D city with a custom HLSL shader.

Scene management and audio were built at the game level:

- Scene management uses a scene dictionary with a history stack.
- Audio covers sound effects, a multi-track soundtrack, and volume controls.

## Repository layout

| Folder | What it is |
| --- | --- |
| `GameEngine/` | The engine library (builds `GameEngine.dll`) |
| `Skyline-Premier/` | Final game built on the engine |

## Building

Requires Visual Studio 2022 and the .NET 6 SDK (Windows). Open the solution file, set `Skyline-Premier` as the startup project, and run. MonoGame 3.8.1 (WindowsDX) restores from NuGet.

## Tech

C# · MonoGame 3.8.1 · .NET 6 · HLSL

## What I learned

Building the engine system by system made the tradeoffs concrete: how a component model keeps game code decoupled from engine code, why input needs previous-frame state for clean button presses, and how much of a "game engine" is really managers and plumbing around a render loop. Skyline Premier was the proof that the pieces composed. The game code mostly wires components and GUI callbacks together instead of reaching into engine internals.
