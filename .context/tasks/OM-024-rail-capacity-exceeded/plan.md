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
- [ ] Probe (unit 02): load v011 under Moono with his full loadout, never save; log every packet over 20 kg at insert and at Ronivan's DumpItem (item, element, mass, MassPerUnit, tags, cells, inserting building), and mass changes of packets while on the rail; run long enough for several warnings. Jeremy: may spawn varied debris near the loader to repro faster, never save. Run 1 never reached the colony (Moono exited 0 after 214 s, no moono.log — reported as intercepted by Jeremy's Moono launcher, which he then disabled). Relaunch was refused by the permission check; Jeremy: "launcher's off, go ahead" (2026-12-18) — run 2 (label om024-rail2) started. Jeremy watching run 2: the sweeper deposits the refinery's refined metal into the loader, but the loader still reports no contents — items vanish ("eating"); later it stopped doing it every time but still eats some. Check rail.log's loader-input vs dispense vs insert records for the vanished items first.
- [x] First event caught live (run om024-rail2-20261218-135910, rail.log lines ~150-200, game t=833255-833262): loader holds a 94 kg Lead chunk (id -2868715), dispenses 20 kg splits each second. At 14 kg the SAME chunk is listed in the sweeper's storage (SolidTransferArmComplete, tags Stored|Sealed) — the sweeper took the remainder back out of the loader. Loader then dispenses it whole (Take(20) of 14 kg moves the object itself, id -2868715, onto the rail). 0.6 s later the sweeper's FetchAreaChore stores that same object into the loader: Storage.Store_Patch1 → Pickupable.TryAbsorb_Patch1 → Pickupable.Absorb → ElementChunk.OnAbsorb: the rail item absorbs ITSELF, units 14 → 28 (mass duplicated). The 28 kg packet trips Ronivan's DumpItem at cells 263664, 263663 (returned item=null → the packet vanishes: the "eating"); loader shows count=1 mass 0 (ghost). Open: which mods patch Storage.Store / Pickupable.TryAbsorb (the _Patch1s), and why the sweeper fetches from the loader's storage.
- [x] Run 2 finished: 844 s real, 2100 game s, exit 0; 9 dumps; 4 organic ABSORB RAIL-ITEM events (Lead 14→28 twice, Lead into an 8372 kg stack, Sulfur 13→17); spawn phase ran 9 steps. mods.json hash fabc19e1 unchanged; 57 save files, none newer than the run; no game process left.
- [ ] Analyse (unit 03): full rail.log — every self-absorb/dump, spawn-step outcomes; identify the mods owning Storage.Store_Patch1 and Pickupable.TryAbsorb_Patch1 and whether vanilla alone lets a sweeper fetch from a loader and lets a chunk absorb itself; recommend a fix and where it belongs ← IN PROGRESS Probe RailProbe built (scratchpad om024_probe), deployed to mods\local\RailProbe, inert without --saverun; mods.json and save folder verified unchanged. Command in units/02-probe-report.md ← IN PROGRESS

## Open Questions / Blockers
- (answered 2026-12-18) Colony "Aftermath", latest save v011, under Moono. The overloaded building is a vanilla Conveyor Loader rotated HORIZONTAL (vanilla allows the rotation) right of the power station (screenshot: scratchpad aftermath-loader.png). It emits one packet every few seconds with no automation, as if batching like a blocked gas pump; nothing blocks its output. Ruled out (Jeremy): rotation — his other horizontal loaders are fine; a bugged instance — rebuilt it several times, still happens. Cause is specific to this loader's surroundings, feed or contents. Jeremy invited loading v011 under Moono to look at it (read-only; never save over it).

## Constraints
- No game launches without asking Jeremy; in-game runs take his desktop.
- Never save over an existing save.
