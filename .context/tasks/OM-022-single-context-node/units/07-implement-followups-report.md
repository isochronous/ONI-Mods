# Unit 07 report: friction and common META scope

## Landed (ONI-Mods, `.context/domains/tooling-friction.md`, one apply, exit 0)
| Section | Id |
|---|---|
| 2026-12-22 OM-022 unit 06: ks brief --for resolves a relative path against the shell cwd | blk-bac67899b952 |
| 2026-12-22 OM-022 unit 06: the protected iconrc write also wrote conformance_version | blk-77a8deae3a1b |
| 2026-12-22 OM-022 unit 06: ks tags at a store root listed no terms before the migration | blk-da5df20bcf8d |
| 2026-12-22 OM-022 unit 05: narrative.create cannot keep a migrated document's doc_id | blk-2bf4558260d6 |
| 2026-12-22 OM-022 unit 05: a witness digest cannot be carried across a copy | blk-00d65620fac8 |
| 2026-12-22 OM-022 unit 05: ks members list at root counts the nested store's tool rows | blk-737a16b8f4ae |

## META change (common)
`ks write schema --row meta`: the mode-less write refuses to change a declared scope, and no `fields` route exists for it. The one route is `meta` `repair` (kind `correction`, protected, ratified with `--confirm sha256:7d99c441...f7159`). Only the frontmatter changed: `scope: aggregator` to `scope: root` (the value the ONI-Mods root node declares; the enum offers root, aggregator, leaf, workspace). Body bytes unchanged. Prior bytes preserved at `common/.context/.ks/repair/tx-2026-12-22T22-28-39-991Z-9d85c4f1` (a `.ks` path, not staged).

## Checks
- ONI-Mods `ks check --strict`: 0 block, 9 advise.
- common `ks check --strict`: 0 block, 1 advise (linked-tree reachability); "a node's declared scope agrees with the structure it actually has" is 0 advise, so the aggregator advisory is gone.

## Friction (for the receiver to record)
- `ks write` with `fields.scope` on an existing META is refused by design, yet the `scope` property text says "a declared scope is changed through `fields`". The help sends you to a route that refuses; the only working route is a protected `repair` that replaces the whole file.
