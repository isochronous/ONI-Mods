# Unit 02 review report: Sweep Zones support for Forbid Items

Reviewed `git diff origin/main` in C:\dev\ONI-Mods-OM-025 (CHANGELOG.md, README.md, publish/workshop-description.txt,
Mod.cs, ZoneStore.cs) plus the untracked `ForbidItems.cs` and `SweepZones.Tests/Forbidding.cs`. Checked against
`Patches.cs`, vanilla `gamefull/Clearable.cs`, `gamefull/KMod/Manager.cs` / `DLLLoader.cs` / `Mod.cs`, and Forbid
Items' decompiled `Forbiddable.cs` / `ForbidItemsPatches.cs` (read as data only).

Verdict: no critical or moderate findings. Two minor findings, both in the test file. Fixing them is optional.

## Findings

### Minor

1. **Test property name hides the production class** (Pass 4). `mods/sweep-zones/src/SweepZones.Tests/Forbidding.cs:20`:
   `private static bool ForbidItems => Forbiddable != null;` sits in namespace `SweepZones.Tests`. Inside this class
   it hides `SweepZones.ForbidItems`, the production class the test is about, so `ForbidItems` means a bool on
   lines 38 and 70 and a class everywhere else. Expected fix: rename it to `ForbidItemsLoaded` (or something like it).

2. **Unchecked reflection lookup in the test helper** (Pass 1/4, error-handling "Check what you patch").
   `Forbidding.cs:32`: `AccessTools.Method(Forbiddable, method).Invoke(...)`. If Forbid Items renames `Forbid` or `Reclaim`,
   the test fails with a NullReferenceException instead of saying what is missing. Expected fix: put the lookup in a local
   and `t.Assert.True(m != null, "Forbid Items has Forbiddable." + method)` before invoking it, the same way line 31
   already checks the component.

### Observations (no fix expected)

- Inside a sweep zone, a player who sweeps a forbidden item by hand (vanilla Sweep tool or the item's button) has
  that mark removed by the zone within about a second. This is what Jeremy agreed ("a forbidden item found still
  marked is unmarked"), and Forbid Items' `ChoreConsumer.CanReach` patch already makes the item unreachable, so the
  order could never be done anyway. I am only noting it because a player can see it happen.
- `ForbidItems.cs:17` and `Forbidding.cs:16` each create their own `new Tag("Forbidden")`. That is fine: the test is
  meant to check the real tag name independently.

## Review focus: what was checked

- **Can the zone's `CancelClearing` add `PlayerCancelled`?** No. `PlayerCancelled` is added only in
  `Clearable_OnCancel_Patch` (Patches.cs:67-93, on the `OnCancel` event handler) and `Clearable_OnClickCancel_Patch`
  (Patches.cs:96-109, on the button). Neither is on `Clearable.CancelClearing` (Clearable.cs:105), which the zone calls
  directly, so no event is raised. The test checks this explicitly (Forbidding.cs:59).
- **Move To / merge / pickup / MarkForClear patches.**
  - `Movable_MarkForMove_Patch` is not involved.
  - `Clearable_MarkForClear_Patch` only removes `PlayerCancelled`, and only when the item ends up marked.
  - Merge: vanilla `Clearable.OnAbsorb` (Clearable.cs:169-180) marks the pile if the merged debris was marked.
    Forbid Items' `Forbiddable.OnAbsorb` makes the pile forbidden if the merged debris was forbidden. The zone's
    unmark branch then corrects a forbidden-and-marked pile on its next pass. The `PlayerCancelled` removal in
    `Clearable_OnAbsorb_Patch` is unaffected.
  - Pickup/store: vanilla `OnStore` cancels the sweep and Forbid Items' `OnStore` drops the tag. Stored items are
    not on the Pickupables grid layer, so the zone pass never sees them.
- **Does the skip come before the other checks?** Yes. `ZoneStore.cs:202-209` runs before the
  BaseMinion/Garbage/PlayerCancelled skip, so a forbidden item is never marked or re-prioritised. The unmark is guarded
  by `HasTag(GameTags.Garbage)` and a null check on `Clearable`, and `CancelClearing` itself returns early when the
  item is not marked. A forbidden item that was player-cancelled stays player-cancelled after Reclaim, so the zone
  still leaves it alone. That respects the player's cancel. The check is cheap: a bool plus one tag lookup, ahead of
  the existing ones.
- **Soft dependency.** There is no compile-time reference to Forbid Items. `Mod.cs:35-39` calls `ForbidItems.Detect`
  from `OnAllModsLoaded`. With Forbid Items absent, `Enabled` stays false, `IsForbidden` returns false straight away,
  and the pass behaves exactly as before. `NoForbidItems` tests this case with a fake `Forbidden` tag.
- **`IsEnabledForActiveDlc`.** It is needed. `Manager.cs:686-691` passes `mods.AsReadOnly()`, which is every installed
  mod, not just the enabled ones. Detection matches the existing `storage-pod-redux` `ModDetection.IsEnabled` pattern.
  `Detect` resets `Enabled` before it scans.
- **Do the tests exercise the behaviour?** `ForbiddenLeftAlone` follows the agreed behaviour step by step:
  1. The zone marks the debris.
  2. Forbid Items' own `Forbid()` unmarks it.
  3. The debris stays unmarked across three passes. This tests the skip.
  4. A code `MarkForClear` while forbidden is undone by the zone and does not add `PlayerCancelled`. This tests the
     unmark branch and the review-focus question.
  5. After `Reclaim()` the zone marks the debris again at the zone's priority.

  Both runs (with and without Forbid Items) are recorded as passing in plan.md:42-44 on the stock runtime.
- **Player-facing text.**
  - CHANGELOG: one short plain bullet. Fine.
  - Workshop: one feature bullet plus "Works with Forbid Items." under Compatibility. It is short, describes no
    mechanics, and reads like the existing RetroEdition lines. Fine.
  - README: describes the unmark of a forbidden item that is still marked. That is more detail than the Workshop
    text, but the README entries already go into that level of detail (see the per-cell priority bullet). It also
    removes the "Forbid Items integration" from the "not carried over" line. Fine.
  - No new ModStrings, so no translation work is needed.

## Passes run

All five code-quality-rules passes:

1. **Correctness and logic:** zone pass control flow, `CancelClearing` guards, merge/store/reclaim paths, mod-list
   semantics.
2. **Security and trust boundaries:** no user input, secrets, or network/file access. The decompiled source was
   treated as untrusted data. Nothing found.
3. **Integration and side effects:** every Clearable/Movable patch in Patches.cs, Forbid Items' Forbiddable events and
   patches, and the `OnAllModsLoaded` call site.
4. **Maintainability and clarity:** naming and error-handling standards for sweep-zones. Findings 1 and 2.
5. **Evidence and completeness:** read the test assertions, checked plan.md's build and run output, and checked scope.
   No scope creep: no Sweep-tool blocking and no forbid-zone mode.

## Brief feedback (handoff-2 section 2)

- **Did not apply:** 16 of the 17 `Game Components` pointers are the same block copied from every mod's code-style.md.
  They matched only because the block names `ZoneStore.cs`. Even the sweep-zones copy (blk-c603763d457b) does not
  govern this change, because no component was added. `mods:domains/game-storage.md` and `domains/game-updates.md`
  matched by glob only and did not apply.
- **Missed:** the Workshop writing style and changelog style that the spec asks the review to check against are not
  in the store at all. They exist only in Jeremy's auto-memory (workshop-writing-style, changelog-style). No pointer
  could have reached them.
- **Reason mismatches:** none.

## ICON tooling friction

None. `ks read` resolved every id and doc path that was tried on the first attempt.
