## Task: OM-023
## Branch: OM-023-fanout-gate-overlay-layer
## Objective: Bitshifter's fan-out gate draws on the wrong layer in the automation overlay. With Better Automation Overlay (Jeremy has it enabled), wires draw over gates instead of under them as in vanilla — but the fan-out gate still draws over the wires. Find out whether Bitshifter or Better Automation Overlay is at fault; fix it if it is Bitshifter.
## Folder: .context/tasks/OM-023-fanout-gate-overlay-layer/

## Phase State
- **Phase plan**: investigation → implementation → testing → completion
- **Completed**: (none)
- **Current**: investigation   (status: in-progress)
- **Next**: implementation
- **Loaded skill**: task-plan-phase-investigation
- **Branch**: OM-023-fanout-gate-overlay-layer
- **Attempts (current phase)**: 1

## Decisions
- Fan-out Gate and Ribbon Diagnostic Panel both use `GameTags.OverlayBehindConduits` (Jeremy: "change diagnostic panel as well"); Reader/Writer keep their vanilla tag.
- Worked in a separate worktree (C:\dev\ONI-Mods-OM-023) off origin/main: OM-022 has uncommitted work in C:\dev\ONI-Mods that must not be disturbed.

## Key Files
- (to be found by the investigation)

## Phase Handoff Log

## Progress
- [x] Investigate — units/01-explore-report.md: Bitshifter's fault, BAO cleared (touches no depth/layers). Vanilla `OverlayModes.Logic.OnVisibleOtherTargetAdded` puts `OverlayBehindConduits` buildings 0.2 behind the wire layer and `OverlayInFrontOfConduits` 0.2 in front; vanilla gates use Behind. `FanoutGateConfig.cs:52` adds InFrontOf (copied from the Ribbon Writer). Fix: swap to `OverlayBehindConduits` + fix class summary (lines 12-13). Diagnostic Panel also InFrontOf, as intended (display). Side finding: BAO's bit label on the gate shows lowest picked bit + 1, not the mask.
- [x] Update this plan with findings and next steps
- [x] Jeremy (2026-12-14): "change diagnostic panel as well" — both buildings go behind wires
- [ ] Implement: both configs to `OverlayBehindConduits` + summaries; Layer(0)/Layer(1) tests for both; build (unit 02) ← IN PROGRESS
- [ ] Run the in-game tests — ask Jeremy for "go" first (not given yet)
- [ ] Review, retro, PR

## Open Questions / Blockers
- BAO overlay label on the Fan-out Gate shows `GetBitSelection() + 1` (lowest picked bit, "0" when none) — fix in this task or separately?

## Constraints
- Jeremy's own setup defaults to Moono; Better Automation Overlay is a Workshop mod (test with -Steam <id> when its patches matter).
- In-game test runs take Jeremy's desktop; ask before the first run.
