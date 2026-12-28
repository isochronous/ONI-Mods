## Task: OM-026
## Branch: OM-026-anyall-detector
## Objective: Add the Any/All Detector to Bitshifter's ribbon toolkit: a 2x1 automation building with a ribbon input and a 1-bit output. In Any mode it sends a signal when any of the toggled-on bits (1–31) is active on the ribbon; in All mode when all of them are. Art from 3GuB (`mods/bitshifter/anim-original/any-all_detector/`) shows the mode as a ≥1 or & glyph on the screen, which must stay upright at every rotation.
## Folder: .context/tasks/OM-026-anyall-detector/

## Phase State
- **Phase plan**: investigation → implementation → testing → completion
- **Completed**: investigation
- **Current**: implementation   (status: in-progress)
- **Next**: testing
- **Loaded skill**: task-plan-phase-implementation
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
- Upright glyph — SUPERSEDED 2026-12-28: ~~pre-rotated frames in the texture~~. Unit 01 found no room in the 512x256 texture and no runtime frame pick. Jeremy chose: `make_art.py` writes baked anims `{any,all}_{0,1}_r{0..3}` (16) from the artist's `0`/`1`, each dropping the other mode's glyph element and turning the kept glyph element's matrix (0.55 · R(90°·k)) about its centre to cancel the building's rotation. The texture stays byte for byte. Code only calls `Play(name)` (or `off`). Direction is inferred (orientation k turns the art clockwise by 90°·k; the glyph turns counter-clockwise by 90°·k) and must be checked in game at all four orientations.
- Jeremy, 2026-12-28 (second round): an unwired ribbon INPUT forces the output off and shows `off`, even in All mode with no bits; the symbol and red/green light show whenever the input is wired, whether or not the output is. So: input unwired → `off`, output 0; input wired → `{mode}_{state}_r{k}`.
- From unit 01: Any = `(in & mask) != 0`; All = `(in & mask) == mask` (on with an empty mask), with the input masked to bits 0-30 as the Fan-out Gate does. The 1-tick delay comes free from the logic tick (senders read once per tick, signals set in an event are read next tick); no extra code. Mode toggle: its own PLib side screen with sort order 1, above the vanilla bit selector (precedent: Smart Weight Plate), width within 280 px. The shared bit-selector patches (`ToolkitPatches.cs:73` multi-highlight, `:95` scroll wrap) are widened through a small shared interface for the gate and the detector, keeping the yield unwrap. Saved state: mask plus mode; copy settings carries both. Kanim `anyall_detector_kanim` in `anim/assets/anyall_detector/`.
- Art facts (manager, `kanim.py list/dump`): anims `off`, `0`, `1`, `place`, `ui`; `1` = output on (green light/bloom, frame #0 of glyphs and `green_red_bloom`), `0` = output off (red, frame #1); both glyphs sit at one spot in `0` and `1`, so the code hides the one for the other mode; `off` places neither glyph.

## Key Files
- mods/bitshifter/anim-original/any-all_detector/: 3GuB's export (logic_anyall_detector_{0.png,anim.bytes,build.bytes}), untracked until this task commits it
- mods/bitshifter/src/Bitshifter/Toolkit/: Fan-out Gate and Diagnostic Panel, the pattern to follow
- mods/bitshifter/tools/make_art.py: builds toolkit kanims from anim-original/; gains the detector row and baked anims
- mods/bitshifter/src/Bitshifter/Toolkit/{AnyAllDetectorConfig,AnyAllDetector,AnyAllDetectorSideScreen}.cs (new), Toolkit.cs, ToolkitPatches.cs, FanoutGate.cs, ../SideScreen.cs, ../ModStrings.cs, ../translations/*
- mods/bitshifter/src/Bitshifter.Tests/AnyAllDetector.cs (new), Rig.cs, OverlayLayer.cs
- mods/bitshifter/{README.md,CHANGELOG.md,publish/workshop-description.txt,src/Bitshifter/mod.yaml}

## Phase Handoff Log

### Handoff: investigation → implementation
**Sub-agent outputs**:
- explore unit report (units/01-explore-report.md): Fan-out Gate file map (§1), ribbon input port at (0,0) and output at (1,0) like the vanilla Ribbon Reader (§2), side-screen toggle via a PLib screen at sort order 1 (§3), rotation via `OrientVisualizer` (`kbac.Rotation = -90 * orientation`, R360 never flips) and no runtime frame pick (§4), make_art EXPORTS row plus a detector-only baked-anim step (§5), strings in ModStrings plus all three .po files (§6), tests with a source Diagnostic Panel driving the ribbon and `World.Build` orientations (§7), docs (§8), file list (§9), risks (§10).
- store-fix unit report (units/02-implement-store-fixes-report.md): six stale Bitshifter records corrected (bc96822); the manager also fixed "Where things are" (blk-977e72b83a82) and recorded unit 02's friction.
**Reviewer findings**: N/A this phase.
**Verification evidence**: `ks check --store . --strict` exit 0 after the store writes.
**Decisions delta**: the glyph-rotation supersede, Jeremy's unwired rulings, unit 01's logic/side-screen/patch facts (see ## Decisions).
**Key files delta**: see ## Key Files.
**What the next phase needs**: one implement unit following report §9 with the decisions above. It builds and runs `make_art.py --check` and the translations checker, writes the tests but does not run them (in-game runs need Jeremy's go).

## Progress
- [x] Investigate — units/01-explore-report.md (see handoff)
- [x] Correct stale Bitshifter store records — unit 02 (bc96822) + manager ("Where things are", friction entry)
- [x] Jeremy: unwired behaviour and glyph-rotation method (see ## Decisions)
- [x] Implement the detector — unit 03: d0a2674 (art build, 16 baked anims, texture byte-identical), 1880aa5 (building, PLib mode screen with the game's pink/blue button styles, `IPickedBits` shared by gate and detector), 848bbe8 (11 tests in AnyAllDetector.cs + 2 in OverlayLayer.cs, built not run), cfdc645 (README, CHANGELOG, Workshop, mod.yaml), abf19cd (report, renders). Manager re-checked: `make_art.py --check` "the committed kanims match a fresh build"; mod build 0 errors; tree clean. Renders (units/03-render-sheet.png) read upright at all four turns under the inferred direction.
- [x] Workshop compatibility + translations lines, README release link (Jeremy: yes) — e6ddec5 (manager)
- [x] In-game tests — unit 04: `Invoke-OniTests.ps1 -Mods Bitshifter -Filter "*Any/All?Detector*"`, "13 passed, 0 failed, 0 errors, 0 timeouts, 0 skipped; 59.2 s", Stock, TestRunner + Bitshifter only. Orientation screenshots (units/04-AnimPerOrientation-*.jpg) show ≥1 and & upright at all four turns: the inferred direction is right. Manager checked all_1 and SideScreens-all.
- [x] Review unit 05 → units/05-review-report.md: ready, 0 critical / 0 moderate, 7 minor. m1 (mod.yaml "steps aside" reads as whole mod), m2 (README: copy settings for the detector; README compatibility had the same whole-mod claim), m7 (ko "임의" reads as random → "하나라도") fixed by the manager in f50abfc; translations checker ALL CHECKS PASSED (it also rewrote 5 other mods' .pot line endings, restored). m4 (no test on bit 31) → add with the post-ampersand test run. m3, m5, m6 not taken: m3/m5 are covered elsewhere (FanoutGate.YieldedWrapsGateOnly; CopySettings asserts the copied state), m6 is an optional refactor.
- [x] Plainer ampersand (Jeremy 2026-12-28: 3GuB's & — Graystroke's own glyph — too stylized) — unit 06: 115e845, Roboto Bold & at 12 px stroke in 3GuB's flat green (137,252,76) / red (255,0,0), painted into the two ampersand cells by make_art's REPAINT table from `anim-original/any-all_detector/ampersand_replacement.png`; 0 pixels differ outside those cells; --check passes. Renders units/06-{candidates,chosen,orientations}.png (manager checked candidates and chosen).
- [x] Unit 07: `AnyAllDetector.TopBit` (review m4), ced4bd4; re-run "Session done: 14 passed, 0 failed, 0 errors, 0 timeouts, 0 skipped; 60.2 s" (run-20261228-162622); new & upright at all four turns (units/07-AnimPerOrientation-*.jpg)
- [ ] Unit 08: review of f50abfc, 115e845, ced4bd4 ← IN PROGRESS
- [ ] Unit 09: store records for the detector ← IN PROGRESS
- [ ] Review, retro, PR

## Open Questions / Blockers
- Pre-existing, found by unit 03, asked of Jeremy: Workshop description has no translations line; its Compatibility paragraph says the whole mod stands down (only the Reader/Writer patches do; the toolkit stays); README install link points at github.com/isochronous/bitshifter.
- Store records to update at close (unit 03 report): entities Key Code Paths (detector, IPickedBits), art build (16 baked anims), business rules (overlay tag, unwired rule, All with no bits on); naming blk-3e9cd9430502 (`anyall_detector_kanim`); code-style blk-7a89bf1fb99c (the detector's PLib screen); overview toolkit list.

## Constraints
- New art from the artist goes in `anim-original/` and is rebuilt by `make_art.py`; never edit `anim/assets` by hand.
- In-game tests hold Jeremy's PC: narrowest filter, minimal mod loadout, paced at human speed; ask before the first run.
- Player-facing strings follow `.context/standards/player-facing-text.md` where it applies; the mod ships translations (ModStrings tree + translations checker).
