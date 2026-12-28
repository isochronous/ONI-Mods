# Unit 04 — test: run the Any/All Detector's in-game tests

## Objective
Run the new in-game tests for Bitshifter's Any/All Detector and report the result with evidence. Jeremy has given the go for this task's test runs (2026-12-28): run every run this unit needs without asking again.

## Scope
- IN: `pwsh common/tools/TestRunner/Invoke-OniTests.ps1 -Mods Bitshifter -Filter "*Any/All?Detector*"` (if the glob does not take `/`, use `-Filter "*AnyAll*"`), plus the 2 new tests in `OverlayLayer.cs` (narrowest filter that reaches them). Read `common/tools/TestRunner/README.md` first for flags and where results and screenshots land.
- Look at the orientation test's screenshots at all four rotations: the ≥1 and & must read upright, centred on the screen. Copy them into `.context/tasks/OM-026-anyall-detector/units/` as PNG.
- If a test fails: find out why (test bug vs product bug) from the log and screenshots. A test bug or a clear product bug with a small, obvious fix may be fixed and re-run (commit the fix by path, one-line message ending with the trailer line `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`). If the cause is unclear after one attempt, stop, keep the screenshots of the setup and the failure, and report: do not keep retrying.
- Rules for runs on Jeremy's PC: vanilla game, only Bitshifter and what the tests need; never `-KeepGame`; never stop a runner mid-run; one run at a time; do not foreground or steal focus beyond what the runner itself does. If the game crashes, copy `Player.log` before any relaunch.
- OUT: changes unrelated to a failing test; README/Workshop text (the manager is editing those now — don't touch or stage them); pushing; store records.
- Acceptance: the runner's summary output quoted (pass/fail counts per test), screenshot file names and what they show, any fix commits.

## Context the packet does not carry
- Unit 03's report (`units/03-implement-report.md`) lists every test and what it asserts.
- The rotation direction is inferred (orientation k turns the building clockwise by 90°·k); the screenshots settle it. If the glyph is upside down or sideways, report which orientations and stop — the fix is in `tools/make_art.py`'s turn direction, a decision for the manager.

## Report
- File: .context/tasks/OM-026-anyall-detector/units/04-test-report.md
- Must contain: commands run, summary output, per-test result, screenshots, failure analysis and fixes if any, ICON friction (report, don't record).
- Model tier: default
