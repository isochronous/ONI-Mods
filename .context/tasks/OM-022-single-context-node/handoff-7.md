# Handoff — OM-022-single-context-node

**Scope:** `.context/domains/tooling-friction.md`, `common/.context/META.md`
**Stores:** `C:/dev/ONI-Mods` (the task's own store), `C:/dev/ONI-Mods/common` — one brief each, for the stores this scope reached.
**Task scratch:** `C:/dev/ONI-Mods/.context/tasks/OM-022-single-context-node/` — tracked, write-path exempt, never authoritative ([IF-1.C]).

You are reading this because a coordinator passed you its PATH. It is a file, it stays a file, and you can
re-read it after anything truncates your context. Nothing below was passed to you as a payload.

## 1. Task spec

Source: `.context/tasks/OM-022-single-context-node/units/07-implement-followups.md`

```
# Unit 07 — implement (store writes): friction from units 05/06, and common's stale META scope

## Objective
Two small store writes left over from the migration units.

## Scope
- IN:
  1. Root store `C:/dev/ONI-Mods`, `.context/domains/tooling-friction.md`: one dated `## 2026-12-22 OM-022 unit 05: ...` or `unit 06: ...` section per finding, in the shape of the existing 2026-12-22 OM-022 sections (invocation, what it did, what was expected, what was done instead). The findings:
     - unit 06: `ks brief --for <relative path> --store <dir>` resolves the path against the shell's cwd, not `--store`, and refuses; an absolute path worked.
     - unit 06: the protected `iconrc.json` write (adding `excludes`) also wrote `conformance_version: "2.0"`, a field the change-set did not name (the plan disclosed it).
     - unit 06: before the migration, `ks tags` at common's store root listed no terms because the vocabulary lived only in nested nodes.
     - unit 05: `narrative.create` has no field to keep a migrated document's `doc_id` (unlike `adr.ingest`), so every migrated doc got a new one.
     - unit 05: a witness digest cannot be carried across a copy, so a record's drift history resets.
     - unit 05: `ks members list` at root counts common's (nested store's) tool rows in with the root's own members.
     Evidence is in `units/05-implement-root-report.md` and `units/06-implement-common-report.md`.
  2. common store `C:/dev/ONI-Mods/common` (repo oni-mods-common, branch `OM-022-single-context-node`, already checked out): its `.context/META.md` still declares `scope: aggregator`, which is stale now the store is one node (a baseline `ks check` advisory). Correct it through the write path to what a single project node should declare (find the right value from the engine's schema/help or the root node's META). If the engine has no route for it, say so and stop: no hand edit.
- OUT: anything else in either store; `mods/corner-build-anything/publish/*`; the `common` gitlink in ONI-Mods; pushes.
- Acceptance: apply output for each change-set; `ks check --strict` on both stores with no block finding and, for common, the aggregator advisory gone. Commit: in ONI-Mods stage only `.context/domains/tooling-friction.md` and your report (`OM-022: record migration friction`); in common stage only `.context/` paths (`OM-022: META scope for the single node`). Both messages end with the trailer line `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Commit all created and modified files of this unit.

## Context the packet does not carry
- Engine: `node C:/Users/thegr/.claude/plugins/cache/isochronous/ICON/3.2.0/bin/ks.mjs`. Scratch under `C:\Users\thegr\.claude\jobs\73b6bf75\tmp\om22-followups`.
- Write files with the Write tool, not Bash heredocs.

## Report
- File: .context/tasks/OM-022-single-context-node/units/07-implement-followups-report.md
- Must contain: headings landed with `blk-` ids, the META change, apply/check outputs, both commit shas, any friction you hit (report, don't record).
- Model tier: default
```

## 2. What applies here

The next hop is `ks read`: read the pointer, not the file it sits in.

**2 briefs**, one per store this scope reaches. Each is the selection a brief over that store's share of the scope returns, and each carries its own notices. The budget (8192 bytes) applies to EACH brief on its own, so this section can be as many times that as there are stores.

POINTERS, not contents — ids, one line each, and why each matched. Open what the task needs; the budget was
spent selecting these so yours can be spent reading them.

### Store `C:/dev/ONI-Mods`

Scope here: `.context/domains/tooling-friction.md`

Open this store's pointers with `ks read --store C:/dev/ONI-Mods`: an id here is this store's own, and the same id can name a different record in another.

**Coverage.** nothing in this store declares coverage of these targets, no record names one of them in its own prose, and no target's own bytes cite one, so nothing matched them BY TARGET. What matched, matched by NODE — the records and retrospective entries that sit in the nodes these targets are inside — so the same list comes back for any path inside those nodes. It is still what there is; it is not a selection for the paths you asked about.

**How that is fixed:** a record claims the paths it governs by declaring `applies_to:` in its frontmatter, and a `##`-or-deeper heading block may declare its own `**Applies to:**` — a block that does gets its own pointer, at the block rather than at the whole document.

blk-02c274641a71 · lesson
  Slicksters Aren't Special
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-2c4c83b8107c · lesson
  OM-017 / OM-018: Smart Storage thresholds after load; Save Runner on Moono
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-56c8d371727c · lesson
  No Magic Fridges back in service on live U60
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-63fe9d954fee · lesson
  Sweep Zones supports Forbid Items
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-6644b2fc268f · lesson
  Fan-out Gate and Diagnostic Panel draw behind logic wires
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-7a0366dc2e90 · lesson
  Bitshifter Fan-out Gate
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-b5506fc84692 · lesson
  U60 readiness on the testing branch
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-cf8ee802e81e · lesson
  rail capacity exceeded on a vanilla rail: Visual Fixes and Tweaks' refinery storage
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-d4b1d39342e6 · lesson
  Fast Wireless Automation+ second-load fix
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-f40a55f5b7e6 · lesson
  2026-11-18 session: Jumper Bridges saved links, two releases, unpublished marker
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-ff9a0da9320e · lesson
  Fridge Thresholds Extended: thresholds for Freezer and Industrial Revolution fridges
  .context/retrospectives/icon.md · unpruned lesson in the governing node
tags: this brief answered the path question only. A record about a subject rather than a place is reached by `--tag <term>`; the terms are listed by: ks tags --store C:/dev/ONI-Mods

⚠ 1 record(s) in this node declare no coverage and no tags and name no source path, so a brief reaches them only when a target or a matched record cites them: tags.md. Give them `applies_to` or tags through the write path.

### Store `C:/dev/ONI-Mods/common`

Scope here: `common/.context/META.md`

Open this store's pointers with `ks read --store C:/dev/ONI-Mods/common`: an id here is this store's own, and the same id can name a different record in another.

**Coverage.** nothing in this store declares coverage of these targets, no record names one of them in its own prose, and no target's own bytes cite one, so nothing matched them BY TARGET. What matched, matched by NODE — the records and retrospective entries that sit in the nodes these targets are inside — so the same list comes back for any path inside those nodes. It is still what there is; it is not a selection for the paths you asked about.

**How that is fixed:** a record claims the paths it governs by declaring `applies_to:` in its frontmatter, and a `##`-or-deeper heading block may declare its own `**Applies to:**` — a block that does gets its own pointer, at the block rather than at the whole document.

blk-062fcdde7835 · lesson
  SaveRunner, WorldgenDriver and ModTest follow a game started through oni-moono
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-2fd7612e80b0 · lesson
  overviews and the description, coverage and tag backfills over common
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-8b9ccc27a1b6 · lesson
  TestRunner and ModTest on stock, oni-moono or both
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-a823ce0beb55 · lesson
  populate-context over common's six tool nodes
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-aa6fccf8d4a0 · lesson
  TestRunner follows a game started through oni-moono
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-bbf45d46a749 · lesson
  SaveRunner memory probe
  .context/retrospectives/icon.md · unpruned lesson in the governing node
tags: this brief answered the path question only. A record about a subject rather than a place is reached by `--tag <term>`; the terms are listed by: ks tags --store C:/dev/ONI-Mods/common

⚠ 2 record(s) in this node declare no coverage and no tags and name no source path, so a brief reaches them only when a target or a matched record cites them: domains/tooling-friction.md, tags.md. Give them `applies_to` or tags through the write path.

**Report back, don't write.** You have no write path here — what follows goes back to the coordinator in your report, not into `.context/`. Once you have opened what this work needed: did anything above turn out not to apply once you opened it (nothing above, if nothing was shown)? Did anything that actually governs this work fail to appear here at all — the miss only you can see? Did any pointer's stated one-line reason not match what its record actually says (nothing above, if nothing was shown)?

## 3. Checkpoint contract

**No checkpoints.** The coordinator sized this work at zero deliberately: this unit owes no progress file, because its only deliverable is its report. Zero is a number that was chosen, not a flag that was forgotten.

Write no checkpoint file, and do not invent one under another name — a file this contract does not name is scratch that nothing will read.

Do the work to its end and report. If you cannot finish, your report is what survives this lane: say in it what is done, what is not, and what you would do next.

## 4. Read-beyond licence

This is a strong default, not a cage — read beyond it whenever the task needs it.
