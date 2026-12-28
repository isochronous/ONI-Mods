# Unit 03 report: the Any/All Detector, implemented

Code, art build, strings and translations, docs and in-game tests are done and committed on `OM-026-anyall-detector`. Nothing was run in the game. Paths are relative to `mods/bitshifter/` unless they say otherwise.

## Commits

| Commit | Subject |
|---|---|
| d0a2674 | Bitshifter: Any/All Detector art build, one anim per mode, output and orientation with the glyph kept upright |
| 1880aa5 | Bitshifter: Any/All Detector |
| 848bbe8 | Bitshifter: Any/All Detector tests |
| cfdc645 | Bitshifter: Any/All Detector in the README, changelog and Workshop text |
| (last) | OM-026: implement report and glyph renders (this file and the PNGs) |

Every commit ends with the `Co-Authored-By: Claude Opus 5.5` trailer. Files were staged by path.

## Diff summary per file

**Art (d0a2674)**
- `tools/make_art.py`:
  - New constants `DETECTOR`, `DETECTOR_ORIGINAL` (`anim-original/any-all_detector`), `DETECTOR_EXPORT`, `DETECTOR_GLYPHS` (any → `greaterequal_one`, all → `ampersand`) and `ORIENTATIONS`. `EXPORTS` gains a third row.
  - `sprite_centre` and `turned_glyph`: compute `R·M`, where R turns counter-clockwise on screen by 90°·k (anim y grows downwards, so R = [[cos, sin], [−sin, cos]]), then reset tx/ty so the sprite's centre stays put. The glyph pivots are (0,0), so tx/ty come out unchanged.
  - `baked_detector_anims` appends `{any,all}_{0,1}_r{0..3}` (16 anims) from the artist's `0`/`1`. It drops the other mode's glyph, turns the kept one, and adds the anim names to the hash table (anim hash = SDBM of the name, as the artist's `0` = 48).
  - `build_export` runs `REWORK[name](anim, built)` before the bounds loop.
  - Docstring updated, including "--check builds all five". Imports gain `math` and `sdbm`.
- `src/Bitshifter/anim/assets/anyall_detector/anyall_detector_{0.png,build.bytes,anim.bytes}`: generated. `cmp` shows the PNG is byte for byte the artist's. The other four kanims did not change when I ran it.

**Code (1880aa5)**
- `Toolkit/AnyAllDetector.cs` (new). `KMonoBehaviour, ILogicRibbonBitSelector, IRender200ms, IPickedBits`.
  - Saved state: `[Serialize] int mask` and `[Serialize] Mode mode`. Defaults are Any with no bits.
  - `Detects()`: false when the input is unwired. Any = `(in & mask) != 0`, All = `(in & mask) == mask`, with the input masked to bits 0-30.
  - Output is 1 or 0 on the 1-bit port.
  - `Anim()`: `off` when the input is unwired, otherwise `AnimName(mode, on, rotatable.GetOrientation())` = `{any|all}_{0|1}_r{k}`.
  - Copy settings carries mode and bits.
  - The `Render200ms` wire poll, the `portID` filter and `Redraw` that only plays on a name change are copied from the Fan-out Gate.
  - `IsBitActive` reads the input ribbon, as the vanilla Reader does, so the bit rows show what each watched bit carries.
  - Bit 32 is ignored.
- `Toolkit/AnyAllDetectorConfig.cs` (new). The Fan-out Gate's def values, `anyall_detector_kanim`, `RibbonInputPort` at (0,0), `OutputPort` at (1,0), R360, the `OverlayBehindConduits` tag and registration with the logic overlay.
- `Toolkit/AnyAllDetectorSideScreen.cs` (new). A PLib screen titled "Detect":
  - one horizontal row with an "Any" and an "All" `PButton` (objects named `Any`/`All`), each with a tooltip;
  - the chosen button is `ButtonPinkStyle` and the other `ButtonBlueStyle` (the repo's picked/unpicked convention);
  - `GetSideScreenSortOrder() => 1`;
  - the root carries no horizontal margin beyond the 8 px inset;
  - `Render200ms` refreshes, so a copy-settings change while the screen is open shows.
- `Toolkit/IPickedBits.cs` (new). `internal interface IPickedBits { bool IsPicked(int bit); }`.
- `Toolkit/FanoutGate.cs`: implements `IPickedBits`.
- `Toolkit/Toolkit.cs`: new row `AnyAllDetectorConfig.ID, "wires", after FanoutGateConfig.ID, "ParallelAutomation"`.
- `Toolkit/ToolkitPatches.cs`:
  - registers `AnyAllDetectorSideScreen`;
  - `RefreshToggles` postfix tests `___target is IPickedBits`;
  - the `SetTarget` gate patch wraps when `GetComponent<IPickedBits>() != null` and still unwraps for any other target while yielded;
  - comments updated.
- `SideScreen.cs`: class comment names the detector.
- `ModStrings.cs`:
  - `BUILDINGS.PREFABS.ANYALLDETECTOR`: NAME, DESC, EFFECT, LOGIC_PORT, LOGIC_PORT_ACTIVE, LOGIC_PORT_INACTIVE, LOGIC_PORT_OUTPUT, OUTPUT_PORT_ACTIVE, OUTPUT_PORT_INACTIVE.
  - `BITSHIFTER.ANYALLDETECTOR`: SIDE_SCREEN_TITLE "Bits to watch", MODE_TITLE "Detect", ANY, ANY_TOOLTIP, ALL, ALL_TOOLTIP.
- `translations/Bitshifter.pot`: rewritten by the checker (+15 entries).
- `ko.po`, `ru.po`, `zh.po`: +15 entries each, inserted in key order. Only insertions; the existing entries are unchanged.
  - Names: ko `임의/전체 감지기`, ru `Детектор «Любой/Все»`, zh `任意/全部检测器`.

**Tests (848bbe8)**
- `src/Bitshifter.Tests/AnyAllDetector.cs` (new), 11 tests (see below).
- `Rig.cs`: `DetectorRig`, 5x2 cells:
  - a source Ribbon Diagnostic Panel at 0-1, whose switches feed any 31-bit value;
  - the detector at 2-3;
  - an alarm at 4.
  - `WireInput` draws the input ribbon from 0 to 2 and `CutInput` removes it. `Feed(bits)` and `AlarmInput` set and read the signals.
- `OverlayLayer.cs`: `AnyAllDetectorTags` and `AnyAllDetectorDepth`, the same checks as the gate's. Class comment updated.

**Docs (cfdc645)**
- `CHANGELOG.md`: a new `## Unreleased` section with one bullet (Any/All Detector, art by 3GuB).
- `publish/workshop-description.txt`: one list bullet, and the credit line now names the detector.
- `README.md`:
  - a "What it does" bullet;
  - the Art credit and a make_art sentence;
  - the stale "No PLib, no options, no strings." replaced with what the toolkit does (own Harmony category in `OnLoad`, PLib side screens, `ModStrings.cs` plus `translations/`; still no options).
- `src/Bitshifter/mod.yaml`: "Nothing else changes." replaced with the three toolkit buildings.

## Acceptance outputs

`dotnet build src/Bitshifter/Bitshifter.csproj -c Release --no-incremental`:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```
`dotnet build src/Bitshifter.Tests/Bitshifter.Tests.csproj -c Release --no-incremental`:
```
    0 Error(s)
    3 Warning(s)
```
All three warnings are older and come from `common/tools/TestRunner`, not from this change:
- CS0618 `Object.FindObjectsOfType` at TestBehaviour.cs(219)
- CS0618 `Object.FindObjectOfType` at Worldgen.cs(260)
- CS0618 `Object.FindObjectOfType` at Worldgen.cs(293)

`Invoke-OniTests.ps1 -Mods Bitshifter -BuildOnly` (build and ModCheck, no game):
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
Checking Bitshifter.Tests.dll against the game assemblies
Built and checked against the game assemblies (-BuildOnly: no game session).
```
`python mods/bitshifter/tools/make_art.py --check` (exit 0):
```
anyall_detector: copied from anim-original\any-all_detector with its anim bounds set
the committed kanims match a fresh build
```
`python common/tools/Translations/translations.py bitshifter` (exit 0):
```
Wrote 50 strings to ...\translations\Bitshifter.pot
ko.po: 50/50 translated
ru.po: 50/50 translated
zh.po: 50/50 translated
ALL CHECKS PASSED
```

## Renders (units/, PNG)

- `03-render-any_1_r{0..3}.png` and `03-render-all_0_r{0..3}.png`: `kanim.py render <asset> --anim <name> --scale 0.5`, as stored (unturned).
- `03-render-sheet.png`, four rows:
  1. `any_1_r0..r3` as stored. The ≥1 glyph is turned counter-clockwise by 0°, 90°, 180° and 270°, centred on the screen.
  2. The same images turned clockwise by 90°·k, which is what the game does to the building at orientation k. The ≥1 reads upright in all four: building horizontal, then pointing down, left and up.
  3. `all_0_r0..r3` as stored: the red & turned counter-clockwise by 90°·k.
  4. The same turned clockwise by 90°·k. The & reads upright in all four.

The matrix turn keeps the glyph in its place, so the "stop and report" clause did not apply. The direction (orientation k turns the art clockwise) is still the inference from unit 01. The in-game test `AnimPerOrientation` takes a screenshot per look at all four orientations to confirm it.

## Tests (written, built, not run)

In `src/Bitshifter.Tests/AnyAllDetector.cs` unless noted. Every step waits game time.

| Test | Layer | Asserts |
|---|---|---|
| AnyMode | 1 | A new detector is in Any mode. Ribbon 0: output 0. Watched bit 17 on: output 1 and the alarm on. Only unwatched bit 5 on: 0 and the alarm quiet. |
| AllMode | 1 | Watching bits 3 and 17 in All mode. Bit 3 only: 0. Both on: 1 and the alarm on. Both plus an unwatched bit: still 1. |
| NoBitsPicked | 1 | With no bits picked, Any is 0. Switching to All gives 1 and the alarm on. |
| UnwiredInput | 1 | All with no bits and the input unwired: 0, the alarm quiet, anim `off`. Wired: 1, anim `all_1_r0`. Cut: 0, alarm quiet, `off` again. |
| OneTickDelay | 1 | Counts `logicCircuitManager.onLogicTick`. The first tick the alarm sees the output is exactly one after the first tick the detector's input carries bit 17. |
| SavedAndLoaded | 1 | `SaveFile.Capture`/`Restore` of an All-mode detector with bits 3 and 17 on. Mode, bits, wiring, output 1, the alarm and anim `all_1_r0` all survive. |
| CopySettings | 0 | Copy settings from an All detector with bits gives the target All and the bits. The source keeps its bits. |
| BuildMenuAndResearch | 0 | Automation > wires, right after the Fan-out Gate, unlocked once by Parallel Automation. |
| AnimPerOrientation | 1 | Four detectors (Neutral, R90, R180, R270) on one ribbon from a source panel with bit 1 on. For each of Any/{1} → `any_1`, Any/{2} → `any_0`, All/{1,2} → `all_0`, All/{1} → `all_1`, each detector plays `<look>_r<k>`, which proves the anim exists in the kanim. One screenshot per look, for Jeremy to judge upright. |
| SideScreens | 2 | The mode screen and the bit selector share a tab, and the mode screen's sibling index is lower (above). Its width fits under the details header. Any is styled picked and All is not. Clicking rows 3 and 17 picks both, and both rows are highlighted (the shared patch). Clicking All: mode All, the styles swap, output on. Adding bit 5 (off): output 0. Clicking Any: Any mode, output 1. Screenshots `any` and `all`. |
| YieldedStillWraps | 2 | With `BitshifterMod.Yielded` set, a Writer's bit selector has no scroll view and the detector's has one (the `IPickedBits` branch of the SetTarget patch). |
| OverlayLayer.AnyAllDetectorTags | 0 | The detector's prefab has the AND gate's overlay tags (behind, not in front). |
| OverlayLayer.AnyAllDetectorDepth | 1 | Logic-gate depth with the overlay closed, behind the wires and at the AND gate's depth with it open, back afterwards. |

Coverage evidence:
- `AnyAllDetector.Detects` input-unwired branch → UnwiredInput.
- Any branch on/off → AnyMode.
- All branch on/off → AllMode.
- Empty mask in each mode → NoBitsPicked.
- `Anim()` off/name → UnwiredInput, AnimPerOrientation.
- `AnimName` all four orientations, both modes and states → AnimPerOrientation.
- `OnCopySettings` → CopySettings.
- `[Serialize]` mode/mask → SavedAndLoaded.
- `Toolkit` row → BuildMenuAndResearch.
- `ToolkitPatches` RefreshToggles `IPickedBits` → SideScreens (multi-highlight). The Fan-out Gate path is still covered by `FanoutGate.SideScreenMultiSelect`.
- SetTarget `IPickedBits`/yield unwrap → YieldedStillWraps, and `FanoutGate.YieldedWrapsGateOnly` for the gate and the Writer.
- Side-screen sort order and mode clicks → SideScreens.
- Config overlay tag → OverlayLayer tests.
- Untested on purpose: `TogglePicked`'s bit-32 guard. It is the Fan-out Gate's code, copied, and tested there.

The command to run only the new tests (ask Jeremy first; it takes the desktop):
```
pwsh common/tools/TestRunner/Invoke-OniTests.ps1 -Mods Bitshifter -Filter "*Any/All?Detector*"
```
`?` stands for each space. The pattern matches the 11 detector tests and the two OverlayLayer ones ("the Any/All Detector is tagged…" and "…draws behind…"). If the harness glob does not accept `/`, `-Filter "*AnyAll*"` matches the same tests by id (class `AnyAllDetector`, methods `AnyAllDetectorTags`/`AnyAllDetectorDepth`). Use the minimal loadout (Bitshifter only), as usual.

## Deviations and choices

- **Shared interface**: `IPickedBits` in its own file, `Toolkit/IPickedBits.cs`. The report suggested it; the spec said "a small shared interface".
- **Side-screen title** "Detect". The mode buttons are named `Any`/`All`, and tests find them by name, so the production class has no test accessor.
- **Extra tests**: BuildMenuAndResearch (the gate has the same test) and YieldedStillWraps (the widened SetTarget branch would otherwise go untested for the detector).
- **Not changed**, but out of line with the player-facing-text standard or stale. Flagged here, not fixed: each is outside "Any/All Detector" and wants Jeremy's eye.
  1. `publish/workshop-description.txt` lacks the translation line ("Translations done via artificial intelligence…"). The standard asks for it because the mod ships translations.
  2. Its Compatibility paragraph says the mod "stands down" entirely. Since the toolkit, only the Reader and Writer patches stand down.
  3. README's install link still points at `github.com/isochronous/bitshifter` (unit 01 §8).

## Store records that should change (through the write path)

- `domains/bitshifter/entities.md`:
  - Key Code Paths: the toolkit bullet gains the Any/All Detector (`AnyAllDetector`, `AnyAllDetectorConfig`, `AnyAllDetectorSideScreen` at sort order 1) and `IPickedBits`, which drives the multi-highlight and wrap patches for the gate and the detector.
  - Art build bullet: the third EXPORTS row and the 16 baked anims with the turned glyph matrix; the texture is unchanged.
  - Business Rules: the detector has `OverlayBehindConduits`; an unwired input forces 0 and `off`; All with no bits is on.
- `standards/naming-conventions.md` blk-3e9cd9430502: the kanim list gains `anyall_detector_kanim` (named in `AnyAllDetectorConfig`).
- `standards/code-style.md` blk-7a89bf1fb99c: "the Ribbon Diagnostic Panel's side screen is built with PLib" should also name the detector's mode screen.
- `domains/bitshifter/overview.md`: the toolkit building list, if it has one, gains the detector. Unit 02 fixed "Where things are"; check whether it lists the buildings.

## Brief feedback

- **Did not apply**: `domains/game-storage.md`; lessons blk-02c274641a71, blk-2c4c83b8107c, blk-56c8d371727c, blk-63fe9d954fee, blk-cf8ee802e81e, blk-d4b1d39342e6, blk-f40a55f5b7e6, blk-e71ab89c7ef0; `workflows/ci-cd.md` (only marginally).
- **Applied**:
  - blk-7a0366dc2e90: the shared-screen leak, `?` in filters, and Play(name) for baked art.
  - blk-6644b2fc268f: overlay tag checked against vanilla gates.
  - The player-facing-text standard; unit-testing (pacing, naming); the three Bitshifter "specifics" blocks.
- **Missed**:
  - `common/tools/Kanim/kanim.py`'s header: the element layout and the y-down rotation convention were essential for the matrix turn.
  - `common/tools/TestRunner/Kit/*.cs` (World.Build with orientation, Screens.Find/Click, Anims.Current).
  - The Smart Weight Plate side-screen precedent and its sort-order test.
  - None of these is reachable by path from this unit's scope.
- **Pointer reasons**: all matched their records.

## ICON friction

None. Every `ks read --store C:/dev/ONI-Mods <id>` returned its record on the first try. (Not ICON: my own `cat > /dev/null` in a Bash call blocked on stdin and had to be stopped; I then wrote the scratch scripts with Write.)
