# AGENTS.md

Guidance for AI coding agents (GitHub Copilot agent and others) working in this repository.

## Project overview

**Sokoban** is a 2D, grid-based puzzle game built with Unity. The player pushes boxes onto goal tiles. A level is solved when every box sits on a goal.

- Engine: Unity (use the version in `ProjectSettings/ProjectVersion.txt`; do not upgrade it)
- Language: C# only
- Dimension: 2D (Tilemap, SpriteRenderer, Physics2D only if truly needed)
- Input: Unity Input System (or legacy Input Manager, whichever the project already uses; check before adding code)

## Core game rules (do not break these)

1. The game is **grid-based and turn-based**. Movement happens in whole cells, one step per input.
2. The player can push **at most one box** at a time. A box cannot be pushed into a wall or another box.
3. Boxes are never pulled.
4. A level is complete when all boxes are on goal tiles.
5. **Undo** must restore the exact previous state (player position, all box positions, move count).
6. Game logic must be **deterministic**: same level plus same inputs gives the same result.

## Repository layout

All game-specific content lives under `Assets/_Project/` so it stays separate from third-party packages and Unity-generated folders. Use this structure when adding files; if the real project differs, update this file.

```
Assets/
  _Project/
    Animations/
      Clips/               # .anim files (player walk, box push, win effect)
      Controllers/         # Animator Controllers (.controller)
    Art/
      Sprites/
        Characters/        # Player sprites and sprite sheets
        Environment/       # Walls, floor, goals, boxes
        UI/                # Buttons, icons, panels
      Tiles/               # Tile assets and Tile Palettes
      Materials/
      Fonts/
      VFX/                 # Particle systems, effects
    Audio/
      Music/
      SFX/                 # Move, push, undo, level complete, button click
      Mixers/              # AudioMixer assets (Master, Music, SFX)
    Data/
      Levels/              # Level files (text/JSON) or LevelData ScriptableObjects
      ScriptableObjects/   # Game config, skins, audio libraries
    Prefabs/
      Gameplay/            # Player, Box, Goal, Wall
      UI/
      Managers/
    Scenes/
      MainMenu.unity
      Game.unity
      Bootstrap.unity      # Optional: initial loading scene
    Scripts/
      Core/                # Grid, GameState, move rules, undo (no UnityEngine dependency if possible)
      Gameplay/            # Player, Box, Goal MonoBehaviours
      Levels/              # Level loading, parsing, validation
      Audio/               # AudioManager
      UI/                  # Menus, HUD, level select
      Utils/
      Editor/              # Editor-only tools and custom inspectors
    Settings/              # Input actions, render pipeline, URP 2D assets
    Tests/
      EditMode/            # Pure logic tests
      PlayMode/            # Scene/integration tests
  Plugins/                 # Third-party assets/plugins (do not edit)
  Resources/               # Avoid; use only if runtime loading by name is required
Packages/
ProjectSettings/
```

Folder rules:

- Put new files in the matching folder; do not dump files in the `Assets/` root.
- Keep asset names in `PascalCase` with a type prefix or suffix where helpful (e.g. `Player_Idle.anim`, `SFX_BoxPush.wav`, `Box.prefab`).
- Do not add anything to `Plugins/` or edit third-party code.


## Architecture guidelines

- **Separate logic from presentation.** Keep move validation, push rules, win checks, and undo in plain C# classes (e.g. `GridState`, `MoveResolver`, `UndoStack`). MonoBehaviours should only read input, call the logic, and animate the result.
- Prefer **composition over inheritance**. Avoid deep MonoBehaviour hierarchies.
- Use **ScriptableObjects** or data files for levels and config instead of hardcoding values.
- Avoid singletons unless one already exists and is clearly justified; prefer passing references or using events.
- Use C# events/`UnityEvent` or small interfaces for communication (e.g. `OnLevelCompleted`, `OnMoveMade`) rather than `FindObjectOfType` or `GameObject.Find`.
- **Animations** are purely visual. Game state updates immediately when a move resolves; animations (tweens or Animator) follow and must never change or delay the logic. Input should be queued or ignored while a move animation plays, not allowed to desync state.
- **Audio** is triggered through a single audio service/manager (e.g. `AudioManager`) in response to game events such as `OnMoveMade`, `OnBoxPushed`, `OnUndo`, `OnLevelCompleted`. Gameplay scripts should not hold `AudioSource` references directly. Route sound through the `AudioMixer` groups (Master, Music, SFX) so volume settings work.
- Do not use physics for movement. Positions come from grid coordinates (`Vector2Int`) converted to world positions.

## Level format

Levels use the standard Sokoban symbols unless the project defines otherwise:

| Symbol | Meaning |
|--------|---------|
| `#` | Wall |
| ` ` (space) | Floor |
| `@` | Player |
| `+` | Player on goal |
| `$` | Box |
| `*` | Box on goal |
| `.` | Goal |

When adding or editing levels, validate that the number of boxes equals the number of goals, there is exactly one player, and the level is enclosed by walls.

## Coding conventions

- Follow standard C# naming: `PascalCase` for types, methods, properties; `camelCase` for locals and parameters; `_camelCase` for private fields.
- Use `[SerializeField] private` for inspector-exposed fields instead of `public` fields.
- One top-level class per file; the file name matches the class name.
- Use `Vector2Int` for grid coordinates, never `Vector3` or floats for logic.
- Cache component references in `Awake`/`Start`; never call `GetComponent` or `Find*` in `Update`.
- Avoid per-frame allocations (no `new` collections or LINQ in `Update`).
- Add XML doc comments to public APIs in `Core/`.
- Namespaces: use a root namespace such as `Sokoban.*`, mirroring folder structure.
- Remove unused `using` statements and dead code; no stray `Debug.Log` left in committed code.

## Unity-specific rules

- **Never delete or rename a file without its `.meta` file**, and never hand-edit `.meta` GUIDs. Move/rename files in a way that preserves the meta file.
- Do **not** hand-edit `.unity`, `.prefab`, or `.asset` YAML files unless there is no alternative. Prefer changing behavior in code or via editor scripts. If YAML must be edited, make minimal, targeted changes.
- Do not commit anything from `Library/`, `Temp/`, `Logs/`, `obj/`, `UserSettings/`, or generated `.csproj`/`.sln` files.
- Do not add new packages or change `Packages/manifest.json` without asking.
- Put editor-only code in an `Editor/` folder or behind `#if UNITY_EDITOR`.
- Use Assembly Definitions (`.asmdef`) as already set up; do not break their references.

## Build, run, and test

The Unity Editor is required for most tasks; the agent usually cannot open it. Prefer changes that can be verified with tests.

Run tests from the command line (replace the path and version as needed):

```bash
# Edit Mode tests
Unity -batchmode -projectPath . -runTests -testPlatform EditMode -testResults results-edit.xml -quit

# Play Mode tests
Unity -batchmode -projectPath . -runTests -testPlatform PlayMode -testResults results-play.xml -quit
```

Testing expectations:

- New logic in `Core/` needs **Edit Mode unit tests** (NUnit via Unity Test Framework).
- Cover at minimum: normal move, blocked by wall, push box, box blocked by wall/box, win detection, and undo.
- Bug fixes should include a regression test where practical.
- Test names: `MethodName_Scenario_ExpectedResult`.

## Pull request guidelines

- Keep changes small and focused on one feature or fix.
- Describe what changed and why; mention any scene/prefab changes explicitly.
- Do not mix refactors with behavior changes.
- Make sure the project compiles with no new warnings or errors before finishing.

## Do

- Reuse existing helpers and patterns before creating new ones.
- Ask for clarification when a requirement is ambiguous (e.g. art, level design, UX).
- Keep gameplay logic testable without entering Play Mode.

## Don't

- Don't add third-party assets, plugins, or paid packages.
- Don't change project settings (input, physics layers, quality, build settings) unless asked.
- Don't introduce real-time or physics-based movement; this is a grid puzzle.
- Don't break save data or level file compatibility without a migration path.
- Don't commit secrets, API keys, or local machine paths.
