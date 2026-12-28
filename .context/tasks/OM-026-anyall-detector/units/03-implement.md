# Unit 03 — implement: the Any/All Detector

## Objective
Build Bitshifter's Any/All Detector end to end, minus the in-game test run: code, art build, strings and translations, docs, and the in-game tests written and compiling. Plan step "Implement the detector" of OM-026.

## Scope
- IN: everything plan.md `## Key Files` lists for the detector, following `units/01-explore-report.md` §1–§9 and EVERY line of plan.md `## Decisions` (the 2026-12-28 rulings and the superseding glyph-rotation and unwired rulings win over anything the report says otherwise). In short:
  - **Building**: `AnyAllDetectorConfig.cs` (2x1, ribbon input at (0,0), 1-bit output at (1,0), R360, overlay tag, uses `anyall_detector_kanim`), `AnyAllDetector.cs` (mask bits 0-30 and mode saved; Any/All formulas; input unwired → output 0 and anim `off`; otherwise `Play("{any|all}_{0|1}_r{k}")` with k from the building's orientation; copy settings for mask and mode; defaults Any, no bits), registered in `Toolkit.cs` next to the Fan-out Gate with the same tech.
  - **Side screen**: `AnyAllDetectorSideScreen.cs`, a PLib screen at sort order 1 above the vanilla bit selector, with an Any / All toggle; within 280 px wide.
  - **Shared bit selector**: widen `ToolkitPatches.cs` multi-highlight and scroll wrap to the gate and the detector through a small shared interface; keep the yield unwrap working for other targets.
  - **Art**: commit nothing under `anim/assets` by hand; extend `tools/make_art.py` with the detector's EXPORTS row and a detector-only step that writes the 16 baked anims by turning the glyph element's matrix (0.55 · R(90°·k)) about the glyph's centre, dropping the other mode's glyph, before the bounds loop. The artist's texture stays byte for byte. Update the docstring. Run it; `make_art.py --check` must pass. Render the four rotations of one anim per mode with `common/tools/Kanim/kanim.py render` and look at them: a glyph turned so that, after the building's own clockwise turn of 90°·k, it reads upright. Put those renders in the task folder's units/ (PNG) for the manager.
  - **Strings**: ModStrings name, description, effect, side-screen labels and tooltips; `Bitshifter.pot` and all three `.po` files (ko, ru, zh) translated; the translations checker passes. Player-facing wording follows `.context/standards/player-facing-text.md`.
  - **Docs**: README (also fix its stale "No PLib, no options, no strings" line), CHANGELOG under `## Unreleased`, `publish/workshop-description.txt` (short, player-facing; see the standard), `mod.yaml` if it describes the buildings.
  - **Tests** (written, built, NOT run): `src/Bitshifter.Tests/AnyAllDetector.cs` plus rig changes — one test per behaviour (comprehensive = representative): Any on/off, All on/off, All with no bits on, input unwired → off even in All with no bits, the 1-tick delay, saved state survives save/load if the gate's tests do that, copy settings, the anim name per mode/state at all four orientations, the side-screen toggle sits above the bit selector, overlay layer if the gate has that test. Pace steps at game time between actions, as the existing tests do.
- OUT: running the game or any in-game test; releasing; pushing; store records (report what should change instead).
- Acceptance (quote the actual output for each):
  - `dotnet build` of the mod and the tests project: 0 errors (warnings listed).
  - `python mods/bitshifter/tools/make_art.py --check`: passes.
  - the translations checker over bitshifter: passes.
  - `git status --short` clean after the commits; commit everything this unit created or changed, in a few one-line commits (e.g. `Bitshifter: Any/All Detector`, `Bitshifter: Any/All Detector art build`, `Bitshifter: Any/All Detector tests`), each ending with the trailer line `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Stage by path; never `-A`.
- If a decision cannot be honoured as written (e.g. the anim-matrix turn misplaces the glyph), stop at that point and report the evidence rather than choosing another design.

## Context the packet does not carry
- Branch `OM-026-anyall-detector` is checked out. Don't switch or push.
- Write files with the Write/Edit tools, not Bash heredocs (they collapse backslashes and get cut near 8k chars).
- How to run the in-game tests later (for the report): `common/tools/TestRunner` docs; `-Filter` is a glob on the full test name, `?` for spaces.

## Report
- File: .context/tasks/OM-026-anyall-detector/units/03-implement-report.md
- Must contain: diff summary per file, the build / make_art --check / translations outputs, the render file names and what they show, the test list with what each asserts, the exact TestRunner command to run only the new tests, deviations and why, store records that should change, ICON friction (report, don't record).
- Model tier: complex
