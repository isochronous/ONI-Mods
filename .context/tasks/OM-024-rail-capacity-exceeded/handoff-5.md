# Handoff — OM-024-rail-capacity-exceeded

**Scope:** `.context/tasks/OM-024-rail-capacity-exceeded`
**Store:** `C:/dev/ONI-Mods-OM-024`
**Task scratch:** `C:/dev/ONI-Mods-OM-024/.context/tasks/OM-024-rail-capacity-exceeded/` — tracked, write-path exempt, never authoritative ([IF-1.C]).

You are reading this because a coordinator passed you its PATH. It is a file, it stays a file, and you can
re-read it after anything truncates your context. Nothing below was passed to you as a payload.

## 1. Task spec

Source: `.context/tasks/OM-024-rail-capacity-exceeded/units/05-test.md`

```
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
```

## 2. What applies here

The next hop is `ks read`: read the pointer, not the file it sits in.

POINTERS, not contents — ids, one line each, and why each matched. Open what the task needs; the budget was
spent selecting these so yours can be spent reading them.

**Coverage.** nothing in this store declares coverage of these targets, no record names one of them in its own prose, and no target's own bytes cite one, so nothing matched them BY TARGET. What matched, matched by NODE — the records and retrospective entries that sit in the nodes these targets are inside — so the same list comes back for any path inside those nodes. It is still what there is; it is not a selection for the paths you asked about.

**How that is fixed:** a record claims the paths it governs by declaring `applies_to:` in its frontmatter, and a `##`-or-deeper heading block may declare its own `**Applies to:**` — a block that does gets its own pointer, at the block rather than at the whole document.

blk-02c274641a71 · lesson
  Slicksters Aren't Special
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-2c4c83b8107c · lesson
  OM-017 / OM-018: Smart Storage thresholds after load; Save Runner on Moono
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-2c58c8c2a081 · lesson
  Jumper Bridges heavy-watt joint plates
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-2d96fd4e2f71 · lesson
  reopen: shared ends, heavi-watt art, fixture clear
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-56c8d371727c · lesson
  No Magic Fridges back in service on live U60
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-7a0366dc2e90 · lesson
  Bitshifter Fan-out Gate
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-b5506fc84692 · lesson
  U60 readiness on the testing branch
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-d4b1d39342e6 · lesson
  Fast Wireless Automation+ second-load fix
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-e0ae710e477a · lesson
  Workshop review fixes in five mods
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-f40a55f5b7e6 · lesson
  2026-11-18 session: Jumper Bridges saved links, two releases, unpublished marker
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-ff9a0da9320e · lesson
  Fridge Thresholds Extended: thresholds for Freezer and Industrial Revolution fridges
  .context/retrospectives/icon.md · unpruned lesson in the governing node
tags: this brief answered the path question only. A record about a subject rather than a place is reached by `--tag <term>`; the terms are listed by: ks tags --store C:/dev/ONI-Mods-OM-024

⚠ 1 record(s) in this node declare no coverage and no tags and name no source path, so a brief reaches them only when a target or a matched record cites them: tags.md. Give them `applies_to` or tags through the write path.

**Report back, don't write.** You have no write path here — what follows goes back to the coordinator in your report, not into `.context/`. Once you have opened what this work needed: did anything above turn out not to apply once you opened it (nothing above, if nothing was shown)? Did anything that actually governs this work fail to appear here at all — the miss only you can see? Did any pointer's stated one-line reason not match what its record actually says (nothing above, if nothing was shown)?

## 3. Checkpoint contract

**No checkpoints.** The coordinator sized this work at zero deliberately: this unit owes no progress file, because its only deliverable is its report. Zero is a number that was chosen, not a flag that was forgotten.

Write no checkpoint file, and do not invent one under another name — a file this contract does not name is scratch that nothing will read.

Do the work to its end and report. If you cannot finish, your report is what survives this lane: say in it what is done, what is not, and what you would do next.

## 4. Read-beyond licence

This is a strong default, not a cage — read beyond it whenever the task needs it.
