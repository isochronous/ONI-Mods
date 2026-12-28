---
tags: code-style
doc_id: doc-a8d69141d330
description: "C# code style for every mod in mods/: formatting, imports, comments, Harmony patch and game component conventions, then one specifics section per mod"
applies_to:
  - "mods/*/src/**"
---

# Code Style Guide

## Formatting
**Id:** blk-42df3a59da99

### Indentation
**Id:** blk-1d9ad5f30869

- Tabs, one per level, in every `.cs` file (`mods/bitshifter/src/Bitshifter/Mod.cs`).
- Project files (`.csproj`, `common/oni-mod.props`, `common/oni-mod.targets`) use two spaces.
- Files are committed with LF line endings; Windows checkouts convert them to CRLF (`core.autocrlf` is true), so do not hand-normalise line endings.

### Line Length
**Id:** blk-c02be4756c7c

- No limit is configured and the repository has no `.editorconfig`.
- Wrap long calls and string concatenations after an argument or before a `+`, and indent the continuation one tab. The start-up log call in `mods/jumper-bridges/src/JumperBridges/Mod.cs` is the pattern.
- TODO(owner): decide whether to add an `.editorconfig` recording tabs and brace placement so editors enforce what the code already does.

### Braces
**Id:** blk-064a58168248

- Opening brace on its own line (Allman) for namespaces, types, members and multi-line control blocks.
- A body of one short statement goes on the next line without braces:

```csharp
foreach (Mod mod in mods)
{
	if (!mod.IsEnabledForActiveDlc())
		continue;
	...
}
```

- Multi-line initialisers and enums end with a trailing comma (`YieldToWorkshopIds` in `mods/bitshifter/src/Bitshifter/Mod.cs`, `CoolPodMode` in `mods/storage-pod-redux/src/StoragePodRedux/Options.cs`).

## Language and Toolchain
**Id:** blk-2f4e844db89e

- C# 9 on .NET Framework 4.8 (`LangVersion` 9.0 and `TargetFramework` net48 in `common/oni-mod.props`). Namespace blocks, not file-scoped namespaces; no nullable reference types.
- Mods compile against the game's own assemblies (`common/oni-mod.targets`): `Assembly-CSharp`, `Assembly-CSharp-firstpass`, `0Harmony` and Unity modules. The game's .NET Framework lacks some newer APIs (`ConditionalWeakTable.AddOrUpdate` is missing, see `mods/detect-any-element/src/DetectAnyElement/Patches.cs`).
- Optional references are switched on in the mod csproj before the targets import: `ReferenceUnityUI`, `ReferenceImageConversion`, `UsePLib` (PLib is ILRepack-merged into the mod DLL) and `UseTranslations` (compiles `common/src/Translations.cs` in).
- One namespace per mod, equal to its `RootNamespace`. Subfolders organise files and do not add namespaces (`mods/upgrade-planner/src/UpgradePlanner/Plan`, `Rules`, `Tool`, `UI` all declare `namespace UpgradePlanner`).

## Imports/Includes
**Id:** blk-faa925a5196c

### Organization
**Id:** blk-c912752fe0ac

`using` directives sit above the namespace, in one block with no blank lines, sorted alphabetically with `System.*` first. Aliases for `ModStrings` branches come last.

1. `System.*`
2. Everything else alphabetically: `HarmonyLib`, `Isochronous`, `KMod`, `Newtonsoft.Json`, `PeterHan.PLib.*`, `ProcGenGame`, `UnityEngine`
3. Aliases (`using TOOL = SweepZones.ModStrings.UI.TOOLS.SWEEPZONES;`)

### Example
**Id:** blk-8ce83687722f

```csharp
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Isochronous;
using Klei;
using KMod;
using STRINGS;
using UnityEngine;
```
(`mods/salty-surf/src/SaltySurf/Mod.cs`)

`Debug.Log` resolves either to `UnityEngine.Debug` or to the game's own global `Debug` class, so several `Mod.cs` files omit `using UnityEngine`. When a file imports `System.Diagnostics`, qualify the call as `UnityEngine.Debug.Log` (`mods/just-fall-already/src/JustFallAlready/FallPoke.cs`).

## Comments
**Id:** blk-698de825a898

### When to Comment
**Id:** blk-6090624fb2d7

- On every non-trivial class, an XML `<summary>` that says what the game does and what the patch changes, so a reader can check the patch against the game code. The long summary on `OvercrowdingMonitor_UpdateRegion_Patch` in `mods/dont-count-eggs-on-rails/src/DontCountEggsOnRails/Mod.cs` is the model.
- Where a game quirk forces an odd line: `// The game's .NET Framework has no AddOrUpdate on this table.`
- Where another mod is involved, name it and its Workshop id (`mods/bitshifter/src/Bitshifter/Mod.cs`, `mods/smart-weight-plate/src/SmartWeightPlate/Mod.cs`).
- Escape angle brackets in XML comments as `&lt;` and `&gt;`.

### When NOT to Comment
**Id:** blk-12ba1a8af609

- Code that reads clearly from its names.
- Commented-out code; delete it.
- Restating what a line does.

### Format
**Id:** blk-83105206af84

```csharp
/// <summary>
/// The "Any" choice. It is a tag like the elements a sensor's Filterable holds, so it rides
/// in the same saved field and copies with the building's settings.
/// </summary>
public static class AnyElement

// Single-line note for a quirk or a reason.
```

## Control Structures
**Id:** blk-32740201df97

### Conditionals
**Id:** blk-b81f5e0f86a9

Guard clauses and early `return` or `continue` keep nesting shallow (`SettleSimBackwalls.UpdateFromSim` in `mods/natural-backwalls-everywhere/src/NaturalBackwalls/SettleSimPatch.cs`):

```csharp
if (!Grid.IsValidCell(cell))
	continue;
ushort idx = data->backwallElement[cell];
if (idx == ushort.MaxValue || idx >= elements.Count)
	continue;
```

### Loops
**Id:** blk-6958eb513dec  
**Tags:** performance

- Plain `for` and `foreach`. Code that runs every sim tick or frame avoids LINQ and allocations; reuse scratch lists (`scratch` in `mods/just-fall-already/src/JustFallAlready/FallPoke.cs`).
- Local types are written out (`Tech tech = ...`). `var` appears mainly in `mods/upgrade-planner`, `mods/natural-backwalls-everywhere` and the test projects; follow the surrounding file.

### Strings
**Id:** blk-417ad5f3c6ec  
**Tags:** mod-strings

- Log and UI text is built with `+` concatenation, or `string.Format` on a `LocString`. String interpolation is not used in mod code.
- Player-visible text is a `LocString` field in `ModStrings`, never a literal at the call site (see [naming conventions](naming-conventions.md)).

## Harmony Patches
**Id:** blk-e0fdf1ca5ef2  
**Tags:** harmony-patching

- A patch is a static class with `[HarmonyPatch(typeof(Type), nameof(Type.Method))]`, or `[HarmonyPatch(typeof(Type), "PrivateMethod")]` for a non-public method, and methods named `Prefix`, `Postfix`, `Transpiler` or `Finalizer` (`mods/bitshifter/src/Bitshifter/Patches.cs`).
- Game state arrives through Harmony parameters: `__instance`, `__result`, `___field`. Fields read repeatedly use `AccessTools.FieldRefAccess` kept in a `static readonly` field (`mods/detect-any-element/src/DetectAnyElement/Patches.cs`).
- A prefix returns `true` to let the game's method run and `false` only when it replaces the method (`mods/dont-count-eggs-on-rails`, `mods/bitshifter` `UpdateVisuals`).
- A patch that depends on an option implements `Prepare()` (`mods/jumper-bridges/src/JumperBridges/Patches.cs`); a patch with several targets implements `TargetMethods()`.
- `UserMod2.OnLoad` calls `base.OnLoad(harmony)`, which applies every patch in the assembly, then registers libraries and logs the version. A mod that must patch after all others applies its patches from `OnAllModsLoaded` instead (`mods/bitshifter/src/Bitshifter/Mod.cs`).
- Transpilers search for the instruction they change and report when it is not found; see [error handling](error-handling.md).

## Game Components
**Id:** blk-c603763d457b  
**Tags:** saved-state, game-component

- A component extends `KMonoBehaviour`, overrides `OnPrefabInit`, `OnSpawn` and `OnCleanUp` and calls `base` from each. Sibling components come in through `[MyCmpGet]` or `[MyCmpReq]` (`mods/no-magic-fridges/src/NoMagicFridges/FridgeThermostat.cs`).
- Saved state uses `[Serialize]` fields with `[SerializationConfig(MemberSerialization.OptIn)]` on the class (`mods/sweep-zones/src/SweepZones/ZoneStore.cs`).
- Components are added to prefabs from a `DoPostConfigureComplete` postfix with `go.AddOrGet<T>()`.

## Project-Specific Rules
**Id:** blk-9543e106622d  
**Tags:** logging, in-game-testing, mod-options

- Mod options are a PLib `POptions` class marked `[JsonObject(MemberSerialization.OptIn)]` and `[ConfigFile(SharedConfigLocation: true)]`, read through a static `Load()` (`mods/vent-freeze-fix/src/VentFreezeFix/Options.cs`) or through `SingletonOptions<Options>` (`mods/storage-pod-redux`). Option titles are string-table keys, so the translation follows the language.
- Every mod logs one line at load: `[<Name>] Loaded version <assembly version>`.
- Tests live in a separate `<Name>.Tests` project and are written as `[OniTest]` coroutines against the real game.

### Bitshifter specifics
**Id:** blk-7a89bf1fb99c  
**Tags:** mod-entry-point, harmony-patching, side-screen, kanim-art  
**Applies to:** `mods/bitshifter/**`  

- The Reader and Writer patches are applied from `OnAllModsLoaded` with `harmony.PatchAllUncategorized(typeof(BitshifterMod).Assembly)`, not from `base.OnLoad`, so every other mod patches first. `OnLoad` initialises PLib, registers translations, applies the toolkit patch category and logs the version (`src/Bitshifter/Mod.cs`).
- Patch classes are `internal static`. The Reader, Writer, display and NOT gate patches live in `src/Bitshifter/Patches.cs`, with the drawing code they share in the internal static class `Display` in the same file; the scroll view patch is in `src/Bitshifter/SideScreen.cs` and the toolkit's patches in `src/Bitshifter/Toolkit/ToolkitPatches.cs`.
- Uses PLib (`UsePLib`) and the translations kit (`UseTranslations`, strings in `src/Bitshifter/ModStrings.cs`) besides `ReferenceUnityUI`. The bit selector's scroll view is built by hand (`src/Bitshifter/SideScreen.cs`); the Ribbon Diagnostic Panel's side screen (`RibbonDiagnosticPanelSideScreen`) and the Any/All Detector's mode screen (`AnyAllDetectorSideScreen`) are built with PLib.
- Art is in `src/Bitshifter/anim`; `tools/make_art.py` generates it.

### Corner Build Anything specifics
**Id:** blk-7a0bd3890da4  
**Applies to:** `mods/corner-build-anything/**`  
**Tags:** transpiler, harmony-patching, mod-entry-point, reach-table

- The mod is two transpilers over one shared method. They are nested in `internal static class ReachTablePatches` (`src/CornerBuildAnything/ReachTablePatches.cs`) and call `SwapTable(instructions, original)`.
- No PLib, no translations, no options; `Mod.cs` only logs the version.
- `ReachTablePatches.cs` uses `var` for the instruction list, one of the few places in production code.

### Detect Any Element specifics
**Id:** blk-75650a2c420e  
**Applies to:** `mods/detect-any-element/**`  
**Tags:** mod-entry-point, mod-strings, game-tag, harmony-patching

- Uses `UseTranslations` and `ReferenceUnityUI`; no PLib. `Mod.cs` registers `ModStrings` and passes an `afterApply` callback that re-sets the "Any" tag's proper name after every language pass (`src/DetectAnyElement/Mod.cs`).
- `AnyElement` is a public static class in `Mod.cs`: the tag, its name and `Is(Tag)`.
- `Patches.cs` holds the side-screen and sensor patches (`FilterSideScreen_SetTarget_Patch`, `ConduitElementSensor_ConduitUpdate_Patch`, `LogicElementSensor_Sim200ms_Patch`, `LogicElementSensor_OnElementSelected_Patch`) plus the small internal helper `Switches`. `AnyGlyph.cs` holds the glyph component and `SensorConfigs_DoPostConfigureComplete_Patch`, a multi-target patch with `TargetMethods()` that yields the five sensor configs.
- `ConditionalWeakTable` is the per-screen cache (`anyRows`); the game's .NET Framework has no `AddOrUpdate`, so the code removes and adds.

### Don't Count Eggs on Rails specifics
**Id:** blk-d3ccac80ebf9  
**Applies to:** `mods/dont-count-eggs-on-rails/**`  
**Tags:** harmony-patching, mod-entry-point

- The whole mod is one file, `src/DontCountEggsOnRails/Mod.cs`: the `UserMod2` class and one public static patch class, `OvercrowdingMonitor_UpdateRegion_Patch`, with a public `Prefix`.
- No PLib, no translations, no options.
- The patch's XML summary carries the explanation of the game mechanics; keep it in step with any change.

### Jumper Bridges specifics
**Id:** blk-d5fba21e032c  
**Applies to:** `mods/jumper-bridges/**`  
**Tags:** mod-entry-point, game-component, bridge-end

- `UsePLib`, `UseTranslations` and `ReferenceUnityUI`. `JumperBridgesMod.LogPrefix` (`"[JumperBridges] "`) is the one log-prefix constant in the repository and every log call uses it.
- `OnLoad` order matters: `Options.Load()` and the `BridgeKind.Logic.Enabled` and `BridgeKind.Power.Enabled` flags come before `base.OnLoad`, because patch classes read those flags in `Prepare()` to decide whether to apply (`src/JumperBridges/Mod.cs`, `Patches.cs`).
- `BridgeKind` holds everything that differs between the automation and power kinds (layers, manager, art); the rest of the mod reads from it.
- `JumperBridge`, `BridgeEndNode` and `BridgeFootprint` are the components; `tools/make_preview.py` builds the Workshop preview from the preview tests.

### Just Fall Already! specifics
**Id:** blk-58f12d9bf0cf  
**Applies to:** `mods/just-fall-already/**`  
**Tags:** harmony-patching, navigation-grid

- `FallPoke` is a public static class that is both the patch on `Pathfinding.AddNavGrid` and the holder of all state, with the nested patch `Door_SetWorldState_Patch` (`src/JustFallAlready/FallPoke.cs`).
- State is private static fields: constants in PascalCase (`ArmSeconds`, `SlowMilliseconds`), mutable caches in camelCase (`armed`, `scratch`, `lastGrid`, `crittersByCell`).
- The file imports `System.Diagnostics` for `Stopwatch`, so log calls are written `UnityEngine.Debug.Log`.
- No PLib, no translations, no options.

### Motion Sensor Range specifics
**Id:** blk-2a165385de59  
**Applies to:** `mods/motion-sensor-range/**`  
**Tags:** game-component, side-screen, copy-settings, harmony-patching

- `UseTranslations` only; no PLib. `Mod.cs` has no `using UnityEngine`, so `Debug` is the game's global class.
- `RangeSlider` is the component and the `IIntSliderControl` for the side screen; `range` is `[Serialize]` so it saves with the building. `CopyRangeFrom` serves the copy-settings tool and construction completion (`src/MotionSensorRange/RangeSlider.cs`).
- Patches (`Patches.cs`): `GeneratedBuildings.LoadGeneratedBuildings`, `Constructable.FinishConstruction`, `LogicDuplicantSensorConfig.DoPostConfigureComplete`.
- `assets-src/` holds a preview generator program outside the mod's `src`.

### Multichannel Critter Sensor specifics
**Id:** blk-0bd1ebe66e1f  
**Applies to:** `mods/multichannel-critter-sensor/**`  
**Tags:** mod-entry-point, building-unlock, side-screen, harmony-patching

- `UsePLib`, `UseTranslations` and `ReferenceUnityUI`. `Mod.cs` initialises PLib, registers translations and calls `ThresholdAdapter.RegisterNoUnits()`.
- `Patches.cs` is a `public static class Patches` holding the nested patch classes: build-menu placement (`ModUtil.AddBuildingToPlanScreen`), research unlock (`Db_Initialize_Patch`, `TechId` "Multiplexing"), and side-screen registration (`PUIUtils.AddSideScreenContent`).
- The side screen (`MultichannelCritterSensorSideScreen.cs`) is built with PLib UI and clones vanilla prefabs; `ThresholdAdapter` is an `internal sealed` `MonoBehaviour` implementing `IThresholdSwitch`.
- `MultichannelCritterSensorConfig.ID` is the building id.

### Natural Backwalls Everywhere specifics
**Id:** blk-a2d21dcff957  
**Applies to:** `mods/natural-backwalls-everywhere/**`  
**Tags:** harmony-patching, settle-sim, worldgen

- The folder is `natural-backwalls-everywhere` but the project, assembly, namespace and log prefix are `NaturalBackwalls`; `staticID` is `Isochronous.NaturalBackwallsEverywhere`.
- `UsePLib`, `UseTranslations` and `ReferenceUnityUI`. The mod ships a `worldgen` folder, copied next to the DLL by the `DeployWorldgen` target in `src/NaturalBackwalls/NaturalBackwalls.csproj`.
- Patches are split by what they patch: `Patches.cs`, `PlanetoidPatch.cs`, `FeaturePatch.cs`, `SettleSimPatch.cs`, `WorldgenThreadPatch.cs`, `Census.cs`. They are `public static` classes; `Census.cs` names its patch `Game_OnSpawn_Census`.
- `SettleSimPatch.cs` uses `unsafe` code to work on the sim's update buffers.
- `Options` implements `IOptions` and builds one row per biome group at run time (`Options.cs`, `BiomeOptionsEntry.cs`, `PatternOptionsEntry.cs`); it is read again for every world generated, so changes need no restart. `using OPTIONS = ...` aliases the string branch.
- `tools/BiomePreview` is a separate WinForms project that previews biomes outside the game; it is not part of the mod DLL.

### No Magic Fridges specifics
**Id:** blk-6a0e4de0eca7  
**Applies to:** `mods/no-magic-fridges/**`  
**Tags:** refrigerator, harmony-patching, game-component, reflection

- `Patches.cs` is a `public static class Patches` with nested patch classes. `FridgeThermostat` is a `KMonoBehaviour` with `[MyCmpGet]` fields and a static `EventSystem.IntraObjectHandler` named `OnStorageChangeDelegate` (`src/NoMagicFridges/FridgeThermostat.cs`).
- Private game members are reached through `static readonly FieldInfo` fields (`ActiveField`, `StorageField`) and delegates built with `AccessTools.MethodDelegate`.
- `Mod.cs` has no `using UnityEngine`; `Debug` is the game's global class.
- No PLib, no translations, no options.

### Refined Building specifics
**Id:** blk-a69b73b86b85  
**Applies to:** `mods/refined-building/**`  
**Tags:** harmony-patching

- One patch, `ElementLoader_Load_Patch`, `internal static` with a `private static void Postfix()` (`src/RefinedBuilding/Patches.cs`).
- Uses `var` for locals in the patch, one of the few production files that does.
- No PLib, no translations, no options.

### Salty Surf specifics
**Id:** blk-1669d9f26a50  
**Applies to:** `mods/salty-surf/**`  
**Tags:** reflection, harmony-patching, mechanical-surfboard, mod-strings

- `UseTranslations` only. The patches follow the mod class in `Mod.cs`; there is no `Patches.cs`. `SurfWater` is the shared static class (`Tag`, `Elements`, `Names()`).
- The file uses `using STRINGS;` so `BUILDINGS.PREFABS.MECHANICALSURFBOARD...` resolves to the game's strings.
- `MechanicalSurfboard_GetDescriptors_Patch` finds an explicit interface method through `TargetMethod()` and reflection.
- `Names()` formats the translated connective `ModStrings.SALTYSURF.ELEMENT_LIST` (`"{0} or {1}"`) with `string.Format`.

### Smart Weight Plate specifics
**Id:** blk-c75d34988677  
**Applies to:** `mods/smart-weight-plate/**`  
**Tags:** building-unlock, side-screen, mod-compatibility

- `UsePLib`, `UseTranslations` and `ReferenceUnityUI`.
- `Patches.cs` is a `public static class Patches` with nested patches: build-menu placement after the vanilla Weight Plate, research unlock (`private const string TechId = "LogicCircuits"`), side-screen registration and a fix to the vanilla `ActiveRangeSideScreen` text boxes.
- Compatibility with Better Automation Overlay is `BetterAutomationOverlayCompat` in `Mod.cs`, applied from `OnAllModsLoaded` (`src/SmartWeightPlate/Mod.cs`).
- `SmartWeightPlateConfig.ID` is the building id; the side screen is built with PLib UI.

### Storage Pod Redux specifics
**Id:** blk-7e6babf9ac79  
**Applies to:** `mods/storage-pod-redux/**`  
**Tags:** mod-entry-point, harmony-patching, building-registration

- `UsePLib` and `UseTranslations`. `Options` derives from `SingletonOptions<Options>` and carries `[RestartRequired]` on the class; `CoolPodMode` is an enum whose values each carry an `[Option]` (`src/StoragePodRedux/Options.cs`).
- `StoragePodReduxMod.OriginalActive` is a static property with a private setter, set in `OnAllModsLoaded` from `ModDetection.IsEnabled`; `Buildings.Decide(mods)` then decides which buildings exist.
- `Patches.cs` is a `public static class Patches` with nested patches. `BuildingConfigManager_RegisterBuilding_Patch.Prefix` returns `Buildings.IsEnabled(config)`, so a disabled building is never registered.
- `StoragePodConfig` and `CoolPodConfig` use the ids of the original mod's buildings.

### Sweep Zones Redux specifics
**Id:** blk-e3db311484c0  
**Applies to:** `mods/sweep-zones/**`  
**Tags:** hotkey, saved-state, reflection, mod-strings

- `UsePLib`, `UseTranslations` and `ReferenceUnityUI`. The rebindable hotkey is a PLib action created in `OnLoad`; `SweepZonesMod.ToolAction` holds `PAction.MaxAction` until then (`src/SweepZones/Mod.cs`).
- `ZoneStore` is a `KMonoBehaviour, ISim1000ms` with `[SerializationConfig(MemberSerialization.OptIn)]` and `[Serialize]` dictionaries; it is attached to the `SaveGame` object so the zones save with the game. The static `Instance` is set in `OnPrefabInit` and cleared in `OnCleanUp` only when `Instance == this`.
- `SweepZoneTool` is a `DragTool` that copies cursor and visualizer fields from a donor tool by reflection (`CopyField`).
- `using TOOL = SweepZones.ModStrings.UI.TOOLS.SWEEPZONES;` aliases the string branch.

### Upgrade Planner specifics
**Id:** blk-f5da873da87c  
**Applies to:** `mods/upgrade-planner/**`  
**Tags:** mod-entry-point, reflection, mod-compatibility

- `UsePLib`, `UseTranslations` and `ReferenceUnityUI`. It builds against the vendored PLib in `lib/PLib/PLib.dll` (`PLibDll`, `PLibDraggable` in `src/UpgradePlanner/UpgradePlanner.csproj`); `-p:PLibDraggable=false` builds against the NuGet PLib instead.
- Files sit in subfolders `Compat`, `Plan`, `Rules`, `Tool`, `UI`; all declare `namespace UpgradePlanner`.
- `Mod.cs` carries `[assembly: InternalsVisibleTo("UpgradePlanner.Tests")]`; members the tests need are `internal`. It also registers the PLib hotkey action and calls `ModCompat.Apply` and `BlueprintsCompat.Init` from `OnAllModsLoaded`.
- This mod uses `var` more than any other; match the file you are editing. Newtonsoft JSON stores presets (`Plan/Presets.cs`).
- `Compat/` classes bind to other mods by reflection and log what they found.

### Vent Freeze Fix specifics
**Id:** blk-f3f3abcc3239  
**Applies to:** `mods/vent-freeze-fix/**`  
**Tags:** game-component, saved-state, developer-tooling

- `UsePLib`, `UseTranslations` and `ReferenceUnityUI`. The two vent patches sit after the mod class in `Mod.cs`: `LiquidVentConfig_Storage_Patch` and `LiquidVentConfig_Patch`.
- `VentFreezeWatcher` is a `KMonoBehaviour` whose snapshot fields are `[Serialize]` and filled in an `[OnSerializing]` method, so a load has a "previous tick" to compare with.
- Options (`Options.cs`) include a Developer category with `DebugMode` and `ReproButton`; `DebugSave.cs` holds the debug save and the Debug mode patches, and `DigRequests.cs` the dig requests sent to the sim.
- Options are read with `Options.Load()`; `VentFreezeWatcher.RepairEnabled` is a static copy read once per game.

## Related
**Id:** blk-37783b691bda

- See also: [naming conventions](naming-conventions.md)
- See also: [error handling](error-handling.md)
