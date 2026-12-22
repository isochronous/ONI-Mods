# Unit 05 report: root store collapsed to one node

Engine: ICON 3.2.0 (`ks` = `node C:/Users/thegr/.claude/plugins/cache/isochronous/ICON/3.2.0/bin/ks.mjs`). Every change-set was built by script from the working tree (HEAD `fc56ede`, after the 876c63f merge), not from the design report's numbers. Scripts and change-sets are in `C:\Users\thegr\.claude\jobs\73b6bf75\tmp\om22-root\`: `lib.js`, `r1.js`, `r2.js`, `build.js` (R3–R21), `r22.js` (R22–R24), `adr2.json`. The source bytes were snapshotted with `git archive HEAD` into `om22-root/snap/` before G1. Plan and apply outputs sit beside them (`r1-plan.txt`, `r1-apply.txt`, `plan-*.txt`, `apply-*.txt`).

Baseline before R1: `ks check --strict` exit 0, "297 files, 2057 records, 20 nodes", findings 15 × `docs.orphaned` and 1 × `task-prefix.shared-with-nested-store` (all advise). Saved as `pre-check.json` and `pre-sweep.json`.

## Change-sets

Every apply exited 0 and ended "validated against 27 rule(s) … complete — C:/dev/ONI-Mods". None was refused and none was protected.

| # | File | Ops | Applied | New paths |
|---|---|---|---|---|
| R1 | `r1.json` | 57 × `tags.section` (`create_section`) | y | none (`tags.md` updated). Re-derived: 29 root terms, 57 new, 0 gloss conflicts, `placeholder` skipped |
| R2 | `r2.json` | 1 × `adr.ingest number: 1`, frontmatter `tags: harmony-patching, saved-state`, `applies_to: mods/ovagros-overhead/**` | y | `decisions/001-ceiling-ovagro-is-a-hidden-plant-and-vine-pair-reached-through-the-vanilla-seed.md`; `decisions/README.md` index updated. Writer: "ADR-001 … (verbatim ingest)" |
| G1 | git | `git rm -r -q` (staged) | y | 298 files: 275 under `mods/.context` + the 18 mod `.context/`, `mods/.gitattributes`, the 18 node `.gitattributes`, and the 4 strays. The untracked `mods/u60-mod-fixes/.gitattributes` held only the 7 ICON lines, so it was deleted |
| R3 | `r3.json` | 5 creates | y | `standards/README.md`, `code-style.md` (37 blocks, 17 `**Applies to:**`, 22048 B body), `error-handling.md` (38, 17, 18830 B), `naming-conventions.md` (29, 17, 14530 B), `player-facing-text.md` (`mods/*/CHANGELOG.md`, `mods/*/README.md`, `mods/*/publish/**`, witness none) |
| R4 | `r4.json` | 2 creates | y | `domains/game-interfaces.md` (`mods/*/src/**`), `domains/game-storage.md` (`mods/**/src/**/*.cs`) |
| R5–R21 | `r-mod-<mod>.json` × 17 | 3 creates each (51) | y, all 17 | `domains/<mod>/{overview,entities,glossary}.md` for bitshifter, corner-build-anything, detect-any-element, dont-count-eggs-on-rails, jumper-bridges, just-fall-already, motion-sensor-range, multichannel-critter-sensor, natural-backwalls-everywhere, no-magic-fridges, refined-building, salty-surf, smart-weight-plate, storage-pod-redux, sweep-zones, upgrade-planner, vent-freeze-fix. Overview: `mods/<mod>/**`, witness none. Entities and glossary: `mods/<mod>/<old selector>` with the source witness class kept (23 `loose`; 11 entities had none and still have none). Example: "coverage recorded over 15 files; tags: cleaning-errands, toolbar-tool" |
| R22 | `r22.json` | 3 × `overview.section` (What this is, Where things are, new Mods) + 1 × `overview.describe` | y | none |
| R22b | `r22b.json` | 1 × `overview.section` (Where things are) | y | none. Links the four domain notes (see deviations) |
| R23 | `r23.json` | 3 × `cover` | y | none. "testing/integration-testing.md — applies_to (+1) recorded", same for unit-testing, "domains/game-updates.md — applies_to (-1) recorded" |
| R24 | `r24.json` | 1 × `projects` with 23 rows | y | none. "projects.md — 23 pointer row(s) added" |
| ADR-002 | `adr2.json` | 1 × `adr.create`, tags `knowledge-store` | y | `decisions/002-each-knowledge-store-in-oni-mods-is-one-node-scoped-by-applies-to.md`; index updated |

Block ids: 552 ids carried. All 1402 source ids are accounted for, except 848 shared-standards ids in the 16 non-sweep-zones copies, which merged into the sweep-zones copy's ids as designed, and the 2 ids of the ovagros TODO overview, which was dropped. The cited ids `blk-279f9dc39e51` and `blk-2d2edc3c3db1` survive.

## V1

1. `ks check --store C:/dev/ONI-Mods --strict --baseline pre-check.json`: **exit 0**, "82 files, 908 records, 1 node", "baseline 0 new blocking findings introduced against this baseline · 0 standing blockers disregarded". Findings: 8 × `docs.orphaned` (the 8 workflows documents, all already in the baseline) and 1 × `task-prefix.shared-with-nested-store` (`common`). `new_findings []`. The first run, before R22b, had 2 new advise orphans (game-interfaces, game-storage). R22b cleared them, along with the pre-existing game-updates and tooling-friction orphans.
2. `ks sweep --json`, compared with the baseline. Before: drift 3 (bitshifter entities and glossary, sweep-zones glossary), 1 `coverage.selector-matches-nothing` (game-updates), 15 orphaned, 3 singleton terms, 1 untagged node. After: **0 `witness.drift`, 0 `selector-matches-nothing`**, 8 orphaned, 11 `records.promote-candidate` (expected: specifics blocks), 68 `coverage.no-witness-mode` (inform, was 63), 1 `uncovered-churn`. The witnesses were re-derived on create, so the old drift is gone.
3. `ks generated verify --store C:/dev/ONI-Mods`: "every generated artifact matches the sources it is generated from (4 registered)."
4. `ks map --json` counts: `{"records":908,"decision":2,"reference":889,"lesson":17,"nodes":1,"files_read":82}`. There are 2 decisions, not 1, because ADR-002 is counted too.
5. `ks brief --for mods/sweep-zones/src/SweepZones/ZoneStore.cs` (6331 B, 28 of 28 candidates). It returned everything §12 item 5 expects:
   - `domains/sweep-zones/{entities,glossary,overview}.md`;
   - `blk-e3db311484c0`, `blk-5e96eee2377c`, `blk-0d8ba70b7c33` (the Sweep Zones Redux specifics);
   - `standards/{code-style,error-handling,naming-conventions}.md` once each;
   - `testing/integration-testing.md`, `testing/unit-testing.md`;
   - `domains/game-updates.md`, `game-interfaces.md`, `game-storage.md`.

   It also returned `blk-c603763d457b` (Game Components, once, by source-mention), `standards/README.md` and `workflows/ci-cd.md` (link-hop), and 11 lessons. **No other mod's `domains/`.**
7. `ks members list`: "32 members · 2 stores". That is `common` plus `mods` plus 23 mod rows, plus common's `tools` and 6 tools through the common store (unit 06's in-flight state). `ks members find sweep-zones` printed `C:/dev/ONI-Mods/mods/sweep-zones` and exited 0.
8. `ks tags --store C:/dev/ONI-Mods`: **86 terms**.
9. `ks integrate --at C:/dev/ONI-Mods` (plan only, exit 0): "25 node(s) to write, in this order: mods/fast-wireless-automation-fix → … → mods → ." This is the documented limit; the plan was not applied (ADR-002).
10. `find . -name .context -type d -not -path '*/.git/*'` gives `./.context` and `./common/.context`. `git ls-files '*.gitattributes'` gives `.gitattributes` and **`mods/injury-report/.gitattributes`** (see deviations).

## Commit

`OM-022: collapse the mods nodes into the root node`, sha in the hand-back (the report is part of the commit). Staged by path:
- `.context` (minus `tasks/.../plan.md` and `units/06-implement-common-report.md`, which are not this unit's);
- the 298 `git rm`'d paths.

Not staged: `common`, `mods/corner-build-anything/publish/*`.

## Deviations from the design, and why

1. **Counts re-derived.** There are 23 tracked mod folders, not 22: `injury-report` came in with main. That gives 23 `projects.md` rows and "23 mods" in the root overview. G1 is 298 files, not 302.
2. **`mods/injury-report/.gitattributes` is still tracked.** It holds the same 7 ICON lines as the 4 strays, but Jeremy's approval named only fast-wireless-automation-fix, fridge-thresholds-extended, slicksters-arent-special and smooth-borders. Removing it needs his word.
3. **Per-mod overview `.context/` bullet and paragraph.** The design drops them. I replaced each with one line linking `entities.md`, `glossary.md` and `../../standards/README.md`. Six overviews (bitshifter, corner-build-anything, detect-any-element, dont-count-eggs-on-rails, jumper-bridges, just-fall-already) carry that pointer as a paragraph, not a bullet. Replacing keeps entities and glossary reachable by links. The 4 overview descriptions that mentioned "`.context` folders" were trimmed to drop that phrase.
4. **The root overview took an extra `describe`** ("its 23 mods under mods/ with a line on each"), because the description said 17. "Where things are" absorbed the per-mod layout bullets from the old `mods/` overview.
5. **R22b** is a second section write that turns the backticked domain notes in "Where things are" into links. The first V1 check showed game-interfaces and game-storage as new orphans.
6. **The Mods section has 6 unlinked lines, not 5:** fast-wireless-automation-fix, fridge-thresholds-extended, injury-report, ovagros-overhead, slicksters-arent-special, smooth-borders. Their one-liners came from each README or `mod.yaml` (the old `mods/` overview listed only 17).
7. **`doc_id`s were re-minted.** `narrative.create` has no `doc_id` field, so every created document got a new one. The old doc ids are cited only in old task scratch files (`tasks/OM-002…/work/*.json`), never in a record.
8. **Witness digests were re-derived** on create (the schema gives no way to carry one), so the 3 baseline `witness.drift` findings are gone, not carried over as the design expected.
9. `player-facing-text.md` line 48 still says "(`workflows/ci-cd.md` in the root node, section Release)". This is verbatim and still true.
10. ADR-002's decision text says "an `integrate` or `init` plan that proposes nodes under `mods/` or `tools/` is never applied", as the design asked. It also notes that common follows the same shape.

## ICON friction (report only)

1. **`narrative.create` cannot keep a `doc_id`.**
   - *Invocation:* a create carrying a migrated document's body.
   - *What it did:* minted a new `doc_id`. The schema has no field for one, unlike `adr.ingest`, which lands bytes verbatim.
   - *Expected:* a migration copy can keep its document identity, as it keeps its `blk-` ids.
   - *Done instead:* accepted the new ids. Nothing in the store cited the old ones.
2. **The witness digest cannot be carried across a copy.** The digest is "DERIVED … never supplied here", so a migrated record's drift history resets on copy. It was harmless here: the drift disappeared.
3. **`ks members list` counts common's tools through the common store** while that store still has tool nodes. The count, 32, mixes both stores' rosters. Expected, but easy to misread as root rows.
4. **No new apply refusal.** G1-before-copies made the duplicate-id refusal (design point 8) moot, as planned.

## Packet feedback (§2 of handoff-5)

- **Not applicable once opened:** the 34 standards-block pointers (17 × "try/catch", 17 × "Game Components") are the duplicate copies this unit removed, matched by source-mention. They governed nothing about the migration.
- **Missing:** the design report and plan `## Decisions` (by path, as given in the spec). `domains/tooling-friction.md` entries on the write path were not needed.
- **Wrong reasons:** none.
