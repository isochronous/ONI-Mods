## Task: OM-021
## Branch: OM-021-slicksters-arent-special
## Objective: New mod "Slicksters Aren't Special". A falling Slickster can land on an open Mechanical Airlock door, which every other land-based critter cannot. Change the Slickster's navigation so it lands like the others and never on an open mechanical airlock door.
## Folder: .context/tasks/OM-021-slicksters-arent-special/

## Phase State
- **Phase plan**: investigation → implementation → testing → completion
- **Completed**: (none)
- **Current**: investigation   (status: in-progress)
- **Next**: implementation
- **Loaded skill**: task-plan-phase-investigation
- **Branch**: OM-021-slicksters-arent-special
- **Attempts (current phase)**: 1

## Decisions
- Mod folder name: mods/slicksters-arent-special (repo layout: mods/<name>, tags <name>-v<ver>).

## Key Files
- (to be found by the investigation)

## Phase Handoff Log

## Progress
- [ ] Investigate: why a falling Slickster can land on an open mechanical airlock door when other land critters cannot (its nav grid / fall logic vs. theirs), and the smallest patch that removes the special case ← IN PROGRESS
- [ ] Update this plan with findings and next steps
- [ ] Scaffold the mod from the repo's existing mod pattern and implement the patch
- [ ] In-game tests (one per behaviour)
- [ ] Review, retro, PR

## Open Questions / Blockers
- (none yet)

## Constraints
- In-game test runs take Jeremy's desktop; he said "go" for this task's tests in the same message that asked for the mod. Narrowest filter, minimal loadout, no -KeepGame, tests paced at game speed.
- No hedging language in Workshop text; Workshop writing style applies.
