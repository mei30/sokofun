# Technical Architecture

**Status:** ✅ Complete  
**Phase:** 4 of 7  
**Depends on:** discovery.md ✅, requirements.md ✅, game-design.md ✅

---

## What Is Technical Architecture (in this context)?

Architecture defines *how* we build what we've designed — the structure of the codebase, the Unity scene layout, how systems communicate, and which tools and patterns we use. Good architecture makes the game easy to build, test, and debug. Over-engineered architecture wastes time on patterns we'll never need.

Our guiding principle: **just enough structure to ship cleanly.**

---

## Areas

1. [Scene Structure](#1-scene-structure)
2. [Core Systems](#2-core-systems)
3. [Data & Level Loading](#3-data--level-loading)
4. [Save System](#4-save-system)
5. [Animation Approach](#5-animation-approach)
6. [Input System](#6-input-system)
7. [UI Architecture](#7-ui-architecture)
8. [Audio Architecture](#8-audio-architecture)
9. [Dependency Map](#9-dependency-map)

---

## 1. Scene Structure

**Status:** ✅ Confirmed

| Scene | Responsibility |
|-------|---------------|
| `Bootstrap` | Entry point; initializes persistent managers (AudioManager, SaveManager); loads MainMenu immediately |
| `MainMenu` | Main Menu, Level Select, Settings, Credits screens — all as UI panels within one scene |
| `Game` | Active gameplay — grid rendering, player, boxes, HUD, win detection |

**Rules:**
- `Bootstrap` initializes `AudioManager` and `SaveManager`, then loads `MainMenu` in single mode
- `MainMenu` and `Game` replace one another in single mode; the service root objects persist with `DontDestroyOnLoad`
- All 150 levels are loaded within the single `Game` scene by swapping level data — no per-level scenes

---

## 2. Core Systems

**Status:** ✅ Confirmed

### Logic Layer *(pure C#, no UnityEngine — fully unit-testable)*

| Class | Responsibility |
|-------|---------------|
| `LevelDefinition` | Immutable board topology: dimensions, walls, goals, and initial player/box positions |
| `GridState` | Runtime positions and move/push counters; contains no Unity types |
| `MoveResolver` | Resolves one cardinal direction against a definition and state; returns a move result or rejects it without mutation |
| `UndoStack` | Stores complete prior `GridState` snapshots so undo restores positions and both counters exactly |
| `LevelParser` | Parses standard Sokoban text into a validated `LevelDefinition`; reports malformed levels as data errors |
| `WinChecker` | Returns true when every box occupies a goal |

### Presentation Layer *(MonoBehaviours — Unity-dependent)*

| Class | Responsibility |
|-------|---------------|
| `GameController` | Owns the active definition/state/undo history; coordinates accepted moves, undo, restart, win, and view updates |
| `GridRenderer` | Builds the board and entity views from a definition and initial state; destroys/rebuilds on level change |
| `PlayerView` / `BoxView` | Render entities and perform visual-only movement between grid cells |
| `CameraFitter` | Fits the orthographic camera to board dimensions and configured padding on level load or viewport resize |
| `GameInput` | Converts Input System actions and HUD callbacks into move/undo/restart requests; does not implement rules |
| `GameHud` | Displays level and counters; raises UI events for undo, restart, menu, and D-pad actions |

### Services *(persistent — live in Bootstrap scene)*

| Class | Responsibility |
|-------|---------------|
| `AudioManager` | Plays music/SFX through Master, Music, and SFX mixer groups; exposes event-oriented methods |
| `SaveManager` | Reads/writes local progress, best move scores, and audio settings |

**Namespace:** `Sokoban.*` mirroring folder structure (e.g. `Sokoban.Core`, `Sokoban.Gameplay`, `Sokoban.Audio`)

---

## 3. Data & Level Loading

**Status:** ✅ Confirmed

| Asset | Description |
|-------|-------------|
| Level text (`TextAsset`) | One standard-notation `.txt` file per level; this is the source format required by R4.2 |
| `LevelCatalog` (ScriptableObject) | Ordered list of the 150 text asset references; `GameController` selects by index |

**Loading flow:**
1. `GameController` receives a level index (0–49)
2. It reads `LevelCatalog.levels[index]` to get the level text asset
3. `LevelParser` converts the text into a validated `LevelDefinition`
4. `GameController` creates the initial `GridState`; `GridRenderer` builds the scene from the definition and state

**Location:** `Assets/_Project/Data/Levels/` for text files; `Assets/_Project/Data/` for the catalog asset

**Advantage:** Levels stay human-readable and inspectable; an explicit catalog preserves original order without runtime file-path lookup.

---

## 4. Save System

**Status:** ✅ Confirmed

- Use Unity `PlayerPrefs` for this small, local-only release; no account, cloud sync, or save-file migration system is planned.
- Store furthest unlocked level (1-based, initially 1), each level's best move count, and music/SFX volume (0–1).
- Best score is the lowest move count recorded for a completed level. Push count is displayed for the current run but is not a score requirement and is not persisted.
- `SaveManager` is created in `Bootstrap`, survives scene loads, validates/clamps values on read, and exposes typed methods rather than raw keys.
- Save progress when a level is completed and when leaving gameplay; save volume when settings change. Call `PlayerPrefs.Save()` at these checkpoints, not every move.
- Advancing from a completed level updates the furthest unlocked level, capped at level 150. Completing level 150 records completion and leads to the congratulations state.

## 5. Animation Approach

**Status:** ✅ Confirmed

- Use short coroutines in `PlayerView` and `BoxView` to interpolate world positions over the specified 150 ms. No tween package is required.
- The core move is resolved and committed immediately; the views animate from the previous positions to the returned positions. Box and player animations run simultaneously.
- `GameController` locks gameplay input until all move animations finish. Undo/restart/level change cancel or finish active visual routines and then render the authoritative logic state, so visuals cannot alter game rules.
- Invalid moves leave state and counters unchanged; the player view may play the specified subtle 100 ms shake.
- Restart and initial level load place views directly at their cells. Win UI appears after the accepted final move has finished animating.

---

## 6. Input System

**Status:** ✅ Confirmed

- Use the project's installed Unity Input System package (1.14.2) and existing `Assets/InputSystem_Actions.inputactions` asset; do not add a package.
- Add/maintain gameplay actions for cardinal movement, undo, and restart. Bind arrows/WASD and Z or Ctrl+Z / R on keyboard; D-pad UI buttons call the same `GameInput` methods on Android.
- Sample one cardinal direction per performed action. Ignore diagonals and input while a move animation is active; do not queue held/repeated input, keeping one accepted step per input.
- Unity UI uses the Input System UI module for buttons and navigation. Android movement is through on-screen D-pad buttons, not swipe detection.
- `GameInput` is enabled only while gameplay is active and unsubscribes/disables actions on scene exit.

---

## 7. UI Architecture

**Status:** ✅ Confirmed

- Use Unity UI (uGUI, already included) with Canvas Scaler set to scale with screen size, anchors, layout groups, and safe-area-aware margins. Android defaults to portrait; desktop supports resizable windows.
- Keep menu, level select, settings, credits, gameplay HUD, level-complete, and congratulations panels as scene UI, with `MainMenu` and `Game` scene responsibilities as defined above.
- UI sends intent through events/callbacks to controllers; it does not directly mutate `GridState`, save keys, or entity transforms.
- `GameHud` renders level number, move/push counts, undo/restart/menu controls, and D-pad. The level-complete panel reads current moves and saved best score and offers next level / level select.
- Settings UI reads and updates `SaveManager` volume values; level select receives the furthest unlocked level and disables later entries.
- Keep transitions simple: a short UI fade/slide (at most 1 second) between levels; no added UI framework.

---

## 8. Audio Architecture

**Status:** ✅ Confirmed

- One persistent `AudioManager` in `Bootstrap` owns AudioSources and an AudioMixer with Master, Music, and SFX groups.
- Assign the small set of music and sound clips as serialized references on `AudioManager`; no separate library asset, runtime asset-name lookup, or direct AudioSource references in gameplay scripts.
- `GameController` reports accepted move, push, undo, invalid move, and level-complete events to the audio service. Music loops in gameplay; settings control Music and SFX group volume.
- Store normalized volume settings through `SaveManager` and apply them on startup and when changed. All shipped audio must have license/attribution recorded for Credits.

---

## 9. Dependency Map

**Status:** ✅ Confirmed

```text
LevelCatalog ──references──> Level text TextAssets ──> LevelParser ──> LevelDefinition
                                                        │
GameInput ──requests──> GameController <──> MoveResolver / GridState / UndoStack / WinChecker
                              │
                              ├──> GridRenderer ──> PlayerView / BoxView
                              ├──> GameHud / level-complete UI
                              ├──> AudioManager ──> AudioMixer
                              └──> SaveManager ──> PlayerPrefs

Bootstrap owns AudioManager and SaveManager across MainMenu and Game scene loads.
Core logic has no dependency on UnityEngine, views, UI, audio, or persistence.
```

**Level data format:** Requirements R4.2 confirm plain text files as the source format. The ordered `LevelCatalog` references those text assets; the parser converts selected text into a validated `LevelDefinition`.

**Assembly boundaries:** Keep the pure logic in the existing Core assembly (or a Core assembly definition if one is established); presentation, UI, audio, and Unity asset loading depend on Core. Core must not reference Unity-facing assemblies. Add no assembly definitions unless needed by the repository's existing setup.

---

## Confirmed Architecture Constraints

| # | Constraint | Source |
|---|------------|--------|
| C1 | Levels use standard Sokoban notation in text files | requirements.md R4.2 |
| C2 | The game uses the Unity Input System for keyboard and touch controls | requirements.md R1.4–R1.5; game-design.md §3 |
| C3 | Movement is grid-based and deterministic; undo restores the previous state and move count | Repository AGENTS.md; requirements.md R3.1 |
| C4 | No package changes without approval | Repository AGENTS.md |

## Approved Architecture Decisions

| # | Decision | Rationale | Date |
|---|----------|-----------|------|
| A1 | Use `PlayerPrefs` for local progress, best move counts, and audio settings | The release has no account or cloud-save requirement | 2026-11-27 |
| A2 | Reference the 150 level text assets from one ordered `LevelCatalog` ScriptableObject | Preserves text files as the source format and makes selected source order explicit | 2026-12-18 |
| A3 | Use built-in coroutines for movement animation; do not add a tween package | Meets the 150 ms animation design without adding dependencies | 2026-11-27 |
| A4 | Use uGUI for responsive menus and the gameplay HUD | Already included and supports planned touch and desktop UI | 2026-11-27 |
| A5 | Route music and SFX through separate AudioMixer groups owned by one persistent `AudioManager` | Supports independent volume controls and centralizes playback | 2026-11-27 |
| A6 | Include move and push counts in runtime state and undo snapshots | Ensures undo restores the complete previous run state | 2026-11-27 |
| A7 | Load `MainMenu` and `Game` in single mode; keep `AudioManager` and `SaveManager` alive with `DontDestroyOnLoad` | Keeps the scene flow simple while persistent services remain available | 2026-11-27 |
