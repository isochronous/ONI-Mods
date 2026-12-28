---
tags: code-style
doc_id: doc-0134d3c19144
description: "Naming rules for every mod in mods/: files, namespaces, patch classes, variables, ModStrings keys, ids and tests, then one specifics section per mod"
applies_to:
  - "mods/*/src/**"
---

# Naming Conventions

## Files and Directories
**Id:** blk-0456d3990549

### General Rules
**Id:** blk-e66420a087a1

- A mod lives in `mods/<kebab-case-name>/` (`natural-backwalls-everywhere`, `just-fall-already`).
- Its code is under `mods/<name>/src/<PascalName>/` with a matching `src/<PascalName>.Tests/` project. `AssemblyName`, `RootNamespace` and the project folder share one PascalCase name (`DontCountEggsOnRails`).
- C# files are PascalCase and named for the main type they hold. One concept per file; small related types may share a file (`Display` in `mods/bitshifter/src/Bitshifter/Patches.cs`).
- Release tags are `<mod-folder>-v<version>` (repository README).

### Examples by Type
**Id:** blk-44860daaca69

| Type | Convention | Example |
|------|------------|---------|
| Mod entry class | `Mod.cs`, class `<Name>Mod : UserMod2` | `BitshifterMod` in `Mod.cs` |
| Harmony patches | `Patches.cs`, or a file named for what is patched | `PlanetoidPatch.cs`, `SettleSimPatch.cs` |
| Building config | `<Building>Config.cs`, class `<Building>Config : IBuildingConfig` with `public const string ID` | `SmartWeightPlateConfig.cs` |
| Side screen | `<Building>SideScreen.cs` | `SmartWeightPlateSideScreen.cs` |
| Components | `<Thing>.cs` named for the component | `FridgeThermostat.cs`, `ZoneStore.cs` |
| Strings | `ModStrings.cs` | `mods/salty-surf/src/SaltySurf/ModStrings.cs` |
| Options | `Options.cs`, class `Options` | `mods/vent-freeze-fix/src/VentFreezeFix/Options.cs` |
| Tests | `<Topic>.cs` in `<Name>.Tests`, one static class per topic | `Reach.cs`, `Gates.cs`, `Persistence.cs`; `Kit.cs` for shared helpers |
| Mod metadata | `mod.yaml`, `mod_info.yaml` in the project folder | `staticID: "Isochronous.<PascalName>"` |
| Translations | `translations/<locale>.po`, template `<Name>.pot` | `mods/detect-any-element/src/DetectAnyElement/translations` |
| Art | `anim/` (kanim files), `assets/` | `bitshifter_ribbon_reader_kanim` |
| Release material | `mods/<name>/publish/`, `CHANGELOG.md`, `README.md` | |

## Code Naming
**Id:** blk-1c7ce0b4ee2a

### Variables
**Id:** blk-699b426eb8f6

- camelCase for locals, parameters and private instance fields; no underscore prefix.
- PascalCase for constants (`ArmSeconds`, `Bits`, `TechId`) and for `static readonly` values that act as constants or lookups (`Standard`, `YieldToWorkshopIds`, `Contested`).
- camelCase for private static mutable state and caches (`armed`, `scratch`, `lastGrid`, `symbols`, `anyRows`).
- Descriptive names; single letters only for loop indexes and the `e` of a catch.

```csharp
private const float ArmSeconds = 2f;
private static readonly Dictionary<int, float> armed = new Dictionary<int, float>();
```
(`mods/just-fall-already/src/JustFallAlready/FallPoke.cs`)

### Functions/Methods
**Id:** blk-adcf522275dd  
**Tags:** harmony-patching

- PascalCase, starting with a verb: `Apply`, `Decide`, `SwapTable`, `CopyRangeFrom`, `ApplyRange`.
- Game callbacks keep the game's names (`OnSpawn`, `OnPrefabInit`, `OnCleanUp`, `Sim1000ms`).
- Harmony methods are named for their kind: `Prefix`, `Postfix`, `Transpiler`, `Finalizer`, plus `Prepare`, `TargetMethod`, `TargetMethods`.

### Classes/Types/Interfaces
**Id:** blk-f762b16a72b6  
**Tags:** harmony-patching

- PascalCase nouns. Interfaces take an `I` prefix (`IPlanTab` and `ITabView` in `mods/upgrade-planner`, and the game's own).
- Harmony patch classes: `<PatchedType>_<PatchedMethod>_Patch` (`LogicRibbonReader_GetBitDepth_Patch`, `Db_Initialize_Patch`, `GeneratedBuildings_LoadGeneratedBuildings_Patch`). A patch for a type with one concern may use `<Type>_Patch` (`LiquidVentConfig_Patch`). Patches nested in a holder class may drop the suffix (`Constructable_OnSpawn` in `ReachTablePatches`).
- Classes are `sealed` unless built for inheritance. The mod class is `public sealed`. Types the game does not reach are `internal`.
- Option enums and nested helper types are PascalCase (`CoolPodMode`, `BridgeKind`).

### Booleans
**Id:** blk-9f5089655039

- Prefix with `Is`, `Has`, `Can`, `Should` or name the state: `IsEnabled`, `OriginalActive`, `isSpawned`, `warnedMissingInternals`.

### Strings (`ModStrings`)
**Id:** blk-254a8f5beb0c  
**Tags:** mod-strings

- `ModStrings` mirrors the game's `STRINGS` tree: nested static classes and `LocString` fields in UPPER_SNAKE_CASE. `ModStrings.BUILDINGS.PREFABS.<BUILDINGID>.NAME` is registered as `STRINGS.BUILDINGS.PREFABS.<BUILDINGID>.NAME`, the key the game looks a building name up by (`mods/smart-weight-plate/src/SmartWeightPlate/ModStrings.cs`).
- Mod-private text goes under a branch named for the mod in capitals (`ModStrings.SALTYSURF.ELEMENT_LIST`, `ModStrings.JUMPERBRIDGES.OPTIONS`).
- Option keys are written out as `STRINGS.<MOD>.OPTIONS.<OPTION>.NAME` and `.TOOLTIP`; categories as `STRINGS.<MOD>.OPTIONS.CATEGORY.<NAME>`.
- Long branches are shortened with an alias at the top of the file (`using OPTIONS = NaturalBackwalls.ModStrings.NATURALBACKWALLS.OPTIONS;`).

### Ids and Tags
**Id:** blk-0e590ef3072b

- Building ids are PascalCase and match the config class (`SmartWeightPlate`); a mod that replaces another mod's buildings reuses that mod's ids (`StoragePodConfig`, `CoolPodConfig` in `mods/storage-pod-redux`).
- Tags and PAction ids carry a mod prefix: `DetectAnyElement_Any`, `Isochronous.SweepZones.Tool`.
- The `staticID` in `mod.yaml` is `Isochronous.<PascalName>`.
- Test names start with the mod's name or an abbreviation of it: `[OniTest("Bitshifter: a NOT gate on a ribbon inverts every bit")]`, `VFF:` for Vent Freeze Fix.

## Project-Specific Conventions
**Id:** blk-a1c97004256a

### Bitshifter specifics
**Id:** blk-3e9cd9430502  
**Tags:** harmony-patching, bit-depth, kanim-art, logging  
**Applies to:** `mods/bitshifter/**`  

- Patch classes: `LogicRibbonReader_GetBitDepth_Patch`, `LogicGate_UpdateState_Patch`, and so on, all `<Type>_<Method>_Patch`.
- `BitshifterMod.Bits` is the one constant for the bit count (31); the kanims are `bitshifter_ribbon_reader_kanim` and `bitshifter_ribbon_writer_kanim` (`Display.ReaderAnim`, `Display.WriterAnim`), and, for the toolkit, `diagnostic_panel_kanim`, `fanout_gate_kanim` and `anyall_detector_kanim` (named in `RibbonDiagnosticPanelConfig`, `FanoutGateConfig` and `AnyAllDetectorConfig`).
- Log prefix `[Bitshifter]`; `staticID` `Isochronous.Bitshifter`.

### Corner Build Anything specifics
**Id:** blk-8ab8f88f3345  
**Applies to:** `mods/corner-build-anything/**`  
**Tags:** harmony-patching, transpiler, logging

- Nested patch classes are named for the patched type and method without the `_Patch` suffix: `Constructable_OnSpawn`, `Deconstructable_OnSpawn`.
- The two `FieldInfo` lookups are PascalCase `static readonly` fields (`Standard`, `WithCorners`).
- Log prefix `[CornerBuildAnything]`; `staticID` `Isochronous.CornerBuildAnything`.

### Detect Any Element specifics
**Id:** blk-5c798c858255  
**Applies to:** `mods/detect-any-element/**`  
**Tags:** mod-strings, game-tag, logging

- `ModStrings` has one branch, `MISC.TAGS.DETECTANYELEMENT_ANY`, because the game keeps tag names under `STRINGS.MISC.TAGS`.
- The tag name is `DetectAnyElement_Any` (`AnyElement.TagName`); the glyph symbols are prefixed by the `AnyGlyph` constants `SymbolPrefix` and `KanimSuffix`.
- Log prefix `[DetectAnyElement]`; `staticID` `Isochronous.DetectAnyElement`.

### Don't Count Eggs on Rails specifics
**Id:** blk-f396cf5b26c8  
**Applies to:** `mods/dont-count-eggs-on-rails/**`  
**Tags:** harmony-patching, in-game-testing, logging

- One patch, named `<Type>_<Method>_Patch`; helper `OnRail` is private static.
- Test class `Eggs` in `src/DontCountEggsOnRails.Tests/Eggs.cs`.
- Log prefix `[DontCountEggsOnRails]`; `staticID` `Isochronous.DontCountEggsOnRails`.

### Jumper Bridges specifics
**Id:** blk-35d2d918a6cd  
**Applies to:** `mods/jumper-bridges/**`  
**Tags:** mod-options, mod-strings, harmony-patching, logging

- `Options` keys: `STRINGS.JUMPERBRIDGES.OPTIONS.AUTOMATION.*` and `STRINGS.JUMPERBRIDGES.OPTIONS.POWER.*` (`ModStrings.JUMPERBRIDGES`).
- Patch classes follow `<Type>_<Method>_Patch` (`BuildingDef_MarkArea_Patch`, `DisconnectTool_OnMouseMove_Patch`).
- Kinds are the static instances `BridgeKind.Logic` and `BridgeKind.Power`; `BridgeKind.All` lists them.
- Log prefix `[JumperBridges]`; `staticID` `Isochronous.JumperBridges`.

### Just Fall Already! specifics
**Id:** blk-f21fb042f2ec  
**Applies to:** `mods/just-fall-already/**`  
**Tags:** harmony-patching, in-game-testing, logging

- Patch classes: `FallPoke` (top-level, patches `AddNavGrid`) and `Door_SetWorldState_Patch`.
- Test class `Doors` in `src/JustFallAlready.Tests/Doors.cs`.
- Log prefix `[JustFallAlready]`; `staticID` `Isochronous.JustFallAlready`.

### Motion Sensor Range specifics
**Id:** blk-76023d37cf80  
**Applies to:** `mods/motion-sensor-range/**`  
**Tags:** side-screen, mod-strings, in-game-testing, logging

- `ModStrings.UI.UISIDESCREENS.MOTION_SENSOR_RANGE_SIDE_SCREEN` holds the side-screen text.
- Test classes: `Range`, `Detection`, `Persistence` in `src/MotionSensorRange.Tests`.
- Log prefix `[MotionSensorRange]`; `staticID` `Isochronous.MotionSensorRange`.

### Multichannel Critter Sensor specifics
**Id:** blk-6e1b5edea3c7  
**Applies to:** `mods/multichannel-critter-sensor/**`  
**Tags:** mod-strings, logging

- `ModStrings` branches: `BUILDINGS.PREFABS.MULTICHANNELCRITTERSENSOR` and `UI.UISIDESCREENS.MULTICHANNEL_CRITTER_SENSOR_SIDE_SCREEN`, aliased in code as `SIDE_SCREEN`.
- `ThresholdAdapter.NoUnits` is a `LocString` kept out of `ModStrings` on purpose: an empty string has no translation and an empty msgid is a header to po tools.
- Log prefix `[MultichannelCritterSensor]`; `staticID` `Isochronous.MultichannelCritterSensor`.

### Natural Backwalls Everywhere specifics
**Id:** blk-f63e1ff3f8ed  
**Applies to:** `mods/natural-backwalls-everywhere/**`  
**Tags:** mod-strings, harmony-patching, in-game-testing, biome-group

- Biome and zone groups are UPPERCASE branches in `ModStrings.NATURALBACKWALLS` (`BIOMES`, `PATTERNS`, `ZONES`); biome group ids are the keys of the option dictionaries.
- Patch classes follow `<Type>_<Method>_Patch` (`TerrainCell_ApplyBackground_Patch`, `WorldGen_GenerateOffline_Patch`).
- Test classes: `Generated`, `Guards`, `Looks`, `Planning`, `Support` in `src/NaturalBackwalls.Tests`.

### No Magic Fridges specifics
**Id:** blk-f148924a5693  
**Applies to:** `mods/no-magic-fridges/**`  
**Tags:** refrigerator, harmony-patching, game-component, in-game-testing

- Patch classes are nested in `Patches`: `SimulatedTemperatureAdjuster_OnItemSimRegistered_Patch`, `GeneratedBuildings_LoadGeneratedBuildings_Patch`.
- Component fields are camelCase (`storage`, `operational`, `items`); the nested helper types `Tracked` (class) and `Sample` (struct) are private.
- Test class `Fridges` in `src/NoMagicFridges.Tests/Fridges.cs`.
- Log prefix `[NoMagicFridges]`; `staticID` `Isochronous.NoMagicFridges`.

### Refined Building specifics
**Id:** blk-e51b20086b2b  
**Applies to:** `mods/refined-building/**`  
**Tags:** logging, in-game-testing

- Test class `RefinedMetals` in `src/RefinedBuilding.Tests/RefinedMetals.cs`.
- Log prefix `[RefinedBuilding]`; `staticID` `Isochronous.RefinedBuilding`.

### Salty Surf specifics
**Id:** blk-3172870f57ef  
**Applies to:** `mods/salty-surf/**`  
**Tags:** mod-strings, harmony-patching, game-tag, in-game-testing

- One `ModStrings` branch, `SALTYSURF`.
- Patch classes: `ElementLoader_Load_Patch`, `MechanicalSurfboardConfig_Patch`, `MechanicalSurfboard_IsReady_Patch`, `MechanicalSurfboard_GetDescriptors_Patch`.
- The tag is `SaltySurfWater`.
- Test classes: `Board`, `Intake`, `Spill`, `Surfing`, `Persistence` in `src/SaltySurf.Tests`.
- Log prefix `[SaltySurf]`; `staticID` `Isochronous.SaltySurf`.

### Smart Weight Plate specifics
**Id:** blk-4a874c4487b8  
**Applies to:** `mods/smart-weight-plate/**`  
**Tags:** mod-strings, in-game-testing, logging

- `ModStrings.BUILDINGS.PREFABS.SMARTWEIGHTPLATE` and `ModStrings.UI.UISIDESCREENS.SMARTWEIGHTPLATE_SIDE_SCREEN`; the file keeps the shared automation-state texts in private `Green` and `Red` fields.
- Test classes: `Weighing`, `Signal`, `Settings`, `SideScreen`, `Compatibility`; `Kit.cs` for helpers.
- Log prefix `[SmartWeightPlate]`; `staticID` `Isochronous.SmartWeightPlate`.

### Storage Pod Redux specifics
**Id:** blk-e06de07a6336  
**Applies to:** `mods/storage-pod-redux/**`  
**Tags:** mod-strings, mod-options, in-game-testing, logging

- Option keys: `STRINGS.STORAGEPODREDUX.OPTIONS.<OPTION>.NAME` and `.TOOLTIP`, categories `STRINGS.STORAGEPODREDUX.OPTIONS.CATEGORY.STORAGE_POD` and `COOL_POD`.
- `ModStrings` branches: `BUILDINGS.PREFABS.STORAGEPODCONFIG`, `BUILDINGS.PREFABS.COOLPODCONFIG`, `STORAGEPODREDUX.OPTIONS`.
- Test classes: `Pods`, `Registration`, `Decisions`; `Helpers.cs` for shared code.
- Log prefix `[StoragePodRedux]`; `staticID` `Isochronous.StoragePodRedux`.

### Sweep Zones Redux specifics
**Id:** blk-0d8ba70b7c33  
**Applies to:** `mods/sweep-zones/**`  
**Tags:** mod-strings, hotkey, in-game-testing, logging

- `ModStrings.UI.TOOLS.SWEEPZONES` and `ModStrings.UI.FILTERLAYERS`.
- The PLib action id is `Isochronous.SweepZones.Tool`.
- Test classes: `Zones`, `Painting`, `Marking`, `Display`, `ByHand`.
- Log prefix `[SweepZones]`; `staticID` `Isochronous.SweepZones`.

### Upgrade Planner specifics
**Id:** blk-14778d74c092  
**Applies to:** `mods/upgrade-planner/**`  
**Tags:** mod-strings, hotkey, in-game-testing, logging

- `ModStrings.UI.TOOLS.UPGRADEPLANNER`; the hotkey id is `Isochronous.UpgradePlanner.Tool`.
- Folder names are the layers: plan data in `Plan` (`UpgradePlan`, `ReplaceTypePlan`, `ChangeMaterialPlan`), matching rules in `Rules` (`Families`, `Materials`, `Variants`), the drag tool in `Tool`, views in `UI` (`TypeTabView`, `MaterialTabView`, `PresetBar`).
- Interfaces `IPlanTab` and `ITabView` are internal.
- Test classes are named for the behaviour tested (`MaterialChange`, `WireReplace`, `DoorCrusher`, `ToolParity`, ...).
- Log prefix `[UpgradePlanner]`; `staticID` `Isochronous.UpgradePlanner`.

### Vent Freeze Fix specifics
**Id:** blk-cd738d94de4d  
**Applies to:** `mods/vent-freeze-fix/**`  
**Tags:** mod-strings, mod-options, in-game-testing, logging

- `ModStrings.VENTFREEZEFIX.OPTIONS` with `CATEGORY.DEVELOPER`; option properties are PascalCase and match the key names (`InsulateVents` is `INSULATE_VENTS`).
- Test classes: `Storage`, `Repair`, `ReproSave`; test names start with `VFF:`.
- Log prefix `[VentFreezeFix]`; `staticID` `Isochronous.VentFreezeFix`.

## Related
**Id:** blk-6dc4cac2a330

- See also: [code style](code-style.md)
- See also: [error handling](error-handling.md)
