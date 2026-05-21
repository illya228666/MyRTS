# MyRTS Architecture

This is the architecture entry point for the MyRTS Godot project.

## Current Slice

The project currently implements the smallest playable RTS foundation:

- a Godot 4.6 Mono project;
- a rendered isometric square field;
- one controllable unit;
- direct click-to-move behavior.

## Layer Overview

- Application layer: scene entry points and input routing.
- World layer: map/grid presentation and world coordinate helpers.
- Unit layer: unit runtime state and movement behavior.
- Scene layer: Godot node composition.
- Resource/asset layer: reusable data and visual files.

Read `architecture/layers.md` for ownership rules and `architecture/first-playable-slice.md` for the current implementation details.
