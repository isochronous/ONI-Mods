# Unit 07 — test: bit 31, and a re-run after the new ampersand

## Objective
Close review finding m4 (no detector test watches bit 31, 0-based 30, the top of the mask) and re-run every Any/All Detector in-game test after the ampersand swap (115e845). Jeremy's go for this task's runs stands: run what this unit needs without asking again.

## Scope
- IN:
  - Add one representative test to `mods/bitshifter/src/Bitshifter.Tests/AnyAllDetector.cs` proving bit 31 is honoured: e.g. All with only bit 31 picked is on when bit 31 is on and off when it is off (drive the ribbon the way the existing tests do, e.g. a source Diagnostic Panel). Paced at game time like the others; assert the output, not just a call. Build the tests project (0 errors).
  - Run `pwsh common/tools/TestRunner/Invoke-OniTests.ps1 -Mods Bitshifter -Filter "*Any/All?Detector*"` (all detector tests, incl. the new one and the OverlayLayer pair). Rules on Jeremy's PC: vanilla, only Bitshifter and what the tests need; never `-KeepGame`; never stop a runner mid-run; one run at a time; copy `Player.log` before any relaunch after a crash.
  - Open the four `AnimPerOrientation-*` screenshots: the new & (plain, Roboto-style) and ≥1 upright and centred at all four turns. Copy them into `.context/tasks/OM-026-anyall-detector/units/` as `07-*.jpg`, downscaled to 1280 px wide (the 2560 px PNGs are 4–5 MB).
  - A test bug may be fixed and re-run; if the cause of a failure is unclear after one attempt, stop with screenshots and report.
  - Commit the test (and report + JPGs) by path, one-line messages ending with the trailer line `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- OUT: product code (report a product bug instead), art, README/Workshop text, pushing, store records.
- Acceptance: the runner's summary line quoted; per-test results; screenshot files and what they show; `git status --short` clean apart from the manager's plan.md.

## Context the packet does not carry
- units/04-test-report.md (first run: 13 passed) and units/03-implement-report.md (test list).

## Report
- File: .context/tasks/OM-026-anyall-detector/units/07-test-report.md
- Must contain: the new test and what it asserts, commands, summary output, screenshots, any fixes, ICON friction (report, don't record).
- Model tier: default
