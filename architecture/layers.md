# Architecture Layers

## Application Layer

The application layer coordinates high-level scene behavior. It may route input and issue commands, but it should not own low-level gameplay algorithms.

Current owner: `Main`.

## World Layer

The world layer owns map and grid concepts. It is responsible for field rendering, coordinate conversion, and future map data integration.

Current owner: `IsoGridField`.

## Unit Layer

The unit layer owns runtime unit behavior. Unit movement is delegated to `UnitMover` so future systems can replace direct movement with pathfinding without rewriting scene input.

Current owners: `Unit`, `UnitMover`.

## Scene Layer

Scenes compose Godot nodes and wire scripts together. They should stay thin and avoid becoming the source of gameplay rules.

Current entry scene: `scenes/Main.tscn`.

## Asset And Resource Layer

Assets are raw or authored files. Resources are Godot data files. Gameplay code should reference them through clear exported fields or resource definitions as the project grows.
