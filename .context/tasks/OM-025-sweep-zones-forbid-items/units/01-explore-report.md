# Unit 01 report — how Sweep Zones Redux and Forbid Items meet

Read only. No code, game, mods.json or save changes. Forbid Items decompiled with ilspycmd 9.1 into
`C:\Users\thegr\AppData\Local\Temp\claude\s\050772606671\scratchpad\om025_forbid\` (cited below as `FI/`, paths
relative to `FI/PeterHan.ForbidItems/`). Vanilla citations are `gamefull/<File>.cs` in the scratchpad. Sweep Zones
citations are relative to `mods/sweep-zones/src/`. "Inferred" marks anything I reasoned from code and did not see
run.

## 1. Sweep Zones Redux today

- **Storage.** `ZoneStore` is a saved component on the `SaveGame` object (`SweepZones/Patches.cs:20-27`). It holds
  three saved dictionaries, cell -> `PrioritySetting`: `sweepCells`, `mopCells` and `pumpCells`
  (`SweepZones/ZoneStore.cs:37-45`).
- **Marking pass.** `Sim1000ms` runs once a second: `MarkSweepZones`, then `PlaceMopErrands`, then `PlacePumpErrands`
  (`ZoneStore.cs:174-180`). For each sweep cell it walks the pickupables chain (`ZoneStore.cs:184-195`). It skips an
  item with `BaseMinion`, `Garbage` (already marked) or `PlayerCancelled` (`ZoneStore.cs:206-208`), or one that is
  not clearable or is a Duplicant (`ZoneStore.cs:213-217`). Otherwise it calls `Clearable.MarkForClear()` and sets
  the zone's priority (`ZoneStore.cs:218-221`). This is the only place a zone marks anything. There is no hook on
  debris arriving; it is polling.
- **When marks come off.** The zone itself never unmarks. Vanilla removes a mark through `CancelClearing`
  (`gamefull/Clearable.cs:105-120`), which takes off `Garbage` and unregisters the clearable. `OnStore`, `OnCancel`,
  `OnClickCancel` and `OnEquipped` all call it (`Clearable.cs:89-103,140-148`). Erasing a zone keeps the errands
  that already exist (`RemoveSweep`, `ZoneStore.cs:92-96`).
- **The player-cancel memory.** When a player cancels a marked item in a zone (Cancel tool, or the item's Cancel
  Sweep button), the item gets the saved tag `Isochronous_SweepZones_PlayerCancelled`
  (`ZoneStore.cs:33`, `Patches.cs:67-109`). The patches hook `OnCancel` and `OnClickCancel`, not `CancelClearing`.
  A cancel that some other code makes by calling `CancelClearing` directly is not remembered, and the zone marks
  the item again on the next pass. The test `Marking.cs:40` ("sweeping cancelled by code (not the player) comes
  back") covers this. The tag comes off when the item is absorbed, marked again or stored
  (`Patches.cs:131-159`), or when a zone is painted over it (`ZoneStore.cs:70-83`).
- **Pump zones.** These are the repo's existing optional integration, with ONI:RetroEdition. Detection is
  prefab-by-tag only: `Assets.TryGetPrefab(new Tag("SlurpPlacer"))` (`ZoneStore.cs:19,25`). The tool offers pump
  modes only when that prefab exists (`SweepZoneTool.cs:105`). Pump cells stay saved when the mod is absent
  (`ZoneStore.cs:43-45`). The tests follow the same pattern: `Pumping.cs:15-17` checks for the prefab, the comment
  at `Pumping.cs:9` says to run with `-Steam 3655492674,3172734005`, and `Pumping.cs:127` has a test for the game
  without the mod.
- **Tests.** In-game suites. `Marking.cs` covers marking, lifecycle, player cancel, merge, Move To, mop and
  serialization (`Marking.cs:22-213`). `Pumping.cs` covers pump zones. No test touches Forbid Items or any
  "forbidden" state.

## 2. Forbid Items 1.6.0.0 (Steam 2834936494)

- **Identity.** It is by Peter Han: `staticID: PeterHan.ForbidItems`, version 1.6.0.0, minimumSupportedBuild
  699077, supportedContent VANILLA_ID and EXPANSION1_ID (`mod_info.yaml`, `mod.yaml` in the Steam folder). The
  assembly says "Peter Han", "Copyright ©Peter Han 2024", product "PeterHanONIMods", and an informational version
  with commit `06faecea2b34…` (`FI/Properties/AssemblyInfo.cs:10-18`). It uses PLib, merged into the DLL. It ships
  ru and zh translations.
- **How an item becomes forbidden.** Every ore template and loose entity gets a `Forbiddable` component
  (`ForbidItemsPatches.cs:33-49`). There is no tool. A per-item user-menu button, "Forbid Item" / "Reclaim Item",
  appears only on items that are not stored (`Forbiddable.cs:71-97`). Forbidding adds the saved tag
  `new Tag("Forbidden")` (`Forbiddable.cs:23-32`, `ForbidItemsPatches.cs:112`, which is `internal`). Reclaiming
  removes it (`Forbiddable.cs:118-129`). Storing the item removes it (`Forbiddable.cs:99-105`). If a forbidden pile
  is absorbed into another pile, that pile becomes forbidden too (`Forbiddable.cs:57-69`). The "Item Forbidden"
  status item follows the tag (`Forbiddable.cs:107-116,131-135`, `ForbidItemsPatches.cs:116-129`).
- **Forbidding cancels the sweep.** `RefreshStatus` runs on spawn and whenever the `Forbidden` tag changes
  (`Forbiddable.cs:47-55,107-116`). When the item is forbidden and clearable, it calls
  `clearable.CancelClearing()` (`Forbiddable.cs:136-139`). It does this once per tag change. It never reacts to
  `Garbage` or to `MarkForClear`. Nothing in Forbid Items stops the item being marked for sweeping again. The
  vanilla Sweep button and Sweep tool still work on a forbidden item, because no patch touches `Clearable`.
- **How a forbidden item is kept from being picked up.**
  - `Pickupable.CouldBePickedUpCommon` returns false unless the carrier is allowed (`ForbidItemsPatches.cs:86-98`).
    This covers `CouldBePickedUpByMinion`, which FetchManager's fetchable gathering uses
    (`gamefull/FetchManager.cs:201`), and the `CanPickup` precondition (`gamefull/ChorePreconditions.cs:490`).
  - `ChoreConsumer.CanReach` returns false for a forbidden `Pickupable` unless the consumer has
    `AllowForbiddenUse` (`ForbidItemsPatches.cs:14-31`).
  - `FetchableMonitor.Instance.IsFetchable` returns false (`ForbidItemsPatches.cs:62-74`).
  - Auto-sweepers go through `CouldBePickedUpByTransferArm` (`ForbidItemsPatches.cs:100-110`). An auto-sweeper
    with the "Allow Forbidden Items" checkbox gets the `AllowForbiddenUse` tag (`AllowForbiddenItems.cs:1-56`,
    `AllowPrefabID.cs:1-59`, `ForbidItemsPatches.cs:76-84`).
- **The gap: a forbidden item that is marked for sweeping (inferred, not tested in game).** Duplicants fill sweep
  errands through `ClearableManager.CollectChores`. It runs a storage `FetchChore`'s preconditions with the marked
  pickupable as `context.data` (`gamefull/ClearableManager.cs:82-131`). For a given pickupable,
  `IsFetchTargetAvailable` calls `FetchManager.IsFetchablePickup` and `ChoreConsumer.GetNavigationCost`
  (`gamefull/FetchChore.cs:65-109`). Neither one goes through `CouldBePickedUpCommon`, `CanReach` or
  `IsFetchable` (`gamefull/FetchManager.cs:427-470`, `gamefull/ChoreConsumer.cs:398-419`). `FetchChore` adds no
  `CanPickup` precondition (`FetchChore.cs:364-396`). So a forbidden item that is marked for sweeping can, as far
  as I can tell, still be swept by a Duplicant. On storage the `Forbidden` tag comes off
  (`Forbiddable.cs:99-105`). Forbid Items avoids this only by cancelling the mark when the item is forbidden.
- **Public surface without a hard reference.**
  - The tag name `"Forbidden"`. It is not namespaced, and vanilla has no such tag (grep of `gamefull/` found none).
  - The public types `PeterHan.ForbidItems.Forbiddable`, which has public `Forbid()` and `Reclaim()`
    (`Forbiddable.cs:10,23,118`), and `PeterHan.ForbidItems.AllowForbiddenItems`.
  - The tag `AllowForbiddenUse` (`AllowForbiddenItems.cs:10`).
  - The staticID `PeterHan.ForbidItems`.
  - It has no API meant for other mods.

## 3. What happens today with both mods loaded

All of this is inferred from the code above and was not seen in game.

1. **An item in a sweep zone is marked, and the player forbids it.** The `Forbidden` tag goes on.
   `RefreshStatus` calls `CancelClearing` (`Forbiddable.cs:136-139`). This bypasses `OnCancel` and
   `OnClickCancel`, so the item does not get `PlayerCancelled` (`Patches.cs:67-109`).
2. **The next pass, within 1 s.** The item has no `Garbage` and no `PlayerCancelled`, and it is clearable, so
   `MarkSweepZones` marks it again at the zone priority (`ZoneStore.cs:206-221`). Forbid Items does not react
   again, because it only responds to changes of its own tag (`Forbiddable.cs:112`). There is no ping-pong. The
   steady state is an item that is both forbidden and marked for sweeping.
3. **What the player sees.** The item shows both the "Item Forbidden" status and Pending Clear
   (`gamefull/Clearable.cs:187-199`). Its menu has both "Reclaim Item" and "Cancel Sweep". The sweep errand stays
   live. A Duplicant may then sweep the item, which lifts the forbid when it is stored (see the gap in section 2).
   Net effect: forbidding debris inside a sweep zone does not hold. Auto-sweepers would not take it
   (`ForbidItemsPatches.cs:100-110`). Nearby piles a Duplicant gathers on the same trip are filtered through
   `CanReach` (`gamefull/FetchAreaChore.cs:266`), so only the root item is exposed.
4. **On load.** `Forbiddable.OnSpawn` runs `RefreshStatus`, which unmarks a saved item that was forbidden and
   marked (`Forbiddable.cs:47-55`). The zone marks it again a second later.
5. **The workaround today.** The player presses "Cancel Sweep" after forbidding. That sets `PlayerCancelled`, and
   the zone leaves the item alone until the next store, merge or repaint.

## 4. Integration options

Detection patterns already in the repo:

- **Prefab or tag probe.** Sweep Zones itself, for RetroEdition (`ZoneStore.cs:25`).
- **staticID plus `IsEnabledForActiveDlc` over the mod list.** `mods/storage-pod-redux/src/StoragePodRedux/ModDetection.cs:10-18`
  and `mods/upgrade-planner/src/UpgradePlanner/Compat/BlueprintsCompat.cs:42`.
- **`AccessTools.TypeByName` inside try/catch.** `mods/smart-weight-plate/src/SmartWeightPlate/Mod.cs:42` and
  `mods/fridge-thresholds-extended/src/FridgeThresholdsExtended/ThresholdsCompat.cs:89-126`.
- The error-handling standard (blk-ee3d8ea21939, case 1) asks for try/catch plus a log line around reading another
  mod's types.

| # | Option | Detection | Cost | Risk |
|---|---|---|---|---|
| A | Zones skip forbidden items: add `|| prefabID.HasTag(Forbidden)` to the skip line `ZoneStore.cs:206-207`. When the item is reclaimed, the zone marks it on the next pass. | None needed: a static `new Tag("Forbidden")`. With Forbid Items absent, no item carries it. Optionally gate it on staticID `PeterHan.ForbidItems` being enabled, or on `TypeByName("PeterHan.ForbidItems.Forbiddable")`, so another mod's `"Forbidden"` tag is not honoured by accident. | About 3 lines, plus one in-game test run with `-Steam 2834936494` and one without (the `Pumping.cs` pattern). | Very low. It is a hash-set tag check on a path that already does three. If Forbid Items renames its tag, the check silently stops working. |
| B | A, plus clean up items that were already marked: in the pass, an item that is forbidden and marked gets `CancelClearing`. This fixes old saves and marks made by vanilla Sweep. | Same as A. | A few more lines. | Low. It reaches beyond the zone's own marks to the vanilla Sweep tool's marks on forbidden items in zones. That is a behaviour choice (Q2). |
| C | Patch `Clearable.MarkForClear` so a forbidden item is never marked anywhere. | Same tag. | A Harmony prefix. | This changes vanilla Sweep together with Forbid Items. It fixes what looks like Forbid Items' own gap, which is outside Sweep Zones' scope. |
| D | A "forbid zone" mode: debris landing there is forbidden, by adding the `Forbidden` tag with serialize, or by calling `Forbiddable.Forbid()` through reflection. | Show the mode only when `TypeByName("PeterHan.ForbidItems.Forbiddable")` is found, like the pump modes. | Large: a new mode, cell dictionary, tint, strings and translations, and tests. | Medium. It depends on Forbid Items internals (tag name, status refresh). |

**Recommendation: A.** That is what "supports Forbid Items" most plausibly means: forbidding an item inside a sweep
zone sticks, and reclaiming it hands it back to the zone. It costs a one-line check and two test runs, and needs no
reference or reflection. A static tag needs no detection at all. I would still gate it on the staticID check,
because the tag name is generic. B is a cheap addition if Jeremy wants items that were already marked to be
cleaned up. C and D change scope and should only happen if he asks.

## Open questions for Jeremy (behaviour choices)

1. Is "support" A (a forbidden item in a zone is left alone), or does he want a zone that forbids items (D)?
2. If a forbidden item in a zone is already marked for sweeping, by an old save or the vanilla Sweep tool, should
   the zone take the mark off (B) or leave it?
3. When an item is reclaimed, should the zone mark it again right away (A's natural behaviour), or should a
   reclaim count like a player cancel until the item is picked up?
4. Should Sweep Zones also close Forbid Items' own gap (C: a Duplicant can still sweep a forbidden item that is
   marked), or leave that to Forbid Items?

## Brief feedback

- **Did not apply.** 32 of the brief's pointers were the same two standards blocks (try/catch and Game Components),
  copied once per mod node. Only the sweep-zones copies were relevant.
- **Stale.** `mods/sweep-zones:domains/entities.md` does not mention pump zones, `pumpCells`, the
  RetroEdition detection or `Pumping.cs`. Its Business Rules and Key Code Paths describe only sweep and mop zones.
  That drifts from `ZoneStore.cs:18-45,110-129,247-264`.
- **Nothing missing** that governs this work.

## ICON friction (for the coordinator to record)

- **Invocation:** `ks brief` as embedded in handoff-1.md (`--for mods/sweep-zones/src/SweepZones
  mods/sweep-zones/src/SweepZones.Tests`).
  - **What it did:** It spent most of its 8 KiB budget on 32 duplicate copies of the same two standards blocks,
    one per mod node, and truncated 4 candidates.
  - **What I expected:** One copy per distinct block, or the target node's copy ranked first, with the duplicates
    collapsed.
  - **What I did instead:** I read the sweep-zones copies and `entities.md` with `ks read` and ignored the rest.
    (OM-022, the single-node plan, would remove the duplication.)
