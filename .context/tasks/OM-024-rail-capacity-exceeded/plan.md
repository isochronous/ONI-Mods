## Task: OM-024
## Branch: OM-024-rail-capacity-exceeded
## Objective: Jeremy keeps getting "rail capacity exceeded" notifications on a conveyor rail built only from vanilla Conveyor Loaders, Auto-Sweepers and Conveyor Rails (no High Pressure Applications high-capacity rails). That should be impossible: a loader puts at most 20 kg on the rail per packet, and rail packets do not merge. Find what puts an over-capacity packet on the rail (or what raises the notification falsely) and which mod — his own, another in his loadout, or vanilla — is responsible.
## Folder: .context/tasks/OM-024-rail-capacity-exceeded/

## Phase State
- **Phase plan**: investigation → implementation → testing → completion
- **Completed**: (none)
- **Current**: investigation   (status: in-progress)
- **Next**: implementation (only if the fault is in a mod of this repo; otherwise a report to Jeremy)
- **Loaded skill**: task-plan-phase-investigation
- **Branch**: OM-024-rail-capacity-exceeded
- **Attempts (current phase)**: 1

## Decisions
- Worked in a separate worktree (C:\dev\ONI-Mods-OM-024) off origin/main: C:\dev\ONI-Mods has OM-022's uncommitted work; OM-023 is in C:\dev\ONI-Mods-OM-023 awaiting merge.
- Jeremy's own bug: his setup defaults to Moono; his other mods' patches are suspects as much as ours.

## Key Files
- (to be found by the investigation)

## Phase Handoff Log

## Progress
- [ ] Investigate: when vanilla raises the rail capacity-exceeded status/notification, and which mod in Jeremy's loadout (ours or others') can put more than 20 kg in one rail packet or merge packets ← IN PROGRESS
- [ ] Update this plan with findings and next steps from investigation

## Open Questions / Blockers
- Which save / colony shows it (not given yet — the unit looks for his most recent save).

## Constraints
- No game launches without asking Jeremy; in-game runs take his desktop.
- Never save over an existing save.
