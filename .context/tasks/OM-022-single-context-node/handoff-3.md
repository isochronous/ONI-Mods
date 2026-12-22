# Handoff — OM-022-single-context-node

**Scope:** `.context`, `mods/.context`, `mods/sweep-zones/.context`, `common/.context`, `common/tools/TestRunner/.context`
**Stores:** `C:/dev/ONI-Mods` (the task's own store), `C:/dev/ONI-Mods/common` — one brief each, for the stores this scope reached.
**Task scratch:** `C:/dev/ONI-Mods/.context/tasks/OM-022-single-context-node/` — tracked, write-path exempt, never authoritative ([IF-1.C]).

You are reading this because a coordinator passed you its PATH. It is a file, it stays a file, and you can
re-read it after anything truncates your context. Nothing below was passed to you as a payload.

## 1. Task spec

Source: `.context/tasks/OM-022-single-context-node/units/03-design.md`

```
# Unit 03 — design: the migration to one node per store

## Objective
Design the migration that collapses the ONI-Mods `.context` store to one node at the repository root, and the oni-mods-common store (submodule `common/`) to one node at `common/`. The output is a migration design the implementation phase can execute change-set by change-set, written so its ruling can land as a decision record.

## Scope
- IN (read-only, probing with `ks write plan` and other no-apply commands is fine):
  - Root store: root node + `mods/` + 18 `mods/*/.context` nodes → root only. 6 mod folders have no node today.
  - common store: `common/.context` + `common/tools/.context` + 6 tool nodes → `common/` only.
  - The design must settle:
    1. Target layout at each root (file paths for the merged standards, per-mod/per-tool domains, overview/projects rewrites, what happens to `mods/.context/domains/game-interfaces.md`, the ovagros decision, task folders).
    2. Standards merge: one body per standard (from the 17 identical copies) plus one `### <Mod> specifics` section per mod with `**Applies to:** mods/<mod>/**`. For common's tools, whose standards differ substantially, say whether the same shape works or per-tool sections are needed.
    3. Coverage: rewrite of the 109 node-relative `applies_to` and 23 witnesses to repo-relative selectors.
    4. Links: repointing the 402 relative links for the new layout.
    5. Tags: merging 87 new terms into root; proposed wording for the 2 gloss conflicts (`code-style`, `exception-handling`: "a mod's" vs "the tool's"); do the same for common's dictionary.
    6. Retros: common's lessons stay in common (it stays its own store); confirm nothing in the mod nodes needs replaying. Root's own retro log stays as is.
    7. `tooling-friction.md`: root vs common each keep theirs (two stores) — confirm or argue otherwise.
    8. Id uniqueness during the copy (`narrative.create` with source bytes keeps `blk-` ids) → `git rm` window. Is a store with the same `blk-` id in two nodes refused, warned, or fine between change-sets? Probe it with a plan.
    9. Preventing re-scaffolding: how to stop `ks integrate`/`init` from proposing per-mod nodes again (iconrc `excludes`, `nodes`, or nothing supported — then say so as an ICON friction finding).
    10. `projects.md`/`ks members`: does the root still list the mod projects after the collapse.
    11. Order and batching of change-sets, then the `git rm` of emptied nodes (approved by Jeremy) and their `.gitattributes`; the common submodule commit (its own branch in oni-mods-common, must NOT include the uncommitted `tools/TestRunner/Harness.cs` and `Kit/TestContext.cs`) and the pointer bump here.
    12. Verification: the exact commands that prove it worked (`ks check`, `ks sweep`, `ks generated verify`, `ks map` node counts, and briefs for a mod source path and a common tool path that return that mod's/tool's records and the testing docs).
- OUT: any write (`--apply`), file edit or commit.
- Acceptance: every claim about engine behaviour quotes help/schema text or a plan output.

## Context the packet does not carry
- Jeremy's decisions (2026-12-22) are in plan.md `## Decisions`: common/ is its own store collapsed to one node; emptied nodes removed with `git rm` after clean check/sweep; one standards body + per-mod specifics, entities/glossary at `domains/<mod>/`.
- Unit 01's inventory and engine-route table: `.context/tasks/OM-022-single-context-node/units/01-explore-report.md`. Its scratch evidence (cs1–cs12, dup.js, tags.js) may be gone; re-probe what you need.
- Root `domains/tooling-friction.md` holds the per-mod duplication history (OM-012/015/020/021) and the 2026-10-17/18 init, submodule and `git mv` precedent entries.
- Engine: `node C:/Users/thegr/.claude/plugins/cache/isochronous/ICON/3.2.0/bin/ks.mjs`.
- Phase template: `.context/workflows/task-plan/phase-architecture.md`.

## Report
- File: .context/tasks/OM-022-single-context-node/units/03-design-report.md
- Must contain: recommendation (Approve / Approve with modifications / Reject) for the approach in plan.md; the answer to each of the 12 points; an ordered change-set list (grouped, with sizes); risks and mitigations; alternatives rejected; open questions only Jeremy can settle; any ICON friction found (report it, don't record it).
- Model tier: complex
```

## 2. What applies here

The next hop is `ks read`: read the pointer, not the file it sits in.

**2 briefs**, one per store this scope reaches. Each is the selection a brief over that store's share of the scope returns, and each carries its own notices. The budget (8192 bytes) applies to EACH brief on its own, so this section can be as many times that as there are stores.

POINTERS, not contents — ids, one line each, and why each matched. Open what the task needs; the budget was
spent selecting these so yours can be spent reading them.

### Store `C:/dev/ONI-Mods`

Scope here: `.context`, `mods/.context`, `mods/sweep-zones/.context`

Open this store's pointers with `ks read --store C:/dev/ONI-Mods`: an id here is this store's own, and the same id can name a different record in another.

domains/game-updates.md · reference
  How ONI-Mods gets ready for an Oxygen Not Included update: where the new and previous game buil…
  .context/domains/game-updates.md · mods/** → mods/.context · mods/** → mods/sweep-zones/.context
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
tags: this brief answered the path question only. A record about a subject rather than a place is reached by `--tag <term>`; the terms are listed by: ks tags --store C:/dev/ONI-Mods

⚠ 4 record(s) in these 3 nodes declare no coverage and no tags and name no source path, so a brief reaches them only when a target or a matched record cites them: mods/sweep-zones:tags.md, mods:domains/game-interfaces.md, mods:overview.md, tags.md. Give them `applies_to` or tags through the write path.

### Store `C:/dev/ONI-Mods/common`

Scope here: `common/.context`, `common/tools/TestRunner/.context`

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

⚠ 2 record(s) in these 2 nodes declare no coverage and no tags and name no source path, so a brief reaches them only when a target or a matched record cites them: domains/tooling-friction.md, tools/TestRunner:tags.md. Give them `applies_to` or tags through the write path.

**Report back, don't write.** You have no write path here — what follows goes back to the coordinator in your report, not into `.context/`. Once you have opened what this work needed: did anything above turn out not to apply once you opened it (nothing above, if nothing was shown)? Did anything that actually governs this work fail to appear here at all — the miss only you can see? Did any pointer's stated one-line reason not match what its record actually says (nothing above, if nothing was shown)?

## 3. Checkpoint contract

**No checkpoints.** The coordinator sized this work at zero deliberately: this unit owes no progress file, because its only deliverable is its report. Zero is a number that was chosen, not a flag that was forgotten.

Write no checkpoint file, and do not invent one under another name — a file this contract does not name is scratch that nothing will read.

Do the work to its end and report. If you cannot finish, your report is what survives this lane: say in it what is done, what is not, and what you would do next.

## 4. Read-beyond licence

This is a strong default, not a cage — read beyond it whenever the task needs it.
