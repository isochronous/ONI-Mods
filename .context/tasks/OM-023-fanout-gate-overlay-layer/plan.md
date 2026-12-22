## Task: OM-023
## Branch: OM-023-fanout-gate-overlay-layer
## Objective: Bitshifter's fan-out gate draws on the wrong layer in the automation overlay. With Better Automation Overlay (Jeremy has it enabled), wires draw over gates instead of under them as in vanilla — but the fan-out gate still draws over the wires. Find out whether Bitshifter or Better Automation Overlay is at fault; fix it if it is Bitshifter.
## Folder: .context/tasks/OM-023-fanout-gate-overlay-layer/

## Phase State
- **Phase plan**: investigation → implementation → testing → completion
- **Completed**: investigation, implementation, testing, completion
- **Current**: completion   (status: done)
- **Next**: (none — task complete; PR open)
- **Loaded skill**: task-plan-phase-completion
- **Branch**: OM-023-fanout-gate-overlay-layer
- **Attempts (current phase)**: 0

## Decisions
- Fan-out Gate and Ribbon Diagnostic Panel both use `GameTags.OverlayBehindConduits` (Jeremy: "change diagnostic panel as well"); Reader/Writer keep their vanilla tag.
- Worked in a separate worktree (C:\dev\ONI-Mods-OM-023) off origin/main: OM-022 has uncommitted work in C:\dev\ONI-Mods that must not be disturbed.
- Float comparisons in tests go through a new harness assert `OniAssert.Near` (fails on NaN), not `Mathf.Abs` in test code (harness changes welcome). Committed in common/ on branch OM-023-fanout-gate-overlay-layer.
- BAO bit label on the Fan-out Gate is a separate follow-up, not this task.

## Key Files
- mods/bitshifter/src/Bitshifter/Toolkit/FanoutGateConfig.cs: overlay tag → `OverlayBehindConduits`; class summary.
- mods/bitshifter/src/Bitshifter/Toolkit/RibbonDiagnosticPanelConfig.cs: same.
- mods/bitshifter/src/Bitshifter.Tests/OverlayLayer.cs: new — 2 Layer(0) tag tests, 2 Layer(1) overlay depth tests.
- mods/bitshifter/CHANGELOG.md: Unreleased line for the Diagnostic Panel (the gate itself is unreleased).
- common/tools/TestRunner/Kit/OniAssert.cs: `Near`; common/tools/TestRunner/README.md lists it.
- Store: mods/bitshifter/.context/domains/entities.md (Business Rules), common/tools/TestRunner/.context/domains/entities.md + standards/naming-conventions.md, .context/retrospectives/icon.md.

## Phase Handoff Log

### Handoff: investigation → implementation
**Sub-agent outputs**:
- explore unit report (units/01-explore-report.md): "BAO is not involved. The Fan-out Gate draws over wires because of a tag Bitshifter copied from the Ribbon Writer" — `OverlayModes.Logic.OnVisibleOtherTargetAdded` sets z = LogicWires ∓ 0.2 by `OverlayInFrontOfConduits` / `OverlayBehindConduits`; vanilla gates are Behind; `FanoutGateConfig.cs:52` was InFrontOf. BAO (Workshop 1878896484) patches labels, abbreviations, localization and port colour only.
**Reviewer findings**: N/A this phase
**Verification evidence**: decompiled citations in the report
**Decisions delta**: Diagnostic Panel too (Jeremy)
**Key files delta**: the two configs
**What the next phase needs**: swap the tag in both configs, fix summaries, tests for tag + overlay depth.

### Handoff: completion
**Sub-agent outputs**:
- implement (units/02-implement-report.md): tag swaps, OverlayLayer.cs (4 tests), OniAssert.Near; build 0 errors.
- review (units/03-review-report.md): approve; 1 important (missing changelog line for the shipped Diagnostic Panel), nits: Near passed NaN, stale assert lists in README/store, "every vanilla gate" wording, panel readability unchecked.
**Reviewer findings**: all fixed — changelog line added; `Near` uses `!(Math.Abs(e - a) <= tol)`; README + TestRunner store list `Near`; comments say "as the vanilla logic gates do"; panel screenshot 4b with overlay (run-20261214-191030) shows the lamps readable, wires over the ports only.
**Verification evidence**:
- `dotnet build ONI-Mods.sln -c Release -p:ModDeployFolder=none`: 0 Error(s).
- `-Mods Bitshifter -Filter "*behind?the*wires*"`: PASS FanoutGateTags, DiagnosticPanelTags, FanoutGateDepth (4.2 s), DiagnosticPanelDepth (4.1 s); "4 passed, 0 failed" (run-20261214-190709).
- Red check, old tag on the gate: FAIL FanoutGateTags, FAIL FanoutGateDepth "(z -13.7, wires -13.5)" (run-20261214-190803).
- `ks check --store .`: 0 block · 14 advise.
**Decisions delta**: Near harness assert; BAO label separate.
**Key files delta**: CHANGELOG.md, README.md, store records.
**What the next phase needs**: none — PR, then release when Jeremy chooses.
**Retro Stage-1 draft**: landed in .context/retrospectives/icon.md (Avoid: config copied wholesale copies overlay tags; -Filter spaces match nothing. Repeat: decompile the suspected third-party mod first; red-then-green by reverting one tag; worktree for a dirty tree. Updated: bitshifter entities Business Rules, TestRunner entities + naming).

## Progress
- [x] Investigate — units/01-explore-report.md: Bitshifter's fault, BAO cleared. `FanoutGateConfig.cs:52` adds `OverlayInFrontOfConduits` (copied from the Ribbon Writer); vanilla gates use `OverlayBehindConduits`.
- [x] Update this plan with findings and next steps
- [x] Jeremy (2026-12-14): "change diagnostic panel as well" — both buildings go behind wires
- [x] Implement (unit 02) — both configs swapped + summaries; 4 tests in Bitshifter.Tests/OverlayLayer.cs; harness `OniAssert.Near`; build 0 errors
- [x] Run the in-game tests — Jeremy said "go" 2026-12-14. First run matched 0 tests (-Filter takes no spaces; use `?`). Rerun 4/4 PASS (run-20261214-190709). Red check with the old tag: both gate tests FAIL (run-20261214-190803); tag restored.
- [x] Review (unit 03) — approve; 1 important + 4 nits, all fixed (3bffb19); panel overlay screenshot checked
- [x] Store updates + retro (icon log); ks check 0 block
- [x] PR

## Open Questions / Blockers
- Follow-up (separate task): with BAO on, the Fan-out Gate's overlay label shows `GetBitSelection() + 1` (lowest picked bit, "0" when none) rather than its mask — needs an in-game look with BAO.

## Constraints
- Jeremy's own setup defaults to Moono; Better Automation Overlay is a Workshop mod (test with -Steam <id> when its patches matter).
- In-game test runs take Jeremy's desktop; ask before the first run.
- TestRunner `-Filter` takes no spaces: write a space as `?`.
