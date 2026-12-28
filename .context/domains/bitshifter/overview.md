---
tags: automation-ribbon
doc_id: doc-2c0ed248f881
description: "What the Bitshifter mod does (31-bit selection on the Ribbon Reader and Writer, amber display, NOT gate), its version, and where its source, tests, art tool, README and publish folder sit"
applies_to:
  - "mods/bitshifter/**"
witness: none
---

# bitshifter

## What this is
**Id:** blk-037b09df0318  
**Tags:** bit-depth, not-gate, side-screen, mod-compatibility

Bitshifter is an Oxygen Not Included mod that lets the Automation Ribbon Reader and Ribbon Writer select any of bits 1 to 31 instead of 1 to 4, so one ribbon can carry up to 31 independent signals. The bit selector side screen lists Bit 1 to Bit 31 in a scroll view, both buildings show the selected bit on an amber two-digit display with a light for that bit's state, and a NOT gate on a ribbon inverts all 31 bits. The mod steps aside and logs it when Digital CPU is enabled or another mod already patches the reader's or writer's bit depth. Version 1.4.0 in `mod_info.yaml`, minimum supported build 744825, published on the Steam Workshop. Players of ribbon-based automation builds use it.

## Where things are
**Id:** blk-977e72b83a82

Top-level folders and key files:

- `src/Bitshifter/`: the mod. `Mod.cs` (entry point and compatibility checks), `Patches.cs` (bit depth, building defs, visuals, display and NOT gate patches), `SideScreen.cs` (the 31-bit selector), `OverlayLabelGuard.cs` (keeps Better Automation Overlay labels working), `ModStrings.cs` (the strings tree), `translations/` (`Bitshifter.pot` and the `ko`, `ru`, `zh` `.po` files), `anim/` (the built kanims), `mod.yaml`, `mod_info.yaml`.
- `src/Bitshifter/Toolkit/`: the ribbon toolkit buildings that stay available when the mod yields. `Toolkit.cs` (the building table: menu spot, tech), `ToolkitPatches.cs` (registration and the shared bit-selector patches), `IPickedBits.cs` (the interface those patches key on), `FanoutGate.cs` and `FanoutGateConfig.cs`, `AnyAllDetector.cs`, `AnyAllDetectorConfig.cs` and `AnyAllDetectorSideScreen.cs`, `RibbonDiagnosticPanel.cs`, `RibbonDiagnosticPanelConfig.cs` and `RibbonDiagnosticPanelSideScreen.cs`.
- `src/Bitshifter.Tests/`: in-game tests for compatibility, the diagnostic panel and its look, the fan-out gate, the any/all detector, gates, overlay layer, readout, settings, side screen and signals; rigs in `Rig.cs`.
- `anim-original/`: the artist's exports for the toolkit buildings, one folder per building.
- `tools/make_art.py`: builds the reader and writer kanims from the game's own and the toolkit kanims from `anim-original/`.
- `README.md`: what the mod does, compatibility, installing and how it works.
- `CHANGELOG.md`: release notes per version.
- `publish/`: Workshop description, tags, preview image and the packaged mod.

Its knowledge-store documents: [entities](entities.md) and [glossary](glossary.md) beside this overview, and the shared [standards](../../standards/README.md) (code style, error handling, naming conventions), each with a section for this mod.
