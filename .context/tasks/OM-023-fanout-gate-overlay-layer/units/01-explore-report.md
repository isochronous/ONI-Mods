# Unit 01 report: why the Fan-out Gate draws over wires in the automation overlay

## Answer in one paragraph

BAO plays no part in this. The draw order is set by the vanilla automation overlay, from a tag on the building's prefab. `OverlayModes.Logic.OnVisibleOtherTargetAdded` moves every visible non-wire overlay target to a fixed depth when the overlay opens:
- `GameTags.OverlayBehindConduits` puts it 0.2 behind the logic wire layer.
- `GameTags.OverlayInFrontOfConduits` puts it 0.2 in front.

Vanilla logic gates carry `OverlayBehindConduits`. The Fan-out Gate carries `OverlayInFrontOfConduits`, copied with the rest of the Ribbon Writer's config. So wires draw over the vanilla gates and under the Fan-out Gate.

This is Bitshifter's fault. The fix is a one-line tag change in `FanoutGateConfig.DoPostConfigureComplete`.

## The mechanism (vanilla, not BAO)

Decompiled from the live `Assembly-CSharp.dll` (F:\SteamLibrary\...\Managed) with ilspycmd 9.1. Full project output is in the scratchpad at `C:\Users\thegr\AppData\Local\Temp\claude\s\050772606671\scratchpad\gamefull`.

- `OverlayModes.Logic.Update` (gamefull/OverlayModes.cs:1385-1400) walks `gameObjPartition`, built from `HighlightItemIDs`. Wires, bridges, ribbons and ribbon bridges are logic targets. Every other building goes through `AddTargetIfVisible(..., objectTargetLayer, onVisibleOtherTargetAddedDelegate)`.
- `OverlayModes.Logic.OnVisibleOtherTargetAdded` (gamefull/OverlayModes.cs:1359-1380):
  ```csharp
  if (component.HasTag(GameTags.OverlayInFrontOfConduits))
      z = Grid.GetLayerZ(Grid.SceneLayer.LogicWires) - 0.2f;
  else if (component.HasTag(GameTags.OverlayBehindConduits))
      z = Grid.GetLayerZ(Grid.SceneLayer.LogicWires) + 0.2f;
  ```
  `Grid.GetLayerZ` is `-0.5 - layer * LayerMultiplier` (Grid.cs:1610). A higher scene layer therefore has a more negative z, and more negative is nearer the camera. So -0.2 means in front of the wires and +0.2 means behind them.
- A building with neither tag keeps its own SceneLayer depth. For `LogicGates` that is 14, in front of `LogicWires` at 13 (Grid.cs:590-591). Removing the tag alone would leave the gate in front of the wires.
- `Disable` puts every target back at its default depth (OverlayModes.cs:1198-1203), so the change only lasts while the overlay is open.
- The frozen previous build (F:\ONI-Frozen\APP) has the same logic, inlined in a lambda (frozen OverlayModes.cs:1396-1402). This is long-standing vanilla behaviour, not something U60 changed.

### Which vanilla buildings sit where (grep over the full decompile)

- **Behind the wires** (`OverlayBehindConduits`):
  - `LogicGateBaseConfig.DoPostConfigureComplete` (LogicGateBaseConfig.cs:75). This covers AND, OR, XOR, NOT, Multiplexer and Demultiplexer.
  - `LogicGateBufferConfig.cs:51` and `LogicGateFilterConfig.cs:51`, which override and tag again.
  - `LogicMemoryConfig.cs:43`.
  - Pumps, bottlers, reservoirs, `CometDetector`, `PixelPack`.
- **In front of the wires** (`OverlayInFrontOfConduits`):
  - `LogicRibbonReaderConfig.cs:35` and `LogicRibbonWriterConfig.cs:34`.
  - Every sensor, `LogicSwitch`, `LogicPowerRelay`, `LogicHammer`, `LogicAlarm`, `LogicCounter`.
  - Valves, filters and vents.

## BAO checked: it does not touch the draw order

- The Workshop item is `F:\SteamLibrary\steamapps\workshop\content\457140\1878896484\16792088023546730115_legacy.bin`. It is a zip holding `BetterLogicOverlay.dll` (staticID `Aze.BetterLogicOverlay`, version 2026.6.15.1). It is byte-identical (sha256 9d17871d...) to the copy in `Documents\Klei\OxygenNotIncluded\mods\Steam\1878896484`.
- The decompile is in the scratchpad at `C:\Users\thegr\AppData\Local\Temp\claude\s\050772606671\scratchpad\bao\src`. It contains exactly these Harmony patches:
  - `ElementLoader.CopyEntryToElement`
  - `Localization.Initialize` and `SetLocale`
  - `GeneratedBuildings.LoadGeneratedBuildings` (adds label components, `ApplySettingsToDefs`)
  - `OverlayModes.Logic.AddUI`, `FreeUI`, `UpdateUI`, `Enable` and `Disable` (labels, `LogicOverlayLabels`)
  - One transpiler on `OverlayModes.Logic.UpdateUI` that wraps `LogicCircuitNetwork.IsBitActive` (the "Fix Wire Overwriting" option, `GateOutputColor_Patch`). Despite its name, this option is about port colour, not draw order. Its tooltip says "green signals will not make a red output port display as green".
- Nothing in BAO mentions `SceneLayer`, `GetLayerZ`, either overlay tag, or `OnVisibleOtherTargetAdded`.
- I scanned every installed mod DLL under `Documents\Klei\OxygenNotIncluded\mods`. None references `OnVisibleOtherTargetAdded`, so no mod in Jeremy's loadout changes this mechanism. Several mods (including our MultichannelCritterSensor and SmartWeightPlate) only tag their own buildings.
- **Conclusion:** the order "wires over gates" is what vanilla does whether BAO is on or off. The report linked it to BAO, but the link is a coincidence of when Jeremy looked. Note also that mods.json currently has BAO `"enabled": false`.

## The Fan-out Gate property that causes it

- `mods/bitshifter/src/Bitshifter/Toolkit/FanoutGateConfig.cs:52`: `go.GetComponent<KPrefabID>().AddTag(GameTags.OverlayInFrontOfConduits);`
- This was copied from `LogicRibbonWriterConfig.DoPostConfigureComplete`. The class doc at FanoutGateConfig.cs:12-13 says "The other values are the Ribbon Writer's". The Writer is a ribbon adapter that vanilla keeps in front. The Fan-out Gate behaves as a gate, so it should follow `LogicGateBaseConfig`.
- Everything else already matches a vanilla gate (FanoutGateConfig.cs:28-31, 45):
  - `ObjectLayer.LogicGate`
  - `SceneLayer.LogicGates`
  - `ViewMode = OverlayModes.Logic.ID`
  - Registration with `OverlayModes.Logic.HighlightItemIDs`

  Only the tag decides the overlay depth.

## Recommended fix

Smallest change, in Bitshifter only. In `FanoutGateConfig.DoPostConfigureComplete`, replace `GameTags.OverlayInFrontOfConduits` with `GameTags.OverlayBehindConduits`, which is what `LogicGateBaseConfig.cs:75` does. Then update the class summary (lines 12-13), which says the values are the Ribbon Writer's, to say the overlay layering is a gate's.

Alternatives:
- **Remove the tag only.** Rejected: with no tag the gate keeps SceneLayer `LogicGates` (14) and stays in front of the wires.
- **Patch BAO or the overlay.** Not justified: neither is at fault.

## Other Bitshifter buildings

- **Ribbon Diagnostic Panel:** same tag (`RibbonDiagnosticPanelConfig.cs:53`), so it also draws over wires in the overlay. Whether that is a bug is a design call for Jeremy.
  - The panel is a display and switch, like vanilla sensors and the Ribbon Reader and Writer, which all stay in front.
  - Its config summary says it keeps the Writer's LogicGate layer "so the panel can sit in front of other buildings".
  - My recommendation is to leave it in front, so its digits stay readable when a wire runs across it. If Jeremy wants every toolkit building to match the gates, it is the same one-line change.
- **Reader and Writer:** these are vanilla buildings with the vanilla `OverlayInFrontOfConduits` tag. Bitshifter only swaps their kanim and patches `GetBitDepth` and `UpdateVisuals`, never their tags. They draw over wires exactly as in vanilla, so nothing to fix.

## How an in-game test could check it

- **Layer(0) prefab check:**
  - `Assets.GetPrefab(FanoutGateConfig.ID)` has `GameTags.OverlayBehindConduits` and not `OverlayInFrontOfConduits`.
  - It has the same overlay tag as `Assets.GetPrefab(LogicGateAndConfig.ID)`.
  - Optionally, the panel keeps `OverlayInFrontOfConduits`, if Jeremy decides it stays in front.
- **Layer(1) behaviour check** (the pattern already used in `Bitshifter.Tests/Compatibility.cs:78-79` and `DiagnosticPanelLook.cs:78-84`):
  1. Build a Fan-out Gate and a vanilla AND gate, each with a logic wire across one of its cells.
  2. Centre the camera on them, because the z change only happens for targets inside the visible extents.
  3. Call `OverlayScreen.Instance.ToggleOverlay(OverlayModes.Logic.ID)`, with cleanup back to `None`.
  4. Wait a few frames.
  5. Assert that `gate.transform.GetPosition().z` is greater than `Grid.GetLayerZ(Grid.SceneLayer.LogicWires)` (behind the wires) and equals the AND gate's z.
  6. Leave the overlay and assert that the depth is back to `Grid.GetLayerZ(Grid.SceneLayer.LogicGates)`.
- A screenshot through the harness in the overlay would show it to Jeremy directly.

## Side finding (out of scope, for the coordinator)

`FanoutGate` implements `ILogicRibbonBitSelector` (FanoutGate.cs:23). Under BAO, `ApplySettingsToDefs` therefore gives it a `LogicRibbonBitSelectorSetting` label, which shows `GetBitSelection() + 1`. For the gate, `GetBitSelection` returns the lowest picked bit, or -1 (FanoutGate.cs:159-167). The overlay label will read the lowest picked bit, or "0" when none is picked, not the gate's mask. This should be checked in game with BAO on. It may deserve its own task.

## Store pointers: did they apply?

- `entities.md` and `glossary.md` applied: they gave the BAO Workshop id and the toolkit layout.
- `standards/*` were not needed for a read-only explore.
- `game-updates.md` was useful for the frozen-build location.
- No miss that governed this work. No pointer reason disagreed with its record.
- The store has nothing on the overlay layer tags. A short block in `entities.md` under the Ribbon toolkit (gates are `OverlayBehindConduits`, displays and adapters are `OverlayInFrontOfConduits`) would have shortened this.

## ICON / ks friction

None. `ks read` on both pointers worked first time. The handoff warned about one record with no coverage (`mods/bitshifter:tags.md`), which did not affect this work.
