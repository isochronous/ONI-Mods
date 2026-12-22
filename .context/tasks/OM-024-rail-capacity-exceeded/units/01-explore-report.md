# Unit 01 report: "Rail Capacity Exceeded!" on a vanilla loader line

Read-only. No game launch, no save load, no writes outside this file. Decompiles are in the session scratchpad:
- vanilla: `C:\Users\thegr\AppData\Local\Temp\claude\s\050772606671\scratchpad\gamefull` (made 2026-12-14; the game DLL is from 2026-12-09, so it is current)
- Ronivan's Legacy: `...\scratchpad\om024_ronivan`
- other mods: `...\scratchpad\om024_mods\<Name>`

## 1. What raises the notification

The notification does not come from the vanilla game. No string or status item for conduit capacity exists in `STRINGS/*` or in any solid-conduit class.

It comes from **Ronivan's Legacy - Industrial Revolution** (Workshop 3557584850, v1.21.4, files dated 2026-12-15), from its bundled High Pressure Applications (HPA) code:

- `STRINGS.BUILDING.STATUSITEMS.HPA_SOLIDCONDUITITEMDROPPED`
  - NAME = "Rail Capacity Exceeded!"
  - TOOLTIP = "...The incoming item was {0} kg, but it could only hold {1} kg of that. Excess mass was dropped."
- `HighPressureConduitEventHandler.ScheduleDropNotification(GameObject, int mass, int capacity)` is called only from `HighPressureConduitRegistration.DumpItem(pickupable, mass, targetMass, dumpCell, target)` (decompiled `HighPressureConduitRegistration.cs:763-783`).
- `DumpItem` has two callers:
  1. **`SolidConduitFlow_Patches.DropExcessRailMaterialsAtCell`**
     - A transpiler on `SolidConduitFlow.UpdateConduit` calls it right after each `RemoveFromGrid`, which is every time a packet moves one cell (`SolidConduitFlow_Patches.cs:28-52, 122-159`).
     - Condition:
       - the item's `PrimaryElement.MassPerUnit == 1`, and
       - the packet's **current (source) cell** is not an HPA rail (`HasHighPressureConduitAt(cell)`), and
       - `TotalAmount > SolidCap_Regular + 0.0001`.
     - The cap becomes `SolidCap_Logistic` instead if a logistic *bridge* is registered at that source cell.
     - The excess is `Take`n, dropped at the source cell, and the notification is attached to **the rail conduit at that cell** (`GetConduitAt(cell, Solid)`), **not to the building that inserted the packet**.
  2. **`SolidConduitBridge_Patches.SetMaxFlowForBridge`**
     - Runs on the bridge output (`SolidConduitBridge_Patches.cs:42-79`).
     - Fires if the packet exceeds min(the rail capacity at the output cell, the bridge capacity) + 0.001.
     - The notification is attached to the bridge.
- Jeremy's live caps, from Player.log 2026-12-18:
  - regular solid = **20**
  - logistic = **10** (multiplier 0.5)
  - HP solid = **200** (multiplier 10)
  - Customize Buildings `ConveyorRailPackageSize` = 20, and the PRegistry cache = 20.
  - The cap starts at 20 in the static ctor (`InitCache`), so it is never -1 at runtime.

So the notification means a packet **heavier than 20 kg** (or above 10 kg at a logistic bridge cell) sits on a non-HPA rail cell.

## 2. Vanilla: how big a packet can be

- **The loader caps packets at 20 kg.**
  - `SolidConduitDispenser.ConduitUpdate` (`SolidConduitDispenser.cs:89-112`) dispenses only when `operational.IsOperational || alwaysDispense` and the output cell is empty (`IsConduitEmpty(utilityCell)`).
  - It takes at most `Take(Max(20, MassPerUnit))`.
  - `SolidConduitFlow.MAX_SOLID_MASS = 20` (`SolidConduitFlow.cs:503`).
- **Rotation changes nothing.**
  - The vanilla `SolidConduitInbox` is 1x2, `R360`, `UtilityOutputOffset (0,0)`, `capacityKg 1000` (`SolidConduitInboxConfig.cs:11-53`).
  - The dispenser's `utilityCell = GetOutputCell()` uses the rotated offset.
  - No mod in the loadout patches the output-cell logic.
- **A splittable item always splits.**
  - `Pickupable.Take` (`Pickupable.cs:836-868`) calls `OnTake`.
  - For element chunks, `ElementSplitterComponents.OnTake` spawns a new chunk of exactly the amount with `prevent_merge: true` (`ElementSplitterComponents.cs:79-108`).
  - For food, seeds and meds, `EntitySplitter` does the same.
- **An item with no `OnTake` goes onto the rail whole, whatever its mass.**
  - `Pickupable.Take` returns `this` when the item has no `OnTake` (`Pickupable.cs:863-868`).
  - Vanilla heavy items avoid Ronivan's check: equipment and artifacts are `unitMass: true`, so `MassPerUnit != 1` and Ronivan skips them; IceBellyPoop has a splitter.
  - So this path needs a modded or unusual item: MassPerUnit 1, more than 20 kg, no splitter.
- **A rail packet cannot grow in vanilla.**
  - `AddPickupable` and `SetContents` fire event 856640610(true).
  - That runs `Pickupable.OnStore`, then `RefreshStorageTags`, which adds `GameTags.Stored`, then `OnTagsChanged`, then `UpdateListeners(false)`.
  - That clears `objectLayerListItem` and unsubscribes cell change (`Pickupable.cs:548-576, 742-754, 887-911`).
  - Both merge routes need the pickupables layer:
    - debris landing in the cell, through `Pickupable.OnCellChange`, which walks `objectLayerListItem` (`Pickupable.cs:707-726`);
    - spawned resources, through `Substance.SpawnResource`, which reads `Grid.Objects[cell,3]` (`Substance.cs:134-160`).
  - Neither can reach a rail item. Storage merging (`Storage.cs:447-460`) only touches `storage.items`.
  - Loading a save re-adds rail items through `SolidConduitSerializer.Deserialize` and then `SetContents` (store event).

## 3. Code in his loadout that can put a packet over 20 kg on a rail

Loadout: Moono's live data root `Documents\Klei\OxygenNotIncluded` is a **symlink to `OxygenNotIncluded.live`**. Its `mods\mods.json` (edited 2026-12-18 13:19) lists 166 enabled mods, and Player.log confirms Ronivan loaded. `OxygenNotIncluded.APP` is a separate, older root (mods.json from 2026-11-05).

I scanned every enabled mod DLL for references to the solid-conduit, sweeper, absorb and splitter types and members, then decompiled the hits.

| Mod | Code | Effect on a vanilla loader / vanilla rail |
|---|---|---|
| Ronivan's Legacy (3557584850) | `SolidConduitDispenser_Patches.ReplaceCapacityConditionally` (a transpiler on the `20` in `ConduitUpdate`) | Returns the HP cap for "dynamic" dispensers (warp receiver, rocket ports), 10 when a logistic rail is at the output, `massDispensed` for `ConfigurableSolidConduitDispenser`, and **20 for a vanilla loader**. |
| Ronivan's Legacy | `HPAInBoxConfig` ("HPA_InBox": **3x1, R360**, Storage `multiplier*1000` kg) | Its `ConfigurableSolidConduitDispenser.massDispensed = SolidCap_HP` = **200 kg packets**. It only runs with an HPA rail at its output (`HPA_SolidConduitRequirement`, an operational flag). |
| Ronivan's Legacy | HPA rails and bridges | Carry up to 200 kg. A packet leaves an HPA cell into a vanilla cell without a check (the check reads the *source* cell). The **next** move, out of that first vanilla cell, triggers the drop and notification **on that first vanilla cell**. |
| Ronivan's Legacy | `DumpItem` | For an item with no `OnTake`, `pickupable.Take(excess)` returns the item itself. The whole packet object is then "dumped" and repositioned while still in the conduit's handle (a Ronivan bug; it can repeat the notification). |
| Customize Buildings (1818138009) | `SolidConduitDispenser_ConduitUpdate` transpiler | Prepare is false (package size 20), so it is not applied. |
| Customize Buildings | `UserControlledConduitInbox`, `SolidConduitInbox_AcceptAny` (on), sweeper capacity 1000 kg, `AutoSweeperPickupAnything` (on) | Storage-side only, so loader packets stay at 20 or less. PickupAnything widens what sweepers feed the loader, which matters only for the non-splittable path in section 2. |
| Piped Everything (3033409170) | `ConduitDispenserOptionalSolid` / `ConduitDispenserGeyser` | Package size `SolidPipeOutput` = 20 in his config, so 20 or less. |
| Sweepy Mega Tweaks (3752819733) | `SolidSweepStationDispenser` | Applies `Take(20)` only when `absorbable`. A non-absorbable item over 20 kg goes on whole. This is the Sweepy dock, not an auto-sweeper. |
| Grip Now Included (3664750796) | `ElementSplitterComponents.CanFirstAbsorbSecond` / `EntitySplitter` postfix | Only *blocks* merges (carried items). |
| Stock Bug Fix, Allow Food In Storage Dispenser, ConveyorTiles, Waste Not Want Not, this repo's mods | — | Nothing that touches packet size or rail merging. Our mods only call `AddPickupable` in tests. |

Ronivan config (`mods\config\RonivansLegacy_ChemicalProcessing\config.json`):
- HighPressureApplications on, HPA_Rails on, HPA_Rails_Insulation on.
- DupesLogistics **off**, so no logistic rails or bridges should exist.

## 4. Ranked candidates

Jeremy's facts:
- One loader only; rebuilt twice.
- Other horizontal loaders are fine.
- It emits a packet every few seconds, not continuously.

1. **Most likely: oversized packets arrive from upstream through this loader's output cell, and the HP→vanilla transition is at or next to it** (Ronivan code).
   - A vanilla loader dispenses only when its output cell is empty (`IsConduitEmpty`).
   - If the rail runs *through* its output cell and carries traffic from another source, the loader waits for gaps. That looks exactly like "one packet every few seconds, as if batching".
   - Ronivan's notification is attached to the vanilla rail cell where the heavy packet sits, which is right next to or at this loader. So the loader looks like the culprit.
   - The heavy packets would come from any HP source upstream: an HPA rail segment, an HPA_InBox, an HP bridge, or a warp/rocket port.
   - This explains why rebuilding the loader changes nothing and why other loaders are fine.
2. **The building is not a vanilla loader.**
   - If it were HPA_InBox, it would need an HPA rail stub at its output, then emit 200 kg packets that drop on the first vanilla cell.
   - The screenshot box is about 2 tiles wide (other loaders are about 72 px per tile; HPA_InBox is 3 wide), and Jeremy says it is a vanilla loader. So this is unlikely, but the probe settles it in one line (prefab ID).
3. **Non-splittable item at more than 20 kg with MassPerUnit 1** (a modded item, or anything with no `OnTake`), fed by a sweeper with PickupAnything.
   - `Take(20)` returns the whole item.
   - Ronivan's `DumpItem` then cannot split it either (see the bug above).
   - Only this loader's sweeper reaches that item, which would explain why it is just this loader.
   - It does not explain the slow cadence.
4. **A logistic bridge cap (10 kg) registered at a source cell.**
   - DupesLogistics is off, so this needs a leftover logistic building in the save. Very unlikely.
   - The tooltip would read "...could only hold 10 kg".
5. **Vanilla merge or growth on the rail.** Closed by code (section 2). Element transitions and temperature changes do not add mass.

## 5. What settles it

**From Jeremy, without a probe:**
- Hover the notification or status tooltip. "{0} kg ... {1} kg" tells the cases apart:
  - about 200 or any value over 20 vs 20: an HP source (1 or 2);
  - "10 kg": logistic (4);
  - an odd mass of one item type: a non-splittable item (3).
- Which building or rail cell the notification's click-through selects.
- The Conveyor overlay (packets with masses) around the loader: is the loader's output cell mid-line with traffic from elsewhere, and are there HPA (tinted) rails or bridges upstream?

**A read-only probe of `The Aftermath v011.sav`** (`Documents\Klei\OxygenNotIncluded.live\save_files\The Aftermath\The Aftermath v011.sav`, 2026-12-18 13:30; never save) should capture:

1. **The building.** Prefab ID (`SolidConduitInbox` vs `HPA_InBox`), rotation, and output cell. Components present: `ConfigurableSolidConduitDispenser.massDispensed`, `HPA_DynamicSolidConduitDispenser`, `HPA_SolidConduitRequirement`, `UserControlledConduitInbox.userMaxCapacity`. Operational flags and IsOperational, power status.
2. **Storage.** `capacityKg` and each item's prefab, element, Mass, MassPerUnit, TotalAmount, whether it has `OnTake` / ElementSplitter / EntitySplitter, and its tags (Stored, Sealed, MarkedForMove, `MassMoveTo_BlockedFromMerging`). Sampled over a few seconds of sim, so watch stack growth and dispense events.
3. **The rail topology around the output cell.** For each solid-conduit cell within about 10 cells upstream and downstream:
   - prefab;
   - flow direction (`soaInfo` src/target);
   - whether it is in `HighPressureConduitRegistration.HPA_Solid`, `HPA_SolidBridge`, `AllInsulatedSolidConduitCells`, or `LogisticConduit` Conduits/Bridges;
   - other dispensers (loaders, bridges, ports) whose output cell is on the same network.
4. **The packets.** For each rail cell on that network: the packet's prefab, element, TotalAmount, MassPerUnit, and where it came from. Log every `DumpItem` call (cell, mass, cap) and which dispenser's `AddPickupable` created a packet over 20 kg. A Harmony postfix logger on `SolidConduitFlow.AddPickupable`, `SolidConduitDispenser.ConduitUpdate` and `HighPressureConduitRegistration.DumpItem` gives this directly.
5. **The sweeper(s) feeding it.** Prefab (`SolidTransferArm` vs Ronivan `HPA_TransferArm` / `LogisticTransferArm`), `max_carry_weight`, and what they pick up.
6. **Environment.** Cell temperature, element (liquid or gas flooding), and the loader storage items' temperatures and state transitions. Expected to be irrelevant, but cheap to record.

**Reproduction idea (in-game test, our TestRunner):**
- With Ronivan HPA enabled, build: an HPA_InBox (or HPA rail stub) → 1 HPA rail cell → vanilla rails.
- Stock it with more than 200 kg sandstone.
- Assert that the "Rail Capacity Exceeded!" notification appears on the first vanilla cell with a 200→20 tooltip.
- Variant for candidate 1: put a vanilla loader whose output cell is a vanilla rail cell downstream of that HP stub. Assert that it dispenses only in gaps (slow cadence) and that the notification sits next to it.

## 6. Still unknown
- What is upstream or downstream of this loader's output cell, and whether any HPA rail, bridge or port is on that network.
- The tooltip numbers.
- Whether the items in the loader are one non-splittable type.

## 7. Handoff packet / ks friction
- The packet's 25 shown pointers were all generic `code-style` / `error-handling` sections. The same "try/catch" section appeared 17 times, once per mod node, all naming the same files. None applied to this investigation, so I did not open them with `ks read`.
- The packet reported "nothing carries `mod-compatibility`". What would have helped (decompile locations, Moono's data root being the `.live` symlink, the SaveRunner notes) lives in auto-memory, not in the store.
- Missing from the packet: anything on Moono's data-root layout. I first read `OxygenNotIncluded.APP` (stale) before finding that `Documents\Klei\OxygenNotIncluded` is a symlink to `.live`.
- No ks command was run, so there are no command errors to report.
