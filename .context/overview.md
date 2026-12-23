---
tags: mod-build, release-process, steam-workshop, common-submodule
description: "Overview of the ONI-Mods monorepo: its 23 mods under mods/ with a line on each, the shared common/ build kit submodule, the solution and props files, GitHub folder, and where each part of the repository lives"
---

# ONI-Mods

## What this is
**Id:** blk-8d8441ddc4a4

ONI-Mods is the monorepo for isochronous's Oxygen Not Included mods: 23 mods, one folder each under `mods/`, built from one solution (`ONI-Mods.sln`) against a shared build kit. Players get the mods from the Steam Workshop and from this repo's GitHub Releases; the repo is also where issues are filed. Each mod is released on its own, tagged `<mod>-v<version>`. The mods were separate repositories until October 2026; each one's history was brought here with it.

The shared build, in-game test harness and release tools live in `common/`, a git submodule of [oni-mods-common](https://github.com/isochronous/oni-mods-common). `Directory.Build.props` points every project at it as `$(OniCommon)`. A mod build deploys the mod into the game's local mods folder.

## Where things are
**Id:** blk-7aa672e09782

- `mods/` — the 23 mods, one folder each; this node covers them through `applies_to`, not through nodes of their own. Each mod follows one shape:
  - `<mod>/src/<ModName>/` — the mod's code, `mod.yaml`, `mod_info.yaml` and, where it has them, `anim/` and `assets/`.
  - `<mod>/src/<ModName>.Tests/` — the mod's in-game tests.
  - `<mod>/publish/` — Workshop description, preview and release files.
  - `<mod>/README.md`, `<mod>/CHANGELOG.md` — what the mod does and what changed per version.
  - `<mod>/tools/` — art or helper scripts, in `bitshifter`, `detect-any-element`, `jumper-bridges`, `natural-backwalls-everywhere` and `smart-weight-plate`.
- `common/` — submodule oni-mods-common: `oni-mod.props` and `oni-mod.targets` (shared build and deploy), `ilrepack-plib.targets`, `src/Translations.cs`, and `tools/` (Release, WorkshopUpload, ModTest, TestRunner, SaveRunner, WorldgenDriver, Kanim, MakePreview, ModCheck, Translations). It is its own store, with its own `.context/`.
- `ONI-Mods.sln` — the solution holding every mod project and its tests.
- `Directory.Build.props` — defines `$(OniCommon)`, the path to `common/`.
- `README.md` — mod list, build instructions and how releases are tagged.
- `.github/` — `workflows/label-mod.yml` (labels an issue with the mod named in the form's Mod answer) and `ISSUE_TEMPLATE/` (bug report and feature request forms).
- `.claude/commands/release-mods.md` — the `/release-mods` command that runs `common/tools/Release/release_mods.py`.
- `.gitmodules`, `.gitattributes`, `.gitignore` — repo plumbing.
- `.context/` — this store's one node: [standards](standards/README.md) (code style, error handling, naming conventions and player-facing text, each with one specifics section per mod), `domains/` (one folder per mod listed under Mods, plus [game-interfaces](domains/game-interfaces.md), [game-storage](domains/game-storage.md), [game-updates](domains/game-updates.md) and [tooling-friction](domains/tooling-friction.md)), [workflows](workflows/) (branching, commit conventions, CI/CD, task-plan phases), [testing](testing/) (unit and integration conventions), [decisions](decisions/), [retrospectives](retrospectives/) and `tasks/`. `projects.md` lists `common` and each mod folder.

There is no top-level `tools/` or `scripts/` folder; shared tooling is under `common/tools/`.

## Mods
**Id:** blk-ba4a5bb05f07

One line per mod in `mods/`. A linked mod has an overview, entities and glossary under `domains/<mod>/` and a specifics section in each of the [standards](standards/README.md); the others have none yet.

- [`bitshifter`](domains/bitshifter/overview.md) — the Automation Ribbon Reader and Writer can select any of bits 1-31 instead of 1-4, and show the selected bit on the building.
- [`corner-build-anything`](domains/corner-build-anything/overview.md) — duplicants can build and deconstruct any building through a diagonal gap; bridges count from either end.
- [`detect-any-element`](domains/detect-any-element/overview.md) — the element sensors get an Any choice that fires on any element, gas, liquid or item.
- [`dont-count-eggs-on-rails`](domains/dont-count-eggs-on-rails/overview.md) — critter sensors no longer count eggs riding a conveyor rail through the room.
- `fast-wireless-automation-fix` — stops Fast Wireless Automation+ emitters of a newly loaded colony from calling the receivers of the previous one; requires Fast Wireless Automation+.
- `fridge-thresholds-extended` — makes the High and Low threshold sliders of Storage Refrigerator Thresholds drive the automation port of more fridges and freezers, and keeps them in charge of the Smart Storage Locker's port on load.
- `injury-report` — hovering a Duplicant's Fleeing status shows what it is running from and where, and an injury status shows what hurt it, by how much and when.
- [`jumper-bridges`](domains/jumper-bridges/overview.md) — an Automation Wire or Ribbon Bridge, or a power bridge, can have an end directly on any port cell, which then counts as connected.
- [`just-fall-already`](domains/just-fall-already/overview.md) — a critter whose footing a door just took away falls at once.
- [`motion-sensor-range`](domains/motion-sensor-range/overview.md) — the Duplicant Motion Sensor's range is set by a slider in its side screen (2-16 tiles, default 4).
- [`multichannel-critter-sensor`](domains/multichannel-critter-sensor/overview.md) — adds a room-based critter and egg counter that outputs on an Automation Ribbon, with a choice of species and egg types.
- [`natural-backwalls-everywhere`](domains/natural-backwalls-everywhere/overview.md) — gives every biome the natural backwall tiles the Aquatic Planet Pack places, with the material chosen from the biome's own solids and adjustable coverage.
- [`no-magic-fridges`](domains/no-magic-fridges/overview.md) — a powered fridge only ever cools, its contents share heat, and food colder than 1 C is never warmed.
- `ovagros-overhead` — Ovagro grows from ceilings: Pips plant the seeds on natural ceilings, Duplicants in flipped Farm Tiles and Hydroponic Farms, and the vines grow along the ceiling.
- [`refined-building`](domains/refined-building/overview.md) — every refined metal can be used wherever a building asks for raw Metal Ore.
- [`salty-surf`](domains/salty-surf/overview.md) — the Mechanical Surfboard runs on Salt Water as well as Water.
- `slicksters-arent-special` — a falling Slickster drops through doors the way a Hatch does, instead of landing on an open Mechanical Airlock.
- [`smart-weight-plate`](domains/smart-weight-plate/overview.md) — adds a weight plate with a low and a high threshold, so its signal behaves like a reservoir's.
- `smooth-borders` — draws the neutronium wall around every asteroid flat, one thickness along each whole edge.
- [`storage-pod-redux`](domains/storage-pod-redux/overview.md) — adds the 1x1 Storage Pod and Cool Pod, buildable anywhere including inside rockets; a rewrite of Skyrunner's Storage Pod.
- [`sweep-zones`](domains/sweep-zones/overview.md) — adds a Sweep Zones tool: painted zones mark debris for sweeping and puddles for mopping at the painted priority.
- [`upgrade-planner`](domains/upgrade-planner/overview.md) — a box-drag tool that marks buildings to be rebuilt in another material or as another type, such as plain pipes to insulated.
- [`vent-freeze-fix`](domains/vent-freeze-fix/overview.md) — fixes a save/load bug with liquid vents.
