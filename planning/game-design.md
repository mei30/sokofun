# Game Design

**Status:** ✅ Complete  
**Phase:** 3 of 7  
**Depends on:** discovery.md ✅, requirements.md ✅

---

## What Is Game Design (in this context)?

Game Design here means specifying *how* the game plays and looks in enough detail that implementation decisions have clear answers. It bridges requirements ("what") and architecture ("how to build it").

We cover:
1. [Screen Orientation & Layout](#1-screen-orientation--layout)
2. [Grid & Camera](#2-grid--camera)
3. [Input Design](#3-input-design)
4. [Animation & Feedback](#4-animation--feedback)
5. [Screen Flow](#5-screen-flow)
6. [Difficulty Progression](#6-difficulty-progression)

---

## 1. Screen Orientation & Layout

**Status:** ✅ Confirmed

| Field | Decision |
|-------|----------|
| Android orientation | Portrait |
| PC/Linux orientation | Free window resize (landscape-friendly by default) |

**Implications:**
- Grid width is the constraining dimension on Android — wide levels must scale down to fit
- UI elements (HUD, buttons) stack vertically — top bar for counters, bottom bar for controls
- PC and Android will look slightly different in aspect ratio — UI must anchor correctly for both

---

## 2. Grid & Camera

**Status:** ✅ Confirmed

| Field | Decision |
|-------|----------|
| Camera behaviour | Auto-fit — entire level always visible with padding |
| Tile size | Dynamic — calculated per level based on level dimensions and screen size |
| Scrolling/panning | None — not needed |

**Implications:**
- Camera calculates required zoom on level load based on level width/height vs. screen dimensions
- Small levels appear larger; large levels appear smaller — consistent readability
- No panning system needed — reduces complexity significantly
- Padding around the grid prevents the level from touching screen edges

---

## 3. Input Design

**Status:** ✅ Confirmed

| Platform | Control Scheme | Details |
|----------|---------------|---------|
| Android | On-screen D-pad | 4 directional buttons; positioned bottom-center in portrait layout |
| PC / Linux | Keyboard | Arrow keys (primary) + WASD (secondary) |

**Undo & Restart input:**
| Action | Android | PC / Linux |
|--------|---------|------------|
| Undo | On-screen button (HUD) | Z key or Ctrl+Z |
| Restart | On-screen button (HUD) | R key |

**Implications:**
- D-pad buttons are part of the HUD UI — sized for thumb reach in portrait
- Unity Input System handles both touch and keyboard through the same action map
- No swipe detection needed — reduces input complexity
- Input is ignored while move animation is playing (prevents state desync)

---

## 4. Animation & Feedback

**Status:** ✅ Confirmed

| Element | Spec |
|---------|------|
| Player move animation | 150ms slide between cells |
| Box push animation | 150ms slide (same as player, simultaneous) |
| Input during animation | Blocked — additional input is ignored until animation completes |
| Win feedback | Win state triggers immediately; Level Complete appears after the final 150 ms move animation, with no celebration effect |
| Invalid move feedback | Subtle visual shake (player only, ~100ms) — no animation for boxes |

**Implications:**
- A simple tween system (DOTween or Unity's built-in coroutines) handles all movement
- No particle systems needed for win — reduces art scope
- Input lock during animation prevents desync (consistent with R2.1 determinism requirement)

---

## 5. Screen Flow

**Status:** ✅ Confirmed

```
App Launch
    └──► Main Menu
              ├──► Level Select ──► Game (selected level)
              ├──► Settings
              └──► Credits / Quit

Game (playing)
    ├── Solve level ──► Level Complete ──► Next Level ──► Game
    │                                  └──► Level Select
    ├── Menu button ──► Main Menu (immediate, no pause screen)
    └── Undo / Restart stay within Game screen

Level Complete (level 150)
    └──► Congratulations screen ──► Main Menu
```

**Decisions:**
- No pause menu — a single Menu button exits directly to Main Menu
- Progress is saved before exiting so the player resumes from their furthest level
- Back button (Android) on Game screen behaves the same as Menu button

---

## 6. Difficulty Progression

**Status:** ✅ Confirmed

| Field | Decision |
|-------|----------|
| Level ordering | Source order — levels 1–150 as numbered in the selected collection |
| Curation work | None — zero reordering or grouping |
| Difficulty expectation | Communicated to player implicitly; no difficulty labels needed |

**Note:** Original ordering is well-known to Sokoban veterans and requires no additional production work. Newcomers may hit a difficulty spike but undo and restart mitigate frustration.

---

## Design Decisions Log

| # | Decision | Status | Date |
|---|----------|--------|------|
| GD1 | Portrait orientation on Android; free window on PC/Linux | ✅ | 2026-11-26 |
| GD2 | Auto-fit camera — entire level always visible, no scrolling | ✅ | 2026-11-26 |
| GD3 | On-screen D-pad (Android); Arrow keys + WASD (PC) | ✅ | 2026-11-26 |
| GD4 | Movement animation: 150ms; Input blocked during animation | ✅ | 2026-11-26 |
| GD5 | Win state triggers immediately; Level Complete appears after the final 150 ms move animation, with no celebration effect | ✅ | 2026-11-26 |
| GD6 | No pause menu — simple Menu button exits to Main Menu | ✅ | 2026-11-26 |
| GD7 | Levels in selected source order 1–150; no reordering or grouping | ✅ Updated | 2026-12-18 |
