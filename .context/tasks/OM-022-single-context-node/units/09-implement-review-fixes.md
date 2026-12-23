# Unit 09 — implement (store writes): review fixes, and one friction entry

## Objective
Resolve review findings M1, m1 and m3 from `units/08-review-report.md`, and record the last friction entry.

## Scope
- IN:
  1. common store `C:/dev/ONI-Mods/common` (branch `OM-022-single-context-node`, checked out), one change-set:
     - M1: `standards/naming-conventions.md` block `blk-8ff7fead9871` (ModCheck › Files and Directories) still says "The ICON store for the tool is `common/tools/ModCheck/.context`". Drop or reword that bullet so it is true now (the tool's knowledge lives in common's single node: `domains/ModCheck/` and the ModCheck sections of the standards).
     - m1: `domains/StringsTemplate/overview.md` block `blk-04261b4be94e` ("outside this node") and `standards/code-style.md` block `blk-233f0aed6e04` ("all in the node root"): reword "node" to the tool's folder, which is what they mean.
     - Commit in common, staging only `.context/` paths: `OM-022: review fixes`.
  2. Root store `C:/dev/ONI-Mods`, one change-set:
     - m3: give ADR-002 (the one-node decision) coverage of `.context/**` through the route `adr-discipline` names for a decision's coverage.
     - Friction: a `## 2026-12-22 OM-022 unit 07: ...` section in `.context/domains/tooling-friction.md`, in the shape of the other 2026-12-22 OM-022 sections. Finding: `ks write schema --row meta`'s `scope` property text says a declared scope is changed through `fields`, while the `fields` description says a different value is refused (read from the schema, not run); the working route was a protected `repair` (kind `correction`), which replaces the whole file. Evidence: `units/07-implement-followups-report.md`.
     - Commit in ONI-Mods, staging only the changed `.context/` files and your report: `OM-022: review fixes`.
  Both commit messages end with the trailer line `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Commit all created and modified files of this unit.
- OUT: anything else; `mods/corner-build-anything/publish/*`; the `common` gitlink; pushes.
- Acceptance: apply outputs; `ks check --strict` on both stores, 0 block; `ks brief --store C:/dev/ONI-Mods --for C:/dev/ONI-Mods/.context/overview.md --decisions` lists ADR-002; grep shows no `tools/<Tool>/.context` reference left in common outside `tasks/`. Quote the outputs.

## Context the packet does not carry
- Engine: `node C:/Users/thegr/.claude/plugins/cache/isochronous/ICON/3.2.0/bin/ks.mjs`. Scratch under `C:\Users\thegr\.claude\jobs\73b6bf75\tmp\om22-fixes`. Write files with the Write tool, not heredocs.

## Report
- File: .context/tasks/OM-022-single-context-node/units/09-implement-review-fixes-report.md
- Must contain: the new text of each changed block, the apply and check outputs, both commit shas, any friction you hit (report it, don't record it).
- Model tier: default
