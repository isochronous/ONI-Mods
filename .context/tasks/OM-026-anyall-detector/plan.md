## Task: OM-026
## Branch: OM-026-anyall-detector
## Objective: Add the Any/All Detector to Bitshifter's ribbon toolkit: a 2x1 automation building with a ribbon input and a 1-bit output. In Any mode it sends a signal when any of the toggled-on bits (1–31) is active on the ribbon; in All mode when all of them are. Art from 3GuB (`mods/bitshifter/anim-original/any-all_detector/`) shows the mode as a ≥1 or & glyph on the screen, which must stay upright at every rotation.
## Folder: .context/tasks/OM-026-anyall-detector/

## Phase State
- **Phase plan**: investigation → implementation → testing → completion
- **Completed**: (none)
- **Current**: investigation   (status: in-progress)
- **Next**: implementation
- **Loaded skill**: task-plan-phase-investigation
- **Branch**: OM-026-anyall-detector
- **Attempts (current phase)**: 1

## Decisions
- Jeremy, 2026-12-28:
  1. Ports: ribbon input on the screen side (left cell), 1-bit output on the disc (right cell), as the art and vanilla gates.
  2. Unwired: the art's `off` anim as drawn (blank screen, grey light).
  3. All mode with no bits toggled counts as ON; Any mode with no bits toggled is off.
  4. A new detector starts in Any mode with no bits on.
  5. Mode is a toggle in the side screen ("config") above the bit selector; copy settings carries mode and bits.
  6. Name "Any/All Detector"; menu spot next to the Fan-out Gate, same tech.
  7. Timing: a gate's 1-tick delay.
- Upright glyph (proposed by the manager, Jeremy raised no objection): `make_art.py` adds pre-rotated frames of `greaterequal_one` and `ampersand` (4 rotations × green/red) when it builds the kanim; the code picks the frame that cancels the building's rotation. The artist's export stays untouched.
- Art facts (manager, `kanim.py list/dump`): anims `off`, `0`, `1`, `place`, `ui`; `1` = output on (green light/bloom, frame #0 of glyphs and `green_red_bloom`), `0` = output off (red, frame #1); both glyphs sit at one spot in `0` and `1`, so the code hides the one for the other mode; `off` places neither glyph.

## Key Files
- mods/bitshifter/anim-original/any-all_detector/: 3GuB's export (logic_anyall_detector_{0.png,anim.bytes,build.bytes}), untracked until this task commits it
- mods/bitshifter/src/Bitshifter/Toolkit/: Fan-out Gate and Diagnostic Panel, the pattern to follow
- mods/bitshifter/tools/make_art.py: builds toolkit kanims from anim-original/

## Phase Handoff Log

## Progress
- [ ] Investigate: how the Fan-out Gate is built end to end (config, logic, side screen and bit selector, saved state, copy settings, toolkit registration, art build, strings/translations, tests) and how rotation reaches a kanim, to spec the detector ← IN PROGRESS
- [ ] Update this plan with the implementation steps
- [ ] Implement
- [ ] In-game tests (ask Jeremy before taking the desktop)
- [ ] Review, retro, PR

## Open Questions / Blockers

## Constraints
- New art from the artist goes in `anim-original/` and is rebuilt by `make_art.py`; never edit `anim/assets` by hand.
- In-game tests hold Jeremy's PC: narrowest filter, minimal mod loadout, paced at human speed; ask before the first run.
- Player-facing strings follow `.context/standards/player-facing-text.md` where it applies; the mod ships translations (ModStrings tree + translations checker).
