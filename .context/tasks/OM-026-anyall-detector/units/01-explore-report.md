# Unit 01 report: the Fan-out Gate end to end, as the pattern for the Any/All Detector

Read-only. Paths are relative to `mods/bitshifter/` unless they start with `common/` or `.context/`. Vanilla code: `C:/dev/oni-decompiled` **does not exist** (`ls: cannot access 'C:/dev/oni-decompiled'`). I decompiled single types with `ilspycmd -t <Type>` from `F:/SteamLibrary/steamapps/common/OxygenNotIncluded/OxygenNotIncluded_Data/Managed/Assembly-CSharp.dll` into the scratch folder `C:/Users/thegr/.claude/jobs/73b6bf75/tmp/om26/<Type>.cs`. Line numbers marked "(decomp)" refer to those files.

## 1. File-by-file map of the Fan-out Gate

### `src/Bitshifter/Toolkit/FanoutGateConfig.cs` (56 lines): the building def
- `ID = "FanoutGate"` (:18). `CreateBuildingDef(ID, 2, 1, "fanout_gate_kanim", 30, 30f, TIER0, REFINED_METALS, 1600f, Anywhere, noise NONE, decor PENALTY.TIER0)` (:22-24). These are the Ribbon Writer's values. Vanilla gates use hp 10 and 3 s build time (`LogicGateBaseConfig` :15 decomp). The detector copies all of it and changes ID and kanim.
- `Overheatable/Floodable/Entombable = false`, `PermittedRotations = R360`, `ViewMode = Logic`, `ObjectLayer = LogicGate`, `SceneLayer = LogicGates`, `AlwaysOperational = true` (:25-33). Copy all of it.
- Ports (:35-44): `LogicPorts.Port.InputPort(FanoutGate.InputPort, new CellOffset(0, 0), ...)` and `LogicPorts.Port.RibbonOutputPort(FanoutGate.OutputPort, new CellOffset(1, 0), ...)`, both with `show_wire_missing_icon: true`. **The detector changes both**: `RibbonInputPort` at (0,0) and `OutputPort` (1-bit) at (1,0). This is the vanilla Ribbon Reader's pair: `LogicRibbonReaderConfig` :102-103 (decomp), `RibbonInputPort(INPUT_PORT_ID, new CellOffset(0, 0), ...)` and `OutputPort(OUTPUT_PORT_ID, new CellOffset(1, 0), ...)`. Vanilla 2x1 gates also have input (0,0) and output (1,0): `LogicGateBufferConfig`/`LogicGateFilterConfig`/`LogicGateNotConfig` :8-12 (decomp). Decision 1 (screen = left cell = input) matches. The art's screen glyphs sit at x = -98.9, the left cell's centre, and `output_disc` sits at x = 141.8 (`kanim.py dump`, §5).
- `def.AddSearchTerms(SEARCH_TERMS.AUTOMATION)` and `GeneratedBuildings.RegisterWithOverlay(OverlayModes.Logic.HighlightItemIDs, ID)` (:45-46). Copy both.
- `DoPostConfigureComplete` (:50-54): `go.AddOrGet<FanoutGate>()` and `AddTag(GameTags.OverlayBehindConduits)` (lesson blk-6644b2fc268f: check the tag against vanilla gates; `LogicGateBaseConfig` :75 decomp uses BehindConduits). Copy it. If the glyph uses symbol overrides (option B in §5), also add `SymbolOverrideControllerUtil.AddToPrefab(go)` here, as `mods/detect-any-element/src/DetectAnyElement/AnyGlyph.cs:118-121` does.
- Strings come in through the alias `PREFAB = Bitshifter.ModStrings.BUILDINGS.PREFABS.FANOUTGATE` (:5).

### `src/Bitshifter/Toolkit/FanoutGate.cs` (188 lines): the runtime
- `[SerializationConfig(MemberSerialization.OptIn)]`, `KMonoBehaviour, ILogicRibbonBitSelector, IRender200ms` (:22-23).
- Port ids `HashedString("FanoutGateInput")` and `("FanoutGateOutput")` (:25-26). `Mask = (int)((1L << BitshifterMod.Bits) - 1)` covers bits 0-30 (:29).
- Anim names `off`, `on_1`, `on_0` (:31-33). Delegates for `LogicEvent` and `CopySettings` (:35-38).
- `[MyCmpAdd] CopyBuildingSettings`, `[MyCmpGet] LogicPorts`, `[MyCmpGet] KBatchedAnimController` (:40-47). Copy them.
- **Saved state**: `[Serialize] private int mask;` (:49-50). The detector adds `[Serialize]` for the mode. The default field values (mode Any = 0, mask 0) give decision 4 with no extra code.
- `InputWired`/`OutputWired` use `ports.IsPortConnected` (:57-59). `InputOn` = wired and `IsBitActive(0, GetInputValue)` (:62). For the detector, the input value is the whole ribbon: `InputWired ? ports.GetInputValue(InputPort) : 0` (see :181).
- `IsPicked`, `SetBits` (mask & Mask, then SendOutput and Redraw), `TogglePicked` with the 0..30 range check (:66-80). The range check is what drops Digital CPU's leftover 32nd row (:153). Copy it.
- `Anim()` (:83-88): `off` when neither port is wired, otherwise the input's state.
- `OnPrefabInit` subscribes CopySettings (:90-94). `OnSpawn` subscribes `LogicEvent`, then SendOutput and Redraw (:96-102).
- `Render200ms` re-sends when `OutputValue != Output()` and redraws (:104-110). This is how a wire cut from the input gets noticed, because the game raises no event for it (comment :18-20). Copy it.
- `OnLogicValueChanged` ignores events whose `portID` is not the input port (:112-119). The output port raises the same event when its own value changes. Copy it.
- `OnCopySettings` takes the bits from `data is GameObject go ? go.GetComponent<FanoutGate>()` (:121-126). The detector copies the mode and the bits (decision 5).
- `Output() => InputOn ? mask : 0` (:128). `SendOutput` → `ports.SendSignal(OutputPort, Output())` (:130-134). **The detector changes `Output()`**: Any = `(input & mask) != 0`, All = `(input & mask) == mask`, which gives ON for mask 0 (decision 3). It sends 1 or 0.
- `Redraw` plays only when the anim name changes (:136-145). Copy it. For the detector the name also carries the mode and the rotation (§5).
- `ILogicRibbonBitSelector` (:147-186):
  - `SideScreenTitle` returns the *key* `"STRINGS.BITSHIFTER.FANOUTGATE.SIDE_SCREEN_TITLE"` (:149). The vanilla screen does `titleKey = target.SideScreenTitle` (LogicBitSelectorSideScreen :86 decomp) and `GetTitle` does `Strings.Get(titleKey)` (SideScreenContent :28 decomp).
  - `SetBitSelection` toggles (:154-157). `GetBitSelection` returns the lowest picked bit (:160-168).
  - `GetBitDepth` returns 31. Reader and Writer descriptions are false.
  - `IsBitActive` reads the OUTPUT (:177). **The detector should read the input ribbon** (the vanilla Reader reads the input network, `LogicRibbonReader` :150-159 decomp), so each row's state icon (`UpdateStateVisuals`, LogicBitSelectorSideScreen :122-127 decomp) shows whether a watched bit is on.

### `src/Bitshifter/Toolkit/Toolkit.cs` (42 lines): registration table
- `PatchCategory = "BitshifterToolkit"`, `PlanCategory = "Automation"` (:12-15). `Entry(id, subcategory, after, tech)` (:18-32).
- `Buildings` (:34-40), with the Fan-out row at :39: `new Entry(FanoutGateConfig.ID, "wires", RibbonDiagnosticPanelConfig.ID, "ParallelAutomation")`. **Add** `new Entry(AnyAllDetectorConfig.ID, "wires", FanoutGateConfig.ID, "ParallelAutomation")` (decision 6).

### `src/Bitshifter/Toolkit/ToolkitPatches.cs` (102 lines)
- `GeneratedBuildings_LoadGeneratedBuildings_Patch` (:17-26, `ModUtil.AddBuildingToPlanScreen` per entry) and `Db_Initialize_Patch` (:29-47, tech unlock) are table-driven. They need no change.
- `DetailsScreen_OnPrefabInit_Patch` (:50-58) calls `PUIUtils.AddSideScreenContent<RibbonDiagnosticPanelSideScreen>()` (:56). **Add a line** for the detector's mode screen.
- `LogicBitSelectorSideScreen_RefreshToggles_Patch` (:67-78): `if (!(___target is FanoutGate gate)) return;` (:73), then `ChangeState(gate.IsPicked(row.Key) ? 0 : 1)` for every row. **Change it** so it also handles the detector. Recommended: a small internal interface (for example `IPickedBits { bool IsPicked(int bit); }`) on both classes, tested at :73.
- `LogicBitSelectorSideScreen_SetTarget_GatePatch` (:88-100, `[HarmonyPriority(Priority.Last)]`) wraps the rows when `new_target.GetComponent<FanoutGate>() != null` (:95). Otherwise, while `BitshifterMod.Yielded`, it unwraps. **Change :95** to accept the detector, through the same interface.
- Every patch carries `[HarmonyPatchCategory(Toolkit.PatchCategory)]`. `Mod.cs:55` applies them in `OnLoad` regardless of the yield. New patches need the attribute or they stand down with the Reader and Writer patches (class comment :8-13).

### `src/Bitshifter/SideScreen.cs` (304 lines): the scroll wrap
- `LogicBitSelectorSideScreen_SetTarget_Patch` is uncategorized, so it stands down on a yield. Its `Postfix` calls `WrapRows` (:34-37).
- `WrapRows` (:54-66), `UnwrapRows` (:73-113, restores the recorded layout), `IsWrapped` (direct parent has a `KScrollRect`, :143-146), `FitUnderHeader` (280 px clamp, :204-217).
- The detector needs no code here. The class comment (:15-20) names only the Fan-out Gate, so update it.
- The "yield cleanup" is the `else if (BitshifterMod.Yielded) UnwrapRows(...)` branch in `ToolkitPatches.cs:97-98`. Lesson blk-7a0366dc2e90: a patch on the shared screen leaks to every target unless it is undone.

### `src/Bitshifter/Mod.cs` (99 lines)
- `OnLoad`: `PUtil.InitLibrary(false)`, `Translations.Register(harmony, typeof(ModStrings))`, `harmony.PatchCategory(..., Toolkit.PatchCategory)` (:51-57).
- `OnAllModsLoaded`: guard, `WhyYield`, `Yielded = reason != null`, then `PatchAllUncategorized` (:59-71).
- The detector changes nothing here.

### `src/Bitshifter/ModStrings.cs` (88 lines)
- Building strings `BUILDINGS.PREFABS.FANOUTGATE`: NAME as `FormatAsLink("Fan-out Gate", "FANOUTGATE")`, DESC, EFFECT, LOGIC_PORT, LOGIC_PORT_ACTIVE/INACTIVE, LOGIC_PORT_OUTPUT, OUTPUT_PORT_ACTIVE/INACTIVE (:36-51).
- Side-screen strings `BITSHIFTER.FANOUTGATE.SIDE_SCREEN_TITLE = "Bits to send"` (:82-85).
- Shared helpers `Green`, `Red`, `Ribbon` (:11-13).
- Class comment: `ModStrings.BUILDINGS.X` is the key `STRINGS.BUILDINGS.X` (:3-7).

### Tests: `src/Bitshifter.Tests/FanoutGate.cs` (316 lines), `Rig.cs` (247 lines), `OverlayLayer.cs`
See §7.

### Art: `tools/make_art.py`, `anim-original/fanout_gate/`, `src/Bitshifter/anim/assets/fanout_gate/`
See §5.

## 2. Ribbon input port and the 1-tick gate delay

**Port.** Use `LogicPorts.Port.RibbonInputPort(id, cell_offset, description, active, inactive, show_wire_missing_icon, display_custom_name)` (`LogicPorts` :55-58 decomp), which sets `LogicPortSpriteType.RibbonInput`. Vanilla uses it on the Reader (`LogicRibbonReaderConfig` :102 decomp). Vanilla `LogicGate` does not use `LogicPorts`: it builds `LogicEventHandler`s on cells from `inputPortOffsets` (`LogicGate` :341-355 and `Connect` :412-462 decomp). Keep the Fan-out Gate's `LogicPorts` route. `ports.GetInputValue(InputPort)` gives the full 32-bit network value (`LogicPorts` :471 decomp). The Reader declares `obj.InitialOrientation = Orientation.R180` (:96 decomp). The Fan-out Gate does not, and the detector should not either (its art has the screen on the left).

**Delay. The vanilla delay comes from the logic clock, not from code in the gate.** `LogicCircuitManager.Refresh` runs `PropagateSignals` every `ClockTickInterval = 0.1f` of unpaused render time (:20, :58-79 decomp). `PropagateSignals` does `UpdateLogicValue()` on every network and then `SendLogicEvents()` on every network (:92-114 decomp):
- `UpdateLogicValue` ORs each sender's `GetLogicValue()` into the network value (`LogicCircuitNetwork` :173-190 decomp).
- `SendLogicEvents` calls `ReceiveLogicEvent` on the receivers when the value changed (:217-226 decomp).

A vanilla gate computes `outputValueOne` inside the receive callback (`LogicGate.UpdateState` :523-638 decomp) and only exposes it through `GetLogicValue()` (:795-798 decomp). It is read in the *next* tick's `UpdateLogicValue`, which is one tick of delay.

The Fan-out Gate behaves the same way. `ports.SendSignal` → `LogicEventSender.SetValue` only stores `logicValue` (`LogicPorts` :432-444 and `LogicEventSender` :59-63 decomp). The network reads it next tick through `GetLogicValue` (:34-37 decomp). **So copying the Fan-out pattern gives exactly the gate's 1-tick delay (decision 7) with no extra buffering.** Changes from the side screen or from `Render200ms` also land on the next tick. Nothing in the repo tests ticks today (`grep -rn "Tick" src/Bitshifter.Tests/*.cs` found nothing). A test can count ticks with the public `Game.Instance.logicCircuitManager.onLogicTick` (`LogicCircuitManager` :36, invoked after each `PropagateSignals` :75-77 decomp).

## 3. Side-screen toggle above the bit selector

- The bit selector is vanilla `LogicBitSelectorSideScreen : SideScreenContent, IRenderEveryTick`. `IsValidForTarget` is any `ILogicRibbonBitSelector` (decomp :68-71). It does not override `GetSideScreenSortOrder`, so it takes the base 0 (`SideScreenContent` :23-26 decomp). One instance is shared by the Reader, the Writer, the Fan-out Gate and Digital CPU's buildings.
- `DetailsScreen` sorts the valid side screens by `GetSideScreenSortOrder()`, higher first, and sets sibling indices in that order (`DetailsScreen` :760-779 decomp).
- **Option A (recommended): a second `SideScreenContent`** for the detector only, built with PLib, `GetSideScreenSortOrder() => 1`, `IsValidForTarget` true only for the detector. It is registered in `ToolkitPatches.DetailsScreen_OnPrefabInit_Patch` beside the panel's. There is an exact precedent: Smart Weight Plate's PLib panel "shown above the vanilla two-slider screen", with sort order 1 against the vanilla 0 (`mods/smart-weight-plate/src/SmartWeightPlate/SmartWeightPlateSideScreen.cs:10-14, 38-42`). It is registered with `PUIUtils.AddSideScreenContent` (`mods/smart-weight-plate/src/SmartWeightPlate/Patches.cs:44`), and its test asserts the order (`mods/smart-weight-plate/src/SmartWeightPlate.Tests/SideScreen.cs:31`). Multichannel Critter Sensor does the same (`MultichannelCritterSensorSideScreen.cs:122-125`). The in-mod pattern for building a PLib screen (EnsureBuilt, Render200ms refresh, the "root carries no margin so it never exceeds the vanilla 280px width" rule) is `src/Bitshifter/Toolkit/RibbonDiagnosticPanelSideScreen.cs:15-75`. A two-button row (Any | All, the chosen one highlighted) with tooltips would do. Nothing touches the shared screen, so nothing leaks.
- Option B: a patch that injects a toggle row into `LogicBitSelectorSideScreen` for the detector. It has to be created and destroyed or hidden per target, on the one instance the Reader, Writer and Digital CPU also use. That is the leak class from lesson blk-7a0366dc2e90. Not recommended.

## 4. Rotation: how it reaches the kanim, and reading it

- `Rotatable` keeps a serialized `orientation` (`Rotatable` :9-11 decomp). `OrientVisualizer` sets `kbac.Rotation = GetVisualizerRotation()`, which is `-90f * (float)orientation` for R90/R360 (:97-105 decomp), plus Pivot, Offset and FlipX/FlipY. It then triggers event `-1643076535` (:146-156 decomp).
- `R360` makes `Rotate()` cycle `(orientation + 1) % 4`, so only Neutral, R90, R180 and R270 occur, never Flip (:59-65 decomp). `GetOrientation()` is at :264-267 (decomp).
- Repo precedent for reading orientation: `Display.Update` does `building.GetComponent<Rotatable>()` and `rotatable.GetOrientation() == upsideDown` (`src/Bitshifter/Patches.cs:107-108`), with `WriterUpsideDown = R270, ReaderUpsideDown = R90` (:52).
- **Direction, from repo evidence.** The reader's digits are drawn with PIL `rotate(-90)`, which is clockwise (`tools/make_art.py:95` turn -90, applied at :156). They read upright with the building at R270, because the reader is upside down at R90 (Patches.cs:48-52). So orientation k turns the art clockwise by 90°·k on screen. A glyph frame for orientation k must be pre-turned counter-clockwise by 90°·k, which is PIL `image.rotate(90 * k)`. Confirm it with an in-game screenshot at all four orientations.
- Orientation is fixed once the building exists. Reading it in `OnSpawn`/`Redraw` is enough, as `Display` does. Subscribing to `-1643076535` is optional.
- **Runtime symbol control:**
  - `KAnimControllerBase.SetSymbolVisiblity` (decomp :817-830) hides or shows a whole symbol.
  - `SymbolOverrideController.AddSymbolOverride(target, KAnim.Build.Symbol source, priority)` (decomp :75-101). `ApplyOverrides` maps the target symbol's frame range onto the source symbol's frames (`SetSymbolOverrides(symbol.firstFrameIdx, numFrames, atlasIdx, ..., source.firstFrameIdx, source.numFrames)`, :142-196). A source from the same build works, because its texture is already in the batch atlas (`GetAtlasIdx`, :182-186).
  - Precedent: Detect Any Element overrides the symbol `elements` with a symbol from its own kanim (`mods/detect-any-element/src/DetectAnyElement/AnyGlyph.cs:62-68, 85-97`). The controller must be on the prefab (:101-123).
  - **There is no API that picks a frame of a symbol at runtime.** An anim element fixes the frame index, and the anim chooses which frame of a symbol is drawn. "Code picks the frame" therefore has to happen through the anim played or through a symbol override (§5).

## 5. The art build

**What happens today.** `make_art.py` starts with `EXPORTS = ((DIAG, DIAG_ORIGINAL, DIAG), (GATE, GATE_ORIGINAL, GATE_EXPORT))` (:73-74), with `GATE = "fanout_gate"` and `GATE_EXPORT = "logic_fanout"` (:68-71). `build_export` (:348-382) then:
1. copies `<base>_0.png` byte for byte (:355);
2. writes the build back with its name changed when it differs (:356-362);
3. sets each anim frame's bounds (NaN in the export) to the box around its transformed sprites (:366-379), and writes the anim (:380-381).

`main` runs every EXPORTS row (:414-415). `--check` builds into a temp folder and compares every BUILDINGS and EXPORTS folder with `drift` (:410, :416-420; `common/tools/Kanim/kanim.py:297-307`). The docstring says "builds all four" (:44), which will need updating. Helpers come from `common/tools/Kanim/kanim.py`: `read_build_file`/`write_build_file` (:120-148), `read_anim_file`/`write_anim_file` (:151-184), `read_kanim`/`write_kanim` (:347-431), `pack_atlas` (:322-335).

**The artist's export** (`anim-original/any-all_detector/logic_anyall_detector_*`, untracked):
- Anims (`kanim.py list`): `off`, `0`, `1`, `place`, `ui`.
- Symbols: `ampersand` 2 frames 176x176; `greaterequal_one` 2 frames 176x176; `green_red_bloom` 2 frames (bloom); `light` 3 frames; `output_disc` 3 frames; `body`, `place`, `ui`.
- `kanim.py dump`:
  - `0`: `greaterequal_one #1` and `ampersand #1`, both with matrix 0.55 at (-98.9, -101.0); `green_red_bloom #1`; `light #1`; `output_disc #2`; `body #0`.
  - `1`: the same with glyphs `#0`, bloom `#0`, light `#0`, disc `#1`.
  - `off`: `light #2`, `output_disc #0`, `body`, no glyph.
- Build (my scratch dump of `read_build_file`): every glyph frame has pivot (0,0) and size 176x176. The texture cells are 88x86 (`greaterequal_one #0`), 88x88 (`#1`), 86x88 (`ampersand #0`) and 88x88 (`#1`). A 90° turn inside the 176x176 frame keeps each source axis at its own scale, so it adds no distortion.
- The texture is 512x256 with the alpha bbox at (2, 2, 488, 247). **There is no room for 12 more 88x88 cells** (3 extra rotations × 2 colours × 2 glyphs).

**Where a pre-rotated-frames step goes.** Add a third EXPORTS row, `("anyall_detector", ANYALL_ORIGINAL, "logic_anyall_detector")`. Assets folder `src/Bitshifter/anim/assets/anyall_detector/`, kanim `anyall_detector_kanim`; the export folder's hyphen is not carried into the name. Then add a detector-only step between reading the export and writing it:
1. Grow the texture to 512x512 with the export pasted unchanged at (0,0), and halve every existing frame's v1/v2. The u values stay. The texture can no longer be copied byte for byte, so `build_export` needs a hook, for example `extra=` or a wrapper.
2. Crop each glyph frame, `rotate(90*k)` for k = 1..3, and pack the results into the free lower half.
3. Append them as new frames of `greaterequal_one` and `ampersand`: frame numbers 2-7, pivot (0,0), size 176x176. Use the raw `BuildFile` lists (`kanim.py:120-148`) so the existing frames stay as they are.
4. Add anims that use them (below). Do this before the bounds loop (:366-379) so the new anims get bounds too.

**Runtime selection: pick one**
- **(1) Baked anims, recommended.** It follows the Fan-out lesson "baked-colour art needs only Play(name)" (blk-7a0366dc2e90). make_art writes `any_0_r0` … `all_1_r3` (2 modes × 2 states × 4 rotations = 16) from the artist's `0`/`1`. Each drops the other mode's glyph element and sets the kept glyph's frame index to the turned frame for its state and rotation. The artist's `off`, `place` and `ui` are kept, and `0`/`1` can stay untouched for reference. Code: `Play(mode + "_" + state + "_r" + k)`, or `off`. No `SetSymbolVisiblity` and no override controller. Tests assert the anim name with `Anims.Current` (`common/tools/TestRunner/Kit/Anims.cs:17-23`).
- (2) The artist's `0`/`1` plus `SetSymbolVisiblity` for the mode, plus 6 extra symbols (`greaterequal_one_r1`…) applied as symbol overrides per rotation. More moving parts, and it needs a `SymbolOverrideController` on the prefab.
- (3) No new pixels: the baked anims turn the glyph element's own matrix (0.55·R(90°·k)) about its centre instead of using pre-rotated frames. The texture stays byte for byte and `build_export` barely changes. This departs from the manager's proposal, which Jeremy saw, so list it as an alternative only.

## 6. Strings and translations

- **Building strings** go in `ModStrings.BUILDINGS.PREFABS.<ID upper-case>` (`src/Bitshifter/ModStrings.cs:36-51` pattern):
  - NAME `FormatAsLink("Any/All Detector", "ANYALLDETECTOR")`, DESC, EFFECT.
  - LOGIC_PORT "Ribbon Input", LOGIC_PORT_ACTIVE/INACTIVE.
  - LOGIC_PORT_OUTPUT "Output", OUTPUT_PORT_ACTIVE/INACTIVE.
- **Screen strings** go in `ModStrings.BITSHIFTER.ANYALLDETECTOR`: the bit selector title (the key string returned by `SideScreenTitle`, as `FanoutGate.cs:149`), the mode screen title, Any, All and their tooltips.
- `Translations.Register(harmony, typeof(ModStrings))` (`Mod.cs:54`) picks them up. The csproj has `<UsePLib>true</UsePLib>` and `<UseTranslations>true</UseTranslations>` (`src/Bitshifter/Bitshifter.csproj`).
- `.po` files exist for **ko, ru and zh** (`src/Bitshifter/translations/{Bitshifter.pot,ko.po,ru.po,zh.po}`), and each carries the 22 Fan-out lines (`grep -c FANOUTGATE` = 22 in each). zh example: `扇出门` (`zh.po:125-128`).
- The checker is `python common/tools/Translations/translations.py bitshifter [--build]`. It rewrites the .pot from the built DLL and fails on missing, stale or empty entries in any .po (docstring :1-12). **A new building needs entries in all three .po files**, written with Write rather than heredocs (memory: mod translations system).
- Player-facing wording follows `.context/standards/player-facing-text.md` (no hedging; CHANGELOG bullets under `## Unreleased`).

## 7. Tests

- **`FanoutGate.cs`** covers:
  - output with the input on and off (:41-60); a bit change while on (:62-82); unwired or cut input (:84-105);
  - save and load through `SaveFile.Capture`/`Restore`, asserting bits, output and anim (:107-130); copy settings via `b.Trigger((int)GameHashes.CopySettings, a)` (:132-145);
  - build-menu position and tech from `TUNING.BUILDINGS.PLANORDER` and `Db.Get().Techs` (:147-160); anim per wiring with a screenshot (:162-191);
  - side screen multi-highlight through `t.Screens.Select`, `SideScreen<LogicBitSelectorSideScreen>()` and `Click(toggles_by_int[bit])` (:193-227); the Reader keeping its single highlight (:229-254); a yielded wrap through `Traverse` on `BitshifterMod.Yielded` (:256-314).
- **`OverlayLayer.cs`** checks the overlay tag against an AND gate (:62-73) and the depth in the overlay (:76-86). Add the detector to both.
- **`Rig.cs`**: `GateRig` is switch, gate, Reader, alarm in one row (:180-246). For the detector, a `DetectorRig` would be: a source Ribbon Diagnostic Panel whose `SetSwitches(mask)` (`RibbonDiagnosticPanel.cs:104`) puts any 31-bit value on a ribbon (the `PanelRig` `Feed.Panel` route, `Rig.cs:95-96, 130-132`), then a ribbon to the detector's input, then a wire from its output to a `LogicAlarm` (`AlarmInput`, :239).
- Orientation: `t.World.Build(prefabId, cell, Orientation orientation = Neutral, ...)` (`common/tools/TestRunner/Kit/World.cs:24`). Anim and symbol oracles are in `Kit/Anims.cs`.
- **Representative detector tests** (memory: comprehensive = representative), Layer 0-2 as Fan-out:
  1. Any: a watched bit on gives 1, only unwatched bits give 0.
  2. All: all watched bits give 1, one missing gives 0.
  3. No bits: All gives 1, Any gives 0.
  4. 1-tick delay, counted on `onLogicTick`.
  5. Mode toggle clicked in the new screen, which sorts above the bit selector; multi-highlight.
  6. Save and load keep mode and bits; copy settings carries both.
  7. Build menu after the Fan-out Gate, Parallel Automation tech.
  8. Anim name per mode, state and rotation, plus a screenshot at R0-R270 for Jeremy to judge upright.
  9. Overlay tag and depth.
- **Run:** `pwsh common/tools/TestRunner/Invoke-OniTests.ps1 -Mods Bitshifter -Filter "<glob>"` (`.context/testing/unit-testing.md`, Running Tests). Write spaces as `?`: `"Bitshifter:?Any/All*"`, or a glob on the id such as `"*AnyAll*"` (lessons blk-7a0366dc2e90, blk-6644b2fc268f). Ask Jeremy before the first run (plan Constraints).

## 8. Docs a new building touches

- `CHANGELOG.md`: a bullet under `## Unreleased`, following the 1.4.0 Fan-out line (:5).
- `publish/workshop-description.txt`: a list bullet like :14, and the credit line :22 ("Diagnostic panel and Fan-out Gate art by 3GuB") extended.
- `README.md`: the credit line :49. "What it does" (:9-15) lists none of the toolkit buildings. "Implementation notes" (:59) still says "Eight Harmony patches, applied in `OnAllModsLoaded` … No PLib, no options, no strings", which is stale since the toolkit. The install link (:30) points at `github.com/isochronous/bitshifter`, but the repo is now ONI-Mods.
- `src/Bitshifter/mod.yaml` description: "… Nothing else changes." is stale.
- Store: `.context/domains/bitshifter/entities.md` Key Code Paths (the Ribbon toolkit bullet and the Art build bullet) and Business Rules (overlay tags), through the write path.

## 9. Proposed new and changed files

New:
- `src/Bitshifter/Toolkit/AnyAllDetectorConfig.cs`
- `src/Bitshifter/Toolkit/AnyAllDetector.cs`
- `src/Bitshifter/Toolkit/AnyAllDetectorSideScreen.cs` (PLib, sort order 1)
- `src/Bitshifter/anim/assets/anyall_detector/anyall_detector_{0.png,build.bytes,anim.bytes}` (generated)
- `anim-original/any-all_detector/*` (commit the export unchanged)
- `src/Bitshifter.Tests/AnyAllDetector.cs`

Changed:
- `src/Bitshifter/Toolkit/Toolkit.cs` (row)
- `src/Bitshifter/Toolkit/ToolkitPatches.cs` (:56 registration, :73 and :95 detector-aware)
- `src/Bitshifter/Toolkit/FanoutGate.cs` (implements the shared IsPicked interface, if one is chosen)
- `src/Bitshifter/SideScreen.cs` (comment :15-20)
- `src/Bitshifter/ModStrings.cs`
- `src/Bitshifter/translations/{Bitshifter.pot,ko.po,ru.po,zh.po}`
- `tools/make_art.py` (EXPORTS row, turned frames, baked anims, docstring)
- `src/Bitshifter.Tests/Rig.cs` (DetectorRig), `src/Bitshifter.Tests/OverlayLayer.cs`
- `CHANGELOG.md`, `README.md`, `publish/workshop-description.txt`, possibly `src/Bitshifter/mod.yaml`
- store records (§10)

## 10. Risks

1. **Unwired semantics are open.** With All and no bits, the formula gives ON even with the input unwired. Decision 2 says unwired shows `off`, but the Fan-out's `off` means *neither* port wired (`FanoutGate.cs:85-86`). Ask Jeremy two things:
   - Does an unwired input force the output off?
   - Which anim shows when only one port is wired?
2. **Texture growth breaks the "texture copied byte for byte" rule** of `build_export` (`make_art.py:349-355`). The pre-rotated design forces it. Option (3) in §5 avoids it.
3. **Rotation direction** is inferred from the reader display (§4) and needs an in-game look at all four orientations.
4. **The shared bit selector.** Every change to `RefreshToggles`/`SetTarget` must stay detector-and-gate-only and keep the yield unwrap (lesson blk-7a0366dc2e90).
5. **Two screens in one tab.** The PLib screen's width must stay within 280 px (RibbonDiagnosticPanelSideScreen.cs:17-18). The sort order must be above 0, or the toggle lands below the rows.
6. **Digital CPU's 32nd row and bit 32** of a 32-bit ribbon: mask to bits 0-30 (`FanoutGate.cs:29`). All mode must compare only within that mask.
7. **Translations:** all three .po files need the new keys, or `translations.py` exits 1.

## 11. Where the store is wrong (send through the write path)

- `domains/bitshifter/entities.md`:
  - Overview blk-88f758ea7235: "It adds no buildings of its own" is false. The toolkit adds the Ribbon Diagnostic Panel and the Fan-out Gate.
  - BitshifterMod blk-976bcafad5d2, Relationships: says "harmony.PatchAll" and logs "Disabled: ...". Actually `PatchAllUncategorized` (`Mod.cs:69`) and the log "Reader and Writer left alone: " (`Mod.cs:66`). The toolkit is patched in `OnLoad` (`Mod.cs:55`).
  - Business Rules blk-de8c66751b82: "No PLib, no options, no strings" is false. The csproj sets UsePLib and UseTranslations, and `Mod.cs:53-54` initialises PLib and registers translations.
- `domains/bitshifter/overview.md` blk-037b09df0318: "Version 1.2.0", but `mod_info.yaml:3` says `version: 1.4.0`. blk-977e72b83a82 ("Where things are") omits `Toolkit/`, `ModStrings.cs` and `translations/`.
- `standards/code-style.md` blk-7a89bf1fb99c:
  - "`OnLoad` only logs" is false (`Mod.cs:51-57`).
  - "Uses `ReferenceUnityUI` only: no PLib, no translations" is false (csproj, `ToolkitPatches.cs:3`).
  - "Patch classes … live in `src/Bitshifter/Patches.cs`" is incomplete: there are also `SideScreen.cs` and `Toolkit/ToolkitPatches.cs`.
- `standards/error-handling.md` blk-61aafbf82371: "`OnAllModsLoaded` logs `Disabled: <reason>` and skips `PatchAll`" should be "Reader and Writer left alone: <reason>" and `PatchAllUncategorized`.
- `standards/naming-conventions.md` blk-3e9cd9430502: the kanim list names only the Reader and Writer (there are also `diagnostic_panel_kanim` and `fanout_gate_kanim`). The toolkit patch classes do follow `<Type>_<Method>_Patch`.
- `domains/bitshifter/glossary.md` blk-c32654e0f564: "the mod ships its own for the reader and writer" is incomplete.

## 12. Brief feedback

- **Did not apply:**
  - `domains/game-storage.md` (stored items).
  - Lessons blk-02c274641a71 (Slicksters), blk-2c4c83b8107c (Smart Storage), blk-56c8d371727c (fridges), blk-63fe9d954fee (Sweep Zones), blk-cf8ee802e81e (rail capacity), blk-d4b1d39342e6 (FWA+), blk-f40a55f5b7e6 (Jumper Bridges), blk-e71ab89c7ef0 (context node).
  - blk-4ed03be05da6 is only marginal.
- **Missed:**
  - `standards/player-facing-text.md` (CHANGELOG, README, Workshop text; the plan names it).
  - The Kanim tool docs (`common/tools/Kanim/kanim.py` header).
  - Smart Weight Plate's above-the-vanilla side screen, the precedent for decision 5.
  - Detect Any Element's symbol-override glyph, a precedent for runtime glyph swaps.
- **Pointer reasons:** each matched its record, but the three standards "Bitshifter specifics" blocks are stale (§11).

## 13. ICON friction

None with `ks`: every `ks read --store C:/dev/ONI-Mods <id>` returned the record. (Not ICON: `python -I` hid the user site-packages, so PIL could not be imported; I ran the scratch script without `-I`.)
