# Task Breakdown

**Status:** ✅ Complete — approved  
**Phase:** 6 of 7  
**Depends on:** Approved milestone-plan.md  
**Planning date:** 2026-11-27
**Approval date:** 2026-11-27

---

## Purpose and boundaries

This breakdown turns each approved milestone into implementation-sized tasks. Every task has a completion check and explicit dependencies. Estimates are omitted until the solo developer reviews task sizes. These are planned tasks only; no implementation work is included in this document.

Task IDs use `T<milestone>.<number>`. A task is complete only when its acceptance criteria pass and its resulting evidence is recorded (test result, build, asset, or checklist as applicable).

## M0 — Project foundation

### T0.1 — Establish project-specific folder structure

**Depends on:** None  
**Covers:** Repository organization, architecture layout

- Create only the required `Assets/_Project/` folders following AGENTS.md; keep third-party and generated folders untouched.
- Confirm each new Unity asset has its generated `.meta` file and names follow project conventions.
- Preserve the starter scene and its `.meta` until the replacement scenes are in use.

### T0.2 — Create the three scene shells and service ownership

**Depends on:** T0.1  
**Covers:** R5.1, R5.3; architecture scene structure

- Create Bootstrap, MainMenu, and Game scenes with the approved responsibilities.
- Bootstrap creates exactly one persistent AudioManager and SaveManager, then loads MainMenu in single mode.
- MainMenu and Game can replace each other in single mode without duplicate persistent services.
- Scenes contain no gameplay logic in serialized scene data beyond their planned view/controller references.

### T0.3 — Add approved scenes to the build configuration

**Depends on:** T0.2  
**Covers:** Startup/build foundation

- Bootstrap is the startup scene and all required scenes are available to the build.
- A development build launches Bootstrap and reaches MainMenu.
- **Approval gate:** Repository AGENTS.md prohibits changing Build Settings unless asked. Get the user's explicit approval before editing the build scene list; do not work around this by editing serialized settings files.

## M1 — Deterministic Sokoban logic

### T1.1 — Define level and runtime state types

**Depends on:** T0.1  
**Covers:** R2.1–R2.8, R3.1, R3.4–R3.5

- Define a Unity-independent LevelDefinition for dimensions, walls, goals, and initial positions.
- Define GridState for current player/box positions and move/push counts; logic coordinates use Vector2Int-equivalent integer pairs.
- State creation rejects invalid entity counts, duplicate occupancy, and entities outside the traversable board.

### T1.2 — Implement level text parsing and validation

**Depends on:** T1.1  
**Covers:** R4.1–R4.2

- Parse `#`, space, `@`, `+`, `$`, `*`, and `.` according to the approved notation.
- Return a LevelDefinition with the correct floor, wall, goal, player, and box data.
- Reject malformed levels with actionable error details, including missing/multiple players and mismatched box/goal counts.
- Validate that production level assets are enclosed by walls before accepting them into the catalog.
- Edit Mode tests cover valid symbols, combined player/box-on-goal symbols, and malformed input.

### T1.3 — Implement move resolution and win detection

**Depends on:** T1.1  
**Covers:** R2.1–R2.8

- Resolve one cardinal move at a time without mutating the input state.
- Block wall moves and pushes into a wall or another box; never pull a box or push multiple boxes.
- Increment move count only for accepted player moves and push count only for accepted pushes.
- Report invalid moves without changing positions or counters; report a win when every box is on a goal.
- No time limit or automatic deadlock detection is introduced.

### T1.4 — Implement undo and restart state restoration

**Depends on:** T1.1, T1.3  
**Covers:** R3.1–R3.2

- Store complete prior runtime state before each accepted move.
- Undo restores player position, every box position, move count, and push count exactly.
- Invalid moves do not create undo entries; undo with empty history is safe.
- Restart restores the initial state and clears undo history.

### T1.5 — Cover core logic with Edit Mode tests

**Depends on:** T1.2, T1.3, T1.4  
**Covers:** R2.1–R2.8, R3.1–R3.2

- Tests cover normal movement, wall blocking, box push, box blocked by wall/box, win detection, undo, and restart.
- Repeated identical level/input sequences produce identical states and counters.
- Test names follow `MethodName_Scenario_ExpectedResult` and no UnityEngine dependency is added to Core.

## M2 — First playable level

### T2.1 — Provide a representative test level

**Depends on:** T1.2  
**Covers:** R4.1–R4.2

- Add one small, project-authored standard-notation test level as a text asset; do not use unverified third-party level data.
- Parser returns a valid LevelDefinition from the asset.
- The test level has one player, matching box/goal counts, and a wall-enclosed board.

### T2.2 — Render board and fit the camera

**Depends on:** T0.2, T1.1, T2.1  
**Covers:** R6.7–R6.8

- Render floor, wall, goal, player, and box views from the definition and runtime state.
- Convert integer grid coordinates to world positions only in the presentation layer.
- Orthographic camera fits the whole level with padding and refits when the viewport aspect changes.

### T2.3 — Connect game controller and visual movement

**Depends on:** T1.3, T1.4, T2.2  
**Covers:** R2.1–R2.8, R3.1–R3.3

- GameController owns the active definition, state, undo history, and initial state.
- Accepted moves update logic immediately; player/box views animate together for 150 ms.
- Input is blocked during animation; restart/undo resynchronize views to authoritative state.
- Invalid moves leave logic unchanged and provide the designed subtle player feedback.
- Solving the sample level opens Level Complete after the final movement animation.

### T2.4 — Wire keyboard and touch movement input

**Depends on:** T0.2, T2.3  
**Covers:** R1.4–R1.5, R2.1

- Use the installed Input System and existing action asset; add only the approved gameplay actions/bindings needed for move, undo, and restart.
- Arrow keys and WASD map to four cardinal directions; on-screen D-pad buttons call the same game input methods.
- Diagonal input is ignored; each performed input generates at most one move; held/repeated input cannot desynchronize animation.
- Actions are enabled only during gameplay and unsubscribed on scene exit.

### T2.5 — Add gameplay HUD and first-level controls

**Depends on:** T2.3, T2.4  
**Covers:** R3.1–R3.5, R5.3

- HUD displays level number, move count, and push count from authoritative game state.
- Undo and Restart controls work on keyboard and touch/UI.
- A completed sample level shows moves and offers the designed next-step navigation.

## M3 — Full level set and progression

### T3.1 — Verify the source and license for the selected 150 levels

**Depends on:** None  
**Covers:** R4.1, R6.9

- Record `nMusacchio/sokoban` and its `niveles.txt` as the selected source; retain the repository's MIT notice and attribution with the content.
- Use source entries 1–150 in numbered order; the source has 155 entries.
- Keep the source's lack of per-level authorship/provenance information documented and review it before release.

### T3.2 — Import and validate the complete level catalog

**Depends on:** T3.1, T1.2  
**Covers:** R4.1–R4.2

- Add the first 150 numbered text files under `Assets/_Project/Data/Levels/` and reference them in source order from one LevelCatalog.
- A validation pass parses every entry and reports index/name for failures.
- All levels have exactly one player and matching box/goal counts; source data is preserved.

### T3.3 — Implement persistent progress, best scores, and settings storage

**Depends on:** T0.2  
**Covers:** R3.6, R4.4, R5.5

- SaveManager uses approved PlayerPrefs storage for furthest unlocked level, per-level best moves, and music/SFX volumes.
- Missing or invalid values fall back safely; volume values are clamped to 0–1 and level values to valid bounds.
- Progress saves on completion/exit and volume changes; a completed lower-move run updates best score, otherwise best score is retained.
- Values persist after application restart on each supported target.

### T3.4 — Implement level selection and sequential unlocks

**Depends on:** T3.2, T3.3  
**Covers:** R3.7, R4.3–R4.5, R5.2, R5.4

- Level Select shows all 150 levels; only reached/unlocked levels can be selected.
- Completing level N unlocks N+1 and persists furthest unlocked level.
- Next Level works for levels 1–149; completing level 150 opens the distinct congratulations flow.
- Level Complete displays current moves and the saved best move count.

## M4 — Complete player experience

### T4.1 — Record and apply the approved visual direction

**Depends on:** Approved Phase 5 plan  
**Covers:** Discovery decisions D3/D5; R6.7–R6.8

- Record the approved product identity: preserve original rules and the selected 150 levels, with modern visual presentation as the primary differentiator and QoL features in scope.
- Translate the approved calm, focused, modern direction into a palette and asset style guide before final art production.
- Final assets meet that guide and remain consistent across game sprites and UI.

### T4.2 — Build responsive menu and screen flows

**Depends on:** T0.2, T3.4  
**Covers:** R5.1–R5.4, R5.7

- Main Menu connects Play/Level Select, Settings, Credits, and Quit as platform-appropriate.
- Play starts at the furthest unlocked level; the Game Menu button and Android Back return directly to Main Menu after saving progress.
- Level Select, Game, Level Complete, and final congratulations flows match the approved screen flow.
- Canvas scaling, anchors, layouts, and safe-area margins keep UI readable on portrait Android and resizable desktop windows.

### T4.3 — Build settings and volume controls

**Depends on:** T3.3, T4.2  
**Covers:** R5.5, R6.1

- Settings controls change music and SFX volume independently and reflect saved values when reopened.
- Values apply immediately and persist across relaunch.

### T4.4 — Implement centralized audio playback

**Depends on:** T0.2, T3.3  
**Covers:** R6.1–R6.6, R6.9

- Persistent AudioManager routes music and SFX through Master, Music, and SFX AudioMixer groups.
- Serialized clip references cover accepted move, box push, undo, invalid move, level complete, and gameplay music.
- Clips loop/play at the correct events and use saved independent volume settings.
- License and attribution details for every audio asset are recorded for Credits.

### T4.5 — Produce and integrate the approved visual asset set

**Depends on:** T4.1  
**Covers:** R6.7–R6.9

- Player, boxes, goals, walls, floor, and UI assets use the approved cohesive modern style and palette.
- Every external asset has verified compatible license evidence; attribution text is captured.
- In-game rendering remains legible at representative board sizes and target aspect ratios.

### T4.6 — Complete transitions, invalid-move feedback, and Credits

**Depends on:** T4.2, T4.4, T4.5  
**Covers:** R3.8, R5.6, R6.6, R6.9

- Level transitions take no more than one second; invalid moves use the approved subtle feedback.
- Credits displays developer name and required asset/level attributions if this Could Have remains in scope.
- Remove any unlicensed or unattributed asset before release.

## M5 — Release validation

### T5.1 — Run full automated logic and integration validation

**Depends on:** T1.5, T2.5, T3.4, T4.2–T4.6  
**Covers:** R2.*, R3.*, R4.*, R5.*

- Edit Mode and Play Mode test suites pass with no new compile errors or warnings.
- Full level parser validation passes for all catalog entries.
- Any failure is fixed and a regression test/check is added where practical.

### T5.2 — Build and smoke-test all target platforms

**Depends on:** T0.3, T5.1  
**Covers:** R1.1–R1.5

- Produce Android APK/AAB, Windows standalone, and Linux standalone builds using the approved Unity version.
- Android API 26+ launches, accepts touch D-pad input, and completes representative gameplay.
- Windows 10+ and Linux launch, accept keyboard input, and complete representative gameplay.
- Record build settings, build identifiers, and any platform-specific limitations.

### T5.3 — Verify responsive layouts and end-to-end player journeys

**Depends on:** T4.2, T4.3, T5.2  
**Covers:** R1.6, R5.7 and end-to-end requirements

- Check representative Android portrait, Android landscape, and desktop window sizes for clipping, overlap, and unreadable text.
- Smoke-test new game/resume at furthest unlocked level, level select locks, move/push/undo/restart, completion, next level, final congratulations, Menu/Android Back exit, save persistence, and settings persistence.
- Confirm scene transitions leave exactly one persistent service instance.

### T5.4 — Finalize content, license, and release evidence

**Depends on:** T3.1, T4.4, T4.5, T5.2, T5.3  
**Covers:** R6.9 and release readiness

- Verify license and attribution records for all levels, art, audio, and fonts.
- Archive final build artifacts and test/build evidence; document remaining known limitations.
- Release checklist has no open Must Have requirement and no unresolved defect that blocks a Must Have criterion.

## Dependency notes and gates

- M0's build scene list requires explicit user authorization before changing Unity Build Settings, per repository AGENTS.md. T0.3 cannot begin until that authorization is given.
- T4.1 uses the approved discovery direction as an art-production reference.
- T3.1 records the selected repository's MIT license and attribution. Per-level authorship is not stated by that repository and remains a release review item.
- Test planning is included, but tests are run during implementation and validation, not during this planning phase.

## Requirement traceability

| Requirement range | Primary tasks |
|-------------------|---------------|
| R1.1–R1.6 | T2.4, T4.2, T5.2, T5.3 |
| R2.1–R2.8 | T1.1–T1.5, T2.3, T5.1 |
| R3.1–R3.8 | T1.4–T1.5, T2.3–T2.5, T3.3–T3.4, T4.6, T5.3 |
| R4.1–R4.5 | T1.2, T3.1–T3.4, T5.1 |
| R5.1–R5.7 | T2.5, T3.4, T4.2–T4.3, T4.6, T5.3 |
| R6.1–R6.9 | T3.1, T4.1, T4.4–T4.6, T5.4 |

## Phase gate

Phase 6 is complete when task scope, acceptance criteria, dependencies, and user-approval gates are approved. Phase 7 will then validate coverage and consistency across vision, requirements, design, architecture, milestones, and tasks. Implementation starts only after planning and validation are complete.

## Explicit non-goals

- Do not add new gameplay mechanics, a custom level editor, deadlock detection, post-launch expansions, or unapproved packages.
- Changes to Unity Build Settings, input settings, physics layers, or quality settings require explicit user approval as stated in repository AGENTS.md.
