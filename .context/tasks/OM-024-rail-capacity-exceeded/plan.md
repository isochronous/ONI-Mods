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
- [x] Investigate — units/01-explore-report.md: the notification is not vanilla. Ronivan's Legacy (Workshop 3557584850, v1.21.4) raises `HPA_SOLIDCONDUITITEMDROPPED` from `HighPressureConduitRegistration.DumpItem`, called by a transpiler on `SolidConduitFlow.UpdateConduit` each time a packet moves: MassPerUnit == 1, packet's source cell not a high-pressure rail, mass > 20.0001 kg (10 kg at a logistic bridge). The status lands on the rail cell where the drop happens, not on the inserting building. Vanilla loader takes ≤ 20 kg, only when its output cell is empty; rotation irrelevant; packets can't merge (Stored tag). Ranked: (1) oversized packets from a high-pressure source passing through this loader's output cell — also explains "one every few seconds" (loader waits for an empty output cell); (2) building is actually HPA_InBox (unlikely); (3) a non-splittable item > 20 kg; (4) leftover logistic bridge (logistics off in his config). Jeremy's mods: Documents\Klei\OxygenNotIncluded → symlink to OxygenNotIncluded.live (166 enabled). Save: OxygenNotIncluded.live\save_files\The Aftermath\The Aftermath v011.sav.
- [x] Update this plan with findings and next steps
- [x] Jeremy (2026-12-18): cause (1) ruled out — the rail is ~10 tiles, fed by this single vanilla loader only. The loader picks up the nearby Metal Refinery's output (via sweeper) and the rail drops it on a single tile. The warning shows up about once every 10 minutes. "Feel free to load the game."
- [ ] Probe (unit 02): load v011 under Moono with his full loadout, never save; log every packet over 20 kg at insert and at Ronivan's DumpItem (item, element, mass, MassPerUnit, tags, cells, inserting building), and mass changes of packets while on the rail; run long enough for several warnings ← IN PROGRESS

## Open Questions / Blockers
- (answered 2026-12-18) Colony "Aftermath", latest save v011, under Moono. The overloaded building is a vanilla Conveyor Loader rotated HORIZONTAL (vanilla allows the rotation) right of the power station (screenshot: scratchpad aftermath-loader.png). It emits one packet every few seconds with no automation, as if batching like a blocked gas pump; nothing blocks its output. Ruled out (Jeremy): rotation — his other horizontal loaders are fine; a bugged instance — rebuilt it several times, still happens. Cause is specific to this loader's surroundings, feed or contents. Jeremy invited loading v011 under Moono to look at it (read-only; never save over it).

## Constraints
- No game launches without asking Jeremy; in-game runs take his desktop.
- Never save over an existing save.
