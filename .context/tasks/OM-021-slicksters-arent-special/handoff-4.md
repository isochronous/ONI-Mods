# Handoff — OM-021-slicksters-arent-special

**Scope:** `mods/slicksters-arent-special`
**Store:** `C:/dev/ONI-Mods`
**Task scratch:** `C:/dev/ONI-Mods/.context/tasks/OM-021-slicksters-arent-special/` — tracked, write-path exempt, never authoritative ([IF-1.C]).

You are reading this because a coordinator passed you its PATH. It is a file, it stays a file, and you can
re-read it after anything truncates your context. Nothing below was passed to you as a payload.

## 1. Task spec

Source: `.context/tasks/OM-021-slicksters-arent-special/units/04-implement-fixes.md`

```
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
```

## 2. What applies here

The next hop is `ks read`: read the pointer, not the file it sits in.

POINTERS, not contents — ids, one line each, and why each matched. Open what the task needs; the budget was
spent selecting these so yours can be spent reading them.

domains/game-updates.md · reference
  How ONI-Mods gets ready for an Oxygen Not Included update: where the new and previous game buil…
  .context/domains/game-updates.md · mods/** → mods/slicksters-arent-special
tags: this brief answered the path question only. A record about a subject rather than a place is reached by `--tag <term>`; the terms are listed by: ks tags --store C:/dev/ONI-Mods

⚠ 2 record(s) in this node declare no coverage and no tags and name no source path, so a brief reaches them only when a target or a matched record cites them: mods:domains/game-interfaces.md, mods:overview.md. Give them `applies_to` or tags through the write path.

**Report back, don't write.** You have no write path here — what follows goes back to the coordinator in your report, not into `.context/`. Once you have opened what this work needed: did anything above turn out not to apply once you opened it (nothing above, if nothing was shown)? Did anything that actually governs this work fail to appear here at all — the miss only you can see? Did any pointer's stated one-line reason not match what its record actually says (nothing above, if nothing was shown)?

## 3. Checkpoint contract

**No checkpoints.** The coordinator sized this work at zero deliberately: this unit owes no progress file, because its only deliverable is its report. Zero is a number that was chosen, not a flag that was forgotten.

Write no checkpoint file, and do not invent one under another name — a file this contract does not name is scratch that nothing will read.

Do the work to its end and report. If you cannot finish, your report is what survives this lane: say in it what is done, what is not, and what you would do next.

## 4. Read-beyond licence

This is a strong default, not a cage — read beyond it whenever the task needs it.
