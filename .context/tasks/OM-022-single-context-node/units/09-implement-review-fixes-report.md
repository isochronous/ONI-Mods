# Unit 09 report: review fixes M1, m1, m3 and the unit 07 friction entry

## common store (commit 1788442 `OM-022: review fixes`)
One change-set (3 section ops, `write apply --apply`, exit 0), staged only `.context/standards` and `.context/domains/StringsTemplate`.

- M1, `standards/naming-conventions.md` block `blk-8ff7fead9871` (ModCheck › Files and Directories): the store bullet now reads "The tool's knowledge lives in common's single node: `domains/ModCheck/` and the ModCheck sections of the standards." The other two bullets are unchanged.
- m1, `domains/StringsTemplate/overview.md` block `blk-04261b4be94e`: "one folder up and outside this node" is now "outside this tool's folder".
- m1, `standards/code-style.md` block `blk-233f0aed6e04` (SaveRunner › Layout): "all in the node root" is now "all in the tool's folder".
- Diff: 3 files, 3 insertions, 3 deletions.

## ONI-Mods store
Change-set 1 (protected, `--confirm sha256:1136b664...05a07`, exit 0):
- m3: ADR-002 had no coverage declaration, and `adr` has no mode that sets `applies_to`, so a `repair` (kind `correction`) added the frontmatter lines `applies_to:` / `  - ".context/**"` and changed no other byte. Prior bytes are at `.context/.ks/repair/tx-2026-12-22T22-42-11-633Z-693e2de6` (not staged).
- Friction section `## 2026-12-22 OM-022 unit 07: the meta scope text points at a route that refuses` appended to `.context/domains/tooling-friction.md`.

`witness` mode on ADR-002 was refused: "does not say how closely it tracks the work it governs ... A decision record does not acquire a coverage claim through the write path." The `applies_to` declaration alone gives coverage, and I left it there rather than hand-editing a `witness:` line.

## Acceptance outputs
- `ks brief --store C:/dev/ONI-Mods --for C:/dev/ONI-Mods/.context/overview.md --decisions` now lists `ADR-002 · decision · Accepted ... .context/** -> .context/overview.md`, matched by selector (before: no selector match).
- `ks check --strict` ONI-Mods: exit 0, "28 checks · 22 ran · 6 not run · 0 block · 9 advise · 0 inform".
- `ks check --strict` common: exit 0, 0 block.
- `git grep -nE "tools/[A-Za-z]+/\.context" -- . ':!.context/tasks'` in common: no matches.

## Commits
- common: 1788442
- ONI-Mods: see the final message (created after this report).

## Friction (to be recorded by the receiver)
- `ks write apply` with a `witness` op on a decision with no declared claim is refused, and no mode lets a decision declare one: `adr` has no mode for `applies_to` or `witness`, so giving an existing decision coverage took a protected `repair` of the whole file, the same shape as the unit 07 finding. The adr-discipline operation table lists `witness` as "recording the coverage digest a decision's own declarations call for" but does not say a decision's declarations can only be added by `repair`.
- A shell mistake of mine (a stray empty `python -` heredoc) left a REPL process in the background; stopped with TaskStop. No store effect.
