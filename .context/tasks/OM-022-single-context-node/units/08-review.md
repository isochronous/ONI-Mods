# Unit 08 — review: both store migrations

## Objective
Pre-completion review of OM-022's migration in both repositories before the PRs open.

## Scope
- IN (read-only):
  - ONI-Mods `git diff 876c63f..HEAD` on branch OM-022-single-context-node (876c63f is the merge of origin/main; everything after it is this task's). Main changes: 0a0c3f5 (root collapse), 8caab43, 2863976.
  - oni-mods-common at `C:/dev/ONI-Mods/common`, `git diff origin/main..OM-022-single-context-node` (eb29ec6, 83febbc).
  - Judge against the design (`units/03-design-report.md`) and plan.md `## Decisions` (Jeremy's rulings).
- Check, at least:
  1. **Nothing lost.** Every unique block or document in the removed nodes (snapshot them with `git show 876c63f:<path>` / `git show origin/main:<path>` in common) has a counterpart at the new root, apart from the scaffold the design lists as dropped. Spot-check at least 4 mods and 2 tools in full, and do an id-level count for all of them. Main's late docs (player-facing-text, game-storage, injury-report) are present.
  2. **Coverage.** Selectors are repo- or store-relative and match files: entities/glossary narrow (`mods/<mod>/src/<Mod>/**`), overview `mods/<mod>/**`, specifics blocks `mods/<mod>/**`, tools `tools/<Tool>/**`. Run briefs for one source file in 3 different mods and 2 tools; each returns its own records and no other mod's/tool's domain docs.
  3. **Links.** No dangling relative link, and nothing that points into a removed `.context/`.
  4. **Ids and tags.** No duplicate `blk-` ids; the cited ids blk-279f9dc39e51 and blk-2d2edc3c3db1 resolve; tag glosses read right for their store.
  5. **Prose.** Overviews, ADR-002 and READMEs describe the one-node layout correctly, with no leftover "each mod is its own node" text anywhere in either store (outside `tasks/` and dated friction/retro history).
  6. **Hygiene.** No staged or committed non-`.context` file other than the approved `.gitattributes` removals; `mods/corner-build-anything/publish/*` untouched; no scratch files committed (e.g. `units/02-cs.json`, `units/04-changeset.json` are task scratch and fine; anything outside `tasks/` is not).
  7. Run `ks check --strict`, `ks sweep`, `ks generated verify` on both stores and quote the summaries.
- OUT: any write or commit. Findings go in the report; fixes are another unit's.
- Use the ICON:code-quality-rules skill for how findings are graded.

## Context the packet does not carry
- Unit reports: units/05-implement-root-report.md, units/06-implement-common-report.md, units/07-implement-followups-report.md (deviations are listed there; judge them, don't just accept them).
- Engine: `node C:/Users/thegr/.claude/plugins/cache/isochronous/ICON/3.2.0/bin/ks.mjs`. Scratch under `C:\Users\thegr\.claude\jobs\73b6bf75\tmp\om22-review`.

## Report
- File: .context/tasks/OM-022-single-context-node/units/08-review-report.md
- Must contain: findings ranked critical / moderate / minor, each with evidence (command output or path:line) and a suggested fix; the check outputs; a verdict (ready / fix first).
- Model tier: complex
