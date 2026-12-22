---
tags: building-materials, game-tag
doc_id: doc-80daee60c665
description: "Overview of the Refined Building mod: how refined metals are made usable wherever a building asks for Metal Ore, its version, unlisted Workshop status and supported content, and a map of its source, tests and publish folders"
applies_to:
  - "mods/refined-building/**"
witness: none
---

# refined-building

## What this is
**Id:** blk-d87d99e6bbcc

Refined Building is an Oxygen Not Included mod that lets every refined metal be used wherever a building asks for raw Metal Ore: wire, pneumatic doors and airlocks, mesh tiles, batteries, pumps, valves, vents, coal generators, the electrolyzer, sinks and showers. After the game loads its element table, every solid element tagged `RefinedMetal` that lacks the `Metal` tag gets it, so the refined metals appear in those buildings' material lists. It finds the metals at runtime, so it covers the base game, the enabled DLCs and refined metals added by other mods. Buildings that ask for Refined Metal are untouched. It does the same job as Cairath's Refined Metals Usable As Raw Metals, without a fixed list. Version 1.0.1 is built; `publish/retired.txt` records that the mod is unlisted on the Workshop (id 3806989781) because an existing mod already does this job. `mod_info.yaml` sets `supportedContent: ALL` and `minimumSupportedBuild: 744825`.

## Where things are
**Id:** blk-eecf05761bd9  

- `src/RefinedBuilding/`: the mod. `Mod.cs` (entry point), `Patches.cs` (the postfix on `ElementLoader.Load` that tags the metals), `mod.yaml`, `mod_info.yaml`.
- `src/RefinedBuilding.Tests/`: in-game tests (`RefinedMetals.cs`).
- `publish/`: Workshop material (`workshop-description.txt`, `workshop-id.txt`, `retired.txt`).
- `README.md`, `CHANGELOG.md`: user-facing description and release history.
- Knowledge-store documents: [entities](entities.md) and [glossary](glossary.md) beside this overview, and the shared [standards](../../standards/README.md) (code style, error handling, naming conventions), each with a section for this mod.
