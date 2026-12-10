# Unit 02 report: Slicksters Aren't Special 0.1.0, built and tested in game

## Files created

All under `mods/slicksters-arent-special/`, copied from `mods/just-fall-already`'s layout:

- `.gitattributes`, `.gitignore`: copied unchanged.
- `src/SlickstersArentSpecial/SlickstersArentSpecial.csproj`: version 0.1.0.
- `src/SlickstersArentSpecial/Mod.cs`: `UserMod2` that logs the version.
- `src/SlickstersArentSpecial/LandingPatch.cs`: the patch.
- `src/SlickstersArentSpecial/mod.yaml`: staticID `Isochronous.SlickstersArentSpecial`.
- `src/SlickstersArentSpecial/mod_info.yaml`: version 0.1.0, minimumSupportedBuild 764025.
- `src/SlickstersArentSpecial.Tests/SlickstersArentSpecial.Tests.csproj`, `Falls.cs`: five in-game tests.
- `README.md`, `CHANGELOG.md` (`## Unreleased`, which is what `release_mods.py` expects).
- `publish/workshop-description.txt`, `publish/workshop-tags.txt` (the tags file is copied from JFA).
- No preview image. No translations: the template has none and the mod has no display strings.

Modified: `ONI-Mods.sln`. It gets a `slicksters-arent-special` solution folder with both projects and Any CPU configs, for 16 added lines. `dotnet sln add` rewrote the file with x64/x86 platforms (+481/-37), so I reverted it and inserted the entries with a script that keeps the CRLF line endings and the BOM.

## The patch and why

`[HarmonyPatch]` class with `Prepare` + `TargetMethod`, the Salty Surf fail-safe pattern:

- `TargetMethod` looks up `AccessTools.Method(typeof(GravityComponents), "IsLandableFakeFloor", {Navigator, int})`.
- If the lookup misses, `Prepare` logs a warning and returns false, so the game stays vanilla.

Postfix logic:

```csharp
if (!__result || Grid.Solid[cell] || !Grid.HasDoor[cell]) return;
if (navigator.NavGrid.NavTable.IsValid(cell)) return;          // floor branch said yes: walkers/dupes untouched
GameObject building = Grid.Objects[cell, (int)ObjectLayer.Building];
if (building == null || building.GetComponent<Door>() == null) return;
__result = false;
```

- It acts only when the Hover branch alone made a non-solid door cell landable. That covers open airlocks and pneumatic doors in any state, which is Jeremy's "like Hatches" scope.
- Closed airlocks are Solid, so the game never asks about them.
- Navmesh, `HoverValidator` and the other fake floors are untouched.
- **Deviation from the report's sketch: there is an extra `Door` component check.** `Grid.HasDoor` is also set by `SimpleDoorController`, the exterior door of the rocket habitat modules. Those modules also carry a `FakeFloorAdder`, so `HasDoor` alone could have changed landing on a habitat module.

## Deviation: minimumSupportedBuild 764025

I decompiled the frozen previous build (`F:\ONI-Frozen\APP`, U59). It has no `IsLandableFakeFloor`: the same logic is inlined in `GravityComponents.FixedUpdate`. So the mod needs U60.

- I set 764025, matching `u60-mod-fixes` and `injury-report`.
- I checked the method on live 766861. I have not checked it on 764025 itself.
- If 764025 lacks it, `Prepare` logs the warning and the mod does nothing there.
- The Workshop text says "Build 764025 (U60) or newer". Change it to 766861 if Jeremy wants only what I checked.

## Build output

```
> dotnet build mods/slicksters-arent-special/src/SlickstersArentSpecial.Tests -c Release
  TestRunner -> C:\dev\ONI-Mods\common\tools\TestRunner\bin\Release\TestRunner.dll
  SlickstersArentSpecial -> C:\dev\ONI-Mods\mods\slicksters-arent-special\src\SlickstersArentSpecial\bin\Release\SlickstersArentSpecial.dll
  Deployed mod to C:\Users\thegr\Documents\Klei\OxygenNotIncluded\mods\local\SlickstersArentSpecial
  SlickstersArentSpecial.Tests -> ...\bin\Release\SlickstersArentSpecial.Tests.dll
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

The build deploys the mod to the local mods folder, as every mod here does. The harness registered it as a new local mod, and the warden restored `mods.json` after each run.

## Tests (`Falls.cs`)

- **Setup:** a one-cell shaft of sandstone tiles inside `t.Dupes.Box()`. A 1x2 upright door fills rows 2–3, rows 0–1 below it are open air, and the critter spawns at row 6. A critter that lands on the door ends in row 4; one that drops through ends in row 0.
- **"Landed" wait:** `CreatureFallMonitor.ShouldFall()` is false and the cell has not changed for 1 game second.
- **Pacing:** speed 3, with game seconds between build, state change and spawn.

| Test | Checks |
|---|---|
| `SAS: a Slickster falling onto an open mechanical airlock drops through it` | open PressureDoor (not Solid, still FakeFloor), Slickster ends in row 0 |
| `SAS: control: a Hatch falling onto an open mechanical airlock drops through it, as in the unmodded game` | Hatch ends in row 0 |
| `SAS: a Slickster falling onto a closed pneumatic door drops through it` | Door on Auto (closed), FakeFloor and not Solid, Slickster ends in row 0 |
| `SAS: a Slickster falling onto a closed mechanical airlock lands on top of it` | Locked PressureDoor (Solid), Slickster ends in row 4 |
| `SAS: a Slickster falling into a Liquid Pumping Station still lands on its floor` | 2-wide shaft; the station's bottom row (row 2) is FakeFloor, not Solid, no door; Slickster ends in row 3 |

The prefab id is `Oilfloater` (lower-case f), not `OilFloater`.

### Test run (mod as shipped)

```
> pwsh common/tools/TestRunner/Invoke-OniTests.ps1 -Mods SlickstersArentSpecial -Label sas-final
Loadout: TestRunner + SlickstersArentSpecial; mode Spaced Out; fixture ...\fixtures\testbed-so.sav; runtime Stock
PASS     SlickstersArentSpecial.Tests/Falls.OpenAirlock (2.4 s)
PASS     SlickstersArentSpecial.Tests/Falls.HatchOpenAirlock (2.4 s)
PASS     SlickstersArentSpecial.Tests/Falls.PneumaticDoor (2.0 s)
PASS     SlickstersArentSpecial.Tests/Falls.ClosedAirlock (1.9 s)
PASS     SlickstersArentSpecial.Tests/Falls.PumpingStation (1.6 s)
Session done: 5 passed, 0 failed, 0 errors, 0 timeouts, 0 skipped; ... of 5; 25.7 s real time
Player's folders: nothing new in save_files, cloud_save_files, RetiredColonies
results in C:\dev\ONI-Mods\common\tools\TestRunner\runs\sas-final-20261210-153617
```

`Player.log` contains `[SlickstersArentSpecial] Loaded version 0.1.0.0` and 0 lines matching "Exception". The first run (`runs/sas-20261210-153447`) had the identical 5/5 result.

### Negative control (patch disabled, then reverted)

I made `Prepare` return false temporarily to show the tests detect the behaviour, then restored it and rebuilt before the final run above.

```
> ... -Label sas-nopatch
FAIL     Falls.OpenAirlock (2.3 s): the Slickster dropped through to the floor (it is in row 4) (expected 118402, got 120946)
PASS     Falls.HatchOpenAirlock (2.5 s)
FAIL     Falls.PneumaticDoor (1.9 s): the Slickster dropped through to the floor (it is in row 4) (expected 118402, got 120946)
PASS     Falls.ClosedAirlock (1.9 s)
PASS     Falls.PumpingStation (1.6 s)
Session done: 3 passed, 2 failed ...
```

This confirms the vanilla bug in game: the Slickster lands on the open airlock and on the pneumatic door.

### With Sgt_Imalas's Critters Fall Through Open Doors (`-Steam 3816086407`)

```
> ... -Mods SlickstersArentSpecial -Steam 3816086407 -Label sas-cftod
Loadout: TestRunner + SlickstersArentSpecial + Workshop 3816086407; ...
PASS x5 — Session done: 5 passed, 0 failed, 0 errors, 0 timeouts, 0 skipped
```

`Player.log`: `CrittersFallThroughOpenDoors - Mod Version: 1.0.0` loaded. This is the basis for the Workshop Compatibility line ("falling Slicksters drop through the same doors with it installed").

The game had exited after every run; no -KeepGame was used.

## Workshop description

- Short, player-facing text: what it does, a three-bullet door list and one line saying floating and the other floors are unchanged.
- Compatibility section: the build number and the CFTOD line above, which was tested.
- The footer is copied verbatim from just-fall-already.

## Not done / for the coordinator

- **No `.context/` node for the new mod.** JFA has one, but creating it needs the write path (icon-integrate), which this unit does not have.
- **Standing gap with CFTOD is not addressed (report §4, optional add-on).** With CFTOD, a Slickster standing on a door that opens stays put, while walkers fall. The Workshop and README text claim only what the tests cover and do not mention this.
- **`common` has uncommitted changes I did not make.** `tools/TestRunner/Harness.cs` and `Kit/TestContext.cs` gained `PointAt(GameObject)` / `LockMouse(GameObject)`, dated 2026-12-04, probably from the injury-report work. I left them alone, and the test build compiled with them present.
- Not committed, per instructions.

## Handoff pointers

- **Did not apply:** every `mods`-store pointer shown (per-mod code-style "Loops"/"Example" and naming "Variables" copies). I followed JFA's own code-style and error-handling docs directly.
- **Missing from the brief:**
  - The testing docs (`testing/unit-testing.md`, `integration-testing.md`). I reached them with `ks brief --tag in-game-testing`.
  - `domains/game-updates.md`, which holds the frozen-build location and the two-lane minimumSupportedBuild rule.
  - The Workshop writing style, which lives in auto-memory, not the store.
- **Pointer reasons:** accurate.

## ICON friction

- `ks brief --at C:/dev/ONI-Mods --tag in-game-testing` returned 48 of 74 candidates. Most were ci-cd/branching blocks, and the two documents I needed were in the middle of the list. This was a minor cost and I did not need a second command.
- The handoff brief for `mods/just-fall-already` spent its whole 8 KB budget on 36 near-duplicate per-mod standards blocks and showed none of the testing docs. This was the same finding as unit 01.
