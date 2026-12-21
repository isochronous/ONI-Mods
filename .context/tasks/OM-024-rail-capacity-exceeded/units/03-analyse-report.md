# Unit 03 report: why the loader "eats" refinery output and how a rail packet goes over 20 kg

Read-only. No game launch, no edits outside this file, no commits.

Inputs:
- Run log: `C:\Users\thegr\AppData\Local\Temp\claude\s\050772606671\scratchpad\om024_probe\runs\om024-rail2-20261218-135910\` (`rail.log`, 1826 lines; `moono.log`).
- Decompiled code, all in the same scratchpad:
  - vanilla: `gamefull\`;
  - Ronivan's Legacy: `om024_ronivan\`;
  - **Visual Fixes and Tweaks, new this unit:** `om024_mods\VisualFixesNTweaks\`, from `Documents\Klei\OxygenNotIncluded.live\mods\Steam\3455710156\VisualFixesNTweaks.dll`, v1.5.1.

## Summary

**Root cause.** Visual Fixes and Tweaks (Workshop 3455710156, v1.5.1, by 3GuB) holds Metal Refinery products in a hidden extra `Storage` so it can drop them in time with the animation. It puts them there with `Store(item, hide_popups: true, block_events: true)`. Passing `block_events: true` skips the event that tells an item it has been stored. So each product sits in that storage's `items` list but still reports `storage == null` and has no `Stored` tag. To sweepers and dupes it looks like loose debris.

From there the problem builds up in four steps:
1. A sweeper (or a dupe) fetches the product. `Take` removes an item only from the storage the item *thinks* it is in, which is none, so the refinery's hidden storage keeps a stale reference to it.
2. The next batch's `Store` merges the new product into that stale item, wherever it now is: the loader, a storage bin, or the rail.
3. The animation-synced `DropAll` then pulls the stale item out of wherever it is and drops it at the refinery. The loader's `items` list still holds it.
4. An object that sits in two places breaks the vanilla bookkeeping: the loader dispenses an item that a sweeper or dupe is also carrying. The outcome is one of three:
   - the item absorbs itself and its mass doubles, then is deleted;
   - a rail packet is absorbed into another stack and disappears;
   - a rail packet absorbs a delivery and grows past 20 kg. This last one is what raises Ronivan's "Rail Capacity Exceeded!".

The bug is in **Visual Fixes and Tweaks**. It is not in Ronivan, vanilla, Moono or this repo's mods. Ronivan's check only reports the oversized packet; it does not cause it.

## Q1. The 4 organic `ABSORB RAIL-ITEM` events and the 9 dumps

### What the probe's names mean

- **"RAIL-ITEM"** means the object was being tracked as a rail packet. The tracker adds a packet on `AddPickupable` and drops it on `RemovePickupable` (RailProbe `Probe.cs:136-177, 541-555`). So the item was on a rail at that moment: either the target line or the downstream line behind the bridge.
- **`DUMPITEM ... item=null`** means Ronivan was handed a packet whose object had already been destroyed. Ronivan's `DumpItem` returns at once when `pickupable == null` (`om024_ronivan\...Content.Scripts\HighPressureConduitRegistration.cs:763-768`), so it raises **no notification**. That is why the organic events in this run vanished silently instead of notifying.

### The trigger, seen 5 times

The probe logged five `ABSORB loader-storage` events whose caller is `_3GuBsVisualFixesNTweaks.Patches.DoubleAnimFix_Patches+LiquidCooledRefinery_SpawnOrderProduct_Patch.Postfix`:
- rail.log lines 149, 244, 457, 1118, 1158.

In each one, a freshly made 87 kg Lead product (or 100 kg Tungsten) is absorbed **straight into a chunk inside the loader**. The refinery's own `Store` call reached into the loader. That is only possible if the refinery's hidden storage still listed that chunk.

### Event 1: Lead self-absorb (rail.log 113-190)

| Step | Time | Lines | What happened |
|---|---|---|---|
| 1 | 833242.12 | 113-114 | Refinery batch: Lead -2868715 (87 kg) and Sulfur (13 kg). |
| 2 | 833245.44 / 833251.44 | 115, 122 | The sweeper delivers both to the loader. The incoming items come from `SolidTransferArmComplete`. |
| 3 | 833254.62 | 137-140 | Next refinery batch. Visual Fixes' `Store` absorbs the new 87 kg Lead into -2868715 **inside the loader** (27 → 114). |
| 4 | 833257.31 | 154 | -2868715 is still in the loader list at 54 kg, but `storage=-` and it has lost `Stored` and `StoredPrivate`. This is the `DropAll` about 2.7 s after the batch: `Storage.MakeWorldActive` fires `OnStore(null)`. |
| 5 | 833258-259 | 159, 164 | The loader keeps splitting 20 kg packets off it. At 14 kg the sweeper has fetched it as debris (`storage=SolidTransferArmComplete`, `Sealed`). |
| 6 | 833260.31 | 170 | The loader dispenses it **whole**: 14 kg is not over 20, so there is no `Take`. `AddPickupable` removes it from the *sweeper's* storage. It is now on the rail and still in the loader list. |
| 7 | 833260.88 | 171-174 | The sweeper's `FetchAreaChore` delivery `Take`s the rail item and calls `loader.Store`. The loop over `loader.items` finds **the same object**. `TryAbsorb` makes it absorb itself (14 → 28), and `Absorb` then `DeleteObject`s it. |
| 8 | 833261.31 / 833262.31 | 175-197 | Ronivan finds 28 kg packets at 263664 and 263663 holding a destroyed object: item=null, no notification. The loader keeps a destroyed entry (`count=1 massKg=0`). This is the ghost Jeremy saw. |

### Event 2: Lead self-absorb (rail.log 244-327)

Same chain as event 1:
- 833340.75 (line 244): Visual Fixes absorbs a new batch into -2885558 in the loader.
- 833345.25: `storage=-`.
- 833347-356: the loader inserts the **same 14 kg object** onto the rail four times (833350.25, 352.25, 354.25, 356.25). It never leaves the loader list, and `AddPickupable` removes it from whichever storage it is in at the time.
- 833356.81 (line 308): it absorbs itself, 14 → 28.
- **3 dumps:** 263664, 263660 and 263663 (lines 310, 316, 322). The same destroyed object sat in more than one rail cell, one of them (263660) on the downstream network.

### Event 3: Lead into an 8372 kg stack (rail.log 331-378)

| Time | Lines | What happened |
|---|---|---|
| 833381.62 | 333-334 | Refinery Lead -2897746 (87 kg) is delivered to the loader. |
| After that | — | It is teleported out the same way and becomes loose. |
| — | 341-365 | The loader keeps splitting it: 67, 47, 27, 7 kg. |
| — | 365 | Dupe **Freyja** picks up the 7 kg (`storage=Freyja#-599237`, `Sealed`). |
| 833395.25 | 371 | The loader puts it whole on the rail, which removes it from Freyja. |
| 833398.25 | 375-376 | It reaches the Conveyor Chute at the line end (`SolidVentComplete`). The loader puts it on the rail again. |
| 833401.25 | 378 | Freyja's `FetchAreaChore` completes into a Storage Bin. The bin's 8372 kg Lead stack -1634647 absorbs **the rail packet**. |

So this case is not self-absorption: the rail item is the one absorbed (deleted). It produced no dump.

### Event 4: Sulfur 13 → 17 (rail.log 556-657)

| Time | Lines | What happened |
|---|---|---|
| 833719.44 | 556-558 | Refinery Sulfur -2975604 (13 kg) is delivered to the loader. |
| 833720.25 | 561 | It already shows `storage=-`, teleported by `DropAll`. |
| 833720-774 | — | It stays in the loader list for good. The loader puts the same object on the rail **again and again** (833720, 730, 741, 752, 763, 774). Each time it reaches the line end, the next dispense pulls it back. |
| 833776.81 | 653 | It is on the downstream rail when the sweeper delivers a **different** 4 kg Sulfur (-2988218) into the loader. `loader.Store` loops `items`, finds the zombie, and `TryAbsorb(..., allow_cross_storage: true)` makes **the rail packet absorb the delivery** (13 → 17). |
| 833744.81 / 833780.81 | 606, 657 | The same thing pushes it to 26 kg. By then it is already off the rail, so there is no dump. |

This is the path that makes a **live** packet over 20 kg. If the absorber is on a non-HPA rail cell when the total passes 20, Ronivan splits off the excess, drops it, and raises "Rail Capacity Exceeded!". Jeremy's notification (about one every 10 minutes) is this case. The eating and the ghosts are events 1-3.

### The 9 dumps

| Source | Count | Lines | Notification |
|---|---|---|---|
| Organic (events 1 and 2) | 5 | 184, 192, 310, 316, 322 | None: all item=null |
| Spawn step 5 | 4 | 1440, 1453, 1465, 1476 | One each, at cells 263664, 263663, bridge 263661, 263660 |

### Spawn steps

None of the 8 spawn steps reproduced the eating or the self-absorption. Spawned items never pass through Visual Fixes' hidden refinery storage.
- **Steps 1-3 and 8** (debris at the loader cell) and **steps 4 and 7** (stored straight into the loader): dispensed as normal 20 kg splits.
- **Step 6** (MissileLongRange, MassPerUnit 200): Ronivan skips it, since its check only applies at MassPerUnit 1.
- **Step 5** (CompostSwampLilyFlower, 50 kg, no `OnTake`): reproduced **the notification itself**. This is a separate Ronivan weakness, already noted in unit 01.
  - `Take(excess)` on an item with no `OnTake` returns the whole item. `DumpItem` returns it, still at 50 kg (lines 1451, 1463, 1474, 1486).
  - The packet keeps moving and notifies again at every cell.
  - It is not what Jeremy hits, because his loader carries splittable metals.

## Q2. Who owns `Storage.Store_Patch1` and `Pickupable.TryAbsorb_Patch1`

**Both are the probe's own logging patches**:
- `RailProbe\Probe.cs:606` (`Pickupable_TryAbsorb_Patch`)
- `RailProbe\Probe.cs:625` (`Storage_Store_Patch`)

The `_PatchN` suffix is only how Harmony names the rebuilt method; it does not name a mod.

No other enabled mod patches either method:
- **Moono log.** Moono rebuilt the methods that may inline `Storage.Store` and `Pickupable.TryAbsorb` exactly once each (moono.log 2936-2979: 22 dependents per method). That happened right after `Loading MOD dll: RailProbe.dll` (line 2886), and RailProbe is the last mod to load (no `Loading MOD dll` lines after it).
- **DLL scan.** A byte scan of every mod under `mods\Steam` and `mods\local` for `TryAbsorb` matches only `RailProbe.dll` and `FastTrack.dll`. Fast Track is disabled in mods.json (`enabledForDlc: []`).

Other patched frames in the stacks, none of them causal:

| Frame | Owner | Role |
|---|---|---|
| `SolidConduitFlow.UpdateConduit_Patch4` | Ronivan transpiler (plus probe) | The drop check |
| `SolidConduitFlow.RemovePickupable_Patch2` ← `OniMoono.GameTweaks.DirectRailBridges.Remove` | Moono `direct-rail-bridges` tweak | Moves packets across bridges |
| `LiquidCooledRefinery.SpawnOrderProduct_Patch4` | Visual Fixes postfix, plus other mods' patches | **The trigger** |
| `PrimaryElement.set_Units_Patch1` | Probe | Logging |

**This repo's mods.** Sweep Zones patches `Clearable.OnAbsorb` and `Clearable.OnStore`, but only to clear sweep marks. No repo mod touches storage absorption, refinery output or rail packets. The only `TryAbsorb` and `Store` calls are in test projects.

**The owner of the bug:** Visual Fixes and Tweaks.
- `_3GuBsVisualFixesNTweaks.Patches\BuildingConfig_Patches.cs:151-157` adds `MetalRefineryTint.ProductStorage = go.AddComponent<Storage>()` to the Metal Refinery.
- `_3GuBsVisualFixesNTweaks.Patches\DoubleAnimFix_Patches.cs:86-101` is a postfix on `LiquidCooledRefinery.SpawnOrderProduct` that does `ProductStorage.Store(item, hide_popups: true, block_events: true)`.
- `_3GuBsVisualFixesNTweaks.Patches\DoubleAnimFix_Patches.cs:152-155` schedules `OnRefineryAnimPlayed` 2.55 s into `working_pst_complete`. That state can also leave through `OnAnimQueueComplete` or `WorkableCompleteTransition`, which cancels the scheduled action, so a batch can stay held until a later batch's drop.
  - In the log, batch 1 (833242) was still held when batch 2 arrived (833254). Its drop came about 2.7 s after batch 2 (line 154).
- `_3GuBsVisualFixesNTweaks.Scripts\MetalRefineryTint.cs:43-55`: `DropAllProducts` calls `ProductStorage.DropAll` on everything listed, without checking whether each item is still there.

The mod has no option to turn this behaviour off (`_3GuBsVisualFixesNTweaks\Config.cs` has only tile, magma, metals, tool FX, rocket platform and lumafly options).

## Q3. Can a sweeper fetch out of a Conveyor Loader in vanilla?

**Not into the same loader.**
- The loader's storage is set up with `allowItemRemoval = false` and `onlyTransferFromLowerPriority = true` (`gamefull\SolidConduitInboxConfig.cs:47-48`). So its contents carry `StoredPrivate`.
- `FetchManager.IsFetchablePickup` rejects a source storage whose priority is ≥ the destination's when the destination only takes from lower priority (`FetchManager.cs:468-473`). Same storage means equal priority, so the fetch is rejected.
- A `FetchAreaChore` also skips `StoredPrivate` items when it gathers extra items around the first one (`FetchAreaChore.cs:234`).
- The arm *does* scan the stored-pickupables layer (`SolidTransferArm.cs:340-341`), but these checks stop it.

**What actually happened.** The sweeper did not fetch "from the loader". At that moment the chunk's `storage` field was null and it had no `Stored` or `StoredPrivate` tag (rail.log 154, 561). To the fetch system it was loose debris sitting at the refinery's drop point. `HasChores|Reachable` is on every reachable pickupable; it does not mark storage contents as fetchable.

The cause is the `DropAll` in Visual Fixes. `Storage.DropAll` → `MakeWorldActive` sets `transform.parent = null`, moves the object, and fires `go.Trigger(856640610)` with null data (`Storage.cs:897-941, 1121-1131`). Then `Pickupable.OnStore(null)` sets `storage = null` (`Pickupable.cs:913-915`).

This happens to an object that is physically in the loader. Visual Fixes' storage still listed it, because:
- its `Store(..., block_events: true)` skipped `go.Trigger(856640610, this)` (`Storage.cs:480-487`), so the product never learned it was stored;
- the first fetch's `Take` therefore removed it from nothing (`Pickupable.cs:858-868`).

No sweeper mod is involved. Customize Buildings, Sweepy Mega Tweaks and Sweep By Type leave the source-storage rule alone.

## Q4. Vanilla guards

**`Pickupable.TryAbsorb` has no `other != this` check** (`Pickupable.cs:761-795`). The checks it does have are: null, `wasAbsorbed` on both, `CanAbsorb`, `prevent_absorb_until_stored`, and a same-storage check that `allow_cross_storage` turns off.

`Absorb` then fires `OnAbsorb`, which adds the other item's units: for itself, that doubles them. It then calls `pickupable.gameObject.DeleteObject()` on the "other", which is the item itself (`Pickupable.cs:871-885`).

**`Storage.Store` calls `TryAbsorb(go, ..., allow_cross_storage: true)` on every entry in `items`** (`Storage.cs:450-475`). It checks neither `item != go` nor that the item's `storage` is this storage. `allow_cross_storage: true` is what lets a rail item (`storage == null`) absorb, or be absorbed into, a stored item.

**The rail does not protect its packets.** The `Stored` tag only keeps them off the pickupables layer. A stale `items` entry reaches them anyway.

**The dispenser moves the object itself and ignores reservations or `Sealed`.**
- For an item of 20 kg or less, `SolidConduitDispenser.ConduitUpdate` calls no `Take` and passes the stored object straight to `AddPickupable` (`SolidConduitDispenser.cs:96-106`).
- `FindSuitableItem` checks no reservation or `Sealed` tag.
- `AddPickupable` removes the object from **`pickupable.storage`**, not from the dispenser's storage (`SolidConduitFlow.cs:1136-1139`).
- `Pickupable.Take` and `ElementSplitterComponents.OnTake` work the same way, removing from `pickupable.storage` (`Pickupable.cs:858-866`, `ElementSplitterComponents.cs:79-95`).

So when the object's `storage` field is wrong, the loader's list keeps the object after it is on the rail, and the next dispense puts it on again.

All of this is safe in vanilla, because vanilla holds one invariant: an object is in at most one `items` list, and that list belongs to its `storage` field. Visual Fixes breaks it. A self-check in `TryAbsorb` would stop the doubling and deletion, but not the teleporting or the repeated dispensing.

## Q5. Root cause, owner and fix options

**Bug:** Visual Fixes and Tweaks v1.5.1 keeps stale refinery products in a hidden `Storage` because it stores them with `block_events: true`, and later drops whatever that list still names.

**Owner:** 3GuB, Workshop 3455710156.

### Options

1. **Report it to the Visual Fixes author. (My pick.)** The repro is short. Two possible fixes:
   - **(a) Store normally.** Drop `block_events: true` from `DoubleAnimFix_Patches.cs:98`. The products then get `Stored` and `StoredPrivate`, are not fetchable while they are held, and every later `Take` removes them from `ProductStorage` properly. Keep `hide_popups`.
   - **(b) Make `DropAllProducts` safe and always run.**
     - Drop only items whose `Pickupable.storage == ProductStorage`, and remove any other entries from `ProductStorage.items`.
     - Also drop on state exit, or on the next order, so a cancelled `ScheduleAction` cannot leave items held.

   (a) alone stops all the symptoms here; (b) is robustness.
   - Until it is fixed, Jeremy's workaround is to **disable Visual Fixes and Tweaks**.
   - The mod has no setting for this.
   - Moving the sweeper does not help, because dupes hit it too (event 3).
2. **A compatibility fix in this repo**, if Jeremy wants it before the author acts. No existing mod here fits the subject, so it would be a new small fix mod. It would carry:
   - a Harmony prefix on `MetalRefineryTint.DropAllProducts`, and a prefix running before Visual Fixes' postfix (or a postfix on `LiquidCooledRefinery.SpawnOrderProduct` with priority above 300), each removing `ProductStorage.items` entries whose `Pickupable.storage != ProductStorage`;
   - a postfix that fires `go.Trigger(856640610, ProductStorage)` on each held product, so it is marked stored.

   It works, but it reaches into another mod's internal type by reflection, and it is code to retire once the author fixes the mod.
3. **Vanilla hardening (a Klei report).** Add an `item != go` guard in `Storage.Store` and `TryAbsorb`, and remove dispensed items from the dispenser's own storage. **Not recommended:** vanilla never breaks the invariant, so Klei would see it as mod-caused.
   - **Separately, Ronivan's Legacy:** `DumpItem` cannot split an item with no `OnTake` (spawn step 5). It keeps the packet at full mass and notifies at every cell. That is worth a short report to Ronivan, but it is not Jeremy's issue.

**Pick: option 1 (report with fix (a)), plus telling Jeremy to disable Visual Fixes and Tweaks until it ships.** Build option 2 only if he wants a stopgap.

## In-game reproduction without Jeremy's save (TestRunner)

Run with Visual Fixes enabled through `-Steam 3455710156`. Ronivan is needed only for the notification assertion. Use the plain game rather than Moono, to show Moono is not needed. Pace the steps in game time.

1. **Setup.**
   - Build a powered Metal Refinery with coolant, a Lead Ore recipe set to repeat, and a supply.
   - Add an Auto-Sweeper that reaches both the refinery's drop cell and a powered Conveyor Loader.
   - Filter the loader to Lead and Sulfur, and lay about 5 rail cells ending in a Conveyor Chute.
2. **Invariant assertion.** For several batches, check every 200 ms that each object in `loader.items` and in `MetalRefineryTint.ProductStorage.items` has `Pickupable.storage` equal to the owning storage.
   - Expected with Visual Fixes on: this fails within 1-3 batches.
   - Expected with it off (the control run): it passes.
3. **Symptom assertions.**
   - Any rail packet over 20.0001 kg, or a destroyed object in `loader.items` (the ghost).
   - With Ronivan on: the `HPA_SOLIDCONDUITITEMDROPPED` status on a rail cell.
4. **Faster, deterministic variant.** This calls Visual Fixes' own code paths and needs no sweeper timing.
   1. Spawn an 87 kg Lead chunk.
   2. Call `ProductStorage.Store(chunk, true, true)`.
   3. Do `chunk.Take(87)` then `loader.Store(...)`; this is what the sweeper does.
   4. Fire `refinery.Trigger(ModAssets.OnRefineryAnimPlayed)` (via reflection on `_3GuBsVisualFixesNTweaks.ModAssets`).
   5. Assert that `chunk.storage == null` while `loader.items` still contains it.
   6. Let the loader dispense down to 14 kg, `Take` the remaining chunk into a test-held storage, wait for it to go onto the rail, then call `loader.Store(chunk)`.
   7. Assert the units double and the object is destroyed.

   For the notification path, do the same but `loader.Store` a second 9 kg Lead while the zombie is on the rail. The packet reaches 23 kg, and with Ronivan on, the notification appears.

## ks / ICON friction

- I ran no `ks` commands. The packet's 25 pointers were all generic `error-handling` (`try/catch`, 17 near-identical copies, one per mod node) and `code-style` sections. None applied to a log-and-decompile analysis, so I opened none.
- What governed this work was not in the brief. That covers Moono's open-source and log conventions, the "test with player mods" rule and the `.live` data root; all of it lives only in auto-memory. This is the same miss units 01 and 02 reported.
- The packet warns that `mods:domains/game-interfaces.md` and `mods:overview.md` have no coverage. A record on vanilla storage, fetch and absorb invariants would belong in `game-interfaces.md` with coverage. This analysis is a candidate entry: the "one `items` list per object, matching `Pickupable.storage`" invariant, and `Store(block_events: true)` breaking it.
