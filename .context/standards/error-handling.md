---
doc_id: doc-137ac3cc99e7
description: "Error handling and logging rules for every mod in mods/: guarding patches, try/catch use, yielding to other mods, log levels and anti-patterns, then one specifics section per mod"
applies_to:
  - "mods/*/src/**"
---
# Error Handling Conventions

## Principles
**Id:** blk-158971e58660  
**Tags:** vanilla-fallback, logging, exception-handling

1. **Never break the game for a mod's sake.** A patch that cannot do its job leaves the vanilla behaviour in place and says so in the log. It does not throw into the game's update loop.
2. **Check what you patch.** Game updates rename fields and move code. Every reflection lookup, transpiler match and prefab or tech lookup is checked for a miss.
3. **Say what degraded.** A warning names the thing that was not found and the consequence, so a bug report with `Player.log` is enough to diagnose.
4. **Don't swallow.** A `catch` logs and either returns a safe default or continues; it is never empty.
5. **Log at the right level.** `Debug.Log` for start-up and summaries, `Debug.LogWarning` for degraded behaviour, `Debug.LogError` for a failed player action.

There is no custom exception hierarchy. Mods are small patches over game code, so errors are handled where they occur.

## Guarding Patches
**Id:** blk-b3c2ea7c4004  
**Tags:** harmony-patching

### Missing member: warn, leave vanilla
**Id:** blk-8f52e2f92d48  
**Tags:** reflection, vanilla-fallback

A reflection lookup that returns null is checked before use. The patch then does nothing, or returns `true` from a prefix so the game's method runs.

```csharp
if (ActiveField == null || StorageField == null)
	return true; // the game renamed its fields: leave vanilla alone rather than throw
```
(`mods/no-magic-fridges/src/NoMagicFridges/Patches.cs`; the warning is logged once at load by `SimTransferMethod` in `FridgeThermostat.cs`.)

### Transpiler: count the match
**Id:** blk-645f2ba277e7  
**Tags:** vanilla-fallback, transpiler

A transpiler counts the instructions it replaced. Zero (or more than expected) logs a warning and returns the original code, so a game update disables the change instead of breaking the method.

```csharp
if (swapped == 0)
	Debug.LogWarning("[CornerBuildAnything] " + where + " does not load OffsetGroups.InvertedStandardTable; corner reach not applied there");
```
(`mods/corner-build-anything/src/CornerBuildAnything/ReachTablePatches.cs`; same pattern in `mods/bitshifter/src/Bitshifter/Patches.cs` and `mods/natural-backwalls-everywhere/src/NaturalBackwalls/SettleSimPatch.cs`.)

### Missing data: warn, continue
**Id:** blk-52d2797f1664  
**Tags:** vanilla-fallback, logging

A build-menu, tech or asset lookup that finds nothing warns and keeps the mod working:

```csharp
Tech tech = Db.Get().Techs.TryGet(TechId);
if (tech == null)
{
	Debug.LogWarning("[SmartWeightPlate] Tech '" + TechId + "' not found; building will be unlocked from the start");
	return;
}
```
(`mods/smart-weight-plate/src/SmartWeightPlate/Patches.cs`; also `mods/multichannel-critter-sensor`, `mods/storage-pod-redux`.) Missing art or a missing vanilla prefab degrades the same way (`Display.UseAnim` in `mods/bitshifter/src/Bitshifter/Patches.cs`, `mods/multichannel-critter-sensor/src/MultichannelCritterSensor/MultichannelCritterSensorSideScreen.cs`).

### Null checks on game objects
**Id:** blk-2af030a5b58e  
**Tags:** vanilla-fallback

Components and arguments that can be absent are tested before use: `if (stt == null || !Sim.IsValidHandle(stt.SimHandle)) return true;`, `if (sensor == null || GameScenePartitioner.Instance == null) return;` (`mods/motion-sensor-range/src/MotionSensorRange/RangeSlider.cs`).

### Warn once
**Id:** blk-ca4ff363e185  
**Tags:** logging

Work that repeats every frame or tick warns once behind a flag (`warnedMissingInternals` in `RangeSlider.cs`).

## try/catch
**Id:** blk-ee3d8ea21939  
**Tags:** logging, exception-handling

`try`/`catch (Exception e)` is used in four situations and nowhere else:

1. **Optional integration with another mod.** Patching or reading another mod's types may fail for any reason. Log the message and skip the integration (`BetterAutomationOverlayCompat.Apply` in `mods/smart-weight-plate/src/SmartWeightPlate/Mod.cs`; `mods/upgrade-planner/src/UpgradePlanner/Compat/BlueprintsCompat.cs`).
2. **File and JSON reads and writes.** Return an empty or null result (`mods/upgrade-planner/src/UpgradePlanner/Plan/Presets.cs`, `mods/storage-pod-redux/src/StoragePodRedux/ModDetection.cs`, `mods/sweep-zones/src/SweepZones/ToolIcon.cs`).
3. **Patches that run inside worldgen or per-cell work**, where an escaping exception kills a thread or a whole pass (`mods/natural-backwalls-everywhere/src/NaturalBackwalls/FeaturePatch.cs`, `PlanetoidPatch.cs`, `Patches.cs`, `Census.cs`).
4. **Per-job work in a queue**, so one failure does not stop the rest (`mods/upgrade-planner/src/UpgradePlanner/Tool/PlacementQueue.cs`, logged with `Debug.LogError`).

The message form is `"[<Name>] <what was skipped>: " + e.Message`. Use `e.GetBaseException().Message` when the exception may be a reflection wrapper, and the full `e` when the stack trace is needed.

### Finalizer for a thread with no handler
**Id:** blk-cc7965940363  
**Tags:** harmony-patching

`Cluster.BeginGeneration` is the worldgen thread body and has none; an exception ends the thread and the loading screen waits forever. A finalizer reports the failure through the game's own error path and logs the exception (`Cluster_BeginGeneration_Patch` in `mods/natural-backwalls-everywhere/src/NaturalBackwalls/WorldgenThreadPatch.cs`).

## Yielding to Other Mods
**Id:** blk-b6b09cef65e5  
**Tags:** mod-compatibility

When another mod already does the job or shares an id, the mod steps aside and logs why:
- Bitshifter disables itself when Digital CPU is enabled or the contested methods already have Harmony owners (`WhyYield` in `mods/bitshifter/src/Bitshifter/Mod.cs`).
- Storage Pod Redux does not register its buildings while the original Storage Pod is enabled, and logs a warning telling the player to disable one (`mods/storage-pod-redux/src/StoragePodRedux/Mod.cs`).

## Logging
**Id:** blk-805279b2b599  
**Tags:** logging

### Log Levels
**Id:** blk-57da2da5ab95

| Level | Use For | Example |
|-------|---------|---------|
| `Debug.LogError` | A player action failed and was abandoned | `PlacementQueue` in `mods/upgrade-planner` |
| `Debug.LogWarning` | Degraded or skipped behaviour | the examples above |
| `Debug.Log` | Load line, a one-line summary of what a pass changed | `Tagged N refined metal(s)` in `mods/refined-building` |

### What to Include
**Id:** blk-f2b6bec54048

- The `[<ModName>] ` prefix on every line; `JumperBridgesMod.LogPrefix` holds it for that mod.
- What was expected, what was found, and what the mod does instead.
- Cell numbers, building names and element ids when they identify the case (`mods/vent-freeze-fix`).
- Per-tick or per-frame telemetry only behind a debug option (`VentFreezeWatcher.Verbose`, `DebugSave.Enabled`) or capped (`DetailLines` in `SettleSimPatch.cs`).

PLib's `PUtil.Log*` helpers are not used; all mods log through `Debug`.

## Anti-Patterns to Avoid
**Id:** blk-327a42c990dc

### Swallowing exceptions
**Id:** blk-a631265d689a  
**Tags:** exception-handling

An empty `catch` hides a broken patch. The one `catch` that returns a fallback without a log is `GuessLanguageCode` in `common/src/Translations.cs`, because a missing language preference is the normal case before the game has started.

### Throwing from a patch
**Id:** blk-f25e14309104  
**Tags:** harmony-patching

An exception in a prefix or postfix on a per-frame or sim method repeats every frame. Guard, log once, return.

### Assuming the game's internals
**Id:** blk-51e319966868  
**Tags:** reflection, harmony-patching, transpiler

Reading a private field by name without a null check on the `FieldInfo`, or replacing an instruction without confirming it was found, breaks on the next game update.

### Silent degradation
**Id:** blk-ed86c133f6e3  
**Tags:** logging

Doing nothing without a log line leaves a player and the author guessing. Every skipped path logs.

### Spamming the log
**Id:** blk-cce6014b25ed  
**Tags:** logging

A warning inside an update method fires thousands of times. Use a once-flag.

## Project-Specific Patterns
**Id:** blk-6ab37a379d80

### Bitshifter specifics
**Id:** blk-61aafbf82371  
**Tags:** mod-compatibility, not-gate, transpiler, kanim-art  
**Applies to:** `mods/bitshifter/**`  

- `BitshifterMod.WhyYield` returns the reason the mod steps aside (Digital CPU enabled by Workshop id or `staticID`, or a contested method already patched by another Harmony owner). `OnAllModsLoaded` logs `Reader and Writer left alone: <reason>` and skips `PatchAllUncategorized`; the toolkit patches, applied in `OnLoad`, stay.
- `OverlayLabelGuard.Apply` runs even when the mod yields, and only when Better Automation Overlay is present (`AccessTools.TypeByName` returns null otherwise).
- `LogicGate_UpdateState_Patch` expects exactly one four-bit mask; any other count logs a warning and leaves the NOT gate unchanged.
- `Display.UseAnim` warns and keeps the vanilla art when its kanim is missing.

### Corner Build Anything specifics
**Id:** blk-be6bc503e715  
**Applies to:** `mods/corner-build-anything/**`  
**Tags:** reach-table, transpiler

- `SwapTable` counts the loads of `OffsetGroups.InvertedStandardTable` it replaced. Zero logs a warning naming `<Type>.<Method>` and returns the code unchanged; otherwise it logs that the corner table is in place.
- The transpilers run once at patch time, so there is no run-time guard.

### Detect Any Element specifics
**Id:** blk-683194568d75  
**Applies to:** `mods/detect-any-element/**`  
**Tags:** kanim-art, side-screen, saved-state, logging

- `AnyGlyph.Asterisk` looks a symbol up once, warns when the kanim has no such symbol, and returns null so the sensor keeps the vanilla icon (`src/DetectAnyElement/AnyGlyph.cs`).
- Patches return early when the screen is not the in-world filter (`isLogicFilter`) or `Filterable` is null.
- The `Any` tag rides in the sensor's saved `Filterable` field, so the mod's patches are the only code that gives it meaning (documented on `AnyElement`).

### Don't Count Eggs on Rails specifics
**Id:** blk-eb96ea719f12  
**Applies to:** `mods/dont-count-eggs-on-rails/**`  
**Tags:** room-tracking

- The prefix returns `true` (vanilla runs) for anything that is not an egg on a rail: `!smi.IsEgg || !OnRail(smi)`.
- `OnRail` null-checks the `Pickupable` before reading `storage`.
- On a rail the prefix removes the egg from its cavity, refreshes the room, clears `smi.cavity` and returns `false`. No logging beyond the load line.

### Jumper Bridges specifics
**Id:** blk-1864f08493d6  
**Applies to:** `mods/jumper-bridges/**`  
**Tags:** harmony-patching, logging, mod-options, bridge-end

- A kind that is switched off has its patches skipped through `Prepare()`, so there is nothing to guard at run time.
- Log lines describe cells and end nodes (`end nodes at <a> and <b>`, `end nodes removed`) to make player reports traceable (`src/JumperBridges/JumperBridge.cs`, `BridgeEndNode.cs`).
- Options are read with `POptions.ReadSettings<Options>() ?? new Options()`, so a missing or unreadable config file gives defaults.

### Just Fall Already! specifics
**Id:** blk-fc0b4aab1de9  
**Applies to:** `mods/just-fall-already/**`  
**Tags:** harmony-patching, navigation-grid, logging, mod-compatibility

- `Door_SetWorldState_Patch` returns early while the scene is loading (`KMonoBehaviour.isLoadingScene`), when the door is still moving (`!updateSim`) and when the `Building` component is missing.
- Armed cells expire after `ArmSeconds` if no navigation batch touches them (`Purge`); nothing is left armed indefinitely.
- Telemetry is deliberate: every poke is logged, and any handler run slower than `SlowMilliseconds` is logged with its numbers.
- The optional mod Critters Fall Through Open Doors is detected once and the result logged (`found` or `not found`).

### Motion Sensor Range specifics
**Id:** blk-8cd3b544ef00  
**Applies to:** `mods/motion-sensor-range/**`  
**Tags:** detection-range, vanilla-fallback, copy-settings, reflection

- `ApplyRange` returns when `sensor` or `GameScenePartitioner.Instance` is null. If the sensor's private fields cannot be found (`SensorInternalsFound` false) it logs one warning (`warnedMissingInternals`) and the range setting has no effect until the mod is updated.
- `CopyRangeFrom` ignores a null source and a source with the same range, and applies the value only when the building has spawned (`isSpawned`).

### Multichannel Critter Sensor specifics
**Id:** blk-acc3678206db  
**Applies to:** `mods/multichannel-critter-sensor/**`  
**Tags:** building-unlock, side-screen

- The research patch warns `Tech 'Multiplexing' not found; building will be unlocked from the start` and returns (`Patches.cs`).
- The side screen warns and degrades when the vanilla filter row prefab or the vanilla `ThresholdSwitchSideScreen` prefab is missing (`species list unavailable`, `threshold editor unavailable`).

### Natural Backwalls Everywhere specifics
**Id:** blk-7423d5bfd4b5  
**Applies to:** `mods/natural-backwalls-everywhere/**`  
**Tags:** worldgen, settle-sim, vanilla-fallback, developer-tooling

- Worldgen runs on a thread the game does not guard, so the patches wrap their work in `try`/`catch` and log `[NaturalBackwalls] ... skipped` with the exception message, leaving worldgen untouched (`Patches.cs`, `FeaturePatch.cs`, `PlanetoidPatch.cs`, `Census.cs`).
- `Cluster_BeginGeneration_Patch.Finalizer` turns an escaped worldgen exception into the game's failure path with a logged stack trace (`WorldgenThreadPatch.cs`).
- `WorldGenSimUtil_DoSettleSim_Patch` replaces `BackwallManager.UpdateFromSim` in the offline settle sim with `SettleSimBackwalls.UpdateFromSim`, warns when the call is not found, and logs a capped number of detail lines (`DetailLines`) plus one summary.
- Missing noise files log a warning and fall back to `FallbackNoise`.
- `ExportOverlay` and `Census` are developer features behind options; `ExportOverlay` logs `Export failed` with the exception.

### No Magic Fridges specifics
**Id:** blk-79ad1c265438  
**Applies to:** `mods/no-magic-fridges/**`  
**Tags:** refrigerator, harmony-patching, reflection

- `SimulatedTemperatureAdjuster_OnItemSimRegistered_Patch.Prefix` returns `true` (vanilla) for a null `stt`, an invalid sim handle, missing fields, an inactive adjuster and any storage without a `FridgeThermostat`. It returns `false` only for fridge storage.
- `SimTransferMethod` warns once at load when a protected `SimTemperatureTransfer` method is gone and returns null; the thermostat then does nothing and fridge contents keep vanilla behaviour.
- `GeneratedBuildings_LoadGeneratedBuildings_Patch` logs one summary line with the number of fridges that got a thermostat.

### Refined Building specifics
**Id:** blk-11c814061f9e  
**Applies to:** `mods/refined-building/**`  
**Tags:** building-materials, game-tag

- The postfix skips null elements, non-solids, elements without `RefinedMetal` and elements that already carry `Metal`; so running it twice changes nothing.
- It logs one summary line listing the elements it tagged.

### Salty Surf specifics
**Id:** blk-811633b1a486  
**Applies to:** `mods/salty-surf/**`  
**Tags:** harmony-patching, game-tag, info-panel-text, vanilla-fallback

- `ElementLoader_Load_Patch` adds the tag only when the element exists and does not already have it, so a missing element is skipped without a log.
- `MechanicalSurfboardConfig_Patch` and the descriptor patch null-check the components and the text they replace before editing; the descriptor patch compares against the vanilla text and leaves any line that differs.

### Smart Weight Plate specifics
**Id:** blk-550294a8dfe3  
**Applies to:** `mods/smart-weight-plate/**`  
**Tags:** mod-compatibility, building-unlock, side-screen, logging

- `BetterAutomationOverlayCompat.Apply` is wrapped in `try`/`catch`; a missing type or method returns quietly (the other mod is optional) and a failure logs `Better Automation Overlay compatibility skipped: <message>`.
- The research patch warns when the tech is not found and the building is unlocked from the start.
- `ActiveRangeSideScreen_SetTarget_Patch.Postfix` returns when `___target` is null.

### Storage Pod Redux specifics
**Id:** blk-df39373e61dd  
**Applies to:** `mods/storage-pod-redux/**`  
**Tags:** mod-compatibility, building-unlock

- `ModDetection` reads other mods' files inside `try`/`catch`, logs `Could not read <path>: <message>` and returns null.
- A conflict with the original Storage Pod mod is logged as a warning that tells the player what to disable; the mod then adds no buildings.
- `Db_Initialize_Patch.Unlock` warns when a tech is missing and the building is unlocked from the start.
- The load line states which buildings are enabled and why (`Buildings.CoolPodReason`).

### Sweep Zones Redux specifics
**Id:** blk-5e96eee2377c  
**Applies to:** `mods/sweep-zones/**`  
**Tags:** reflection, toolbar-tool

- `SweepZoneTool.CopyField` tolerates a renamed donor field: it warns `A donor tool field is missing; cursor/visualizer may look wrong.` and the tool degrades cosmetically.
- `ToolIcon` loads its embedded icon inside `try`/`catch`, warns and returns null, and the tool uses a fallback icon.
- `ZoneStore.IsValidZoneCell` checks `Grid.IsValidCell` before reading `Grid.Solid`.

### Upgrade Planner specifics
**Id:** blk-b8e68616a6cc  
**Applies to:** `mods/upgrade-planner/**`  
**Tags:** mod-compatibility, plan-presets, reflection

- `BlueprintsCompat` binds to Blueprints Expanded methods by name and return type, logs `<Type>.<Method> not found` or `returns <T>, not <U>`, and treats a failed bind as integration off. Read and copy failures log `e.GetBaseException().Message` and return null or the partial result.
- `Presets` read and save inside `try`/`catch`, log the file path and message, and return an empty list on a read failure.
- `Variants` asks the build tool's patches for a dry run; a refusal is logged with `Debug.Log` and an unexpected exception with a warning.
- `PlacementQueue` catches per job and logs `Debug.LogError` with the building name and the full exception, so the queue continues.
- Missing donor tool fields warn in `Tool/UpgradeTool.cs`, as in Sweep Zones.

### Vent Freeze Fix specifics
**Id:** blk-2b5c26188f86  
**Applies to:** `mods/vent-freeze-fix/**`  
**Tags:** logging, developer-tooling, tile-repair

- Per-tick telemetry in `VentFreezeWatcher` is behind `Verbose` (`DebugSave.Enabled`, from the Debug mode option). The lines that report a repair (`asked the sim to dig it`, `turned back into debris`) always log.
- Component lookups are null-checked (`storage != null && Options.Load().InsulateVents`).
- A dig that the sim has not applied is asked for again on the next tick and logged in debug mode.

## Related
**Id:** blk-1a6673106d58

- See also: [code style](code-style.md)
- See also: [naming conventions](naming-conventions.md)
