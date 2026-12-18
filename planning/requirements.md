# Requirements Engineering

**Status:** ✅ Complete  
**Phase:** 2 of 7  
**Depends on:** discovery.md ✅

---

## What Is Requirements Engineering?

Requirements Engineering translates the product vision into concrete, testable statements about what the game **must do**, **should do**, **could do**, and **will not do**.

We use the **MoSCoW** model:

| Priority | Meaning |
|----------|---------|
| **M** — Must Have | Non-negotiable. The game cannot ship without this. |
| **S** — Should Have | High value, expected by players, but not a blocker. |
| **C** — Could Have | Nice to have if time permits. Cut first under pressure. |
| **W** — Won't Have | Explicitly out of scope. Documented to prevent creep. |

Every requirement gets:
- A unique ID
- A clear, testable statement
- Acceptance criteria (how we know it's done)
- A MoSCoW priority

---

## Requirement Areas

1. [Platform & Distribution](#1-platform--distribution)
2. [Core Gameplay](#2-core-gameplay)
3. [Quality of Life](#3-quality-of-life)
4. [Level System](#4-level-system)
5. [User Interface](#5-user-interface)
6. [Audio & Visual](#6-audio--visual)
7. [Out of Scope](#7-out-of-scope-w)

---

## 1. Platform & Distribution

**Status:** ✅ Confirmed

| ID | Requirement | Priority | Acceptance Criteria |
|----|-------------|----------|---------------------|
| R1.1 | Game runs on Android devices | M | Builds as APK/AAB; runs on Android 8.0+ (API 26+) |
| R1.2 | Game runs on Windows | M | Builds as standalone Windows executable; runs on Windows 10+ |
| R1.3 | Game runs on Linux | M | Builds as standalone Linux executable |
| R1.4 | Touch input works on Android | M | Player moves via on-screen controls or swipe gestures |
| R1.5 | Keyboard input works on PC/Linux | M | Player moves via arrow keys or WASD |
| R1.6 | UI scales correctly across screen sizes | M | No clipping, overlapping, or unreadable text on any target device |

**Implications:**
- Input system must support both touch (Android) and keyboard (PC/Linux) — Unity Input System required
- UI must use responsive layout (anchors, safe areas) — no hardcoded pixel positions
- Three build targets to validate before shipping

---

## 2. Core Gameplay

**Status:** ✅ Confirmed

| ID | Requirement | Priority | Acceptance Criteria |
|----|-------------|----------|---------------------|
| R2.1 | Player moves one cell per input in 4 directions | M | Player position updates exactly one grid cell per key/swipe; diagonal movement impossible |
| R2.2 | Player pushes a box by walking into it | M | Box moves one cell in push direction when player steps into it |
| R2.3 | Box cannot be pushed into a wall | M | Box and player do not move when target cell is a wall |
| R2.4 | Box cannot be pushed into another box | M | Box and player do not move when target cell is occupied by another box |
| R2.5 | Boxes cannot be pulled | M | No input or action moves a box toward the player |
| R2.6 | Level is won when all boxes are on goal tiles | M | Win state triggers immediately when last box lands on a goal; no boxes off-goal |
| R2.7 | Levels have no time limit | M | No timer exists; player can think indefinitely |
| R2.8 | Levels can reach an unwinnable state | M | Game does not auto-detect deadlock; player must undo or restart |

---

## 3. Quality of Life

**Status:** ✅ Confirmed

| ID | Requirement | Priority | Acceptance Criteria |
|----|-------------|----------|---------------------|
| R3.1 | Undo last move | M | Single input undoes last move; player and all boxes return to previous position; move counter decrements |
| R3.2 | Restart level | M | Single input resets level to initial state instantly; all positions and counters reset |
| R3.3 | Smooth movement animation | M | Player and boxes slide between cells; no teleporting; animation feels calm, not snappy |
| R3.4 | Move counter | S | HUD displays current move count; increments each player step; resets on restart/undo |
| R3.5 | Push counter | S | HUD displays current push count; increments only when a box is pushed; resets on restart/undo |
| R3.6 | Best score memory | S | Lowest move count per level saved to device; displayed on level complete screen |
| R3.7 | Level select screen | S | Player can jump to any previously reached level; locked levels are visible but not selectable |
| R3.8 | Level transition effects | S | Fade or slide animation plays between levels; duration ≤ 1 second |

---

## 4. Level System

**Status:** ✅ Confirmed

| ID | Requirement | Priority | Acceptance Criteria |
|----|-------------|----------|---------------------|
| R4.1 | Game includes the first 150 numbered levels from the selected nMusacchio collection | M | All 150 levels load correctly; each has exactly one player and matching box/goal counts |
| R4.2 | Levels are stored as text files using standard Sokoban notation | M | Each level parseable from `#`, ` `, `@`, `+`, `$`, `*`, `.` symbols |
| R4.3 | Levels progress sequentially — complete N to unlock N+1 | M | Level N+1 is inaccessible until level N is solved |
| R4.4 | Furthest unlocked level persists between sessions | M | On relaunch, player resumes from their last unlocked level |
| R4.5 | Completing level 150 triggers an end/congratulations state | M | A distinct screen or message appears after the final included level is solved |

**Note:** Sequential-only progression simplifies the save system to a single integer (furthest level reached). Level select screen (R3.7) becomes a navigation tool for already-unlocked levels only.

---

## 5. User Interface

**Status:** ✅ Confirmed

| ID | Requirement | Priority | Acceptance Criteria |
|----|-------------|----------|---------------------|
| R5.1 | Main Menu screen | M | Displays game title; has Play, Settings, and Quit buttons; all buttons functional |
| R5.2 | Level Select screen | S | Displays all 150 levels; unlocked levels are selectable; locked levels are visible but disabled |
| R5.3 | Game / HUD screen | M | Displays current level number, move counter, push counter, Undo button, Restart button |
| R5.4 | Level Complete screen | M | Shown after solving a level; displays move count, best score, and Next Level button |
| R5.5 | Settings screen | S | Controls for music volume and SFX volume; settings persist between sessions |
| R5.6 | Credits screen | C | Displays developer name and any attributions (level set, fonts, assets used) |
| R5.7 | UI adapts to screen size | M | All screens render correctly on Android portrait, Android landscape, and PC resolutions |

---

## 6. Audio & Visual

**Status:** ✅ Confirmed

**Asset strategy:** Free / CC-licensed assets from sources such as freesound.org, OpenGameArt, itch.io free packs. Attributions to be recorded in Credits screen (R5.6).

| ID | Requirement | Priority | Acceptance Criteria |
|----|-------------|----------|---------------------|
| R6.1 | Background music plays during gameplay | S | Looping ambient/calm track plays in Game scene; volume controllable via Settings |
| R6.2 | SFX: player move | S | Distinct sound plays on each player step |
| R6.3 | SFX: box push | M | Distinct sound plays when a box is pushed |
| R6.4 | SFX: level complete | M | Satisfying sound/jingle plays when all boxes reach goals |
| R6.5 | SFX: undo | S | Subtle sound plays on undo action |
| R6.6 | SFX: invalid move | S | Subtle sound plays when player attempts a blocked move |
| R6.7 | All sprites use a consistent modern visual style | M | Walls, floor, boxes, goals, and player share a cohesive palette and style |
| R6.8 | Soft, cohesive color palette | M | No harsh or clashing colors; consistent with calm/immersed target experience |
| R6.9 | All assets are free/CC-licensed | M | Every asset has a confirmed license; attributions documented |

---

## 7. Out of Scope (W)

> Things we have explicitly decided NOT to build.

| ID | Won't Have | Reason |
|----|------------|--------|
| W1 | New gameplay mechanics (pull, multi-box push, etc.) | Breaks faithful recreation principle |
| W2 | Post-launch updates or expansions | Ship and done direction |
| W3 | Custom level editor | Out of scope for this release |

---

## Requirements Summary

| Area | M | S | C | W | Status |
|------|---|---|---|---|--------|
| Platform & Distribution | 4 | 2 | 0 | 0 | ✅ |
| Core Gameplay | 8 | 0 | 0 | 0 | ✅ |
| Quality of Life | 3 | 5 | 0 | 0 | ✅ |
| Level System | 5 | 0 | 0 | 0 | ✅ |
| User Interface | 4 | 2 | 1 | 0 | ✅ |
| Audio & Visual | 5 | 4 | 0 | 0 | ✅ |
| **Total** | **29** | **13** | **1** | **3** | ✅ |
