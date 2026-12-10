# Unit 01 report — No Magic Fridges on the current game build

## Verdict
The revert is confirmed on the installed build. The mod needs no code change to work: it still resolves everything, builds clean, and its tests build and check clean. It can go back into service as is. The store records that call it retired are wrong for this build.

## Game build and branch
- Installed: `F:\SteamLibrary\steamapps\common\OxygenNotIncluded`, Assembly-CSharp.dll dated 2026-12-09.
- `KleiVersion` (decompiled from the installed dll): `ChangeList = 766861u; BuildBranch = "release"; isDebugBuild = false`. Player.log: `Build: U60-766861-SCRPAN (release)`.
- Steam `appmanifest_457140.acf`: `"buildid" "27244950"`, `"BetaKey" "public"`, `TargetBuildID 0`. This is the live (public) branch, not testing. It is U60, changelist 766861 (the store's U60 record was written against testing 762230).
- Frozen previous build `F:\ONI-Frozen\APP` (build-manifest.json `buildId 24423041`): `ChangeList = 744825u`, branch release. This is U59.

## Revert: confirmed
`CoolingOnly` does not exist anywhere in the current game: `grep -c -a CoolingOnly` gives 0 for current Assembly-CSharp.dll, 0 for the frozen U59 one, and 0 for the native SimDLL.dll and every other plugin dll.

Current build (766861) `SimulatedTemperatureAdjuster` has no cooling-only flag. Its registration code sends the reservoir to every item unconditionally while active:
```csharp
private void OnItemSimRegistered(SimTemperatureTransfer stt)
{
    if (!(stt == null) && Sim.IsValidHandle(stt.SimHandle))
    {
        float num = temperature;
        float heat_capacity = heatCapacity;
        float thermal_conductivity = thermalConductivity;
        if (!active) { num = 0f; heat_capacity = 0f; thermal_conductivity = 0f; }
        SimMessages.ModifyElementChunkTemperatureAdjuster(stt.SimHandle, num, heat_capacity, thermal_conductivity);
    }
}
```
`SimMessages.ModifyElementChunkTemperatureAdjuster(int sim_handle, float temperature, float heat_capacity, float thermal_conductivity)` has four parameters, no cooling-only argument. `RefrigeratorController.StatesInstance` builds it as `temperatureAdjuster = new SimulatedTemperatureAdjuster(def.simulatedInternalTemperature, def.simulatedInternalHeatCapacity, def.simulatedThermalConductivity, storage);`, with no flag set. So an item colder than 274.15 K is pulled up to the setpoint again, as in U59.

Diff of SimulatedTemperatureAdjuster, RefrigeratorController and SimTemperatureTransfer between U59 744825 and 766861 shows only UI/event refactors (CollectDescriptors, Subscribe_obsolete, cell-change handler id, cached callbacks). No behavioural change to the adjuster or its sim message. Could not inspect testing build 762230 (no copy here), so whether it really had `CoolingOnly` is unverified; the store record says so, and the live build has none.

## Patch targets and reflected members on 766861
| Member the mod uses | Where | Resolves on 766861 | Evidence |
|---|---|---|---|
| `SimulatedTemperatureAdjuster.OnItemSimRegistered` (Harmony target, string name) | Patches.cs | Yes, private, param `SimTemperatureTransfer stt`; the prefix's `stt` name matches | decompiled above |
| `SimulatedTemperatureAdjuster.active` (field via `AccessTools.Field`) | Patches.cs | Yes, `private bool active;` | decompiled |
| `SimulatedTemperatureAdjuster.storage` (field) | Patches.cs | Yes, `private Storage storage;` | decompiled |
| `GeneratedBuildings.LoadGeneratedBuildings` (Harmony target) | Patches.cs | Compiles via `nameof`, so it exists | build output |
| `RefrigeratorController.Def` (`GetDef<>`, `simulatedInternalTemperature`, `simulatedThermalConductivity`) | Patches.cs, FridgeThermostat.cs | Yes, public fields, defaults 274.15 / 1000 | decompiled |
| `SimTemperatureTransfer.SimRegister` / `SimUnregister` (protected, via `AccessTools.Method`) | FridgeThermostat.cs | Yes, `protected void SimRegister()`, `protected unsafe void SimUnregister()` | decompiled; so the "not found" warning does not fire |
| `SimTemperatureTransfer.SurfaceArea`, `GroundTransferScale`, `SimHandle`, `isSpawned` | FridgeThermostat.cs | Yes, compiles | build output |
| `Subscribe<T>(int, IntraObjectHandler<T>)` / `Unsubscribe<T>(...)` | FridgeThermostat.cs | Present but `[Obsolete]`, still routes to `Subscribe_obsolete` / `Unsubscribe_obsolete` on the event system, so it works | KMonoBehaviour decompile (Assembly-CSharp-firstpass.dll) |
| `GameHashes.OnStorageChange` | FridgeThermostat.cs | Yes, `OnStorageChange = -1697596308` (the adjuster subscribes to the same hash) | decompiled |

The fail-safe checks (`ActiveField == null || StorageField == null` returns true; `SimTransferMethod` null warning) both pass: all members are found, so the patch is live, not standing down.

## Build
`dotnet build mods/no-magic-fridges/src/NoMagicFridges/NoMagicFridges.csproj -c Release -o %TEMP%/nmf/out`:
```
NoMagicFridges -> C:\Users\thegr\AppData\Local\Temp\nmf\out\NoMagicFridges.dll
  Deployed mod to C:\Users\thegr\Documents\Klei\OxygenNotIncluded\mods\local\NoMagicFridges
Build succeeded.
    2 Warning(s)
    0 Error(s)
```
The two warnings are CS0618 at FridgeThermostat.cs(101,4) and (106,4): `Subscribe<ComponentType>` and `Unsubscribe<ComponentType>` with `IntraObjectHandler` are obsolete in U60. Not errors, still work. A tidy-up would use `Subscribe(int, Action<object,object>, object)` and `Unsubscribe(ref int)`, but those do not exist on U59, so the mod would lose U59 support. Optional.

Side effect to know about: the build deployed to `Documents\Klei\OxygenNotIncluded\mods\local\NoMagicFridges` (the props file does this on every build). `git status` in the repo shows nothing new from my work (`m common` and `?? mods/injury-report/`, `debug.log` were already there; `common` has someone's uncommitted edits to `tools/TestRunner/Harness.cs` and `Kit/TestContext.cs`).

## In-game tests
`mods/no-magic-fridges/src/NoMagicFridges.Tests/Fridges.cs`, 8 tests, all `Layer(0)`, using a boxed room, a real wire and a DevGenerator, real food:
1. every building with `RefrigeratorController.Def` gets the thermostat and nothing else does
2. food frozen to -20 C is not warmed when the fridge gets power (the revert test)
3. warm item and frozen stock settle at one temperature, heat conserved
4. Mini Fridge cools one warm item to its setpoint and no lower
5. crammed warm fridge cools far more slowly, warm item stays open to the room
6. unpowered fridge is vanilla
7. cold item insulated from the room, released on leave / power loss, re-insulated on power return
8. non-fridge building keeps the vanilla reservoir (the Compost heats its contents)

Build-only check, no game launched:
```
pwsh common/tools/TestRunner/Invoke-OniTests.ps1 -Mods NoMagicFridges -BuildOnly
...
Build succeeded.  0 Error(s)
Checking NoMagicFridges.Tests.dll against the game assemblies
Built and checked against the game assemblies (-BuildOnly: no game session).
```
Command to run them (minimal loadout is built in: the launcher enables only TestRunner, the mods under test, plus `-With` / `-Steam`, so no extra flag is needed; no `-Only`, that is SaveRunner's):
```
pwsh common/tools/TestRunner/Invoke-OniTests.ps1 -Mods NoMagicFridges
pwsh common/tools/TestRunner/Invoke-OniTests.ps1 -Mods NoMagicFridges -Filter "NMF: food frozen*"   # one test; -Filter is a glob on the name, ';'-separated
```
Add `-Runtime Moono` for Jeremy's own setup; default Stock is vanilla. Do not use `-KeepGame`. Per memory, in-game runs take Jeremy's desktop; ask before launching.

## What must change in the mod
Nothing is required for function. For the revival:
- Version/CHANGELOG/Workshop text: add an entry (current 0.2.2). If the Workshop page or README says it is retired or only for older builds, reword it (I did not find such text in README.md or publish/workshop-description.txt via grep for "retired|CoolingOnly|U60": no hits).
- Optional: silence the two CS0618 warnings (loses U59 compatibility, so leave unless wanted).

## Store records found wrong
- `.context/domains/game-updates.md`, section "What U60 changed (testing build 762230, from U59 744825)", bullet "Fridges" (blk-d1c23a566ac6): states `temperatureAdjuster.CoolingOnly` is set and the mod is retired. On live U60 766861 there is no `CoolingOnly` anywhere and the adjuster warms cold items; the mod is needed. The header also pins 762230 testing, while live is 766861.
- `.context/domains/game-updates.md` "Where the builds are" (line 13): not read for this report; check that it lists 766861 as live.

## ICON pointer feedback
- The handoff's pointers were 40+ near-duplicate "Game Components" / "Missing member" standards records copied across sibling mods; only the two from `mods/no-magic-fridges` applied. Not useful for this task.
- Missing from the packet: the TestRunner docs (`common/tools/TestRunner/README.md`, `.context`) and `domains/game-updates.md` "Where the builds are". I found them by hand.
- The brief warns `mods/no-magic-fridges:tags.md` declares no coverage or tags.

## ICON tooling friction
- `ilspycmd` 9.1 prints "You are not using the latest version" to stdout, polluting redirected output. Not ICON.
- Nothing in `ks read` failed; I did not hit friction beyond the oversized, duplicated pointer list above (flagging for the coordinator, not a bug).
- The `$TEMP` path in Git Bash expands to a Windows-style path that file globs cannot use; used `/c/Users/...` form instead. Not ICON.
