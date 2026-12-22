## Task: OM-025
## Branch: OM-025-sweep-zones-forbid-items
## Objective: Make Sweep Zones Redux (mods/sweep-zones) work with Jeremy's installed "Forbid Items" mod (Steam Workshop 2834936494), so the two behave sensibly together; what "support" means concretely is settled by the investigation and agreed with Jeremy before any code.
## Folder: .context/tasks/OM-025-sweep-zones-forbid-items/

## Phase State
- **Phase plan**: investigation → implementation → testing → completion
- **Completed**: investigation, implementation, testing, completion
- **Current**: completion   (status: done)
- **Next**: none
- **Loaded skill**: task-plan-phase-completion
- **Branch**: OM-025-sweep-zones-forbid-items
- **Attempts (current phase)**: 1

## Decisions
- Own worktree at C:\dev\ONI-Mods-OM-025 cut from origin/main (90d9a49): the main checkout holds OM-022's uncommitted work.

- Behaviour (Jeremy, 2026-12-22, "sounds good"): with Forbid Items enabled, a zone pass skips items tagged "Forbidden"; a forbidden item a zone finds still marked gets its sweep mark cancelled; a reclaimed item is marked again by the zone's next pass (reclaim = treat normally). Detection by the enabled staticID PeterHan.ForbidItems plus the tag name, no DLL reference. Out of scope: blocking forbidden items from vanilla Sweep (Forbid Items' own gap) and a forbid-zone paint mode.

## Key Files
- mods/sweep-zones/src/SweepZones/ForbidItems.cs: new; Forbid Items detection (enabled staticID PeterHan.ForbidItems) and the "Forbidden" tag check
- mods/sweep-zones/src/SweepZones/Mod.cs: OnAllModsLoaded calls ForbidItems.Detect
- mods/sweep-zones/src/SweepZones/ZoneStore.cs: MarkSweepZones skips forbidden items and cancels the sweep on one still marked
- mods/sweep-zones/src/SweepZones.Tests/Forbidding.cs: new; ForbiddenLeftAlone (with -Steam 2834936494) and NoForbidItems (without)
- mods/sweep-zones/CHANGELOG.md, README.md, publish/workshop-description.txt: Unreleased entry, feature bullet (and dropped "Forbid Items integration" from "Not carried over"), Workshop bullet + Compatibility line

## Phase Handoff Log

### Handoff: investigation → implementation
**Sub-agent outputs**:
- explore unit report (units/01-explore-report.md): "Option A (recommended): add a check for the "Forbidden" tag to the skip line at ZoneStore.cs:206-207 ... gate it on the staticID being enabled (the storage-pod-redux ModDetection pattern), because the tag name is generic. One test run with -Steam 2834936494 and one without, like the RetroEdition tests in Pumping.cs." Option B = A plus cancelling marks on already forbidden-and-marked items.
**Reviewer findings**: N/A this phase
**Verification evidence**: manager read ZoneStore.cs:196-224 (skip line checks BaseMinion, Garbage, PlayerCancelled only) and decompiled Forbiddable.cs (Forbid adds the tag; RefreshStatus cancels clearing only on a Forbidden tag change; OnStore and Reclaim remove it).
**Decisions delta**: options A + B; reclaim re-marks (see Decisions).
**Key files delta**: none yet.
**What the next phase needs**: ZoneStore.cs pass loop; storage-pod-redux's ModDetection pattern for the enabled-staticID check; Pumping.cs's RetroEdition tests as the template for a with/without-mod pair; TestRunner -Steam 2834936494 on the stock runtime.

### Handoff: implementation + testing → completion
**Sub-agent outputs**: none; the manager made the bounded edit and tests itself.
**Reviewer findings**: see the completion block
**Verification evidence**:
- `dotnet build mods/sweep-zones/src/SweepZones.Tests/SweepZones.Tests.csproj -c Release -p:ModDeployFolder=none`: Build succeeded (only the existing TestRunner CS0618 warnings).
- `Invoke-OniTests.ps1 -Mods SweepZones -Steam 2834936494 -Runtime Stock -Filter "*Forbid?Items*"` (run-20261222-153712): "Runtime: Stock asked; Player.log shows Stock / PASS SweepZones.Tests/Forbidding.ForbiddenLeftAlone (6.9 s) / SKIPPED ...NoForbidItems: Forbid Items is enabled / Player's folders: nothing new in save_files, cloud_save_files, RetiredColonies".
- `Invoke-OniTests.ps1 -Mods SweepZones -Runtime Stock -Filter "*Forbid?Items*"` (run-20261222-153802): "SKIPPED ...ForbiddenLeftAlone: Forbid Items is not enabled / PASS SweepZones.Tests/Forbidding.NoForbidItems (2.7 s) / nothing new in save_files, cloud_save_files, RetiredColonies".
**Decisions delta**: detection in OnAllModsLoaded (like storage-pod-redux's ModDetection, inlined: Sweep Zones has no other optional-mod check by staticID); tests press Forbid Items' own Forbid/Reclaim through reflection on PeterHan.ForbidItems.Forbiddable, so they exercise its real tag and CancelClearing.
**Key files delta**: see Key Files.
**What the next phase needs**: review over the diff; store update for mods/sweep-zones:domains/entities.md (Forbid Items + the stale pump zones gap); retro; commit, PR.

### Handoff: completion
**Sub-agent outputs**:
- review unit report (units/02-review-report.md): "no critical or moderate problems ... two minor findings, both in the test file": (1) the test property `ForbidItems` hid the production class `SweepZones.ForbidItems` — fixed, renamed `ForbidItemsLoaded`; (2) `AccessTools.Method(...)` result used without a null check — fixed, asserted with a message before `Invoke`. Review-focus answers: zone `CancelClearing` cannot add `PlayerCancelled`; no bad interaction with merge/Move To/store patches; soft dependency holds; `IsEnabledForActiveDlc` needed because `OnAllModsLoaded` gets every installed mod.
**Reviewer findings**: 2 minor, both fixed (test file only; rebuilt, not re-run in game: a rename and a null assert).
**Verification evidence**: `dotnet build mods/sweep-zones/src/SweepZones.Tests/SweepZones.Tests.csproj -c Release -p:ModDeployFolder=none` after the fixes: "Build succeeded."; `ks check --store .`: exit 0, 0 block, 15 advise (existing unlinked-document advisories); mods.json after both runs: 166 of 189 enabled, Forbid Items and Sweep Zones on, TestRunner off; no game process left.
**Decisions delta**: none.
**Key files delta**: mods/.context/standards/player-facing-text.md (new, after close at Jeremy's request); mods/sweep-zones/.context/domains/entities.md (Forbid Items + pump zones); .context/domains/tooling-friction.md; .context/retrospectives/icon.md (+ archive rotation).
**What the next phase needs**: none; task complete. Release is Jeremy's call (Unreleased changelog entry is in place).
**Retro Stage-1 draft**: landed as written in changesets/03-retro.json (Avoid: CRLF churn from a Python rewrite; style guides only in the manager's memory. Repeat: decompile the other mod first; press its real buttons in tests; with/without test pair).

## Progress
- [x] Investigate (unit 01 explore, units/01-explore-report.md): Forbid Items (Peter Han, 1.6.0.0, staticID PeterHan.ForbidItems) forbids per item via a saved KPrefabID tag "Forbidden" and calls Clearable.CancelClearing() only when the tag changes (Forbiddable.RefreshStatus). Sweep Zones' pass skips BaseMinion/Garbage/PlayerCancelled only (ZoneStore.cs:206-207), and its player-cancel patches hook OnCancel/OnClickCancel, not CancelClearing, so a forbidden item in a zone is re-marked on the next pass and stays forbidden + Pending Clear. Manager spot-checked ZoneStore.cs:196-224 and Forbiddable.cs. Inferred (not seen in game): Forbid Items' patches don't cover the sweep fetch path, so a marked forbidden item can still be swept, and storing it drops the tag. Unit's ICON friction landed (changesets/01-root-friction.json).
- [x] Show Jeremy the options — chose A + B, reclaim re-marks (2026-12-22)
- [x] Implement: skip + unmark in the zone pass, Forbid Items detection; docs (changelog, README, Workshop text)
- [x] Tests: with Forbid Items (-Steam 2834936494) and without; stock runtime — 1 pass + 1 skip each way
- [x] Close: review (2 minor, fixed), store updates (sweep-zones entities.md incl. pump zones), retro, PR #35
- [x] Store the player-facing text rules (Workshop descriptions, changelog, previews, no hedging) at mods/.context/standards/player-facing-text.md, covering */CHANGELOG.md, */README.md, */publish/**; a brief on sweep-zones' CHANGELOG.md and workshop-description.txt returns it

## Open Questions / Blockers
- Resolved: mods/sweep-zones:domains/entities.md now covers pump zones as well as Forbid Items.
- Resolved (Jeremy, 2026-12-22: "add the style rules to the store"): mods/.context/standards/player-facing-text.md (changesets/04). Footer then fixed by Jeremy ("made by", "claude code", "source and issue tracker"): applied to all 21 mods/*/publish/workshop-description.txt (19 changed, credits like "(and Sgt_Imalas)" kept) and pinned in the document (changesets/05).
- Outside this repo: Forbid Items' own patches look not to block the sweep errand on a forbidden item marked by the vanilla Sweep tool (inferred from its code, not seen in game); Peter Han's to fix if real.

## Constraints
- Forbid Items is a soft dependency: Sweep Zones must keep working without it installed.
- Game runs for this task use the base game (stock runtime), not Moono: Jeremy has Moono set to its launcher (2026-12-22). If a Moono run is ever needed, `--launcher off` skips the launcher.
- Standing run rules: never save over an existing save; restore mods.json exactly; no -KeepGame; never stop a runner mid-run; narrowest test filter.
