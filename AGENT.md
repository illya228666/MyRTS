# MyRTS Agent Rules

This project is a Godot 4.6 Mono RTS prototype. Keep the codebase small, explicit, and easy to grow.

## Project Organization

- `assets/` contains source visual/audio assets only.
- `assets/graphics/` contains graphics and visual placeholders.
- `resources/` contains Godot resources such as `.tres` files and data definitions.
- `scenes/` contains `.tscn` files and scene composition.
- `src/` contains C# gameplay, presentation, and application logic.
- `architecture/` contains architecture documentation. Update it when adding or changing a layer.

## Engineering Rules

- Use C# and Godot typed APIs for gameplay code.
- Keep scene composition separate from gameplay logic.
- Prefer small classes with clear ownership over global manager objects.
- Preserve object-oriented boundaries: units own unit state, movement code owns movement behavior, world code owns world/grid behavior.
- Do not put gameplay rules directly into scenes when a reusable class or component is more appropriate.
- Do not mix imported assets, runtime resources, and source code in the same folder.
- Keep the first implementation simple, but leave clear extension points for future RTS systems.

## Documentation Rules

- `architecture/main.md` is the entry point for humans and AI models.
- Add or update architecture markdown files when introducing a new layer, system, or major rule.
- Documentation should explain intent, ownership, and extension direction, not just list files.
