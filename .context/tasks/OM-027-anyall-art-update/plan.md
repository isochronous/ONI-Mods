## Task: OM-027
## Branch: OM-027-anyall-art-update
## Objective: Pull in 3GuB's updated Any/All Detector art (2026-12-29, saved over `mods/bitshifter/anim-original/any-all_detector/logic_anyall_detector_*`). He redrew the ampersand as a plain & and redrew both glyphs at full scale (≥1 96x96, & 80x96, element matrix 1.0, was 176x176 at 0.55). The build must use his new & (drop our REPAINT replacement) and the baked rotation anims must follow his new glyph geometry.
## Folder: .context/tasks/OM-027-anyall-art-update/

## Phase State
- **Phase plan**: implementation → testing → completion
- **Completed**: (none)
- **Current**: implementation   (status: in-progress)
- **Next**: testing
- **Loaded skill**: task-plan-phase-implementation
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

## Progress
- [ ] make_art: drop REPAINT, derive the baked anims' turn from the element's own matrix and centre; rebuild; --check; renders of both glyphs at all four turns — unit 01 ← IN PROGRESS
- [ ] Look at the renders; in-game run of the orientation/anim tests if Jeremy wants it
- [ ] Store (entities "Art build" mentions REPAINT), CHANGELOG if needed, retro, PR

## Open Questions / Blockers

## Constraints
- Exports in `anim-original/` stay as the artist made them; art is rebuilt by `make_art.py`, never edited in `anim/assets`.
- In-game tests hold Jeremy's PC: ask before running.
