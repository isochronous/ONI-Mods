# Unit 05 — test: the Visual Fixes fix in Jeremy's colony

## Objective
Show in game whether the patched Visual Fixes and Tweaks stops the chain unit 03 found, by repeating run 2
(units/02-probe-report.md, run folder om024-rail2-20261218-135910) with the patched build in place of the
Workshop copy, and comparing.

## Scope
- IN:
  - The patched build, already compiled (do not rebuild or edit it):
    `C:\Users\thegr\AppData\Local\Temp\claude\s\050772606671\scratchpad\vfnt_build\VisualFixesNTweaks_dev\`
    (VisualFixesNTweaks.dll 807,936 bytes, 2026-12-19 17:04). Source change (uncommitted, in
    `C:\dev\incubator\Sgt_Imalas-Oni-Mods\3GuBsVisualFixesNTweaks\Patches\DoubleAnimFix_Patches.cs`, SpawnOrderProduct
    postfix): products already in a storage are skipped; others are stored with `Store(obj, hide_popups: true)`
    (events no longer blocked).
  - The RailProbe probe (source in `...\scratchpad\om024_probe\RailProbe\`, deployed at
    `Documents\Klei\OxygenNotIncluded\mods\local\RailProbe`). You may extend it (e.g. log the product's
    `Pickupable.storage` after all SpawnOrderProduct postfixes, count products skipped because already stored,
    log each ProductStorage DropAll with what it drops) and redeploy it.
  - Running the save run under Moono exactly as run 2 did (command and flags in units/02-probe-report.md), same
    save (The Aftermath v011, copied into the run folder), same game-time length. Disable the debris-spawn phase:
    the test is about organic refinery output.
  - Getting the game to load the patched Visual Fixes instead of Workshop item 3455710156: choose the least
    invasive way. Whatever you change (mods.json, the Steam mod folder, the dev/local folders) must be restored
    byte-identical afterwards and verified by hash; record the before/after hashes.
- OUT: editing the fork or this repo's source; committing anything (Jeremy commits); saving the game.
- Hard rules (Jeremy's standing rules):
  - Jeremy has cleared this run ("You are clear to run the game", 2026-12-19). One run; if the game is closed from
    outside or a launcher intercepts it (exit 0, no moono.log), stop and report — do not loop relaunches.
  - Never save; verify afterwards that no file under `Documents\Klei\OxygenNotIncluded\save_files\The Aftermath`
    is newer than the run start. Never stop the runner mid-run. No -KeepGame. Confirm no game process is left.
  - Note: `Documents\Klei\OxygenNotIncluded` is a symlink to `OxygenNotIncluded.live`.
- Acceptance (show the actual log lines and counts; baseline is run 2's rail.log):
  - moono.log shows the patched VisualFixesNTweaks.dll loaded (path/size/version), not the Workshop copy.
  - Zero cases of refinery output absorbing into an item outside the refinery (run 2: 5 into the loader).
  - Zero `ABSORB RAIL-ITEM` self/cross absorbs (run 2: 4) and zero organic `DUMPITEM` (run 2: 9 incl. spawn).
  - Products held by the refinery report `storage=` the refinery's hidden storage, not `-`.
  - Normal flow still works: refinery batches drop, the sweeper delivers them to the loader, the loader
    dispenses ≤ 20 kg packets, the line end receives them. Give counts (batches, deliveries, packets).
  - How many products were skipped as already stored (Piped Everything port) — 0 is a valid answer.
  - Anything new in moono.log (exceptions, errors) compared with run 2.

## Context the packet does not carry
- Root cause: units/03-analyse-report.md. Motive/side-effect research: units/04-explore-report.md.
- Run 2 results and safety checks: plan.md Progress, units/02-probe-report.md. mods.json SHA-256 began `fabc19e1f683`.
- Decompiled code: scratchpad `gamefull\`, `om024_mods\`, `om024_mods2\`.
- Moono source is on GitHub (oni-moono); `--game-arg` passes game args; unknown `--` options exit 2.

## Report
- File: .context/tasks/OM-024-rail-capacity-exceeded/units/05-test-report.md
- Must contain: the exact launch command; how the patched build was swapped in and the restore proof (hashes);
  run length; the acceptance counts with quoted log lines; a PASS/FAIL per acceptance item; run folder path;
  any probe changes; any ICON tooling friction met.
- Model tier: default
