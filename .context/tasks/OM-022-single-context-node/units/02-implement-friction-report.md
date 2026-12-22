# Unit 02 report: unit 01's six ICON friction findings recorded

Route: `ICON:dispatch-context-write`. Change-set `units/02-cs.json` (task scratch), one `section` op per finding with `create_section: true`, matching the document's one-section-per-entry pattern. Planned with `ks write plan`, landed with `ks write apply --apply`. Nothing committed, no branch switch.

## Sections landed in `.context/domains/tooling-friction.md`

| Heading | Id |
|---|---|
| 2026-12-22 OM-022 unit 01: a cross-node rename or move is refused as a missing document | blk-766547e50703 |
| 2026-12-22 OM-022 unit 01: no verb or prune class retires a node or its descriptor files | blk-1d3212384271 |
| 2026-12-22 OM-022 unit 01: narrative.remove does not report the documents that link to the one it deletes | blk-0751f7286ed8 |
| 2026-12-22 OM-022 unit 01: a trailing slash on --node is refused as naming no node | blk-d377860eee9a |
| 2026-12-22 OM-022 unit 01: retro.replay prepends and rotates, so older lessons land above newer ones | blk-e2f0211358a7 |
| 2026-12-22 OM-022 unit 01: the handoff brief omitted this document, the governing history for the task | blk-7868084cd747 |

## Apply output (tail)

```
validated against 27 rule(s); 6 check(s) had nothing to look at here; 4 subject(s) nothing checks yet
complete — C:/dev/ONI-Mods
what this write changed on disk, in the order it was attempted:
  replaced      C:/dev/ONI-Mods/.context/domains/tooling-friction.md
```
Each of the six sections reported "created; 0 line(s) removed, +5 line(s) added". The plan ran with no base digest (planned against sha256:ec821a90...f3b3).

## Check output

`ks check --store C:/dev/ONI-Mods`: every rule shows 0 block. Two rules show advise only: "no nested store spends task ids under this store's own prefix" (1 advise) and "every linked-tree document is reachable by following references" (13 advise). I did not run a check before the write, so I cannot say whether those advise counts moved. Neither is a block. Closing line: "nothing was written — this run is a report".

## Notes

- Finding 6 (brief omitted tooling-friction.md) is recorded as an entry as the spec asked. The document still has no tags and no `applies_to`, which is why briefs miss it. Adding coverage was out of scope.
- `git status` shows `M .context/tasks/OM-022-single-context-node/plan.md`. I did not touch it; it predates or is outside this unit.

## Friction I hit while writing (reported, not recorded)

- None with the engine. Plan and apply ran first time. One small point: the plan said "no base digest given ... planned against it as it is now", which is informational only.

## Brief feedback

- Applied: nothing in the brief's lesson pointers was needed; the spec and the source report carried everything. I did not open the 11 lessons.
- Missing: nothing that governs this write. The existing entries in tooling-friction.md were enough to set the shape.
- Wrong reasons: none.
