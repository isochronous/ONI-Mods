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
