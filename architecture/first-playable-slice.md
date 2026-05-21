# First Playable Slice

## Behavior

The main scene displays a small isometric field and one unit. A left or right mouse click inside the field sets the unit movement target to the exact clicked world position.

## Movement

Movement is direct point-to-point movement. There is no pathfinding, collision avoidance, unit selection, or command queue yet.

`UnitMover` owns the target, movement speed, arrival threshold, and step calculation. `Unit` owns the visible character body and delegates movement math to `UnitMover`.

## Extension Direction

Future RTS features should be introduced as separate systems:

- selection should create an explicit selected-unit model;
- commands should become command objects or services;
- pathfinding should replace direct movement behind the unit movement interface;
- map data should move from drawn placeholder grid data into resources;
- unit definitions should become resources rather than hardcoded exported defaults.
