# Unit 05 report: patched Visual Fixes and Tweaks in Jeremy's colony (run om024-rail3)

Result in one line: the chain is gone (0 of every symptom that run 2 showed), but the acceptance item "products held by the refinery report storage = the refinery's hidden storage" could not be measured, because the probe hooked the wrong method (details under item 4).

## Run

- Run folder: `C:\Users\thegr\AppData\Local\Temp\claude\s\050772606671\scratchpad\om024_probe\runs\om024-rail3-20261219-170543\` (rail.log 665,725 B, moono.log, probe.csv.status, colony.sav copy).
- One run only. Started 17:05:43, game exited on its own after 814 s real time (781 s inside the game), status `done`, 2161 samples, 2160 game s at speed 3. OniMoono exit code 0. Not intercepted, not closed from outside, no relaunch. No `-KeepGame`, runner never stopped.
- Launch command (from `C:\dev\ONI-Mods-OM-024\common`):

```
pwsh -NoProfile -File ./tools/SaveRunner/Invoke-SaveRun.ps1 'C:\Users\thegr\Documents\Klei\OxygenNotIncluded\save_files\The Aftermath\The Aftermath v011.sav' -Seconds 2160 -Speed 3 -TimeoutSec 2700 -Runtime Moono -With RailProbe,VisualFixesNTweaksDev -Without 3455710156,2854869130,3281716506 -Label om024-rail3 -OutDir <scratchpad>\om024_probe\runs
```

  The script turned that into: `OniMoono.exe --log <run>\moono.log --game-arg --saverun=<run>\colony.sav --game-arg --saverun-seconds=2160 --game-arg --saverun-speed=3 --game-arg --saverun-out=<run>\probe.csv --game-arg --saverun-timeout=2700`.
  Same as run 2 except `-With` gained `VisualFixesNTweaksDev` and `-Without` gained the Workshop id `3455710156`.
- Loadout: Jeremy's full loadout, minus Mod Profile Manager and its Light addon, minus Workshop Visual Fixes, plus SaveRunner, RailProbe, and the patched Visual Fixes. Spaced Out.

## How the patched build was swapped in, and the restore proof

Least invasive route: the Steam mod folder was not touched. The compiled build was copied to a new local mod folder `Documents\Klei\OxygenNotIncluded\mods\local\VisualFixesNTweaksDev` (dll SHA-256 `d11f17edc02b86fe175f7a2e11547693e9c5f9a63f84d38e25c8d6156c2636ad`, 807,936 B). The SaveRunner script enabled it and disabled Workshop 3455710156 in mods.json for the run only, then restored mods.json itself. After the run I deleted the local folder (the game had written translation_template.pot files into it).

Proof, taken after the run (before-files are in `...\om024_probe\05\`):
```
mods.json SHA-256 before: 7f3c3733ae6318e43fd7a37f6dd012e2ee31030b78f48e41a4939c97fca7bf46
mods.json SHA-256 after : 7f3c3733ae6318e43fd7a37f6dd012e2ee31030b78f48e41a4939c97fca7bf46
Steam\3455710156: 328 files, sha256 of every file, diff before/after: identical (STEAM-SAME)
mods\local folder list before/after: identical (LOCALLIST-SAME)
no mods.json.saverun-backup left
save_files\The Aftermath: 57 files, size + mtime identical (SAVES-SAME); find -newermt "2026-12-19 17:05:00": no output
tasklist | grep Oxygen|OniMoono: NO-GAME
```
Note: mods.json was `7f3c3733...` at the start of this unit, not the `fabc19e1...` from unit 02. Jeremy has changed it since; the before and after of this unit match.

## Probe changes (RailProbe, scratch mod, no repo source touched)

- Added a `FABRICATOR-ENTRY` postfix (priority First) that logs each product's `Pickupable.storage` and counts those already stored; set the existing `FABRICATOR-OUTPUT` postfix to priority Last.
- Both are on `ComplexFabricator.SpawnOrderProduct` (the base method). **This was a mistake:** `LiquidCooledRefinery` (the Metal Refinery) overrides that method and calls `base.SpawnOrderProduct` (`gamefull\LiquidCooledRefinery.cs:174-176`), and Visual Fixes' postfix is on the override. So both log lines run before Visual Fixes' postfix, whatever their priority. I found this only after the run.
- Spawn phase disabled: `mods\local\RailProbe\spawn.txt` set to `at=-1` for the run (log: `SPAWN config at=-1`, and no spawn steps ran), then restored to `at=1500` + newline (8 bytes, as before). The deployed RailProbe.dll is the extended build (SHA-256 `18748636...`); the backup of the previous source is at `...\om024_probe\RailProbe.bak_pre05`.

## Acceptance items

Baseline = run 2 (`om024-rail2-20261218-135910`); both runs had 54 Metal Refinery batches in the same 2160 game s.

**1. Patched dll loaded, not the Workshop copy: PASS.**
```
moono.log:682  VisualFixesNTweaksDev has a mod.yaml with the title `Visual Fixes and Tweaks`, using that from now on.
moono.log:2946 Loading mod content DLL [Visual Fixes and Tweaks:VisualFixesNTweaksDev] (provides DLL, Animation)
moono.log:2947 Loading MOD dll: VisualFixesNTweaks.dll        (exactly 1 such line; "3455710156" does not appear in the log)
moono.log:3549 [PATH for imports]: ...\Documents\Klei\OxygenNotIncluded\mods\Local\VisualFixesNTweaksDev\assets\replacement_textures
```
Version 1.5.1 (mod.yaml). The size and hash come from the folder I deployed (807,936 B, `d11f17ed...`); moono.log does not print them. Run 2 had 78 "stack probes" in this dll and this run has 80, which fits a different build.

**2. Zero refinery output absorbing into an item outside the refinery: PASS.**
`ABSORB loader-storage`: 0 (run 2: 22, of which 5 had Visual Fixes' postfix as caller). `LOADER-STORE ... (merged into existing)`: 0.

**3. Zero `ABSORB RAIL-ITEM` and zero organic `DUMPITEM`: PASS.**
`ABSORB RAIL-ITEM`: 0 (run 2: 4). `DUMPITEM`: 0 (run 2: 18 lines, 9 dumps). `NOTIFICATION`: 0 (run 2: 4). `MASSCHANGE`: 0. Final line: `[-1.00] PROBE destroyed; inserts=36997 targetInserts=314 dumps=0`.

**4. Products held by the refinery report `storage=` the refinery's hidden storage: NOT MEASURED (probe fault).**
The probe shows `storage=-` for all 108 Metal Refinery products (and 30 Rock Crusher products) in both `FABRICATOR-ENTRY` and `FABRICATOR-OUTPUT`, e.g.
```
[833242.25] FABRICATOR-OUTPUT (after the other postfixes) MetalRefinery#-1811715 cell=260824
    id=-2869003 prefab=Lead ... mass=87 ... storage=- ...
```
That value is read before Visual Fixes' postfix has run (see probe changes), so it says nothing about the patched build. What the run does show indirectly: with the old build the same products ended up in `loader.items` with a null `storage`; here every item the sweeper hands the loader arrives from `SolidTransferArmComplete` and ends in `SolidConduitInboxComplete` (98 incoming, 98 results, no merges). Direct proof needs a probe postfix on `LiquidCooledRefinery.SpawnOrderProduct` with priority Last, and another run. I did not do that: one run was cleared.

**5. Normal flow still works: PASS.**
- Refinery batches: 54 Metal Refinery (run 2: 54), plus 30 Rock Crusher, 1 Suit Fabricator.
- Sweeper deliveries into the loader: 98 `LOADER-STORE incoming`, all from `SolidTransferArmComplete` (50 Lead, 48 Sulfur); run 2 had 89.
- Loader dispenses: 314 `LOADER-DISPENSE` and 314 `INSERT` on the target rail (run 2: 172 target inserts).
- Packet size: largest target packet 20 kg, and 0 packets over 20.0001 kg anywhere (run 2: 15 over 20, largest 200 kg). Elements on the target rail: Lead 256, Sulfur 52, IronOre 4, Zinc 2.
- Line end: 315 `REMOVE` at cell 263662, the last cell (all 314 packets, plus the one packet that was on the rail at start).

**6. Products skipped as already stored (Piped Everything port): 0 observed, but not conclusive.**
`ALREADY-STORED`: 0 of 139 products (`totals products=139 alreadyStored=0`). The probe ran before Visual Fixes' postfix, so this counts only products stored by the base method. Nothing is logged by the patched build itself. Whether any product hit the skip branch is unknown; the Metal Refinery here has no Piped Everything port in the log evidence.

**7. Anything new in moono.log: nothing new.**
`xception` appears once in each of run 2 and run 3 (`BeginExceptionBlock {`, a Harmony/IL line, not an exception). `ERROR`: 0 in both. No new warnings tied to Visual Fixes beyond the usual `[engine] mod ...` lines.

## ks / ICON friction

- The packet's pointers were generic retrospective lessons; I opened only the OM-017/018 one (blk-2c4c83b8107c, Save Runner on Moono), which applied. Nothing that governs a game run (the run rules, the `.live` symlink, the Moono launcher interception) came up in the brief.
- None of the `ks` calls failed.
- A background `until` loop meant to wait for the launcher finished at once because its test (any output in the task file) was true as soon as the command started; I replaced it with a grep on the launcher's own final line. No effect on the run.

# Run 4: the two items run 3 could not measure

Run folder: `C:\Users\thegr\AppData\Local\Temp\claude\s\050772606671\scratchpad\om024_probe\runs\om024-rail4-20261219-182420\`. Same launch as run 3 with `-Label om024-rail4` (`-With RailProbe,VisualFixesNTweaksDev -Without 3455710156,2854869130,3281716506`, spawn phase off, 2160 game s at speed 3). One launch; the game exited on its own after 824 s (783 s in game), status `done`, 2161 samples, exit code 0. Patched dll loaded as in run 3 (`moono.log:2955 Loading mod content DLL [Visual Fixes and Tweaks:VisualFixesNTweaksDev]`, `3455710156` absent from the log).

## Probe changes (RailProbe, scratch; run 3's source kept as `om024_probe\Probe.cs.run3`)
- `Refinery_SpawnLast_Patch`: postfix on `LiquidCooledRefinery.SpawnOrderProduct` (the override), `HarmonyPriority(Priority.Last)`. Per product it logs `HELD-IN-HIDDEN` / `LOOSE` / `OTHER-STORAGE(...)` (the guard-2 case) from `Pickupable.storage`, compared with the refinery's `MetalRefineryTint.ProductStorage` (read by reflection).
- `Hidden_DropAll_Patch`: prefix on `Storage.DropAll(Vector3, ...)`; when the storage is a refinery's `ProductStorage` it logs each item dropped and whether its `Pickupable.storage` is that storage (`FROM-HIDDEN` / `NOT-IN-HIDDEN`).
- Postfix order, as Harmony reports it for the method (logged once):
```
[833247.31] REFINERY-POSTFIX-ORDER (Harmony order, first runs first)
    postfix index=0 priority=0 owner=Isochronous.RailProbe method=RailProbe.Refinery_SpawnLast_Patch.Postfix
    postfix index=1 priority=300 owner=VisualFixesNTweaks method=..._SpawnOrderProduct_Patch.Postfix
```
  Harmony runs postfixes from the highest priority down, so Visual Fixes (300) runs before the probe (0). The log confirms it: the probe sees `HELD-IN-HIDDEN` products, which exist only after Visual Fixes' `Store` has run.

## Results

**A. Held products report the hidden storage: PASS.**
```
[833247.31] REFINERY-LAST MetalRefinery#-1811715 hidden=Storage#-1811769 items=2 totals products=2 heldInHidden=2 loose=0 otherStorage(guard2)=0
    HELD-IN-HIDDEN in hiddenItems=1 id=-2870196 prefab=Lead ... mass=87 ... storage=MetalRefineryComplete#-1811715 ...
    HELD-IN-HIDDEN in hiddenItems=1 id=-2870218 prefab=Sulfur ... mass=13 ... storage=MetalRefineryComplete#-1811715 ...
```
Final totals over 54 Metal Refinery batches: `products=108 heldInHidden=92 loose=16 otherStorage(guard2)=0`. Every product that exists after the postfixes reports the refinery's hidden storage and is in its `items`; none reports `storage=-` while alive (run 3 showed `-` only because of the wrong hook).

The 16 `LOOSE` lines (8 batches) are products that no longer exist: the second batch arrived while the first was still held, `Store` merged the new product into the held one inside the hidden storage, and the new object was deleted. Evidence: every such batch has `hidden items=2` at that point, the loose ids never appear again (`id=-2878607`: 3 lines, all in that batch's FABRICATOR lines), and the next drop carries the summed mass:
```
[833293.69] REFINERY-LAST ... totals products=6 heldInHidden=4 loose=2 ...      (batch merged into the held one)
[833296.44] HIDDEN-DROPALL MetalRefinery#-1811715 count=2 totals drops=2 items=4 notFromHidden=0
    FROM-HIDDEN id=-2875317 prefab=Lead ... mass=174 ...
    FROM-HIDDEN id=-2875339 prefab=Sulfur ... mass=26 ...
```
Drop masses across the run: 87 (x39), 13 (x39), 174 (x6), 26 (x6), 261 (x1), 39 (x1): 8 merges, all inside the refinery. This is normal stacking, not the old bug.

**B. Hidden-storage drops: PASS.** 54 batches produced 46 drops (the other 8 merged into a held stack): `[833250.00] HIDDEN-DROPALL ... count=2 totals drops=1 items=2 notFromHidden=0` ... final `totals drops=46 items=92 notFromHidden=0`. Every dropped item was in the hidden storage (`FROM-HIDDEN` 92, `NOT-IN-HIDDEN` 0, null entries 0), and the items in the `count=` equal the items listed. In run 2 the same drop pulled stale items out of the loader.

**C. Products already stored elsewhere skipped (guard 2): 0, and the probe can see the branch.** `otherStorage(guard2)=0` of 108 products (`OTHER-STORAGE` lines: 0; `ALREADY-STORED` at base-method entry: 0). The probe runs after Visual Fixes' postfix, and a product left in another storage by the guard would show as `OTHER-STORAGE`; none did, so this save's refinery has no Piped Everything output port filling `outStorage`. The guard branch itself was not exercised here.

**D. Run 3's outcome counts again: all PASS.**

| Count | Run 4 | Run 3 | Run 2 |
|---|---|---|---|
| `ABSORB loader-storage` | 0 | 0 | 22 |
| `ABSORB RAIL-ITEM` | 0 | 0 | 4 |
| `DUMPITEM` | 0 | 0 | 18 lines |
| `NOTIFICATION` | 0 | 0 | 4 |
| `MASSCHANGE` | 0 | 0 | n/a |
| rail packets over 20.0001 kg | 0 | 0 | 15 |
| largest target packet | 20 kg | 20 kg | 200 kg |
| Metal Refinery batches | 54 | 54 | 54 |
| sweeper deliveries into loader | 94 | 98 | 89 |
| target-rail inserts / removals at line-end cell 263662 | 322 / 323 | 314 / 315 | 172 inserts |

Final probe line: `STATS ... targetInserts=309 dumps=0` (at 2100 s). moono.log: `ERROR` 0; the single `xception` hit is the same Harmony `BeginExceptionBlock` IL line as before. No probe errors.

## Restore proof (run 4)
```
mods.json SHA-256 before: 7f3c3733ae6318e43fd7a37f6dd012e2ee31030b78f48e41a4939c97fca7bf46
mods.json SHA-256 after : 7f3c3733ae6318e43fd7a37f6dd012e2ee31030b78f48e41a4939c97fca7bf46
Steam\3455710156 (328 files, per-file sha256): STEAM-SAME
mods\local folder list: LOCALLIST-SAME (VisualFixesNTweaksDev removed again)
no mods.json.saverun-backup
save_files\The Aftermath (57 files, size + mtime): SAVES-SAME; files newer than 18:20: 0
RailProbe\spawn.txt back to at=1500 + newline (sha256 e53048ba..., same as before run 3)
tasklist: NO-GAME
```
The deployed RailProbe.dll is now the run-4 build. Nothing was saved or committed, and no repo or fork source was edited.

## Friction
None new. The proof of run order is the probe's own `HELD-IN-HIDDEN` observation, not Harmony's list.
