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
