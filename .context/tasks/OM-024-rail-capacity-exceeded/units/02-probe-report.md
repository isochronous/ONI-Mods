# Unit 02 report: probe of "Rail Capacity Exceeded" in The Aftermath v011 — NOT RUN TO COMPLETION

Status: **the probe is built and deployed, but no game session reached the colony.** No warning event was captured, so the root cause is still open. Nothing was saved, and mods.json and the save folder are exactly as before (see section 4).

## 1. What was built

The probe is a scratch Harmony mod, **RailProbe**. Its source is at `C:\Users\thegr\AppData\Local\Temp\claude\s\050772606671\scratchpad\om024_probe\RailProbe\` (Probe.cs, Spawner.cs, csproj importing `C:\dev\ONI-Mods-OM-024\common\oni-mod.props/targets`).
- It builds clean and is deployed to `Documents\Klei\OxygenNotIncluded\mods\local\RailProbe`, with `spawn.txt` holding `at=1500`.
- It does nothing without `--saverun`.
- It is not enabled in mods.json: the launcher adds it only for the run.
- No shipped mod or repo source was changed. SaveRunner was rebuilt from the OM-024 worktree, with no source change, so the deployed copy matches this checkout.

It writes `rail.log` next to SaveRunner's `probe.csv`. What it records:
- **Target.** The `SolidConduitInbox` nearest the saved camera centre (`CameraSaveData`), on the same world. Logged with every dispenser within 40 cells, its rotation, output cell, operational flags, filter, storage and environment.
- **Network.** The rail network found by following the connections out from the loader's output cell. Per cell: the HPA flag (Ronivan `HasHighPressureConduitAt`) and the logistic-bridge flag. Plus every dispenser, consumer and bridge on that network.
- **Inserts.** Every `SolidConduitFlow.AddPickupable` (and `SetContents` for packets restored on load). The inserting dispenser comes from a `SolidConduitDispenser.ConduitUpdate` prefix; otherwise a stack trace is taken. Item fields logged: prefab, element, mass, units, MassPerUnit, temperature, tags, OnTake/EntitySplitter. All packets are tracked; lines are written for target-network packets and for any MassPerUnit-1 packet over 20.0001 anywhere.
- **Mass changes on the rail.** A `PrimaryElement.Units` setter patch logs before → after with an 8-frame stack. A sweep every 0.5 game s catches direct field writes. `Pickupable.TryAbsorb` is logged for rail items and loader-storage items.
- **Ronivan calls.** Every `HighPressureConduitRegistration.DumpItem` (prefix and postfix) and every `ScheduleDropNotification`. Each logs the cell, mass, cap, the packet's insert record and its full mass history, plus rail and loader snapshots.
- **Loader.** Storage contents and the gap since the last packet at each dispense. `Storage.Store` into the loader (what the sweeper hands it, with the caller). `ComplexFabricator.SpawnOrderProduct` output within 20 cells (refinery batches). Sweepers within 12 cells.
- **Spawning (Jeremy's 2026-12-18 permission).** From game second 1500 of the run, one step per 60 s:
  1. 100 kg of the refinery's output element as debris;
  2. the same, hot;
  3. odd masses 7.3 / 13.9 / 26.4 kg;
  4. 100 kg stored straight into the loader;
  5. a MassPerUnit-1 item with no OnTake, at 50 kg;
  6. an item with MassPerUnit ≠ 1;
  7. another refined metal at 100 kg;
  8. steel and gold debris.

  Spawned instance ids are marked `spawned=1` in every log line, to tell them from the organic case.

## 2. Runs

Planned command (from `C:\dev\ONI-Mods-OM-024\common`):
```
./tools/SaveRunner/Invoke-SaveRun.ps1 '...\save_files\The Aftermath\The Aftermath v011.sav' -Seconds 2160 -Speed 3 -TimeoutSec 2700 -Runtime Moono -With RailProbe -Without 2854869130,3281716506 -Label om024-rail -OutDir <scratchpad>\om024_probe\runs
```
That is Jeremy's full loadout plus SaveRunner and RailProbe, minus Mod Profile Manager and its Light addon, in Spaced Out. The plan was 1500 game s of organic observation, then 660 s of spawn steps.

- **Run 1, `om024-rail-20261218-135349` (13:53).**
  - OniMoono exited with code 0 after 214 s.
  - It wrote no `moono.log`, no `rail.log` and no status file.
  - stderr has only the breakpad/Steam lines.
  - Cause, from Jeremy mid-run: **his Moono launcher was enabled and intercepted the launch.** He says he has disabled it now.
  - The launcher restored mods.json.
- **Run 2: not started.** I tried one relaunch after Jeremy said the launcher was off. The tool permission check refused it ("Destructive or Unwanted Actions"). I did not try to get around that, and stopped here.

## 3. Findings

**No warning event was captured, and there is no root cause yet.**

From code reading done while building the probe (it adds to unit 01):
- `Pickupable.TotalAmount` is `primaryElement.Units`. The vanilla dispenser tests `PrimaryElement.Mass > 20` before it calls `Take(Max(20, MassPerUnit))` (`gamefull\SolidConduitDispenser.cs:96-105`).
- Ronivan's check in `SolidConduitFlow_Patches.DropExcessRailMaterialsAtCell` (`om024_ronivan\...Patches.HPA\SolidConduitFlow_Patches.cs:122-159`) tests `Units > SolidCap_Regular + 0.0001` on the **source** cell after every move. It applies only when MassPerUnit == 1.
- For MassPerUnit 1 the vanilla and Ronivan thresholds agree, so a vanilla loader cannot produce a packet that trips the check unless the packet grows after insert or the item has no `OnTake`. The probe's MASSCHANGE/ABSORB lines and its non-splittable spawn step are aimed at exactly those two cases.
- `ScheduleDropNotification` (`HighPressureConduitEventHandler.cs:27`) only queues a notification for the next tick. It has no cooldown, so "about once every 10 minutes" is the real rate of oversized packets, not throttling.

## 4. Safety checks

Checked at 2026-12-18 13:58, after run 1.
- **mods.json:** SHA-256 `FABC19E1F6833968717047FB5E3CBF039FF11BFAF26780D4F05E1429DC064548` both before (13:5x) and after. No `mods.json.saverun-backup` is left. A copy of the original is at `scratchpad\om024_probe\mods.json.before`.
- **Save folder** `save_files\The Aftermath`: 57 files. Size, mtime and SHA-256 match before and after (`scratchpad\om024_probe\savefolder.before.txt` / `savefolder.after.txt`). The run worked on a copy (`runs\om024-rail-20261218-135349\colony.sav`).
- **No game process** was running at 13:58.

## 5. To finish

1. With the Moono launcher off and permission to launch, run the command in section 2 once, in the background, with `-Label om024-rail2`.
2. Read `runs\om024-rail2-*\rail.log`. Check `TARGET loader` first, to confirm the probe picked the right loader (centre screen, right of the power station; the `DISPENSER near camera` lines list the alternatives).
3. Then read the `DUMPITEM` / `NOTIFICATION` blocks: each carries the packet's insert record and mass history. Finally read the `SPAWN` results after game second 1500.
4. If the target is wrong, change `Target.Pick` to choose by id or cell and run again.
5. Afterwards, delete `mods\local\RailProbe`.

## 6. ks / ICON friction

- The `ks read --store ... tools/SaveRunner:domains/entities.md` and `blk-6c2bbf052519` calls worked first time.
- The packet's pointers covered SaveRunner's structure but none of the operational lessons that mattered here. Those live only in auto-memory:
  - disable MPM with `-Without 2854869130,3281716506`;
  - the build deploys from whichever checkout built last;
  - the `.live` symlink;
  - an external Moono launcher can intercept a `-Runtime Moono` launch.
- The last item belongs in SaveRunner's notes. The launcher's only sign was an exit code 0 with no `moono.log`.
