## Task: OM-027
## Branch: OM-027-anyall-art-update
## Objective: Pull in 3GuB's updated Any/All Detector art (2026-12-29, saved over `mods/bitshifter/anim-original/any-all_detector/logic_anyall_detector_*`). He redrew the ampersand as a plain & and redrew both glyphs at full scale (≥1 96x96, & 80x96, element matrix 1.0, was 176x176 at 0.55). The build must use his new & (drop our REPAINT replacement) and the baked rotation anims must follow his new glyph geometry.
## Folder: .context/tasks/OM-027-anyall-art-update/

## Phase State
- **Phase plan**: implementation → testing → completion
- **Completed**: implementation, testing, completion
- **Current**: completion   (status: done)
- **Next**: none
- **Loaded skill**: task-plan-phase-completion
- **Branch**: OM-027-anyall-art-update
- **Attempts (current phase)**: 1

## Decisions
- Jeremy, 2026-12-29: "pull it in". His new & replaces ours: the REPAINT step and `ampersand_replacement.png` go (OM-026 only repainted because his first & was the game font's stylized glyph).
- The 16 baked anims (`{any,all}_{0,1}_r{0..3}`) keep turning the glyph element against the building's rotation, now from the element's own matrix and its own sprite centre, not a hard-coded 0.55 scale.
- Manager, from `kanim.py list/dump`: anims, symbol names and frame counts unchanged (`ampersand` 2 frames 80x96, `greaterequal_one` 2 frames 96x96, both at (-98.9, -101.0) with matrix 1.0 in `0` and `1`); the code needs no change.

## Key Files
- mods/bitshifter/anim-original/any-all_detector/: 3GuB's export (updated), `ampersand_replacement.png` (to remove)
- mods/bitshifter/tools/make_art.py: REPAINT table, baked-anim step
- mods/bitshifter/src/Bitshifter/anim/assets/anyall_detector/: generated

## Phase Handoff Log

### Handoff: completion
**Verification evidence**: make_art --check passes; texture cmp identical; render sheet checked by the manager; `ks check --store . --strict` exit 0.
**Review**: the code change only deletes the repaint path (−41 lines, no new logic); the manager reviewed the diff and the renders.
**Retro** (landed): Avoid — check every new export's symbol sizes and scales before rebuilding. Repeat — build steps that read each element's own matrix; a render sheet instead of a game run for art-only changes.

## Progress
- [x] make_art: REPAINT and ampersand_replacement.png removed (manager; `turned_glyph` already reads each element's matrix and sprite centre, so the new geometry needed no code) — c605f59. `make_art.py --check`: "the committed kanims match a fresh build"; detector texture byte-identical to 3GuB's export (cmp); other kanims unchanged.
- [x] Renders: all 16 anims turned as the game turns the building (units/01-orientations.png): ≥1 and & upright and centred in green and red. No in-game run: art-only change, anim names and code unchanged, and the OM-026 orientation test already confirmed the turn direction.
- [x] Store: entities Key Code Paths no longer describes REPAINT; CHANGELOG unchanged (the detector is still Unreleased and credits 3GuB); retro; PR

## Open Questions / Blockers

## Constraints
- Exports in `anim-original/` stay as the artist made them; art is rebuilt by `make_art.py`, never edited in `anim/assets`.
- In-game tests hold Jeremy's PC: ask before running.
