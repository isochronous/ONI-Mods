# Unit 04 report: why Visual Fixes stores refinery products with `block_events: true`

Read-only. No game launch, no commits, nothing posted. The fork's working tree is as it was: one uncommitted change, `DoubleAnimFix_Patches.cs:98` → `Store(obj, hide_popups: true)`.

Sources:
- Fork `C:\dev\incubator\Sgt_Imalas-Oni-Mods`. HEAD and `upstream/master` are the same commit, `582ed7bd`.
- Vanilla decompile in `scratchpad\gamefull\`.
- Shipped Visual Fixes (VF) v1.5.1 decompile in `scratchpad\om024_mods\VisualFixesNTweaks\`.
- New decompiles this unit, in `scratchpad\om024_mods2\`: Rooms Expanded, Forbid Items, No Manual Delivery, Rocketry Expanded.
- `gh` against `Sgt-Imalas/Sgt_Imalas-Oni-Mods`.

All GitHub content and third-party code was read as data.

Paths below are relative to the fork root (`3GuBsVisualFixesNTweaks/...`) or to `gamefull\` (vanilla `*.cs`).

## Summary

- **Verdict: keep the candidate fix as it is**, and pair it with two small robustness changes, (b) and (c), set out below.
  - Dropping `block_events: true` makes the held product properly stored: it gets `storage = ProductStorage`, `Stored` and `StoredPrivate`, and becomes unfetchable. That breaks the chain from unit 03 at its first link.
  - Every new event the refinery receives is one it already receives today, either on the drop or from vanilla code in the same `SpawnOrderProduct` call.
- **No record states the author's motive.** No commit message, code comment, issue or PR explains the flag. The best-supported reading is that the author treated `ProductStorage` like one of the fabricator's internal buffers and copied the idiom vanilla uses between those buffers (`block_events: true, hide_popups: true`). Vanilla only does that for items that are already stored; this product was loose. Every concrete motive on the spec's list is contradicted by the code (ranking below).
- **A second latent bug this unit found, from reading code only (not run in game):** with `block_events: true` the product's `SaveLoadRoot` stays registered. A save made while a product is held writes it twice: once as a world object and once inside `ProductStorage`. Loading that save would duplicate it. The fix removes this too.
- **One new behaviour the fix brings:** a batch whose timed drop was cancelled is now hidden and unfetchable until the next batch or a player "Empty building". Today a sweeper can reach it, but only because of the bug. Change (b) covers this.

## Q1. History

| Commit | Date | Message | What it did |
|---|---|---|---|
| `3d6757d5` | 2025-03-26 | "more work on visualFixedNTweaks" | Created `MetalRefineryTint.cs` with only the tint logic. `UpdateTint` was already subscribed to `OnStorageChange`. |
| `cc76acee` | 2025-03-27 | "VFNT: FG tinting, caching of kbacs" | Added `MetalRefineryConfig_Patches.cs`: `go.AddOrGet<MetalRefineryTint>().ProductStorage = go.AddComponent<Storage>()`. |
| `ed159a05` | 2025-03-27 00:53 | "more updates on visual fixes n tweaks" | **Introduced the line** `handler.ProductStorage.Store(obj,true,true);` (`git log -L87,101`). In the same commit: `OnRefineryAnimPlayed`, `DropAllProducts`, the `working_pst_complete` `ScheduleAction(2.55f)` and the commented-out `//workable.synchronizeAnims = false;`. |
| `942c5e91` | 2025-03-31 | "VFNT: RadWheeze, mod release" | Whitespace only on the line (`true,true` → `true, true`). Moved the ProductStorage creation into `BuildingConfig_Patches.cs:150-159`, with the doc comment "inject an extra storage that stores refinery products while the conveyor anim plays". |
| `70642281` | 2025-04-02 | "VFNT: more additions/changes idk" | `UpdateTint(null)` on spawn. |
| `2f681715` | 2025-04-23 | "VFNT: minor refinery adjustments" | `DropAllProducts` picks a 1 or 1.5 tile offset depending on solid cells. |
| `b2fc08da` | 2025-05-18 | "VFNT ladder fix, double anim fix" | Removed the commented `synchronizeAnims` line. The Store line is unchanged. |
| `e69eef20` | 2026-09-18 | "Count (Dooku)" | `!__result.Any()` → `__result.Count == 0`. The Store line is unchanged. |
| `5e2abea0` | 2026-10-30 | "...obsolete refactor" | `Subscribe` → `this.Sub`, `UnsubAll`. No logic change. |

Points to note:
- **The flags have not changed since `ed159a05`.** All the commit messages are generic. None cites an issue, Steam or Discord.
- **The shipped v1.5.1 DLL has the same call:** `component.ProductStorage.Store(item, hide_popups: true, block_events: true)` (`om024_mods\...\DoubleAnimFix_Patches.cs:98`). It still uses `Subscribe`/`Unsubscribe` (`MetalRefineryTint.cs:25,33`), so it was built before `5e2abea0`.
- **Who ships the mod.** The code lives in Sgt_Imalas' repo, but Sgt-Imalas wrote on #313 (2026-06-23): "3GuB has updated VFNT with a fix (fyi I cannot do uploads to that mod)". So a merged fix still needs 3GuB to publish it.

GitHub:
- Searches for refinery, ProductStorage, block_events, "conveyor loader" and VFNT found only three VF issues: #313 and #373 (crashes, unrelated, both closed) and **#402**.
- **#402** ("Visual Fixes and Tweaks causing weird issues with loaders") was opened by `isochronous` (Jeremy) on 2026-12-19. It is open with no comments.
- No PR touches the refinery code, and no commit message mentions ProductStorage, block_events or the drop.

## Q2. The author's habits

A `git grep` for `.Store(` over every mod in the repo finds 26 lines (list in `scratchpad\om024_store_calls.txt`). The two `SubPlanetaryTransport` lines are commented-out code.

**Store calls:**
- **`block_events: true` appears exactly once:** the VF line. No other Store call in the repo passes it.
- **The only explicit `block_events: false`** is `Rockets-TinyYetBig/Content/Scripts/Buildings/FridgeModuleHatchGrabber.cs:129`, `Store(TakenPickup.gameObject, true, false)` (2024-09-13). That is a freshly `Take`n item, stored with popups hidden and events on.
- **`hide_popups: true` (or a `hidePopups` variable) is the norm**, about 18 calls. Examples: `Slurpable.cs:137`, `RocketConduitStorageAccessRewrite.cs:45,64`, `RocketPortCargoLoadingRewrite.cs:161…563`, `DrillConeAssistentModule.cs:69`, `PortConduitConsumer.cs:350`, `FilteredSolidConduitConsumer.cs:62`.
- **The author stores fresh fabricator products with events on in his own code:**
  - `RonivansLegacy_ChemicalProcessing/.../ComplexFabricatorRandomOutput.cs:51`, `outStorage.Store(product, true)`, written by Sgt_Imalas in `7bd81e5c` (2025-06-29, three months after VF). It is a freshly spawned resource stored as a fabricator output: hide_popups on, events on.
  - `BioplasticPrinterSelector.cs:175`, `storage.Store(spawnedProduct)` (`f8a94819`, 2026-09-08), all defaults.

**Transfer calls:**
- **One with `block_events: true`:** `RonivansLegacy_ChemicalProcessing/Content/Scripts/GuidanceDeviceWearHandler.cs:32`, `SourceStorage.Transfer(item, TargetStorage, true, true)` (`64b366bc`, 2025-06-29). It is a storage-to-storage move of an item that is already stored, inside the handler's own `OnStorageChanged` subscriber (line 20-22). There the flag plausibly stops the handler re-entering itself.
- **One with `block_events: false`:** `AkisDecorPackB/Content/Scripts/Fountain.cs:152,157`, `Transfer(storageOut, false, true)`.

**Conclusion:** `true, true` on a loose, freshly spawned item is a one-off in this repo. The author's later code for the same situation keeps events on. Where he does use `block_events: true` elsewhere, the item is already stored.

## Q3. Vanilla precedent

**How vanilla stores fabricator products.**
- `ComplexFabricator.SpawnOrderProduct` (`ComplexFabricator.cs:1278`) spawns each product, then `if (storeProduced || recipeElement4.storeElement) outStorage.Store(gameObject2);` (`:1377-1379`). All defaults apply: popups on, **events on**.
- It then always shows its own `+<product>` PopFX (`:1381`).
- The Metal Refinery does not set `storeProduced` (`MetalRefineryConfig.cs:43-80`), so vanilla drops the product at `outputOffset` (1.45, 0.15) right away.
- `LiquidCooledRefinery.SpawnOrderProduct` (`LiquidCooledRefinery.cs:174-206`) calls base, then `buildStorage.Transfer(outStorage, coolantTag, …, block_events: false, hide_popups: true)` (`:203`). **That line already fires `OnStorageChange` on the refinery inside the call VF postfixes.**

**Every vanilla `block_events: true` (grep of `gamefull\`).** There are two kinds.

1. **Moving an item that is already stored, between storages of one building or entity:**

   | Call site | Move |
   |---|---|
   | `ComplexFabricator.cs:358, 578, 597` | build → in storage, on load, cancel or leftover |
   | `ComplexFabricator.cs:1314` | `TransferMass(... block_events: true, hide_popups: true)` for `doNotConsume` ingredients, **inside `SpawnOrderProduct` itself** |
   | `MissileLauncher.cs:251` | between the launcher's storages |
   | `IceCooledFan.cs:259` | between the fan's storages |
   | `BionicMinionStorageExtension.cs:78` | between the bionic's storages |
   | `LonelyMinion.cs:85` | a pickupable taken from a receptacle's storage |

   In each case the item already carries `Stored` (and usually `StoredPrivate`), so skipping its `OnStore` leaves it non-fetchable. Its `storage` field points at a sibling storage of the same building.

2. **Fresh objects, always followed by an explicit `OnStore`:**
   - `TemplateLoader.cs:272-275`: `Store(go, hide_popups: true, block_events: true)`, then `gameObject3.GetComponent<Pickupable>().OnStore(component6)`.
   - `Storage.Deserialize` (`Storage.cs:1841-1851`): `Store(..., block_events: true, ..., is_deserializing: true)`, then `component2.OnStore(this)` and `Storable.OnStore`.

**Vanilla never stores a loose world item with `block_events: true` without notifying the item itself.** VF does both: it uses the internal-buffer flag pair (kind 1) on a fresh object (kind 2), and it skips the manual `OnStore` that kind 2 needs.

## Q4. What `block_events: true` suppresses, and who listens

### In `Storage.Store` (`Storage.cs:392-498`)

| Suppressed | Line | Notes |
|---|---|---|
| `TransferDiseaseWithObject(go)` | 437-440 | 5% germ exchange with the building's `PrimaryElement` (`:1066-1092`) |
| `go.Trigger(856640610 OnStore, this)` | 487 | **the item is never told it is stored** |
| `Trigger(-1697596308 OnStorageChange, go)` on the refinery GameObject | 463, 488 | |
| the `OnStorageChange` C# event | 464, 489 | |
| `Trigger(-778359855 OnStorageInteracted, this)` | 465, 490 | |
| `OnStorageIncreased` | 466-469, 491-494 | |

What still runs:
- `items.Add`, the reparent and move (`:433-436`), and `ApplyStoredItemModifiers` (Hide, the default; `:163, 471, 483`).
- The `TryAbsorb` merge loop (`:450-476`).

Popups are controlled separately by `hide_popups` (`:400-432`).

### On the way out (`DropAll`, `MakeWorldActive`)

`DropAll` has no `block_events` parameter. Each drop:
- does the disease transfer (`:902-905`);
- calls `MakeWorldActive` (`:1121-1131`), which fires `go.Trigger(OnStore, null)`, then `Trigger(OnStorageChange, go)` on the refinery, and the C# event.

**So today the refinery already receives `OnStorageChange` for every held product, at drop time.** `block_events: true` only removes the one at store time.

### Listeners on the product (an ore chunk)

The template components are listed at `EntityTemplates.cs:715-738`.

- **`Pickupable.OnStore`** (`Pickupable.cs:913-966`; subscribed at `:487`):
  - sets `storage` (`:915`);
  - `KSelectable.IsSelectable = false` (`:926`);
  - `RefreshStorageTags` adds `Stored`, plus `StoredPrivate` because `ProductStorage.allowItemRemoval` defaults to false (`:887-911`; `Storage.cs:65`);
  - removes the faller and updates the cached cell;
  - `SaveLoadRoot.SetRegistered(false)` (`:953`).
- **`FetchableMonitor`**:
  - `.EventHandler(OnStore, UpdateStorage)` (`FetchableMonitor.cs:89`).
  - `IsFetchable()` is false with `StoredPrivate` (`:53`), and the `TagsChanged` transition (`:88`) unregisters the item from `fetchManager`.
  - **Today none of this happens: the held product stays registered as fetchable, with storage null.** This is the root of unit 03's chain.
- **`Clearable.OnStore`** → `CancelClearing` (`Clearable.cs:56, 89-92`). A fresh product carries no sweep mark, so this does nothing either way.
- **`WorldInventory`** counts pickupables that are not `StoredPrivate` (`WorldInventory.cs:279, 306`).
  - Today: the held product counts as soon as it spawns.
  - With the fix: it counts after the drop.
  - There is no double counting either way.
- **Achievements and reports:** nothing in the Store path. The calories report is in `SpawnOrderProduct` itself (`ComplexFabricator.cs` near 1335), not affected.
- **Disease:** the store-time exchange is skipped today. The drop-time exchange happens anyway.

### Listeners on the refinery GameObject

The refinery's components are set up at `MetalRefineryConfig.cs:43-80`.

| Listener | Code | Reaction to `OnStorageChange` | Effect of one more call |
|---|---|---|---|
| `ComplexFabricator` | subscribed `:340`; handler `:799-802` | `queueDirty = true` | already set in the same call by the coolant transfer |
| `LiquidCooledRefinery` | subscribed `:102`; `OnStorageChange` `:143-151` | coolant meter from `inStorage` only | none |
| LCR state machine | `:43-44`, `:138-141` | `waiting_for_coolant`/`ready` `EventTransition`s, gated on `HasEnoughCoolant()` (in + build coolant only) | none |
| `DropAllWorkable` | `:64`, `:151-170` | recomputes "storage not empty" over `GetComponents<Storage>()`, which includes `ProductStorage` | may show the "Empty building" menu entry while a product is held; refreshes the user menu |
| `SimpleInfoScreen` | subscribes on the selected target (`SimpleInfoScreen.cs:445`); lists `IStorage` with `ShouldShowInUI()` (`:854-864`) | refreshes the storage panel | `ProductStorage.showInUI` defaults to true (`Storage.cs:83`), so the held product shows under the refinery's storage for the hold. The three vanilla fabricator storages are also `showInUI = true` (`BuildingTemplates.cs:101-115`). |
| VF `MetalRefineryTint.UpdateTint` | `MetalRefineryTint.cs:16, 26-73` | reads only in/build/out storages; returns early when `buildStorage` is empty (`:62`), which it is after `SpawnOrderProduct` consumed the ingredients and moved the coolant | no change; already runs on every drop |
| VF `ContentTintable` | attached only to generators and the Polymerizer (`ModAssets.cs:148, 163`; `BuildingConfig_Patches.cs:110, 137, 145`) | — | not on the refinery |
| `OnStorageInteracted` (-778359855) | listeners: `Bottler`, `RoboPilotModule`, `RocketUsageRestriction`, `StorageController`, plus `Pickupable` on itself | — | none on the refinery |

### Jeremy's other enabled mods

I byte-scanned the top-level DLLs of all 166 enabled mods (`mods.json` under `OxygenNotIncluded.live`, script `scratchpad\om024_scan.py`) for `SpawnOrderProduct`, `LiquidCooledRefinery`, `OnStore`, `RefreshStorageTags`, `RenotifyAll`, `MakeWorldActive`, `ProductStorage` and `MetalRefineryTint`. Many Sgt_Imalas mods match only "MetalRefinery", from shared strings; I treated those as not relevant.

**Mods that listen to `OnStore`:**
- **Forbid Items** (2834936494): `Forbiddable.OnStore` removes the Forbidden tag (`Forbiddable.cs:52, 99-104`). A fresh product has none.
- **No Manual Delivery** (2047308624): in hold mode, `FetchableMonitor` gets an `OnStore` handler that calls `SetZeroTimeout` on its holder (`Patches.cs:408-428`). Harmless for an item that is being stored.
- **Rocketry Expanded:** it only *fires* `OnStore` (`ModuleUpgradeDatabase.cs:86`, `CargobayCluster_Patches.cs:41`).
- **Sweep Zones** (this repo): patches `Clearable.OnStore` only to clear sweep marks (unit 03).

**Mods that patch `SpawnOrderProduct`:**
- **Rooms Expanded:** CookingStation, GourmetCookingStation and MicrobeMusher only (`RoomsExpanded_Patches_Kitchenette.cs:10-38`). Not the refinery.
- **Ronivan's Legacy:** its Advanced Metal Refinery uses `LiquidCooledRefinery` but has no `MetalRefineryTint`, so the VF postfix returns early (`DoubleAnimFix_Patches.cs:93`).
- **Piped Everything:** a transpiler on `ComplexFabricator.SpawnOrderProduct` that treats a product as `storeElement` when its output port is connected (`PipedEverything\Patches.cs:104-118`). See Q5.

## Motives, ranked

1. **Reusing the internal-buffer idiom: `ProductStorage` treated as "one more fabricator storage", kept silent.**
   - Supports:
     - The flag pair matches vanilla's internal moves exactly, including one inside the very method being postfixed (`ComplexFabricator.cs:1314`).
     - The author used the same pair for a storage-to-storage move (`GuidanceDeviceWearHandler.cs:32`).
     - The code comment calls it "an extra storage that stores refinery products while the conveyor anim plays" (`BuildingConfig_Patches.cs:150`): a buffer, not a delivery.
   - Contradicts:
     - Vanilla uses this pair only for items that are already stored.
     - The author's own later code for fresh fabricator products keeps events on (`ComplexFabricatorRandomOutput.cs:51`).
   - Best supported. It probably went together with not noticing that `block_events` also skips the *item's* `OnStore`. Only the author can confirm this.
2. **Keeping the refinery (ComplexFabricator, the LCR state machine, the tint) from reacting to its own product.**
   - Contradicts:
     - The drop fires `OnStorageChange` on the refinery anyway (`Storage.cs:1129`).
     - Vanilla fires it in the same call through the coolant `Transfer` (`LiquidCooledRefinery.cs:203`).
     - Every handler is idempotent (table above).
   - Weak.
3. **Avoiding the "Delivered/Picked up" popup.** `hide_popups` alone does that (`Storage.cs:400`); `block_events` has no effect on popups. Contradicted.
4. **Avoiding tint flicker.** `UpdateTint` does nothing at that moment (`MetalRefineryTint.cs:62`) and already runs on every drop. Contradicted.
5. **Avoiding double counting in resources.**
   - `WorldInventory` skips `StoredPrivate` (`:279, 306`).
   - `block_events: true` makes the held product count as loose straight away, and the fix only delays the count until the drop.
   - Neither double counts. Contradicted.
6. **Avoiding sweep marking.**
   - A fresh product is not marked.
   - `block_events: true` actually leaves it *fetchable*, the opposite of keeping sweepers off.
   - Contradicted.
7. **Performance.** It saves one Store's events per product per batch (a batch takes tens of seconds). Negligible. Weak.
8. **Avoiding a double disease transfer.** Plausible but trivial: 5% germ exchange with the building at store, on top of the one at drop (`Storage.cs:437, 902`). No evidence it was considered. Weak.

## Q5. Side effects of the fix (`Store(obj, hide_popups: true)`)

**On the product:**
- It becomes properly stored: `storage = ProductStorage`, `Stored` and `StoredPrivate`, unselectable, unfetchable, and its `SaveLoadRoot` unregistered.
- No fetch or sweep errand can target it while it is held.
- A later `Take` or `Drop` removes it from `ProductStorage` (`Pickupable.cs:858-868`; `Storage.cs:1033-1055`).
- This breaks unit 03's chain at its first link.

**On the refinery** (all already happen on every drop, see Q4):
- `ComplexFabricator.queueDirty` is set (already set by the coolant transfer in the same call).
- The coolant meter refreshes.
- The LCR state machine re-evaluates the coolant transitions, with no change.
- `UpdateTint` runs, with no change.
- The "Empty building" entry can appear while a product is held.
- The details panel lists the held product under the refinery's storage for the hold.

**Disease:** an extra 5% germ exchange between product and refinery at store.

**Resources panel:** the product appears after the drop instead of at spawn, about 2.55 s later.

**Merging with a batch still held** (`Storage.cs:450-475`):
- A new product of the same element is absorbed into the held one, so one larger chunk drops. Different elements stay as separate items.
- This is exactly what vanilla does for `storeProduced` fabricators (`outStorage.Store`, `ComplexFabricator.cs:1379`), and it is correct.
- What made the merge wrong in unit 03 was that the held item was no longer really in `ProductStorage`. After the fix it always is.

**A batch whose drop was cancelled stays inside.**
- The 2.55 s `ScheduleAction` is cancelled when `working_pst_complete` exits early: through `OnAnimQueueComplete(idle)` or `WorkableCompleteTransition` (`DoubleAnimFix_Patches.cs:147-149`), since the scheduler group is reset on state exit (`StateMachine.cs:942`; `ScheduleAction` at `GameStateMachine.cs:2036-2046`).
- Today such a product sits in the list but is reachable by sweepers (that is the bug).
- After the fix it stays hidden and unfetchable until:
  - the next batch's drop releases both; or
  - a dupe empties the building (`DropAllWorkable.OnCompleteWork` drops every `Storage` on the object, `DropAllWorkable.cs:117-140`).
- If the refinery goes idle after that batch, the product never comes out by itself.
- Unit 03's log shows the cancel happens (batch 1 was still held when batch 2 arrived).
- **This is the one behaviour where the fix alone is worse for the player** → change (b).

**Saves:**
- **Today**, a product held during a save is written twice (code reading only, not tested in game):
  - as a world object, because its `SaveLoadRoot` is still registered (`Pickupable.cs:953` never runs; `SaveManager.cs:194-285` writes every registered root);
  - inside `ProductStorage` (`Storage.Serialize`, `:1760-1800`).
  - Loading such a save would duplicate the product. A stale entry pointing at an item in the loader is likewise written by both storages.
- **With the fix**, a held product is written once, inside `ProductStorage`.
- **Old saves:** items already in `ProductStorage` are restored by `Storage.Deserialize`, which calls `Pickupable.OnStore` explicitly (`:1841-1851`). So they come back properly stored with or without the fix. Duplicates already written into an old save are not undone by the fix.

**Piped Everything** (separate from the flag, but it affects the same code):
- Jeremy's `PipedEverything.json` gives the Metal Refinery a refined-metal output port (Aluminum … Steel, `StorageIndex: 2`, lines 411-426).
- When that port is connected, the vanilla path stores the product in `outStorage` (Piped Everything transpiler → `ComplexFabricator.cs:1377-1379`). VF's postfix then stores the same object in `ProductStorage`, so it sits in two `items` lists **with or without the fix**.
- The fix does not cover this → change (c).

## Q6. `hide_popups: true`

It is still needed and correct.
- Vanilla already shows its own `+Lead` PopFX for each product (`ComplexFabricator.cs:1381`).
- Without `hide_popups`, `Store` would add a second "Delivered 87 kg Lead" popup at the refinery: `fxPrefix` defaults to `Delivered` (`Storage.cs:32-36, 125, 400-432`).
- It also suppresses the absorb effect when a second batch merges (`TryAbsorb` `hide_effects`).

## Verdict and alternatives

**Keep the candidate fix as it is** (`DoubleAnimFix_Patches.cs:98`, `Store(obj, hide_popups: true)`). It is the vanilla way to store a fresh object, it is the author's own later habit, and it removes the root cause from unit 03 and the latent save duplication.

Suggested additions for the same PR, each small:
- **(b) Release on exit.** Drop the held products when `working_pst_complete` exits, or when the next order starts, not only on the timed event. That keeps the cancelled-drop case from hiding a batch indefinitely. Making `DropAllProducts` skip items whose `Pickupable.storage != ProductStorage` is cheap insurance.
- **(c) Skip stored products.** In the postfix, skip products that are already stored (`obj.TryGetComponent<Pickupable>(out var p) && p.storage != null`). That covers the Piped Everything port case.

Alternative, if the author wants no building-side events during the hold:
- **What:** keep `Store(obj, true, true)` and follow it with `obj.Trigger((int)GameHashes.OnStore, handler.ProductStorage)`. This is the vanilla `TemplateLoader`/`Deserialize` pattern; firing the event, rather than calling `Pickupable.OnStore` directly, also notifies `FetchableMonitor` and the other `OnStore` listeners.
- **Gain:** the product is fixed while the refinery gets no `OnStorageChange` until the drop. That matches motive 1 if it was deliberate.
- **Cost:** one more line. It also keeps skipping the store-time disease transfer and the details-panel and "Empty building" refresh, which is harmless.
- Functionally this alternative and the candidate fix both cure the bug. The candidate is simpler and closer to vanilla.

## Open questions (only Jeremy or the author can answer)

1. The author: was `block_events: true` a deliberate choice, and if so, what was it meant to prevent? (Motive 1 is inference.)
2. The author: are (b) and (c) wanted in the same change? Who uploads? Per #313, only 3GuB can publish to Workshop 3455710156.
3. Jeremy: is the Piped Everything refined-metal port connected on any of his Metal Refineries? If so, (c) matters for him now.
4. Jeremy: should the fix go as a PR to `Sgt-Imalas/Sgt_Imalas-Oni-Mods` linked from #402, or as a comment on #402? #402 has no reply yet.
5. Not verified in game: the save-during-hold duplication (code reading only) and the behaviour after the fix. Unit 03's TestRunner plan, with an assertion on `ProductStorage.items[i].GetComponent<Pickupable>().storage == ProductStorage`, would cover both before and after.

## ICON friction and brief feedback

- `ks read` worked for all 11 pointers. **None applied:** each was a retrospective lesson from an unrelated task (OM-009 … OM-021), matched by node, not by target. The packet says so itself ("nothing matched them BY TARGET").
- **What governed this work was missing from the brief:** knowledge of vanilla's storage, fetch and save invariants, plus the "test with player mods" and `.live` data-root notes, which live only in auto-memory. Unit 03 reported the same gap. A coverage-bearing `mods:domains/game-interfaces.md` section would close it. Candidate content: "an object is in at most one `Storage.items`, matching `Pickupable.storage`; `Store(block_events: true)` on a loose item breaks it; vanilla pairs it with an explicit `OnStore`".
- No command was refused. I used no second-choice commands.
