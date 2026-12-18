# Milestone Plan

**Status:** ✅ Complete — approved  
**Phase:** 5 of 7  
**Depends on:** discovery.md, requirements.md, game-design.md, architecture-overview.md  
**Planning date:** 2026-11-27
**Approval date:** 2026-11-27

---

## Purpose and planning boundary

Milestones divide the approved product scope into verifiable outcomes. They describe what must be true at each checkpoint, the order those outcomes depend on, and the risks to manage. Individual implementation tasks, estimates, and work sessions belong in Phase 6 (`tasks/`), after this milestone plan is approved.

The milestones cover the Must Have requirements and schedule the agreed Should Have experience. The Credits screen is the Could Have item and is scheduled after the core experience; it can be cut first if the solo schedule needs protection. No calendar estimates are set here because task sizing has not been completed.

## Milestones

### M0 — Project foundation

**Outcome:** A clean Unity project structure and startup path ready for implementation.

**Acceptance criteria:**

- Project remains on Unity `6000.2.4f1`; no package or project-setting changes are made without approval.
- Game-specific files follow the repository's `Assets/_Project/` layout and third-party folders remain untouched.
- Bootstrap, MainMenu, and Game scene responsibilities and persistent services can be represented without duplicate managers.
- The existing Input System and uGUI packages are the planned input and UI foundations.
- A clean editor open and baseline development build complete without project errors.

**Dependencies:** Approved architecture.

### M1 — Deterministic Sokoban logic

**Outcome:** The full rules engine and level parser work independently of Unity presentation.

**Acceptance criteria:**

- Valid level text parses into board data; malformed text is rejected with a useful error.
- Normal movement, wall blocking, one-box pushes, blocked pushes, and win detection behave as specified.
- Undo restores player position, all box positions, and move and push counters exactly; restart restores the initial state.
- Logic is deterministic and has no UnityEngine dependency.
- Edit Mode tests cover the required rule cases and a regression case for any discovered bug.

**Dependencies:** M0.

### M2 — First playable level

**Outcome:** One complete level can be played from input through visual feedback to a win.

**Acceptance criteria:**

- One representative level renders with walls, floor, goals, player, and boxes; camera auto-fits with padding.
- Keyboard controls and on-screen D-pad produce one cardinal move per input; invalid moves do not alter game state.
- Player and box move animations run together for the designed 150 ms; input cannot desynchronize state during animation.
- HUD shows level, move count, and push count; undo and restart restore the expected state.
- Solving the level reaches the Level Complete screen after the final move animation.

**Dependencies:** M0 and M1.

### M3 — Full level set and progression

**Outcome:** The first 150 numbered levels from the selected source are playable in order, with progression and progress persistence.

**Acceptance criteria:**

- All 150 standard-notation text levels are included in numbered source order and parse successfully; box and goal counts match the source set.
- Completing a level unlocks the next; later levels remain visible but disabled until unlocked.
- Furthest unlocked level and best move count per level persist after relaunch.
- Best score updates only when a completed run uses fewer moves.
- Completing level 150 reaches the distinct congratulations state.

**Dependencies:** M1 and M2.

### M4 — Complete player experience

**Outcome:** Menus, settings, presentation, and agreed quality-of-life features complete the game around the playable core.

**Acceptance criteria:**

- Main Menu, Level Select, Settings, Credits (if retained), gameplay HUD, Level Complete, and final congratulations flows are connected.
- Play starts at the furthest unlocked level; the Game Menu button and Android Back return directly to Main Menu after saving progress.
- Music and SFX play for the required events, route through the approved mixer groups, and respond to saved volume settings.
- The approved modern visual direction is applied consistently to all game sprites and UI; licensed asset attributions are recorded.
- Android portrait and resizable desktop layouts remain readable and usable, including safe areas and the touch D-pad.
- Navigation transitions meet the agreed duration of one second or less; gameplay remains calm and free of unnecessary effects.

**Dependencies:** M2 and M3. Follow the approved product identity and visual direction in `discovery.md`.

### M5 — Release validation

**Outcome:** Release candidates satisfy the cross-platform, quality, and content requirements.

**Acceptance criteria:**

- Edit Mode and Play Mode suites pass with no new compile errors or warnings.
- Android (API 26+), Windows 10+, and Linux builds launch and complete representative gameplay; Android touch and PC keyboard controls work.
- Smoke checks cover menu flow, level selection and locks, move/push/undo/restart, save persistence, best scores, settings, level completion, and final completion.
- Representative portrait, landscape, and desktop window sizes show no clipping, overlapping, or unreadable text.
- Asset licenses and attributions are verified; final build artifacts and known limitations are documented.

**Dependencies:** M0–M4.

## Dependency order

```text
M0 Project foundation
 └── M1 Deterministic logic
      └── M2 First playable level
           └── M3 Full level set and progression
                └── M4 Complete player experience
                     └── M5 Release validation
```

M2 depends on both M0 and M1. M3 depends on M1 and M2. M4 depends on M2 and M3. M5 validates the completed work from every prior milestone.

## Risks and responses

| Risk | Effect | Response / decision point |
|------|--------|---------------------------|
| Visual assets drift from the approved identity | Rework or inconsistent visuals | Use the approved discovery statement as the M4 art-direction reference. |
| Android, Windows, and Linux behavior differs | Late input, build, or layout failures | Validate target builds incrementally in M0/M2 and repeat representative checks in M5. |
| Parsing or curating the selected 150 levels exposes format errors | Blocks progression and release | Validate the complete set in M3 and preserve source attribution/license evidence. |
| Scope expands beyond a solo ship-and-done release | Delays core delivery | Keep task scope tied to requirement IDs; protect Must Have criteria and cut Credits first if necessary. |
| UI responsiveness is difficult across aspect ratios | Clipping or unusable controls | Use the approved responsive uGUI approach and test representative aspect ratios before M5. |

## Phase gate

Phase 5 is complete when the milestone outcomes, acceptance criteria, dependencies, and risk responses are approved. Phase 6 will then turn each approved milestone into implementation tasks with individual acceptance criteria and dependency links. No implementation work is authorized by this planning document.
