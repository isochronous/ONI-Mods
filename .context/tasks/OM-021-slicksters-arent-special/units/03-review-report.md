# Unit 03 report: review of Slicksters Aren't Special 0.1.0

Reviewed: `git diff main...HEAD -- mods/slicksters-arent-special ONI-Mods.sln` (ea10850), all 14 files opened. Game code checked against my own ilspycmd 9.1 decompile of live `Assembly-CSharp.dll` (U60 766861, `F:\SteamLibrary\...`): `GravityComponents`, `GameNavGrids`, `NavTableValidator`, `Door`, `FallMonitor`, `FallWhenDeadMonitor`, `CreatureFallMonitor`, `SimpleDoorController`, `FakeFloorAdder`.

## Verdict

**Changes needed.** The patch does what it says for Slicksters, but it also changes where falling Duplicants land. That is out of scope, it contradicts the code comment and the README, and it differs from just-fall-already, which states "Dupes ... are not affected" and has a duplicant non-regression test. Fix finding 1 and add its test before the PR. Finding 2 is a narrow divergence from the "match Hatches on every door" decision. The same change to the patch fixes it.

## Findings

### 1. Important: falling Duplicants also drop through open airlocks and pneumatic doors

`mods/slicksters-arent-special/src/SlickstersArentSpecial/LandingPatch.cs:48-56`

The postfix assumes the Hover branch of `IsLandableFakeFloor` is reached only by Slicksters. The comment at line 50 reads "The floor branch said yes: a walker or Duplicant landing". That assumption is wrong:

- `MinionNavGrid` has a Hover nav type. Its validator is `new FlyingValidator(exclude_floor: true, exclude_jet_suit_blockers: true, allow_door_traversal: true)` (`GameNavGrids.CreateDuplicantNavigation`). The validity is per cell, not gated on a jet suit.
- Take a vertical door whose top cell D is not solid: an open airlock, or a pneumatic door that is not Locked. D is dupe-passable, and the cells above it are clear. So `CellAbove(D)` is valid Hover in the dupe table.
- D is not valid Floor for a dupe. Its anchor is the door's bottom cell, which is not FakeFloor, not Solid, and not a ladder.
- So vanilla `IsLandableFakeFloor` returns true through the Hover branch, and the dupe lands on top of the door. Dupes do take this path: `GameTags.BaseMinion` is in `LANDS_ON_FAKEFLOOR`, and `FallMonitor.falling` calls `.ToggleGravity(landfloor)`.
- The postfix then sees: result true, D not solid, `HasDoor`, Floor invalid, and a `Door` component. It returns false.

**Failure scenario:** a dupe falls when the tile under it is dug out or its ladder is deconstructed. If it falls onto an open Mechanical Airlock or onto a Pneumatic Door, it now drops through into the room below, where vanilla lands it on the door top. Bionic dupes share the same grid.

Nothing in the README, Workshop text or changelog mentions this. The test suite has no dupe case, so the in-game runs could not catch it.

**Fix:** gate the postfix on the critter, either `navigator.HasTag(GameTags.Creatures.Hoverer)` or `navigator.NavGrid.id == "FloaterNavGrid"`. Then add one test in the style of just-fall-already's duplicant test, asserting that a Duplicant falling onto an open airlock ends where it does unmodded. That vanilla landing is derived from code here; the test confirms it.

### 2. Important (narrow): on a horizontal door over solid ground, a Slickster ends inside the door instead of on top as a Hatch does

`LandingPatch.cs:48-56`

The postfix rejects every hover-only landing on a non-solid door cell. A Hatch still lands on a door cell when that cell is valid Floor for it, and that does happen:

- A rotated (horizontal) door marks both of its cells FakeFloor and HasDoor (`Door.OnSpawn`).
- An open horizontal airlock sitting directly on tiles has D passable for critters (`CritterImpassable` is false when Opened) with a Solid anchor. So `FloorValidator.IsWalkableCell(D, below, false)` is true, and the Hatch lands on top of the door.
- A Slickster has no Floor bit, so the postfix rejects the landing. The Slickster falls into D and lands on the tile inside the door cell.
- While it stays there, `Door.Controller.RefreshIsBlocked` (any object in layer 40 of a placement cell) holds the airlock in `closeblocked`. A sealed airlock is left stuck open.

This contradicts the plan decision "Slicksters match Hatches on every door" and the README's table.

**Fix (same edit as 1):** for a Hoverer, return `GameNavGrids.FloorValidator.IsWalkableCell(cell, Grid.CellBelow(cell), false)` on door cells, which is the Hatch's own test without `IsClear`, instead of a blanket false. That reproduces the Hatch result for both vertical and horizontal doors. A rotated-door test is optional. One case per behaviour is enough, but this is the one branch the current tests do not reach.

### 3. Nit: the comment and README overstate who reaches the Hover branch

- `LandingPatch.cs:12-15, 50`: "how walkers and Duplicants land" / "the only critter that hovers".
- `README.md:17`: "(how Slicksters land, the only critter that hovers)".

The critter statement is true, since `Hoverer` is added only in `BaseOilFloaterConfig`. But Duplicants reach the same branch through `FlyingValidator`. Reword the comment and README once finding 1 is fixed. With the tag gate, the comment at line 50 can say the gate excludes Duplicants.

### 4. Nit: the ClosedAirlock test never runs the patched code

`Falls.cs:121-133`

A closed airlock top is `Grid.Solid`, so `GravityComponents.FixedUpdate` never calls `IsLandableFakeFloor`, as `LandingPatch.cs:19-20` itself says. The test still has value as a guard on the "closed airlocks still catch it" claim in the Workshop text. Its name and summary should not suggest it covers the patch. No change is needed beyond knowing this.

### 5. Nit: minimumSupportedBuild 764025 is not checked against the target method

`mod_info.yaml:2`, `workshop-description.txt:12`

The implementer verified `IsLandableFakeFloor` on 766861 only. U59 inlines it. If 764025 lacks it, `Prepare` logs and the mod is inert, while the Workshop text promises 764025. This is an accepted decision in plan.md, recorded here so it is a conscious choice at release.

## Checked and fine

- **Fail-safe:** `[HarmonyPatch]` + `Prepare` + `TargetMethod`, the salty-surf pattern. If the lookup misses, Harmony stops at the first `Prepare` returning false, so the warning logs once and nothing is patched. A null navigator yields `__result == false` and exits at the first check.
- **Rocket habitat doors:** the `Door` component check correctly excludes `SimpleDoorController`, which sets `HasDoor` on habitat modules that also carry `FakeFloorAdder`.
- **Gantry, launch pads, LiquidPumpingStation, WaterTrap, rocket modules (FakeFloorAdder):** they never set `HasDoor`, so they are untouched. Test 5 covers one.
- **Dead Slicksters:** `FallWhenDeadMonitor.IsFalling` calls the same method, so the README claim holds.
- **Other hover critters:** `Hoverer` is only on the Slickster morphs. Flyers (FlyingValidator, exclude_floor false) are not in `LANDS_ON_FAKEFLOOR`, so they never reach the method. `RobotNavGrid` has no Hover.
- **Performance:** the method runs only when a falling body with `landOnFakeFloors` is over a FakeFloor cell. In the common path the postfix does three grid array reads. `Grid.Objects` plus `GetComponent<Door>` runs only on a non-solid door cell. Nothing runs per tick for standing critters.
- **Tests:** each one asserts the end cell with a row diagnostic. The Hatch control and the PumpingStation non-regression are good choices. Steps are paced in game seconds at speed 3, with a 1 s settle before landing counts. The set is representative, and the negative control in unit 02 showed the two Slickster tests fail without the patch. The only gap is the dupe case (finding 1).
- **Repo consistency:** the layout, csproj, `.gitignore`/`.gitattributes`, and the `## Unreleased` changelog heading match just-fall-already. The sln entries are minimal (16 lines, Any CPU only), with the BOM and CRLF kept.
- **Workshop text:** it is short and player-facing with no mechanics, has a bold Compatibility section with the build and one tested mod, and the footer matches JFA verbatim. There is no hedging. Once finding 1 is fixed, add a line like JFA's "Dupes ... are not affected"; players of JFA will look for it.
- **Changelog:** one plain bullet, the same shape as JFA's 0.1.0 entry.

## Build output

```
> dotnet build mods/slicksters-arent-special/src/SlickstersArentSpecial.Tests -c Release
  All projects are up-to-date for restore.
  SlickstersArentSpecial -> C:\dev\ONI-Mods\mods\slicksters-arent-special\src\SlickstersArentSpecial\bin\Release\SlickstersArentSpecial.dll
  Deployed mod to C:\Users\thegr\Documents\Klei\OxygenNotIncluded\mods\local\SlickstersArentSpecial
  TestRunner -> C:\dev\ONI-Mods\common\tools\TestRunner\bin\Release\TestRunner.dll
  Deployed mod to C:\Users\thegr\Documents\Klei\OxygenNotIncluded\mods\local\TestRunner
  SlickstersArentSpecial.Tests -> C:\dev\ONI-Mods\mods\slicksters-arent-special\src\SlickstersArentSpecial.Tests\bin\Release\SlickstersArentSpecial.Tests.dll
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

The build deploys to the local mods folder, as every mod here does.

## Handoff pointers

- **Did not apply:** the ~34 per-mod `code-style`/`naming` "Example"/"Loops"/"Variables" copies. They are the same block repeated across every mod's node.
- **Applied:** blk-9d52ccfdb3df (JFA key code paths). It named JFA's duplicant non-regression test, which is how I found the consistency gap behind finding 1.
- **Missing:** the Workshop writing style (it lives in auto-memory, not the store) and the testing docs. Both were also reported by units 01 and 02.
- **Pointer reasons:** accurate.

## ICON friction

- The handoff brief again spent its 8 KB budget on near-duplicate per-mod standards blocks (36 shown, 24 truncated). This is the third unit in a row to report it. I did not need a second `ks` command.
