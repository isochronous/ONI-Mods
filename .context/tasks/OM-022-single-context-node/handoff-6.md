# Handoff — OM-022-single-context-node

**Scope:** `common/.context`, `common/tools/TestRunner/.context`, `common/tools/TestRunner`
**Store:** `C:/dev/ONI-Mods/common` — the store the brief below was computed from.
**Task scratch:** `C:/dev/ONI-Mods/.context/tasks/OM-022-single-context-node/` — tracked, write-path exempt, never authoritative ([IF-1.C]). ⚠ It is in the TASK's own store, which is not the store above: this scope reached across checkouts. The coordinator chose it with `--store`, or by the checkout it was standing in.

You are reading this because a coordinator passed you its PATH. It is a file, it stays a file, and you can
re-read it after anything truncates your context. Nothing below was passed to you as a payload.

## 1. Task spec

Source: `.context/tasks/OM-022-single-context-node/units/06-implement-common.md`

```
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
```

## 2. What applies here

The next hop is `ks read`: read the pointer, not the file it sits in.

Open this store's pointers with `ks read --store C:/dev/ONI-Mods/common`: an id here is this store's own, and the same id can name a different record in another.

POINTERS, not contents — ids, one line each, and why each matched. Open what the task needs; the budget was
spent selecting these so yours can be spent reading them.

blk-3ca89d57dfde · reference
  What this is
  tools/ModCheck/.context/overview.md#what-this-is · names tools/TestRunner/Invoke-OniTests.ps1 → tools/TestRunner
tools/TestRunner:domains/entities.md · reference
  TestRunner's entities: TestRunnerMod, Session members, TestCase and TestResult, TestBehaviour,…
  tools/TestRunner/.context/domains/entities.md · *.cs, Kit/**/*.cs, *.ps1, *.csproj, *.yaml → tools/TestRunner
tools/TestRunner:standards/code-style.md · reference
  TestRunner's C# and PowerShell style: indentation and braces, C# 9 on net48 through TestRunner.…
  tools/TestRunner/.context/standards/code-style.md · *.cs, Kit/**/*.cs, *.ps1, *.csproj → tools/TestRunner · linked from standards/error-handling.md · linked from standards/naming-conventions.md
tools/TestRunner:standards/error-handling.md · reference
  How TestRunner turns problems into results: the five test statuses, session statuses from Sessi…
  tools/TestRunner/.context/standards/error-handling.md · *.cs, Kit/**/*.cs, *.ps1, *.csproj, *.yaml → tools/TestRunner · linked from domains/entities.md · linked from standards/code-style.md
tools/TestRunner:standards/naming-conventions.md · reference
  Naming in TestRunner: files and run folders, the two namespaces, patch classes, Reflect handles…
  tools/TestRunner/.context/standards/naming-conventions.md · *.cs, Kit/**/*.cs, *.ps1, *.csproj, *.yaml → tools/TestRunner · linked from domains/entities.md · linked from standards/code-style.md
tools/TestRunner:domains/glossary.md · reference
  TestRunner glossary: the abbreviations ONI, SO, HUD and DLL, and definitions of harness, kit, f…
  tools/TestRunner/.context/domains/glossary.md · linked from domains/entities.md
blk-647210c6a78a · reference
  What this is
  tools/.context/overview.md#what-this-is · names tools/TestRunner/Invoke-OniTests.ps1 → tools/TestRunner
blk-6c2bbf052519 · reference
  Where things are
  tools/.context/overview.md#where-things-are · names tools/TestRunner/Invoke-OniTests.ps1 → tools/TestRunner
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
