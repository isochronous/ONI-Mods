# Unit 04 — implement: fix the review findings

## Objective
Fix every finding in units/03-review-report.md in mods/slicksters-arent-special, then re-run the in-game tests.

## Scope
- IN:
  1. Important: the postfix must apply only to critters tagged `Hoverer` (Slicksters); falling Duplicants keep vanilla landing. Find how the patched method knows which navigator is falling (or patch at the call site that does) — say in the report which you chose and why.
  2. Important: for a Slickster, a door cell is landable exactly when a walker would land there — use `GameNavGrids.FloorValidator.IsWalkableCell(cell, Grid.CellBelow(cell), false)` (or the equivalent the report justifies) instead of a blanket false, so a Slickster on a horizontal open airlock over solid ground lands on top like a Hatch and never sits inside the door cell.
  3. Nit: correct the comments in LandingPatch.cs and README.md that say only Slicksters reach the hover branch.
  4. Nit: the ClosedAirlock test does not reach the patched method — keep it as a regression guard if it is honest about that, or make it reach the method; state which.
  5. New tests: a falling Duplicant lands where it does unmodded (on an open airlock top); the horizontal-airlock-over-ground case from finding 2.
  - Run `pwsh common/tools/TestRunner/Invoke-OniTests.ps1 -Mods <ModId>` (Jeremy's go covers this task's runs; no -KeepGame; tests paced at game speed). Also prove the new dupe and horizontal tests fail with the patch's old behaviour, as unit 02 did.
- OUT: commits, other mods, common/, `.context/` writes, minimumSupportedBuild (stays 764025).
- Acceptance: build output 0 errors; full test output with every test PASS. Do not claim success without the actual output.

## Context the packet does not carry
- Branch OM-021-slicksters-arent-special, mod committed at ea10850; do not commit or switch branches.
- Reports: units/01-explore-report.md, 02-implement-report.md, 03-review-report.md.
- Testing docs: `ks brief --tag in-game-testing`.

## Report
- File: .context/tasks/OM-021-slicksters-arent-special/units/04-implement-fixes-report.md
- Must contain: per-finding resolution, build output, test output, red-then-green evidence for the new tests.
- Model tier: complex
