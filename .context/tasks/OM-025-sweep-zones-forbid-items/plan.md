## Task: OM-025
## Branch: OM-025-sweep-zones-forbid-items
## Objective: Make Sweep Zones Redux (mods/sweep-zones) work with Jeremy's installed "Forbid Items" mod (Steam Workshop 2834936494), so the two behave sensibly together; what "support" means concretely is settled by the investigation and agreed with Jeremy before any code.
## Folder: .context/tasks/OM-025-sweep-zones-forbid-items/

## Phase State
- **Phase plan**: investigation → implementation → testing → completion
- **Completed**: investigation
- **Current**: implementation   (status: in-progress)
- **Next**: testing
- **Loaded skill**: task-plan-phase-implementation
- **Branch**: OM-025-sweep-zones-forbid-items
- **Attempts (current phase)**: 1

## Decisions
- Own worktree at C:\dev\ONI-Mods-OM-025 cut from origin/main (90d9a49): the main checkout holds OM-022's uncommitted work.

- Behaviour (Jeremy, 2026-12-22, "sounds good"): with Forbid Items enabled, a zone pass skips items tagged "Forbidden"; a forbidden item a zone finds still marked gets its sweep mark cancelled; a reclaimed item is marked again by the zone's next pass (reclaim = treat normally). Detection by the enabled staticID PeterHan.ForbidItems plus the tag name, no DLL reference. Out of scope: blocking forbidden items from vanilla Sweep (Forbid Items' own gap) and a forbid-zone paint mode.

## Key Files
- mods/sweep-zones/src/SweepZones/: the mod (Mod.cs, Patches.cs, SweepZoneTool.cs, ZoneStore.cs, ModStrings.cs)
- mods/sweep-zones/src/SweepZones.Tests/: in-game tests

## Phase Handoff Log

### Handoff: investigation → implementation
**Sub-agent outputs**:
- explore unit report (units/01-explore-report.md): "Option A (recommended): add a check for the "Forbidden" tag to the skip line at ZoneStore.cs:206-207 ... gate it on the staticID being enabled (the storage-pod-redux ModDetection pattern), because the tag name is generic. One test run with -Steam 2834936494 and one without, like the RetroEdition tests in Pumping.cs." Option B = A plus cancelling marks on already forbidden-and-marked items.
**Reviewer findings**: N/A this phase
**Verification evidence**: manager read ZoneStore.cs:196-224 (skip line checks BaseMinion, Garbage, PlayerCancelled only) and decompiled Forbiddable.cs (Forbid adds the tag; RefreshStatus cancels clearing only on a Forbidden tag change; OnStore and Reclaim remove it).
**Decisions delta**: options A + B; reclaim re-marks (see Decisions).
**Key files delta**: none yet.
**What the next phase needs**: ZoneStore.cs pass loop; storage-pod-redux's ModDetection pattern for the enabled-staticID check; Pumping.cs's RetroEdition tests as the template for a with/without-mod pair; TestRunner -Steam 2834936494 on the stock runtime.

## Progress
- [x] Investigate (unit 01 explore, units/01-explore-report.md): Forbid Items (Peter Han, 1.6.0.0, staticID PeterHan.ForbidItems) forbids per item via a saved KPrefabID tag "Forbidden" and calls Clearable.CancelClearing() only when the tag changes (Forbiddable.RefreshStatus). Sweep Zones' pass skips BaseMinion/Garbage/PlayerCancelled only (ZoneStore.cs:206-207), and its player-cancel patches hook OnCancel/OnClickCancel, not CancelClearing, so a forbidden item in a zone is re-marked on the next pass and stays forbidden + Pending Clear. Manager spot-checked ZoneStore.cs:196-224 and Forbiddable.cs. Inferred (not seen in game): Forbid Items' patches don't cover the sweep fetch path, so a marked forbidden item can still be swept, and storing it drops the tag. Unit's ICON friction landed (changesets/01-root-friction.json).
- [x] Show Jeremy the options — chose A + B, reclaim re-marks (2026-12-22)
- [ ] Implement: skip + unmark in the zone pass, Forbid Items detection ← IN PROGRESS
- [ ] Tests: with Forbid Items (-Steam 2834936494) and without; stock runtime
- [ ] Close: review, store updates (sweep-zones entities.md incl. pump zones), retro, PR

## Open Questions / Blockers
- Stale store record noticed: mods/sweep-zones:domains/entities.md doesn't mention pump zones (pumpCells, Pumping.cs). Fix at close if this task touches that area anyway.

## Constraints
- Forbid Items is a soft dependency: Sweep Zones must keep working without it installed.
- Game runs for this task use the base game (stock runtime), not Moono: Jeremy has Moono set to its launcher (2026-12-22). If a Moono run is ever needed, `--launcher off` skips the launcher.
- Standing run rules: never save over an existing save; restore mods.json exactly; no -KeepGame; never stop a runner mid-run; narrowest test filter.
