## Task: OM-021
## Branch: OM-021-slicksters-arent-special
## Objective: New mod "Slicksters Aren't Special". A falling Slickster can land on an open Mechanical Airlock door, which every other land-based critter cannot. Change the Slickster's navigation so it lands like the others and never on an open mechanical airlock door.
## Folder: .context/tasks/OM-021-slicksters-arent-special/

## Phase State
- **Phase plan**: investigation → implementation → testing → completion
- **Completed**: investigation, implementation, testing, completion
- **Current**: completion   (status: done)
- **Next**: (none)
- **Loaded skill**: task-plan-phase-investigation
- **Branch**: OM-021-slicksters-arent-special
- **Attempts (current phase)**: 1

## Decisions
- Mod folder name: mods/slicksters-arent-special (repo layout: mods/<name>, tags <name>-v<ver>).
- Door scope (Jeremy, 2026-12-10): Slicksters match Hatches on every door — no landing on a non-solid door cell (open airlock, any pneumatic door); closed airlocks stay solid and landable.
- Patch point: postfix on `GravityComponents.IsLandableFakeFloor` (units/01-explore-report.md); navmesh untouched.

## Key Files
- (to be found by the investigation)

## Phase Handoff Log

## Progress
- [x] Investigate — units/01-explore-report.md: not the navmesh. `GravityComponents.IsLandableFakeFloor` returns the Floor NavTable check, else `IsValid(CellAbove(cell), NavType.Hover)`; doors keep `Grid.FakeFloor` on their top row while open, `HoverValidator` counts a fake floor as support, and Slicksters (FloaterNavGrid, tag Hoverer) have no Floor nav type, so they always take the Hover branch. Fix: one postfix on `IsLandableFakeFloor` returning false when only the Hover branch made a non-solid door cell landable. Template: mods/just-fall-already (Doors.cs tests).
- [x] Update this plan with findings and next steps
- [x] Jeremy: pneumatic doors — "Like Hatches": Slicksters fall through every door cell a walker falls through (open Mechanical Airlocks, Pneumatic Doors open or closed)
- [x] Scaffold the mod from mods/just-fall-already, implement the patch, write and run in-game tests (unit 02) — 5/5, ea10850
- [x] Review (unit 03) — 2 important (Duplicants affected; Slickster inside a horizontal open airlock), 3 nits
- [x] Fix all findings (unit 04) — Hoverer gate, Hatch floor test, 2 new tests; 7/7 green, red-then-green shown; a868a90
- [x] Workshop text: "Duplicants and other critters are not affected."
- [x] Compatibility re-run with Critters Fall Through Open Doors (-Steam 3816086407): 7/7 (run-20261210-155213)
- [x] Retro (retrospectives/icon.md) and friction entry
- [ ] PR; release when Jeremy chooses (preview image is his)
- Follow-up after merge (Jeremy): collapse `.context` to one node (or mods + common). No per-mod node for this mod.

## Open Questions / Blockers
- (none yet)

## Constraints
- In-game test runs take Jeremy's desktop; he said "go" for this task's tests in the same message that asked for the mod. Narrowest filter, minimal loadout, no -KeepGame, tests paced at game speed.
- No hedging language in Workshop text; Workshop writing style applies.
