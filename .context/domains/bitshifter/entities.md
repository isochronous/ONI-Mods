---
tags: automation-ribbon, harmony-patching
doc_id: doc-d67ed86b6928
description: "The classes and Harmony patches of the Bitshifter mod (src/Bitshifter): entry point and compatibility checks, 31-bit depth, display, side screen, NOT gate and overlay label guard, with locations and rules"
applies_to:
  - "mods/bitshifter/src/Bitshifter/**"
witness: loose
witness_digest: sha256:321482cdfc3cd222a40af0cc5e98d15e1b9f90008499e163abb0d15a34fb1c7c
---

# Bitshifter domain

## Overview
**Id:** blk-88f758ea7235  
**Tags:** bit-depth

Bitshifter lets the Automation Ribbon Reader and Ribbon Writer select any of bits 1 to 31 instead of 1 to 4, and draws the selected bit on the buildings. It also adds a ribbon toolkit of its own: the Ribbon Diagnostic Panel, the Fan-out Gate and the Any/All Detector (`mods/bitshifter/src/Bitshifter/Toolkit/`). Every other entity below is a vanilla game class the mod patches, or a mod class that does the patching. Source is in `mods/bitshifter/src/Bitshifter/`.

## Key Entities
**Id:** blk-0fc6620ccba9

### BitshifterMod
**Id:** blk-976bcafad5d2  
**Tags:** mod-entry-point, mod-compatibility

**Description**: The `UserMod2` entry point. Applies the toolkit's patches in `OnLoad` whatever other mods do, and the Reader and Writer patches in `OnAllModsLoaded` (not `OnLoad`) so the compatibility check sees every other mod's patches; it stands down from the Reader and Writer patches when another mod already widens the reader or writer.  
**Location**: `mods/bitshifter/src/Bitshifter/Mod.cs`

| Member | Type | Description |
|--------|------|-------------|
| Bits | const int (31) | Highest selectable bit. Bit 32 is the int's sign bit and the game tests bits with `> 0`, so it never reads as on |
| YieldToWorkshopIds / YieldToStaticIds | string[] | Digital CPU: Workshop 3244925649, staticID `OniSmallCpu` |
| Contested | MethodBase[] | `GetBitDepth` and `OnSpawn` on `LogicRibbonReader` and `LogicRibbonWriter`; an existing Harmony owner on any of them makes the mod stand down |

**Relationships**: `OnLoad` initialises PLib, registers `ModStrings` translations and applies the toolkit patch category (`Toolkit.PatchCategory`). `OnAllModsLoaded` calls `OverlayLabelGuard.Apply` first (always), then `WhyYield`; if that returns a reason it logs "Reader and Writer left alone: ..." and returns, otherwise it runs `harmony.PatchAllUncategorized` over the mod assembly.

### Reader and Writer bit depth
**Id:** blk-d5c2d70c3f11  
**Tags:** bit-depth, saved-state  
**Description**: `LogicRibbonReader.GetBitDepth` and `LogicRibbonWriter.GetBitDepth` are postfixed to return `Bits`. The bit selector side screen builds one row per `GetBitDepth()`, and both buildings already shift by the selected bit with no upper bound, so this is the whole functional change.  
**Location**: `mods/bitshifter/src/Bitshifter/Patches.cs` (`LogicRibbonReader_GetBitDepth_Patch`, `LogicRibbonWriter_GetBitDepth_Patch`)

**Relationships**: the selected bit is the game's own saved `selectedBit` field, so it is saved with the building and copied by copy-settings with no mod code.

### Display
**Id:** blk-cd081718a091  
**Tags:** kanim-art  
**Description**: Shared draw code for both buildings. Replaces the vanilla four bit lights with a two-digit seven-segment display of the selected bit (1-based) and one light for that bit's state.  
**Location**: `mods/bitshifter/src/Bitshifter/Patches.cs` (`Display`)

| Member | Type | Description |
|--------|------|-------------|
| ReaderAnim / WriterAnim | string | `bitshifter_ribbon_reader_kanim`, `bitshifter_ribbon_writer_kanim`, built by `tools/make_art.py` into `src/Bitshifter/anim/assets` |
| Signal, OutputLight, InputLight | KAnimHashedString | Symbols `signal_bloom`, `output_light_bloom`, `input_light_bloom` tinted with the building's on and off colours |
| Segments | KAnimHashedString[2,7] | Symbols `seg_a_1` to `seg_g_2`, shown or hidden per digit |
| WriterUpsideDown / ReaderUpsideDown | Orientation | R270 for the writer, R90 for the reader; at those orientations the digits trade places and each segment trades with its opposite |

**Relationships**: `LogicRibbonReaderConfig` and `LogicRibbonWriterConfig` `CreateBuildingDef` postfixes swap in the mod's kanims through `Display.UseAnim` (the vanilla art is kept with a warning if the kanim is missing). `LogicRibbonReader.UpdateVisuals` and `LogicRibbonWriter.UpdateVisuals` are replaced by prefixes that return false and call `Display.Update`.

### LogicBitSelectorSideScreen scroll view
**Id:** blk-3546b9b4bcd4  
**Tags:** side-screen  
**Description**: A postfix on `LogicBitSelectorSideScreen.SetTarget` wraps the rows' container in a `KScrollRect` (with `RectMask2D`, `LayoutElement` and `ContentSizeFitter`) the first time the screen is shown. The viewport is 1.5 times the height of the vanilla four rows, with a permanent scrollbar cloned from a vanilla side screen (a flat-colour bar is the fallback). The same postfix clamps layout widths to the details panel header (280 px against the vanilla 316 px ask).  
**Location**: `mods/bitshifter/src/Bitshifter/SideScreen.cs`

**Relationships**: `IsWrapped` checks the row list's direct parent so reopening the screen does not nest a second scroll view.

### NOT gate mask
**Id:** blk-5f2b3567543d  
**Tags:** not-gate, transpiler, vanilla-fallback  
**Description**: A transpiler on `LogicGate.UpdateState` replaces the single `& 15` (four-bit mask) with `Mask` = `(1 << 31) - 1`, so a NOT gate with a ribbon input inverts all 31 bits. If the method has no such mask or more than one, it is left alone and a warning is logged.  
**Location**: `mods/bitshifter/src/Bitshifter/Patches.cs` (`LogicGate_UpdateState_Patch`)

### OverlayLabelGuard
**Id:** blk-4919a4967bb1  
**Tags:** mod-compatibility  
**Description**: When Better Automation Overlay (Workshop 1878896484) is enabled, prefixes every `GetSetting` on its `LogicLabelSetting` labels so a label that has not spawned yet returns blank text instead of throwing a NullReferenceException every frame. Applies even when the rest of the mod stands down.  
**Location**: `mods/bitshifter/src/Bitshifter/OverlayLabelGuard.cs`

## Business Rules
**Id:** blk-de8c66751b82  
**Tags:** bit-depth, not-gate, mod-compatibility

- The reader and writer offer bits 1 to 31 and no more.
- A reader set to a high bit outputs that bit on a 1-bit wire, or the value shifted down by that many bits on a ribbon; a writer shifts its input up by the selected bit. This is the game's own shifting; the mod changes no arithmetic.
- The NOT gate inverts 31 bits. Other gates already work on every bit; Buffer and Filter output a single bit, as in the base game.
- The mod stands down from the Reader and Writer patches and logs the reason when Digital CPU is enabled, or when any other mod has Harmony-patched `GetBitDepth` or `OnSpawn` on the reader or writer by the time all mods have loaded. The toolkit buildings stay.
- Removing the mod leaves a building set above bit 4 working; the vanilla side screen shows no selection for it until a bit is picked again.
- The mod uses PLib (`PUtil.InitLibrary` in `OnLoad`; the Ribbon Diagnostic Panel's and the Any/All Detector's side screens are built with `PeterHan.PLib.UI`) and registers its strings through `Translations.Register` with `ModStrings` (`.po` files in `src/Bitshifter/translations`). It has no options.
- In the automation overlay the Fan-out Gate, the Any/All Detector and the Ribbon Diagnostic Panel draw behind the logic wires, as vanilla gates do: their configs tag them `GameTags.OverlayBehindConduits` (vanilla `OverlayModes.Logic` puts that tag 0.2 behind the wire layer and `OverlayInFrontOfConduits` 0.2 in front). The Ribbon Reader and Writer keep the vanilla in-front tag. Better Automation Overlay changes none of this.
- The Any/All Detector watches the bits picked in its bit selector, ignoring bit 32. Any mode is on when at least one watched bit is on, `(input & mask) != 0`; All mode is on when every watched bit is on, `(input & mask) == mask`, so All with no bits picked is on and Any with no bits picked is off. A new detector is in Any mode with no bits picked. With the ribbon input unwired the output is off and the art plays `off`, in either mode and whatever is picked. The detector adds no code of its own for timing: it reads its input once per logic tick and sets its output as a signal event, so the output is one tick behind the input, as with a gate (test `OneTickDelay`). Copy settings carries the mode and the bits.

## Key Code Paths
**Id:** blk-2fe104dbf053  
**Tags:** mod-entry-point, side-screen, kanim-art, in-game-testing

- **Startup and yield check**: `OnAllModsLoaded` runs the guard, `WhyYield`, then `PatchAllUncategorized`; `BitshifterMod.Yielded` records the outcome; toolkit patches are applied by category in `OnLoad` whatever the yield — see `mods/bitshifter/src/Bitshifter/Mod.cs`
- **Drawing the selected bit**: `UpdateVisuals` prefix, `Display.Update`, `SetDigit` — see `mods/bitshifter/src/Bitshifter/Patches.cs`
- **Scrolling bit list**: `SetTarget` postfix, `WrapRows`, `UnwrapRows`, `FitUnderHeader` — see `mods/bitshifter/src/Bitshifter/SideScreen.cs`
- **Ribbon toolkit**: buildings that stay available when Bitshifter yields, registered from the `Toolkit.Buildings` table (menu spot, tech) under the `BitshifterToolkit` patch category — see `mods/bitshifter/src/Bitshifter/Toolkit/`. The Ribbon Diagnostic Panel (`RibbonDiagnosticPanel*.cs`, PLib grid side screen), the Fan-out Gate (`FanoutGate*.cs`: 1-bit input, ribbon output, sends a saved bit mask while the input is on) and the Any/All Detector (`AnyAllDetector*.cs`: ribbon input, 1-bit output, tests the input against a saved bit mask and a saved Any or All mode). The gate and the detector use the vanilla bit selector and share `IPickedBits` (`IPickedBits.cs`): a multi-highlight `RefreshToggles` postfix and a scroll wrap on `SetTarget` that is removed again for other targets when the mod has yielded, both in `ToolkitPatches.cs` and both keyed on `IPickedBits`. The detector's mode screen (`AnyAllDetectorSideScreen.cs`, built with PLib: an Any button and an All button) sits at sort order 1, above the vanilla bit selector. The gate's art has one "active" lamp and no tints: it plays `off` with neither port wired, `on_1` while the input is on and `on_0` while it is off (`AnimOff`, `AnimInputOn`, `AnimInputOff`). The detector's art has no tints either: it plays `off` while the input is unwired, otherwise `{any|all}_{0|1}_r{0..3}` for its mode, its output state and the building's orientation (`AnyAllDetector.AnimName`)
- **Overlay crash guard**: `OverlayLabelGuard.Apply` — see `mods/bitshifter/src/Bitshifter/OverlayLabelGuard.cs`
- **Art build**: `tools/make_art.py` writes the reader and writer kanims from the game's own, and the panel, gate and detector kanims from the artist's exports in `anim-original/` (bounds fixed, files named after the asset folder: the export `anim-original/fanout_gate/logic_fanout_*` becomes `src/Bitshifter/anim/assets/fanout_gate/fanout_gate_*`); new art from the artist replaces the export there and is rebuilt, never edited in `anim/assets`; `--check` fails when committed kanims differ from a fresh build; `common/tools/Kanim/kanim.py list` names a kanim's anims. The detector row (`DETECTOR`, `EXPORTS`) also bakes 16 anims `{any,all}_{0,1}_r{0..3}` from the artist's `0` and `1` (`baked_detector_anims`): each drops the other mode's glyph element and turns the kept glyph element's matrix to cancel the building's rotation (`turned_glyph`), so the code only plays an anim by name. The `REPAINT` table paints `anim-original/any-all_detector/ampersand_replacement.png` into the ampersand's cells of the texture, the one exception to copying an export's texture byte for byte; every other pixel is the export's, and the exports in `anim-original/` stay unedited
- **Tests**: in-game tests in `mods/bitshifter/src/Bitshifter.Tests/` (`AnyAllDetector.cs`, `Compatibility.cs`, `DiagnosticPanel.cs`, `FanoutGate.cs`, `Gates.cs`, `Readout.cs`, `Settings.cs`, `SideScreen.cs`, `Signals.cs`; rigs in `Rig.cs`)

## Related
**Id:** blk-d6aecc1ac010

- See also: [glossary](glossary.md)
