# Unit 04 — implement (store write): record unit 03's ICON friction

## Objective
Record the ICON friction findings from unit 03 in the root node's `domains/tooling-friction.md`, through the write path (`dispatch-context-write`, change-set applied with `ks write`).

## Scope
- IN: `.context/domains/tooling-friction.md` (root store `C:/dev/ONI-Mods`). One dated `## 2026-12-22 OM-022 unit 03: ...` section per finding, in the shape the 2026-12-22 OM-022 unit 01 sections (landed by unit 02, e.g. blk-766547e50703) already use: the invocation, what it did, what was expected, what was done instead.
- Source: `.context/tasks/OM-022-single-context-node/units/03-design-report.md`, section "ICON friction (report only; the coordinator records it)", plus its brief-feedback note that the packet missed the relevant tooling-friction entries (blk-37372ca436a2, blk-f52a5dcb40e8, blk-df578066c6b1, blk-e187959e96f3, blk-2dfcc5b0839b) and the main-only mods docs. Record that as one entry too.
- OUT: any other store record; task files other than your report; commits.
- Acceptance: `ks write` apply output showing the change-set landed; `ks check --store C:/dev/ONI-Mods` with no block finding. Include both outputs.

## Context the packet does not carry
- The branch was just merged with origin/main (876c63f); the friction document may have new entries from main. Build the change-set from the file as it is now.
- Nothing under `.context/` is hand-edited. Do not commit or switch branches. Leave `common` and `mods/corner-build-anything/publish/*` alone (not ours).

## Report
- File: .context/tasks/OM-022-single-context-node/units/04-implement-friction-report.md
- Must contain: headings landed with their `blk-` ids, apply and check output, any friction you hit yourself (report it, do not record it).
- Model tier: default
