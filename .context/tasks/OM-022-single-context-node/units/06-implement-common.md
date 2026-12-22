# Unit 06 — implement: collapse the oni-mods-common store to one node

## Objective
Execute the common-store half of the migration design, in the oni-mods-common repository checked out at `C:/dev/ONI-Mods/common`. Its 8 nodes (`.`, `tools`, and 6 tool nodes) become the single node at `common/`. Plan step "Migrate common store on its own branch (C1–C6, G2, V2)".

## Scope
- IN: the design report `C:/dev/ONI-Mods/.context/tasks/OM-022-single-context-node/units/03-design-report.md` §1–§12 is the plan. Follow §11 "Step 0" for common, then its common rows in order: C1 tags (51-term `tags.md`, with reworded `code-style`/`exception-handling` glosses) → G2 staged `git rm` → C2 standards (one file each, `## <Tool>` section per tool with `**Applies to:** tools/<Tool>/**`, 6 "See also" links to tool domain docs made plain text) → C3 per-tool domains → C4 overview → C5 projects (6 tool rows) → C6 protected `iconrc.json` `excludes: ["tools"]` (give a reason; Jeremy approved this design) → V2 = §12 items 1–4, 6, 8, 9 (common), and the common parts of 10.
- Step 0 in common: `git -C C:/dev/ONI-Mods/common fetch`, then `git switch -c OM-022-single-context-node origin/main`. Look at `git status` first: if the working tree is not clean, stop and report rather than carrying changes over.
- Build every change-set from the bytes on that branch (origin/main changed three tool documents after the design's simulation): re-derive counts, don't reuse the report's numbers.
- Store changes go only through `dispatch-context-write`. The only file operation outside the write path is G2, Jeremy-approved: `git rm -r` of `tools/.context` and the 6 tool `.context/` folders plus their `.gitattributes`.
- OUT: the ONI-Mods repository outside `common/` (another unit is migrating the root store right now; don't touch it or its index), pushes, PRs, merges.
- Acceptance:
  - Every apply output, plus V2 outputs, verbatim (or trimmed to the summary lines) in the report.
  - `ks check --store C:/dev/ONI-Mods/common --strict` exits 0 with no new blocking finding against a baseline captured before C1.
  - `ks map --store C:/dev/ONI-Mods/common --json` shows 1 node and 6 lessons.
  - The brief for `tools/TestRunner/Harness.cs` matches §12 item 6.
  - `git -C C:/dev/ONI-Mods/common diff --cached --name-only | grep -v '\.context/\|\.gitattributes$'` prints nothing.
  - Then commit in common on the new branch, staging by path only (never `-A`). One line: `OM-022: one context node`, then the trailer line `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Commit all created and modified files of this unit. Do not push.
- If an apply is refused and the cause is not obvious, stop at that change-set and report: do not improvise around the engine.

## Context the packet does not carry
- Engine: `node C:/Users/thegr/.claude/plugins/cache/isochronous/ICON/3.2.0/bin/ks.mjs`. Keep scratch under `C:\Users\thegr\.claude\jobs\73b6bf75\tmp\om22-common`, not in either repo.
- Write files with the Write tool, not Bash heredocs: heredocs collapse double backslashes and get cut near 8k chars.
- Read pointed blocks with `ks read --store C:/dev/ONI-Mods/common`, not whole large documents.

## Report
- File: C:/dev/ONI-Mods/.context/tasks/OM-022-single-context-node/units/06-implement-common-report.md
- Must contain: each change-set (ops, applied y/n, new paths), the G2 file count, V2 outputs, the branch name and commit sha in common, deviations from the design and why, any ICON friction you hit (report, don't record).
- Model tier: complex
