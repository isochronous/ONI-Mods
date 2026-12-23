# Handoff — OM-022-single-context-node

**Scope:** `.context`, `mods/.context`, `mods/sweep-zones/.context`, `mods/sweep-zones/src`
**Store:** `C:/dev/ONI-Mods`
**Task scratch:** `C:/dev/ONI-Mods/.context/tasks/OM-022-single-context-node/` — tracked, write-path exempt, never authoritative ([IF-1.C]).

You are reading this because a coordinator passed you its PATH. It is a file, it stays a file, and you can
re-read it after anything truncates your context. Nothing below was passed to you as a payload.

## 1. Task spec

Source: `.context/tasks/OM-022-single-context-node/units/05-implement-root.md`

```
# Unit 05 — implement: collapse the ONI-Mods root store to one node

## Objective
Execute the root-store half of the migration design: the root node plus `mods/` plus 18 `mods/*/.context` nodes become the single root node. Plan step "Migrate root store (R1–R24, G1, ADR-002, V1)".

## Scope
- IN: the design report `.context/tasks/OM-022-single-context-node/units/03-design-report.md` §1–§12 is the plan. Follow its root rows of §11 in order (R1 tags → R2 ADR-001 ingest → G1 staged `git rm` → R3 standards → R4 mods-wide domains → R5–R21 per-mod domains → R22 overview → R23 coverage → R24 projects → ADR-002 via `adr-discipline`), then V1 = §12 items 1–5, 7, 8, 9 (root), 10.
- Build every change-set from the bytes in the working tree NOW (main was merged at 876c63f, after the design's simulation): re-derive counts, don't reuse the report's numbers. Main's newer docs (`mods/.context/standards/player-facing-text.md`, `mods/.context/domains/game-storage.md`, edits to the sweep-zones and bitshifter entities) must land too.
- Store changes go only through `dispatch-context-write` (and `adr-discipline` for ADR-001's ingest and ADR-002). The only file operation outside the write path is G1, Jeremy-approved: `git rm -r` of `mods/.context`, the 18 mod `.context/` folders, `mods/.gitattributes`, the 18 node `.gitattributes`, and the 4 tracked stray `.gitattributes` in fast-wireless-automation-fix, fridge-thresholds-extended, slicksters-arent-special and smooth-borders. Also delete the untracked `mods/u60-mod-fixes/.gitattributes` (look at it first: if it holds anything other than ICON lines, leave it and report).
- Jeremy's rulings, in plan.md `## Decisions`: entities/glossary keep narrow prefixed witnessed selectors (`mods/<mod>/src/<Mod>/**`); the per-mod overview takes `mods/<mod>/**`; ADR-001 retagged `harmony-patching, saved-state` with `applies_to: mods/ovagros-overhead/**`; `placeholder` is not minted; block ids are kept.
- OUT: `common/` (another unit is migrating it in its own repo right now; do not touch the `common` gitlink or anything under it), `mods/corner-build-anything/publish/*` (someone else's uncommitted edits: never stage them), pushes, branch switches.
- Acceptance:
  - Every apply output, plus the V1 command outputs, verbatim (or trimmed to the summary lines) in the report.
  - `ks check --store C:/dev/ONI-Mods --strict` exits 0 with no new blocking finding against a baseline captured before R1.
  - `find . -name .context -type d -not -path '*/.git/*'` lists only `./.context` and `./common/.context`.
  - The brief for `mods/sweep-zones/src/SweepZones/ZoneStore.cs` matches §12 item 5.
  - Then commit, staging by path only (`git add -- .context mods/` minus the two corner-build-anything publish files, plus the `git rm`'d paths; confirm with `git status --short`; never `-A`, never `common`). One commit, one line: `OM-022: collapse the mods nodes into the root node`, followed by the trailer line `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Commit all created and modified files of this unit.
- If an apply is refused and the cause is not obvious, stop at that change-set and report: do not improvise around the engine. Nothing is committed until V1 is clean; `git checkout HEAD -- <paths>` restores.

## Context the packet does not carry
- Engine: `node C:/Users/thegr/.claude/plugins/cache/isochronous/ICON/3.2.0/bin/ks.mjs`. Keep scratch change-set files under `C:\Users\thegr\.claude\jobs\73b6bf75\tmp\om22-root`, not in the repo.
- Write files with the Write tool, not Bash heredocs: heredocs collapse double backslashes and get cut near 8k chars.
- Read pointed blocks with `ks read`, not whole large documents.

## Report
- File: .context/tasks/OM-022-single-context-node/units/05-implement-root-report.md
- Must contain: each change-set (id, ops, applied y/n, new paths), the G1 file count, V1 outputs, the commit sha, deviations from the design and why, any ICON friction you hit (report, don't record).
- Model tier: complex
```

## 2. What applies here

The next hop is `ks read`: read the pointer, not the file it sits in.

POINTERS, not contents — ids, one line each, and why each matched. Open what the task needs; the budget was
spent selecting these so yours can be spent reading them.

blk-0a2a9b61cd78 · reference
  try/catch
  mods/detect-any-element/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-0b448c6c8b2a · reference
  try/catch
  mods/storage-pod-redux/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-0ed545257e4e · reference
  try/catch
  mods/no-magic-fridges/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-4a4a879b8ab3 · reference
  try/catch
  mods/smart-weight-plate/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-5933d2ff5362 · reference
  try/catch
  mods/multichannel-critter-sensor/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-5938243ee768 · reference
  try/catch
  mods/just-fall-already/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-6a2fff2949c6 · reference
  try/catch
  mods/bitshifter/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-96ea55e00f65 · reference
  try/catch
  mods/motion-sensor-range/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-a14958d9cba8 · reference
  try/catch
  mods/refined-building/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-b0bee0097cdc · reference
  try/catch
  mods/salty-surf/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-dc492987de9b · reference
  try/catch
  mods/dont-count-eggs-on-rails/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-dcc0a4ff3762 · reference
  try/catch
  mods/upgrade-planner/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-e2901713e50b · reference
  try/catch
  mods/vent-freeze-fix/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-e5aba18fd731 · reference
  try/catch
  mods/corner-build-anything/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-ee3d8ea21939 · reference
  try/catch
  mods/sweep-zones/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-f04d3902a855 · reference
  try/catch
  mods/natural-backwalls-everywhere/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-f2a71236c859 · reference
  try/catch
  mods/jumper-bridges/.context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-0e2beaa499b3 · reference
  Game Components
  mods/multichannel-critter-sensor/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-3c9f317e1942 · reference
  Game Components
  mods/corner-build-anything/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-6da88cee9129 · reference
  Game Components
  mods/dont-count-eggs-on-rails/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-86e1c7e9ad24 · reference
  Game Components
  mods/jumper-bridges/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-9213f30d4abe · reference
  Game Components
  mods/motion-sensor-range/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-9703c0ddcb30 · reference
  Game Components
  mods/bitshifter/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-9fead247823f · reference
  Game Components
  mods/just-fall-already/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-c603763d457b · reference
  Game Components
  mods/sweep-zones/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-c8c4aaafedc9 · reference
  Game Components
  mods/detect-any-element/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-cad0cc439cdc · reference
  Game Components
  mods/salty-surf/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-d12bc1aff49d · reference
  Game Components
  mods/no-magic-fridges/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-e214e0eaebc5 · reference
  Game Components
  mods/upgrade-planner/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-ed35ebb87372 · reference
  Game Components
  mods/vent-freeze-fix/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-f75c36d39e17 · reference
  Game Components
  mods/smart-weight-plate/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-f8667089c191 · reference
  Game Components
  mods/storage-pod-redux/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-f9f0a392308b · reference
  Game Components
  mods/refined-building/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
blk-fd0855e66b70 · reference
  Game Components
  mods/natural-backwalls-everywhere/.context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
mods/sweep-zones:domains/entities.md · reference
  The zone store, paint tool, toolbar icons, hotkey and Harmony patches of Sweep Zones Redux, wit…
  mods/sweep-zones/.context/domains/entities.md · src/SweepZones/** → mods/sweep-zones/src · linked from domains/glossary.md
mods/sweep-zones:domains/glossary.md · reference
  Glossary for Sweep Zones Redux: abbreviations (U59, PLib, DLC), terms to avoid such as overlay…
  mods/sweep-zones/.context/domains/glossary.md · src/SweepZones/** → mods/sweep-zones/src · linked from domains/entities.md
mods/sweep-zones:standards/code-style.md · reference
  C# code style for the Sweep Zones Redux mod: formatting, imports, comments, Harmony patch and g…
  mods/sweep-zones/.context/standards/code-style.md · src/** → mods/sweep-zones/src · linked from standards/error-handling.md · linked from standards/naming-conventions.md
mods/sweep-zones:standards/error-handling.md · reference
  Error handling and logging rules for the Sweep Zones Redux mod: guarding patches, try/catch use…
  mods/sweep-zones/.context/standards/error-handling.md · src/** → mods/sweep-zones/src · linked from standards/code-style.md · linked from standards/naming-conventions.md
tags: this brief answered the path question only. A record about a subject rather than a place is reached by `--tag <term>`; the terms are listed by: ks tags --store C:/dev/ONI-Mods

**Truncated.** 16 further candidate(s) matched and are not listed above (7922 of 8192 bytes; the whole selection is 11155). See the rest with:

    ks brief --at C:/dev/ONI-Mods --for .context mods/.context mods/sweep-zones/.context mods/sweep-zones/src --decisions --budget 11155

⚠ 4 record(s) in these 3 nodes declare no coverage and no tags and name no source path, so a brief reaches them only when a target or a matched record cites them: mods/sweep-zones:tags.md, mods:domains/game-interfaces.md, mods:overview.md, tags.md. Give them `applies_to` or tags through the write path.

**Report back, don't write.** You have no write path here — what follows goes back to the coordinator in your report, not into `.context/`. Once you have opened what this work needed: did anything above turn out not to apply once you opened it (nothing above, if nothing was shown)? Did anything that actually governs this work fail to appear here at all — the miss only you can see? Did any pointer's stated one-line reason not match what its record actually says (nothing above, if nothing was shown)?

## 3. Checkpoint contract

**No checkpoints.** The coordinator sized this work at zero deliberately: this unit owes no progress file, because its only deliverable is its report. Zero is a number that was chosen, not a flag that was forgotten.

Write no checkpoint file, and do not invent one under another name — a file this contract does not name is scratch that nothing will read.

Do the work to its end and report. If you cannot finish, your report is what survives this lane: say in it what is done, what is not, and what you would do next.

## 4. Read-beyond licence

This is a strong default, not a cage — read beyond it whenever the task needs it.
