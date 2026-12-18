# Art Style Guide

**Status:** Implementation guide for M4, derived from the approved product direction in `discovery.md` (D3 and D5).  
**Scope:** Game board sprites and UI for the original push-only Sokoban rules and the selected 150-level set. This guide sets a consistent starting point for asset production; it does not change gameplay or level content.

## Product identity

A faithful Sokoban puzzle with its original push-only rules and selected 150 numbered levels, presented with a modern visual style and approved quality-of-life features. Modern visual presentation is the primary differentiator.

## Experience goals

- **Calm:** muted, low-glare colors and restrained contrast; avoid flashing, harsh saturation, and visual noise.
- **Focused:** make the player, boxes, goals, and traversable floor immediately distinguishable. Keep decoration out of the board's visual hierarchy.
- **Modern and clean:** use simple geometry, consistent corner treatment, deliberate spacing, and a small shared palette across board and UI.
- **Quiet feedback:** communicate moves and completion with brief, subtle visual changes; avoid shake-heavy, explosive, or punitive effects.

## Starting palette

The approved discovery decisions specify a soft, cohesive palette but do not prescribe exact color values. The following muted palette is an implementation proposal for the first asset pass. Keep these roles consistent; adjust values only after checking contrast and legibility in representative gameplay layouts.

| Role | Hex | Use |
|---|---|---|
| Deep ink | `#263238` | Primary text, outlines, darkest UI surfaces |
| Slate | `#52636A` | Secondary text, subtle borders, inactive details |
| Mist | `#DCE5E3` | Main background and quiet UI panels |
| Porcelain | `#F4F2E9` | Board floor and light surfaces |
| Sage | `#91A99A` | Secondary board details and restrained success states |
| Forest | `#426B5A` | Primary action, player accent, selected states |
| Ochre | `#C58B55` | Box accent and goal marker; use sparingly |

Use Deep ink for readable text on light surfaces and Porcelain for text on Forest or Deep ink. Do not rely on color alone to communicate selected, locked, completed, or goal states; pair color with shape, icon, or text. Check final contrast at intended mobile and desktop sizes.

## Board asset direction

- Use a restrained, top-down 2D style with consistent light direction and scale across all tiles and pieces.
- Keep floor quiet and low contrast. Walls should read as solid boundaries without busy texture or excessive outlines.
- Give boxes a clear silhouette and a small, consistent highlight or shadow. Use the goal marker as a distinct shape that remains visible under a box.
- Make the player the strongest board focal point after the box/goal interaction. Keep the character readable at the smallest expected cell size.
- Ensure box-on-goal and player-on-goal states remain unambiguous. Do not alter grid positions or rely on animation to communicate game state.
- Avoid perspective, texture detail, and decorative elements that make cell boundaries or occupancy harder to parse.

## UI direction

- Use a small set of surface levels, consistent spacing, and one clear primary action per screen.
- Prefer simple solid or softly tinted surfaces over gradients, glass effects, or high-detail textures.
- Keep labels concise and legible. Use consistent icon stroke/weight and avoid icons that require color alone to convey meaning.
- Reserve Forest for primary actions and selected navigation. Use Ochre only as a limited accent, not for large backgrounds or body text.
- Keep gameplay HUD visually quieter than the board; controls and move information should be easy to find without competing with puzzle pieces.

## Motion and effects

- Preserve the calm, focused feel: short fades or gentle scale/position feedback are suitable; avoid persistent motion.
- Keep navigation transitions at or below the agreed one-second maximum.
- Use invalid-move feedback that is brief and subtle. Never use effects that suggest a state change when a move was rejected.
- Visual animation follows the deterministic game state and must not control or delay move resolution.

## Asset and license requirements

- Prefer original project-made assets. For every external asset, record creator, source URL, license name/version, and any required attribution before integration.
- Preserve the selected level collection's source attribution and MIT notice as documented in the project; level-layout provenance is tracked separately in `planning/level-set-rights.md`.
- Apply this guide consistently to player, box, goal, wall, floor, and UI assets. Review representative portrait and desktop board sizes before accepting final assets.

## Review checklist

- [ ] The scene reads as calm, focused, modern, and clean.
- [ ] Player, box, goal, wall, and floor are distinguishable at representative board sizes.
- [ ] A box on a goal is clearly recognizable without relying on motion or color alone.
- [ ] Text and controls remain legible on portrait Android and resizable desktop layouts.
- [ ] Board and UI use the same palette roles, shape language, and level of detail.
- [ ] External assets have license evidence and attribution recorded.
