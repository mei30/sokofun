# Product Discovery

**Status:** ✅ Complete
**Phase:** 1 of 7

---

## What Is Product Discovery?

Product Discovery answers the question: **"What are we actually building, and why?"**  
Before writing a single line of code or placing a single tile, we need to understand:

- What the product *is* (identity)
- How it should *feel* to play (target experience)
- Why someone would *choose* to play it (value)
- Where the product is *going* (direction)

Skipping discovery is the most common reason solo projects get abandoned — not because the developer lacks skill, but because the vision was never clear enough to make decisions from.

---

## 1. Product Identity

> *"What are we creating?"*

**Status:** ✅ Confirmed

| Field | Decision | Confidence |
|-------|----------|------------|
| Genre | Grid-based puzzle (Sokoban) | ✅ Confirmed |
| Core mechanic | Push boxes onto goals — unchanged from original rules | ✅ Confirmed |
| Tone / style | Modern / clean visual aesthetic | ✅ Confirmed |
| Scope signal | Preserve original push-only rules and include the first 150 numbered levels from the user-selected nMusacchio collection; approved QoL features remain in scope | ✅ Confirmed |

**Identity statement:**
> "A faithful recreation of Sokoban's original push-only rules, with 150 numbered levels from the selected nMusacchio collection, presented with a modern visual style and quality-of-life features for puzzle enthusiasts and curious newcomers."

---

## 2. Target Experience

> *"How should playing feel?"*

**Status:** ✅ Confirmed

**Core feelings:** Immersed · Calm · Focused

**Implications (to validate in design phase):**
- Visual style: soft, cohesive palette — no harsh colors or jarring effects
- Audio: ambient, non-intrusive — music that fades into the background
- Difficulty curve: gradual — calm is broken by sudden hard spikes
- Feedback: satisfying but quiet — no loud celebrations, no punishing failures
- UI: minimal and unobtrusive — keep the player in the puzzle world

**Assumption logged:** Calm + focused means difficulty must ramp gently; hard puzzles are acceptable later but should never feel unfair.

---

## 3. Value Proposition

> *"Why would someone play this?"*

**Status:** ✅ Confirmed

**Differentiators stated:**
- Modern visual presentation is the primary differentiator for a classic game
- 150 numbered Sokoban levels from the selected nMusacchio collection; retain its MIT notice and source attribution. Provenance for the embedded puzzle layouts remains uncertain; see `planning/level-set-rights.md`.

**Target player:** Puzzle enthusiasts — Sokoban fans wanting a modern version, and curious newcomers drawn in by the visual style.

**Note:** Using the selected numbered source collection means no level design work. The creative effort concentrates on visual polish, feel, and QoL features.

---

## 4. Product Direction

> *"What should this become?"*

**Status:** ✅ Confirmed

**Direction: Ship and done.**

Build it well, publish it, move on. No planned expansions, updates, or feature additions after launch.

**Implications:**
- Scope must stay tight — no "maybe later" features that creep in during development
- "Done" needs a clear, agreed definition — we will define this explicitly in milestone planning
- Architecture should be clean but not over-engineered for extensibility we'll never use
- Every feature decision gets tested against: *"Does this help us ship?"*

---

## Decisions Log

| # | Decision | Status | Date |
|---|----------|--------|------|
| D1 | Core rules are original Sokoban (push only, one box at a time, all boxes on goals = win) | ✅ Confirmed | 2026-11-26 |
| D2 | QoL features (undo, restart, move counter, etc.) are in scope if they elevate player experience | ✅ Confirmed | 2026-11-26 |
| D3 | “Faithful recreation” means preserving original mechanics and using the selected 150-level set while allowing approved QoL features | ✅ Updated | 2026-12-18 |
| D4 | Use levels 1–150 from the user-selected nMusacchio collection; preserve source and MIT notice | ✅ Confirmed | 2026-12-18 |
| D5 | Modern visual presentation is the primary product differentiator | ✅ Confirmed | 2026-11-27 |
| D6 | Product direction: ship and done — no planned post-launch updates or expansions | ✅ Confirmed | 2026-11-26 |

## Assumptions Log

| # | Assumption | Risk | Validated? |
|---|------------|------|------------|
| A1 | "Faithful" means core push rules are unchanged, but QoL features (undo, restart, move counter) are acceptable | Medium | ✅ Confirmed |
| A2 | "Modern art style" is the primary differentiator, not new mechanics | Low | ✅ Confirmed as D5 |
