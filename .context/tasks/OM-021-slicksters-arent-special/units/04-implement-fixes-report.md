# Unit 04 report: review findings fixed in Slicksters Aren't Special

Files changed (uncommitted, branch OM-021-slicksters-arent-special):
- `mods/slicksters-arent-special/src/SlickstersArentSpecial/LandingPatch.cs`
- `mods/slicksters-arent-special/src/SlickstersArentSpecial.Tests/Falls.cs`
- `mods/slicksters-arent-special/README.md`

Game code re-checked against my own ilspycmd 9.1 decompile of live `Assembly-CSharp.dll` (766861): `GravityComponents`, `GameNavGrids` (`FloorValidator`, `FlyingValidator`), `NavTableValidator`, `FallMonitor`, `Rotatable`.

## Per-finding resolution

### 1. Duplicants dropped through open airlocks (Important): fixed

The postfix now returns early unless `navigator.HasTag(GameTags.Creatures.Hoverer)`.

**Choice: gate inside the postfix, no call-site patch.** The patched method already receives the falling body's `Navigator`. Both callers pass the faller's own navigator: `GravityComponents.FixedUpdate` passes `gravityComponent.transform.GetComponent<Navigator>()`, and `FallWhenDeadMonitor.IsFalling` passes the body's navigator. So the postfix knows who is falling without patching either call site. I chose the tag over `NavGrid.id == "FloaterNavGrid"` for two reasons. `Hoverer` is the tag `LANDS_ON_FAKEFLOOR` itself uses to opt Slicksters into fake-floor landing. It also stays on a dead Slickster, so the dead-body path is still covered. The tag check runs after the three grid reads, so it costs nothing on the common path.

The old `NavTable.IsValid(cell)` (Floor) check is gone. Every faller that reaches it now has the Hoverer tag, and the Floater grid has no Floor nav type, so that check was always false.

### 2. Horizontal open airlock over solid ground (Important): fixed

On a non-solid `Door` cell, a Hoverer's answer is now `GameNavGrids.FloorValidator.IsWalkableCell(cell, Grid.CellBelow(cell), false)`. That is the Hatch's floor test (`FloorValidator.UpdateCell` = `IsWalkableCell && IsClear`), without the bounding `IsClear`. The postfix still only ever turns true into false, never the reverse. Case by case:
- **Vertical open airlock:** the anchor is the bottom door cell, which is neither FakeFloor nor Solid, so the answer is false and the Slickster drops through (unchanged).
- **Pneumatic door, any orientation, not Opened:** `IsCellPassable(cell, false)` is false (`CritterImpassable`), so the Slickster drops through (unchanged, and the same as a Hatch).
- **Horizontal open airlock lying on tiles:** the cell is passable and the anchor is Solid, so the answer is true. The Slickster lands on top, row 1, as a Hatch does.

### 3. Comments and README overstated who reaches the Hover branch (Nit): fixed

- The `LandingPatch` summary now says Slicksters are the only critter that hovers. It adds that Duplicants reach the same branch through the hover layer their navigation has for jet suits, valid whether or not they wear one. It also says the postfix is gated to the `Hoverer` tag and replaces the answer with the walker's floor test.
- The inline comments say the gate excludes Duplicants.
- README "How it works" has the same rewording. "What it does" gains a row for the horizontal open airlock on tiles and the line "Duplicants are not affected." That line is the counterpart to JFA's, as the review suggested.

### 4. ClosedAirlock test does not reach the patch (Nit): kept as a guard, made honest

I renamed it to "SAS: guard: a Slickster falling onto a closed mechanical airlock lands on top of it (solid; the patch is not asked)". Its summary says it guards the "closed airlocks still catch it" claim and does not test the patch. The method name `ClosedAirlock` is unchanged.

### 5. minimumSupportedBuild 764025 (Nit): untouched

This is out of scope per the unit spec. It stays 764025 and is still an open decision for release.

### 6. New tests

| Test | Setup | Asserts |
|---|---|---|
| `Falls.DupeOpenAirlock`: "SAS: a Duplicant falling onto an open mechanical airlock lands on top of it, as in the unmodded game" | The same 1-wide shaft as the Slickster tests. The PressureDoor is Opened. One Duplicant (`t.Dupes.Spawn`) starts at row 6. | It ends in row 4, on the door top. |
| `Falls.HorizontalAirlockOnGround`: "SAS: a Slickster falling onto an open horizontal airlock lying on tiles lands on top of it, as a Hatch does" | A 2-wide shaft with the PressureDoor built at row 0, rotated R90. R90 maps (0,1) to (1,0), so it covers columns 5–6. The door is Opened. A Slickster starts at row 6. | Before the drop: the cell is FakeFloor, HasDoor and not CritterImpassable. After: the Slickster ends in row 1. |

`DupeLanded` waits until the dupe's `FallMonitor` is out of `falling` and `isFalling` is false, and its cell has been unchanged for 1 game second. The SMI is looked up on every poll. The first run errored with an NRE because a freshly spawned dupe's FallMonitor SMI does not exist yet on the spawn frame. The landed-wait is shared with the critter tests through one `Settled` helper. Pacing is unchanged: speed 3, with game seconds between build, state change and spawn.

## Build output

```
> dotnet build mods/slicksters-arent-special/src/SlickstersArentSpecial.Tests -c Release
  SlickstersArentSpecial -> C:\dev\ONI-Mods\mods\slicksters-arent-special\src\SlickstersArentSpecial\bin\Release\SlickstersArentSpecial.dll
  Deployed mod to C:\Users\thegr\Documents\Klei\OxygenNotIncluded\mods\local\SlickstersArentSpecial
  TestRunner -> C:\dev\ONI-Mods\common\tools\TestRunner\bin\Release\TestRunner.dll
  Deployed mod to C:\Users\thegr\Documents\Klei\OxygenNotIncluded\mods\local\TestRunner
  SlickstersArentSpecial.Tests -> C:\dev\ONI-Mods\mods\slicksters-arent-special\src\SlickstersArentSpecial.Tests\bin\Release\SlickstersArentSpecial.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)
```

## Test output: final, fixed patch

```
> pwsh common/tools/TestRunner/Invoke-OniTests.ps1 -Mods SlickstersArentSpecial -Label sas-fixes-final
Loadout: TestRunner + SlickstersArentSpecial; mode Spaced Out; fixture C:\dev\ONI-Mods\common\tools\TestRunner\fixtures\testbed-so.sav; runtime Stock
Runtime: Stock asked; Player.log shows Stock
PASS     SlickstersArentSpecial.Tests/Falls.OpenAirlock (2.5 s)
PASS     SlickstersArentSpecial.Tests/Falls.HatchOpenAirlock (2.5 s)
PASS     SlickstersArentSpecial.Tests/Falls.PneumaticDoor (2.0 s)
PASS     SlickstersArentSpecial.Tests/Falls.ClosedAirlock (1.9 s)
PASS     SlickstersArentSpecial.Tests/Falls.DupeOpenAirlock (2.5 s)
PASS     SlickstersArentSpecial.Tests/Falls.HorizontalAirlockOnGround (2.4 s)
PASS     SlickstersArentSpecial.Tests/Falls.PumpingStation (1.6 s)
Session done: 7 passed, 0 failed, 0 errors, 0 timeouts, 0 skipped; 7 passed, 0 failed, 0 errors, 0 timeouts, 0 skipped of 7; 31.8 s real time
Player's folders: nothing new in save_files, cloud_save_files, RetiredColonies
Game live after 44 s; results in C:\dev\ONI-Mods\common\tools\TestRunner\runs\sas-fixes-final-20261210-155006
```

`Player.log`: `[SlickstersArentSpecial] Loaded version 0.1.0.0`, with 0 lines matching "Exception". The game had exited about 20 s later (no OxygenNotIncluded process). No -KeepGame was used. An earlier run, `sas-fixes-20261210-154721`, had the identical 7/7 result. The run before it, `sas-fixes-20261210-154620`, was the DupeLanded NRE described above, which is a test bug now fixed.

## Red then green

**Old patch (ea10850's `LandingPatch.cs` swapped in via `git show HEAD:`, then rebuilt):** both new tests fail. In the dupe test, the dupe drops through the open airlock (finding 1). In the horizontal test, the Slickster sinks into the door cell (finding 2).

```
> ... -Label sas-oldpatch   (runs\sas-oldpatch-20261210-154814)
PASS     Falls.OpenAirlock (2.4 s)
PASS     Falls.HatchOpenAirlock (2.4 s)
PASS     Falls.PneumaticDoor (2.0 s)
PASS     Falls.ClosedAirlock (1.9 s)
FAIL     Falls.DupeOpenAirlock (2.7 s): the Duplicant landed on the open airlock (it is in row 0) (expected 120946, got 118402)
FAIL     Falls.HorizontalAirlockOnGround (2.4 s): the Slickster landed on top of the airlock, row 1 (it is in row 0) (expected 1, got 0)
PASS     Falls.PumpingStation (1.6 s)
Session done: 5 passed, 2 failed, 0 errors, 0 timeouts, 0 skipped
```

**Patch disabled (`Prepare` returning false temporarily, then reverted):** both new tests pass. So their expected cells are the unmodded game's own landing, confirmed in game and not only derived from code. The two original Slickster tests fail, as in unit 02.

```
> ... -Label sas-nopatch   (runs\sas-nopatch-20261210-154911)
FAIL     Falls.OpenAirlock (2.2 s): the Slickster dropped through to the floor (it is in row 4) (expected 118402, got 120946)
PASS     Falls.HatchOpenAirlock (2.5 s)
FAIL     Falls.PneumaticDoor (1.9 s): the Slickster dropped through to the floor (it is in row 4) (expected 118402, got 120946)
PASS     Falls.ClosedAirlock (1.9 s)
PASS     Falls.DupeOpenAirlock (2.5 s)
PASS     Falls.HorizontalAirlockOnGround (2.4 s)
PASS     Falls.PumpingStation (1.6 s)
Session done: 5 passed, 2 failed, 0 errors, 0 timeouts, 0 skipped
```

After both experiments, the fixed `LandingPatch.cs` was restored from a scratchpad copy. I checked that it contains no `if (false`, then rebuilt before the final run above.

## Not done / for the coordinator

- **Workshop text (`publish/workshop-description.txt`):** not changed, because the unit's IN list names only the comment and the README. The review's "Checked and fine" section suggests adding a line like JFA's "Dupes ... are not affected". The README now has "Duplicants are not affected."; the Workshop text needs the same line before release if wanted.
- **CFTOD run (`-Steam 3816086407`):** not repeated. The Compatibility line rests on unit 02's run with the earlier patch. The change narrows the patch to Slicksters, and CFTOD patches only the Floor/Ceiling validators. A re-run before release would keep that line exact.
- **Line endings:** I edited the files with LF, as they were. Git warns that LF will be replaced by CRLF, which comes from the repo's autocrlf setting, not from my edits.
- Not committed, per instructions.

## Handoff pointers

- **Did not apply:** `domains/game-updates.md`. minimumSupportedBuild is out of scope here.
- **Missing:** none that this unit needed. The review report and the decompile carried everything.
- **Pointer reasons:** accurate.

## ICON friction

None this unit. I ran no `ks` command beyond reading the packet. The packet's single pointer was enough, so I did not need gather-context.
