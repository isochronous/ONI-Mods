# Unit 02 — implement (store write): record unit 01's ICON friction

## Objective
Record the six ICON friction findings from unit 01 in the root node's `domains/tooling-friction.md`, through the write path (`dispatch-context-write`, change-set applied with `ks write`).

## Scope
- IN: `.context/domains/tooling-friction.md` (root store `C:/dev/ONI-Mods`). One dated `## 2026-12-22 OM-022 unit 01: ...` section per finding, or one section with the six as sub-entries if the document's existing pattern groups a unit's findings. Follow the document's existing entry shape: the invocation, what it did, what was expected, what was done instead.
- Source: `.context/tasks/OM-022-single-context-node/units/01-explore-report.md` §10 (items 1–6) and the evidence it cites (§4 rows for cs1, cs3, cs5, cs6, cs7, cs10; §9 for item 6).
- OUT: any other store record; common/'s friction document; task files other than your report; commits.
- Acceptance: `ks write` apply output showing the change-set landed; `ks check --store C:/dev/ONI-Mods` shows no new block finding. Include both outputs in the report.

## Context the packet does not carry
- Nothing under `.context/` is hand-edited: change-sets only.
- Branch OM-022-single-context-node is checked out; do not commit or switch branches.

## Report
- File: .context/tasks/OM-022-single-context-node/units/02-implement-friction-report.md
- Must contain: the section headings landed with their new `blk-` ids, the apply and check output, any friction you hit yourself while writing (do not record it; report it).
- Model tier: default
