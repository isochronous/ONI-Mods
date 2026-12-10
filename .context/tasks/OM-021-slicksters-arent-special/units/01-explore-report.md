# Unit 01 report: why falling Slicksters land on open mechanical airlocks

Game: live U60, build 766861, `F:\SteamLibrary\steamapps\common\OxygenNotIncluded`. `Assembly-CSharp.dll` decompiled with ilspycmd 9.1 into the session scratchpad (not the repo). All quotes below are from that decompile.

## 1. Summary

The navmesh is not where Slicksters differ. Ordinary walkers and Slicksters both treat the cell above a door as standable, open or closed. The difference is in the **landing check during a fall**, `GravityComponents.IsLandableFakeFloor`. That check has a second branch that only Hover-nav creatures can pass, and the only critter with Hover nav that lands on fake floors is the Slickster. Doors mark their top row as `Grid.FakeFloor` permanently, open or closed, and `HoverValidator` counts any fake floor below as support. So a falling Slickster always passes the Hover branch on a door top and lands on it, even when the airlock is open. A falling walker fails the Floor branch and drops through.

Recommended fix: one Harmony postfix on `GravityComponents.IsLandableFakeFloor`. When the Hover branch alone made the cell landable and the cell is an open airlock door cell, return false.

## 2. Nav grids: Slicksters vs land critters

All Slickster morphs (OilFloater, OilFloaterHighTemp, OilFloaterDecor, plus their babies) go through `BaseOilFloaterConfig.BaseOilFloater`, the only caller outside `GameNavGrids` that names `"FloaterNavGrid"`. No other DLC variant exists in this build.

```csharp
// BaseOilFloaterConfig.BaseOilFloater
gameObject.GetComponent<KPrefabID>().AddTag(GameTags.Creatures.Hoverer);
...
EntityTemplates.ExtendEntityToBasicCreature(..., traitId, "FloaterNavGrid", NavType.Hover, 32, 2f, ...);
...
gameObject.AddOrGetDef<CreatureFallMonitor.Def>().canSwim = true;
```

Hatch, for comparison:

```csharp
// BaseHatchConfig
string navGridName = "WalkerNavGrid1x1"; ... navGridName = "WalkerBabyNavGrid";
EntityTemplates.ExtendEntityToBasicCreature(..., navGridName, NavType.Floor, ...);
...
component.AddTag(GameTags.Creatures.Walker);
```

`GameTags.Creatures.Hoverer` is added only in `BaseOilFloaterConfig` (grep over the whole assembly). Every other land critter (Hatch, Drecko, Pip, Shove Vole, Pokeshell, Sweepy, and the rest) gets `GameTags.Creatures.Walker`.

The FloaterNavGrid has only two validators: Hover and Swim. It has no Floor nav type at all:

```csharp
// GameNavGrids.CreateFloaterNavigation
FloaterGrid = new NavGrid("FloaterNavGrid", transitions2, nav_type_data, bounding_offsets, new NavTableValidator[2]
{
    new HoverValidator(),
    new SwimValidator(requireSubstantialLiquidAbove: true)
}, 2, 3, 22);
```

### Standability (the navmesh) is the same for both on doors

```csharp
// GameNavGrids.FloorValidator.IsWalkableCell (walkers)
if (!NavTableValidator.IsCellPassable(cell, is_dupe)) return false;
if (Grid.FakeFloor[anchor_cell]) return true;          // <- door top: standable, open or closed
if (Grid.Solid[anchor_cell]) { if (Grid.DupePassable[anchor_cell]) return false; return true; }
...
// GameNavGrids.HoverValidator.UpdateCell (Slicksters)
int num = Grid.CellBelow(cell);
bool flag = Grid.Solid[num] || Grid.FakeFloor[num] || Grid.IsSubstantialLiquid(num);
nav_table.SetValid(cell, NavType.Hover, !Grid.IsSubstantialLiquid(cell) && flag && IsClear(cell, bounding_offsets, is_dupe: false));
```

In vanilla, both treat the cell above a door's top row as standable whether the door is open or not. So a Hatch standing on an open door does not fall, and a Slickster doesn't either. This part needs no change.

### Doors are permanent fake floor on their top row

```csharp
// Door.OnSpawn
int num2 = ((rotatable.GetOrientation() == Orientation.Neutral) ? (building.Def.WidthInCells * (building.Def.HeightInCells - 1)) : 0);
int num3 = ((rotatable.GetOrientation() == Orientation.Neutral) ? building.Def.WidthInCells : building.Def.HeightInCells);
for (int i = 0; i != num3; i++)
{
    int num4 = building.PlacementCells[num2 + i];
    Grid.FakeFloor.Add(num4);
    ...
}
foreach (int num5 in placementCells) { Grid.HasDoor[num5] = true; ... }
```

- A vertical door (Neutral, 1x2) is fake floor on its top cell only.
- A horizontal door (rotated) is fake floor on both cells.
- Only `OnCleanUp` removes the flag (`Grid.FakeFloor.Remove(num)`), so it stays set while the door is open.

Opening a door changes only Solid and CritterImpassable:

```csharp
// Door.SetPassableState
case DoorType.Pressure: case DoorType.ManualPressure: case DoorType.Sealed:
    Grid.CritterImpassable[num] = controlState != ControlState.Opened;
    bool solid = !is_door_open;
    bool passable = controlState != ControlState.Locked;
    Game.Instance.SetDupePassableSolid(num, passable, solid);
    ...
case DoorType.Internal:
    Grid.CritterImpassable[num] = controlState != ControlState.Opened;
    Grid.DupeImpassable[num] = controlState == ControlState.Locked;
```

- A closed airlock cell is `Grid.Solid`.
- An open airlock cell is not Solid, but is still FakeFloor and HasDoor.
- A pneumatic door (Internal) is never Solid.

## 3. The mechanism: landing during a fall

A falling critter is in `FallStates.loop`, which toggles gravity and waits for `GameHashes.Landed`:

```csharp
// FallStates.InitializeStates
loop.PlayAnim(...).ToggleGravity().EventTransition(GameHashes.Landed, snaptoground)
    .Transition(snaptoground, (Instance smi) => smi.GetSMI<CreatureFallMonitor.Instance>().ShouldSettleIntoSwim(), UpdateRate.SIM_33ms);
```

`GravityComponents.FixedUpdate` decides when the fall lands:

```csharp
// GravityComponents
public static readonly Tag[] LANDS_ON_FAKEFLOOR = new Tag[3]
{
    GameTags.BaseMinion,
    GameTags.Creatures.Walker,
    GameTags.Creatures.Hoverer
};
...
// FixedUpdate
bool flag4 = Grid.Solid[num6];
if (!flag4 && gravityComponent.landOnFakeFloors && Grid.FakeFloor[num6])
{
    flag4 = IsLandableFakeFloor(gravityComponent.transform.GetComponent<Navigator>(), num6);
}
if (flag4)
{
    vector3.y = Grid.CellToPosCBC(Grid.CellAbove(num6), Grid.SceneLayer.Move).y + groundOffset;   // lands on top of num6
    ...
```

The method that differs:

```csharp
// GravityComponents.IsLandableFakeFloor
public static bool IsLandableFakeFloor(Navigator navigator, int cell)
{
    if (navigator == null) return false;
    if (!navigator.NavGrid.NavTable.IsValid(cell))           // NavType defaults to Floor
    {
        return navigator.NavGrid.NavTable.IsValid(Grid.CellAbove(cell), NavType.Hover);
    }
    return true;
}
```

`NavTable.IsValid(int cell, NavType nav_type = NavType.Floor)` defaults to Floor. The IL confirms it: `ldc.i4.0` then `NavTable::IsValid`, then `ldc.i4.5` (Hover) for the second call.

**Walker (Hatch) falling onto an open airlock's fake-floor cell D:**
- The first branch asks whether D itself is a valid Floor cell. That needs support under D (Solid or FakeFloor).
- In a vertical door, the cell under the top cell is the open bottom cell: not Solid and not FakeFloor. In a horizontal door, the cell under D is the room below.
- So the check is false, and the Hover branch is false because walkers have no Hover nav type. The Hatch keeps falling and passes through the open door.

**Slickster falling onto D:**
- The first branch is always false, because FloaterNavGrid never sets the Floor bit.
- The Hover branch asks whether the cell above D is valid Hover. `HoverValidator` says yes, because D is FakeFloor. So it returns true, and the Slickster lands on top of the open airlock.

**Closed airlock:** D is Solid, so `IsLandableFakeFloor` is never called and everyone lands. This is vanilla-correct.

The same method also decides whether a dead body keeps falling:

```csharp
// FallWhenDeadMonitor.Instance.IsFalling
if (Grid.Solid[num]) return false;
if (Grid.FakeFloor[num] && pickupable != null && pickupable.KPrefabID.HasAnyTags(GravityComponents.LANDS_ON_FAKEFLOOR) && GravityComponents.IsLandableFakeFloor(navigator, num)) return false;
return true;
```

`CreatureFallMonitor.ShouldFall` (whether a fall starts) reads only the navigator's current nav type in its own cell. It does not cause the landing difference:

```csharp
if (navigator.NavGrid.NavTable.IsValid(num, navigator.CurrentNavType)) return false;
...
pos.y += FLOOR_DISTANCE; int num2 = Grid.PosToCell(pos);
if (Grid.IsValidCell(num2) && Grid.Solid[num2]) return false;
return true;
```

### Other fake floors the Hover branch serves

`Grid.FakeFloor` is set by `Door` and `FakeFloorAdder`. `FakeFloorAdder` is used by Gantry, LaunchPad, ModularLaunchpadPortBridge, LiquidPumpingStation, WaterTrap, the habitat, pioneer and orbital-cargo rocket modules, and `RocketModule`. Slicksters currently land on all of them through the Hover branch, so a fix should not remove the branch wholesale.

## 4. Patch points

### Recommended: postfix on `GravityComponents.IsLandableFakeFloor`

```csharp
[HarmonyPatch(typeof(GravityComponents), nameof(GravityComponents.IsLandableFakeFloor))]
public static class LandingPatch
{
    public static void Postfix(Navigator navigator, int cell, ref bool __result)
    {
        if (!__result || !Grid.HasDoor[cell] || Grid.Solid[cell])
            return;
        // Landable only through the Hover branch (the walker branch failed): treat as walkers do.
        if (navigator.NavGrid.NavTable.IsValid(cell))
            return;
        if (!IsAirlock(cell))   // see the decision below
            return;
        __result = false;
    }
}
```

Here `IsAirlock` is `Grid.Objects[cell, (int)ObjectLayer.Building]?.GetComponent<Door>()?.doorType != Door.DoorType.Internal`.

- The method is public static with a 57-byte IL body (`Code size: 57 (0x39)`), above Mono's inline limit, so a Harmony patch reaches both callers.
- It runs only when a creature tagged Walker, Hoverer or BaseMinion touches a non-solid fake-floor cell during a fall, so the cost is negligible.
- `navigator` is never null on the `__result == true` path.

### Decision for Jeremy: pneumatic doors

Only open doors reach the postfix: open mechanical airlocks, open manual airlocks and opened sealed doors, because closed ones are Solid. Pneumatic doors are never Solid, so they reach it open or closed. Walkers today:

- fall through open airlocks;
- fall through closed pneumatic doors, because CritterImpassable makes the cell non-passable so the Floor branch fails;
- fall through open pneumatic doors.

The two variants:

- **Airlocks only** (`doorType != Internal`): changes exactly what was asked. A Slickster still lands on a pneumatic door, open or closed.
- **Every door** (drop the `IsAirlock` filter): full parity with walkers at doors. A Slickster also falls through pneumatic doors, open or closed. This changes Slickster pez droppers built on pneumatic doors.

I recommend "airlocks only" (the narrower change) unless Jeremy wants full parity.

### Alternatives considered

| Option | Effect | Verdict |
|---|---|---|
| Postfix `IsLandableFakeFloor`, door cells only (above) | Only falls onto non-solid door cells change; gantries, launch pads and rocket floors unchanged | **Recommended** |
| Prefix `IsLandableFakeFloor` dropping the Hover branch | Slicksters stop landing on every fake floor (gantry, launch pads, rocket interiors, water trap) | Too broad |
| Remove `Hoverer` from `GravityComponents.LANDS_ON_FAKEFLOOR` (static readonly array) | Same breadth as above, and also stops dead Slicksters landing on fake floors | Too broad |
| Postfix `GameNavGrids.HoverValidator.UpdateCell` to drop cells above open doors (a real navmesh change) | Slicksters standing on a door would fall when it opens, and couldn't path across open doors. Vanilla walkers don't do either; this would match Sgt_Imalas's Critters Fall Through Open Doors instead of vanilla | Not parity with vanilla walkers; only worth it as an optional compatibility add-on (below) |

### Side effects of the recommended patch

- **Slickster pathing and floating:** unchanged. `HoverValidator` is untouched, so Slicksters still walk and hover across open doors and stand on them, as Hatches do. Swim is untouched.
- **Other critters:** unchanged. Walkers never reach the patched case: their result comes from the Floor branch, which the postfix leaves alone. Flyers have no LANDS_ON_FAKEFLOOR tag. Duplicants (BaseMinion) have no Hover nav type, so their true result only ever comes from the Floor branch.
- **Dead Slicksters** also fall through open airlocks (shared `FallWhenDeadMonitor` path), as dead Hatches do.
- **Where the Slickster ends up:** it continues falling through the door cells and lands on whatever lies below, or settles into a swim in liquid (`ShouldSettleIntoSwim`).
- **Compatibility with Sgt_Imalas's Critters Fall Through Open Doors** (Workshop 3816086407; installed, currently disabled in Jeremy's `mods.json`). I decompiled it from the Workshop download. It postfixes only `FloorValidator.IsWalkableCell` and `CeilingValidator.IsWalkableCell` (adds `__result = false` when `anchor_cell` is FakeFloor and an open door). With that mod enabled, walkers can't stand on open doors at all, but Slicksters still can, because it leaves `HoverValidator` alone. If Jeremy plays with that mod, "unlike all other land critters" may also mean standing, not only landing. The landing patch is needed either way. An optional `HoverValidator.UpdateCell` postfix (skip cells whose below-cell is an open door), active only when that mod's assembly is loaded, would close the standing gap too.
- **Just Fall Already** (ours): it reacts to nav-validity changes in door cells. The landing patch changes no nav table, so the two don't interact.

## 5. Template mod to copy: `mods/just-fall-already`

It's the closest match: one small Harmony patch, critter falling with doors, and a Tests project with door/critter fixtures already green. Layout:

- `src/JustFallAlready/JustFallAlready.csproj`: imports `$(OniCommon)oni-mod.props` and `oni-mod.targets`, plus `AssemblyName`, `RootNamespace` and `Version`. `OniCommon` comes from the repo-root `Directory.Build.props`.
- `src/JustFallAlready/Mod.cs`: a `UserMod2` that logs the version. Patches use `[HarmonyPatch]` attributes in their own file (`FallPoke.cs`).
- `src/JustFallAlready/mod.yaml` (title, description, `staticID: "Isochronous.<Name>"`) and `mod_info.yaml` (`supportedContent: ALL`, `minimumSupportedBuild`, `version`, `APIVersion: 2`).
- `src/JustFallAlready.Tests/JustFallAlready.Tests.csproj`: `<ModDeployFolder>none</ModDeployFolder>`, plus ProjectReferences to the mod and to `$(OniCommon)tools\TestRunner\TestRunner.csproj`, both `Private="false"`.
- Tests: `src/JustFallAlready.Tests/Doors.cs`.
- Repo root: `README.md`, `CHANGELOG.md`, `.gitignore` (ignores `publish/content/` and `publish/*.zip`), `.gitattributes`.
- `publish/`: `preview.jpg`, `workshop-description.txt`, `workshop-id.txt` (absent until first upload) and `workshop-tags.txt` (category, then each DLC).
- `.context/`: its own ICON node (overview, projects, standards, domains, decisions, retrospectives).
- Both projects are listed in `ONI-Mods.sln`.

## 6. Proposed in-game tests (TestRunner)

Conventions from `testing/unit-testing.md` and `integration-testing.md`, plus JFA's `Doors.cs`:

- Each test is a `public static IEnumerator X(TestContext t)` with `[OniTest("SAS: ...", Timeout = 90), Layer(0)]`.
- Wait game time between steps.
- Build with `t.World.Build(prefabId, cell, orientation, element)`, carve space with `t.Dupes.Box()`, and use `Util.KInstantiate(Assets.GetPrefab(id), ...)` with `t.Cleanup` for critters.
- The harness turns on `DebugHandler.InstantBuildMode`, so `Door.QueueStateChange` applies at once. An unpowered PressureDoor animates at 0.25x, so allow about 4–6 game seconds.

Use a one-column shaft walled with Tiles (JFA's `Pocket` pattern, made taller), with a `PressureDoor` (Neutral) part-way up the column. Spawn the critter in mid-air above it.

1. **Slickster falls through an open airlock.** Set the door to `Opened` and wait. Spawn `OilFloater` above the door, then wait until `CreatureFallMonitor.ShouldFall()` is false. Assert the Slickster's cell is below the door's bottom cell, not the cell above its top. This fails without the mod.
2. **Control: a Hatch in the same setup** falls through. This proves the setup and states the parity the mod aims for.
3. **Closed airlock still catches a Slickster:** the door is `Locked` or Auto-closed, and the Slickster lands on top.
4. **Standing is unchanged:** a Slickster stands on a closed airlock, the door opens, and the Slickster stays put with valid Hover footing (as a Hatch does in vanilla).
5. **Non-door fake floor unchanged (optional):** pick a `FakeFloorAdder` building that fits the base-game testbed, e.g. `LiquidPumpingStation` or `WaterTrap`, and assert the Slickster still lands on it. One case covers the "other fake floors" path.
6. **Pneumatic door:** run whichever variant Jeremy picks: a Slickster lands on, or falls through, a closed `Door`.

A horizontal (R90) airlock goes through the same code path, so it needs no separate test ("comprehensive = representative").

## 7. Pointers in the handoff

- **Did not apply:** all 25 `mods`-store pointers shown were per-mod `error-handling`, `code-style` and `try/catch` copies (17 near-identical "try/catch" blocks). None bear on this investigation.
- **Missing from the brief:** the testing docs (`testing/unit-testing.md`, `testing/integration-testing.md`). I reached them through `ks brief --tag in-game-testing`.
- **Pointer reasons:** the common-store pointers were accurate (TestRunner entities and standards).
