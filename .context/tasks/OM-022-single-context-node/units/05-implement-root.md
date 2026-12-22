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
