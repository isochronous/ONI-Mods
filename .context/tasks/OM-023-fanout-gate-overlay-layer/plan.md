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
- Worked in a separate worktree (C:\dev\ONI-Mods-OM-023) off origin/main: OM-022 has uncommitted work in C:\dev\ONI-Mods that must not be disturbed.

## Key Files
- (to be found by the investigation)

## Phase Handoff Log

## Progress
- [ ] Investigate: how Better Automation Overlay moves wires above gates, and why the fan-out gate escapes it (Bitshifter's other gates — do they behave?) ← IN PROGRESS
- [ ] Update this plan with findings and next steps from investigation

## Open Questions / Blockers
- Do Bitshifter's other gates draw correctly under the wires, or only the fan-out gate is wrong?

## Constraints
- Jeremy's own setup defaults to Moono; Better Automation Overlay is a Workshop mod (test with -Steam <id> when its patches matter).
- In-game test runs take Jeremy's desktop; ask before the first run.
