---
doc_id: doc-0872ae852171
description: "What the game assumes about stored items (one holder per object, Pickupable.storage and the Stored tag), how Storage.Store's block_events flag breaks that for a fresh object, and the symptoms when it breaks"
applies_to:
  - "mods/**/src/**/*.cs"
---
# Storing items: the game's invariants

## One holder per object
**Id:** blk-2363795bc752

The game assumes an item is listed in at most one `Storage.items` list, and that the item knows it: `Pickupable.storage` names that storage and the item carries `GameTags.Stored` (and `StoredPrivate` for a storage that does not allow removal). Fetching, sweeping, saving and merging all rely on it:

- `FetchManager.IsFetchablePickup` and `FetchableMonitor` treat an item with no `storage` and no Stored tag as loose debris, so sweepers and Duplicants carry it off.
- `Pickupable.Take` and `SolidConduitFlow.AddPickupable` remove the item from `pickupable.storage`, not from the storage that asked.
- `Storage.Store` merges an incoming item into every matching entry of its own `items` list (`TryAbsorb(..., allow_cross_storage: true)`), with no check that the entry is really still held, nor that it is not the incoming item itself.
- An item that is not told it was stored stays registered for saving as a world object, so a save while it is held writes it twice.

## block_events on a fresh object
**Id:** blk-5bc4246506a0

`Storage.Store(go, hide_popups, block_events, ...)` with `block_events: true` skips `go.Trigger(OnStore, storage)` as well as the storage's own change events. The item is then listed but never learns it is stored. The game passes `block_events: true` only when moving an item that is already stored between a building's own storages (`ComplexFabricator.SpawnOrderProduct`, `buildStorage.TransferMass(outStorage, ..., block_events: true, hide_popups: true)`); for a freshly spawned object it either stores with events or follows with an explicit `OnStore` trigger (`TemplateLoader`).

So a mod storing a fresh item keeps `block_events` false. `hide_popups: true` is the flag for suppressing the floating text.

## What it looks like when broken
**Id:** blk-a040146b4cec

Found in OM-024 (Visual Fixes and Tweaks 1.5.1 holding Metal Refinery batches in a hidden storage with `block_events: true`): sweepers deliver the held batch to a Conveyor Loader; the next batch merges into it there; the mod's later `DropAll` pulls it out of the loader while the loader still lists it. One object then has two holders, and the results look unrelated:

- items put in a loader vanish and the loader shows a 0 kg entry (the item merged into itself and was deleted);
- a Storage Bin stack jumps by a whole batch;
- a rail packet absorbs another delivery and goes over 20 kg, which Ronivan's Legacy reports as "Rail Capacity Exceeded!".

A trace of `Storage.Store`, `Pickupable.TryAbsorb` and the rail's `AddPickupable`/`RemovePickupable` with object ids shows it at once: the same id listed by two holders, or absorbing itself.
