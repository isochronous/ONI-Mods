---
tags: critter-sensor, automation-ribbon
doc_id: doc-e15265e4bb1e
description: "Overview of the Multichannel Critter Sensor mod: the ribbon-output critter and egg counter it adds with species filters and thresholds, and a map of its source, art, tests and publish folders"
applies_to:
  - "mods/multichannel-critter-sensor/**"
witness: none
---

# multichannel-critter-sensor

## What this is
**Id:** blk-3ed615c5605e  
**Tags:** kanim-art, side-screen, mod-strings, signal-threshold

Multichannel Critter Sensor is an Oxygen Not Included mod that adds a room-based critter and egg counter for the Automation Ribbon. It counts critters and eggs in its room like the vanilla Critter Sensor, lets the player choose which species and egg types to count, and writes a 4-bit value to its ribbon output port, with combined or separate critter/egg thresholds and rising/falling count pulses. The building has its own kanim art by 3GuB, used with permission, and a side screen built from PLib UI plus clones of the vanilla threshold editors. Version 0.3.0 is released on the Steam Workshop (id 3804039425); `mod_info.yaml` sets `supportedContent: ALL` and `minimumSupportedBuild: 744825`. The mod is available in English, Chinese (Simplified), Korean and Russian.

## Where things are
**Id:** blk-c1548a895d61  

- `src/MultichannelCritterSensor/`: the mod. `Mod.cs` (entry point), `MultichannelCritterSensorConfig.cs` (building definition), `MultichannelCritterSensor.cs` (the counting component), `MultichannelCritterSensorSideScreen.cs` (the side screen), `ThresholdAdapter.cs` (exposes a threshold to the cloned vanilla editor), `Patches.cs` (build menu, research and details-screen patches), `ModStrings.cs`, `mod.yaml`, `mod_info.yaml`.
- `src/MultichannelCritterSensor/anim/` and `anim-original/`: the sensor's kanim art and the original art it came from; `translations/` holds the `.pot` template and `.po` files.
- `src/MultichannelCritterSensor.Tests/`: in-game tests (`Config.cs`, `Counting.cs`, `SideScreen.cs`, shared `Kit.cs`).
- `publish/`: Workshop material (`workshop-description.txt`, `workshop-id.txt`, `logo.jpg`, `preview.gif`).
- `README.md`, `CHANGELOG.md`: user-facing description and release history.
- Knowledge-store documents: [entities](entities.md) and [glossary](glossary.md) beside this overview, and the shared [standards](../../standards/README.md) (code style, error handling, naming conventions), each with a section for this mod.
