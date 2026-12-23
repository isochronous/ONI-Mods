# Unit 01 report — explore: inventory and the engine's route to one node

Engine: ICON 3.2.0 (`ks` = `node C:/Users/thegr/.claude/plugins/cache/isochronous/ICON/3.2.0/bin/ks.mjs`).
Nothing was written to the store. Every change-set below was run through `ks write plan` only (scratch files outside the repo).

## 1. Topology today

`find . -name .context -type d` lists 28 `.context/` directories in two stores:

- **Store `C:/dev/ONI-Mods`**: 20 nodes. `ks map --json` counts: `records 2032, decision 1, reference 2017, lesson 14, nodes 20, files_read 295`.
- **Store `C:/dev/ONI-Mods/common`** (submodule oni-mods-common): 8 nodes. `records 508, decision 0, reference 502, lesson 6, nodes 8, files_read 98`.

`common` is a separate store because it is a separate git repository. `ks brief --store . --for common/tools/TestRunner/Harness.cs` is refused: "these targets are in the store C:/dev/ONI-Mods/common". `ks resolve ... --explain` reports "2 coordinated commits — one per checkout". `lib/topology/nodes.mjs#governingNode` stops climbing at the first directory that has `.git` (`if (repoTop && dir === repoTop) break;`), and `common/.git` exists (`gitdir: ../.git/modules/common`). So removing `common/.context` does **not** put `common/**` under the root store. Those paths would belong to no store at all (see Risks).

`ks check --store .` gives 0 block, 14 advise: 13 "every linked-tree document is reachable" and 1 "no nested store spends task ids under this store's own prefix". `ks generated verify` matches on both stores. `ks write status` shows nothing outstanding on either store.

## 2. Inventory table

Files per directory, from `find <node>/.context -type f` (`.ks/` and `tasks/` excluded). Records come from `ks map --json`. Tags come from `ks tags --node <n> --json`, and every node has 0 undeclared-carried terms.

| Node | Root files | decisions/ | domains/ | standards/ | retrospectives/ | other | narrative docs / blocks | tag terms | decisions | lessons |
|---|---|---|---|---|---|---|---|---|---|---|
| `.` (root) | .gitignore META iconrc overview projects tags | README | game-updates, tooling-friction | — | icon.md (11 entries) + archive/icon.md (3) | testing/ 2, workflows/ 9 (with task-plan phase files) | 15 / 192 | 29 | 0 | 14 |
| `mods` | .gitignore META iconrc overview projects | README | game-interfaces.md | — | — | — | 2 / 4 | 0 (no tags.md) | 0 | 0 |
| 17 full mod nodes (bitshifter, corner-build-anything, detect-any-element, dont-count-eggs-on-rails, jumper-bridges, just-fall-already, motion-sensor-range, multichannel-critter-sensor, natural-backwalls-everywhere, no-magic-fridges, refined-building, salty-surf, smart-weight-plate, storage-pod-redux, sweep-zones, upgrade-planner, vent-freeze-fix) | .gitignore META iconrc overview projects tags | README | README, entities, glossary | README, code-style, error-handling, naming-conventions | shared.md (header only, 0 entries) | — | 9 / 86–111 each | 8–18 each | 0 | 0 |
| `mods/ovagros-overhead` | same six | README + **001-ceiling-ovagro…** (Accepted, tag `placeholder`) | README | README | shared.md (0) | — | 5 / 5 | 1 (`placeholder`) | 1 | 0 |
| common `.` | .gitignore META iconrc overview projects (no tags.md) | README | tooling-friction.md (1 entry) | — | icon.md (6 entries) | .ks/repair/ (old tx, write status clean) | 2 / 3 | 0 | 0 | 6 |
| common `tools` | .gitignore META iconrc overview projects | README | — | — | — | — | 1 / 2 | 0 | 0 | 0 |
| common tools/{ModCheck, SaveRunner, TestRunner, Translations/StringsTemplate, WorkshopUpload, WorldgenDriver} | .gitignore META iconrc overview tags (no projects.md) | README | README, entities, glossary | README, code-style, error-handling, naming-conventions | shared.md | — | 9 / 54–93 each | 11, 15, 25, 12, 16, 16 | 0 | 0 |

`ks tags` counts per mod are bitshifter 14, corner 8, detect 14, dont-count 10, jumper 14, just-fall 10, motion 14, multichannel 18, backwalls 16, fridges 10, ovagros 1, refined 8, salty 11, weight-plate 15, storage-pod 16, sweep-zones 11, upgrade-planner 16, vent-freeze 12.

Six mod folders have no node: fast-wireless-automation-fix, fridge-thresholds-extended, injury-report (untracked), slicksters-arent-special, smooth-borders, u60-mod-fixes. `ks integrate --at .` (plan only) would scaffold a node for each of them.

### Files that are identical in every node

`sha1sum` over each file across all 24 non-root, non-aggregator nodes:

- `decisions/README.md`: 23 identical, 1 different (ovagros, with its index row)
- `retrospectives/shared.md`: 24 identical (4-line header, no entries)
- `.gitignore`: 24 identical
- `iconrc.json`: 24 identical (`repo_type: project`, `OM`, `main`)

Every node's `META.md` holds only `scope:` plus two `TODO(owner)` sections, with no authored content. `projects.md` rows: root has `common`, `mods`; `mods` has 18 mod rows; each mod lists its csproj folders; common `.` has `tools`; common `tools` has 6 tool rows.

### Generated artifacts

`ks generated list` shows 4 registered artifacts: the adr-index (`decisions/README.md` region), the operating-stub (`CLAUDE.md`), `.claude/rules/*` and `.github/instructions/*`. No CLAUDE.md, `.claude/rules` or `.github/instructions` exists in either repo. The only generated region in use is each node's ADR index.

Each node also has a `.gitattributes` beside its `.context/`, written by the gitattributes writer: 24 in ONI-Mods (`mods/` plus every mod folder) and 7 in common.

### Ids that other records cite

- Block ids: 2308 across both stores, 0 duplicates. Doc ids: 178, 0 duplicates. Checked over both `ks map --json` payloads.
- Node-qualified citations (`<node>:<path>`) in durable records appear only in `.context/domains/tooling-friction.md` and `.context/retrospectives/archive/icon.md`. One example: `mods/ovagro-overhead:decisions/001`, which also carries the pre-rename spelling. The other ~600 hits are in `tasks/**` handoffs, which are scratch. `ks rename --check "tools/TestRunner:standards" --repo .` swept 2098 tracked files and found 104 sites, all in task handoffs. The gitlink failure logged on 2026-10-18 no longer happens.
- Relative links inside nodes: 402 `](*.md)` links across the mod and tool nodes. Examples: `overview.md` → `domains/entities.md`, `standards/code-style.md` → `naming-conventions.md`, and tool `entities.md` → `../standards/…`. If documents move into per-mod subfolders, all of these have to be repointed.
- Coverage selectors are node-relative. Each mod node has 5 docs with `applies_to` such as `src/**` and `src/SweepZones/**`. Each tool node has 4 docs with `*.cs`, `Kit/**/*.cs`, `*.ps1` and similar. That is 109 docs in all. Grep finds `witness` in 23 docs. Every one of these selectors breaks once the document sits at the root.

## 3. Duplicate vs unique content

Blocks were split by heading, `**Id:**` and `**Tags:**` lines stripped, and hashed (scratch script `dup.js`).

**Mod nodes (17).**

| doc | blocks identical in ≥16 of 17 nodes | blocks unique to one node |
|---|---|---|
| standards/code-style.md | 22 (122 lines per copy) | 17 (102 lines total): the `### <Mod> specifics` block |
| standards/error-handling.md | 23 (104 lines) | 17 (87 lines) |
| standards/naming-conventions.md | 14 (69 lines) | 17 (92 lines) |
| domains/entities.md | 3 (5 lines: headings) | 171 (1047 lines) |
| domains/glossary.md | 3 (5 lines) | 200 (735 lines) |

The diff for sweep-zones against bitshifter `code-style.md` (normalised) is 19 lines, all in the "specifics" block. The three standards are one body seeded by OM-001 populate-context, plus one mod-specific block each (`grep -l specifics` hits 51 = 17×3). `entities.md`, `glossary.md` and `overview.md` ("What this is", "Where things are") hold mod-specific knowledge worth keeping. Some entities blocks, such as "Game Components" and "Missing member", are near-identical across mods but not byte-identical (friction entries for OM-012, OM-015 and OM-020). Merging those takes a judgement call. The README indexes, META, iconrc, .gitignore, shared.md and decisions/README are pure scaffold.

**Common tool nodes (6).** The tools are mostly unique. code-style has 7 blocks shared by ≥2 tools against 47 unique (270 lines), error-handling 5 vs 58, naming 6 vs 38, entities 3 vs 75, glossary 3 vs 60. The SaveRunner and WorldgenDriver standards differ by 75–110 lines. These were written per tool, not seeded from one copy.

**Root vs common.** Both have a `domains/tooling-friction.md`. The root one has 31 entries and the common one has 1 (`2026-11-12 OM-014 unit 05: ks read on a handoff packet`). That is a path collision, and the entries have to be merged.

### Tag dictionaries

There are 116 distinct declared terms across all nodes, and 53 of them are declared in more than one node. Root declares 29. The other nodes declare 102 distinct terms: 15 are already in root, all with the same gloss, and **87 are new to root**. Each copy of a term has its own `blk-` id per node, so a merge keeps one id per term. Only two terms have conflicting glosses:

- `code-style`: "…a mod's C# source code" in 20 nodes, "…the tool's C# source code" in ModCheck, StringsTemplate and WorkshopUpload.
- `exception-handling`: "…where a mod catches…" in 5 nodes, "…where the tool catches…" in 3 nodes.

New-to-root terms include `placeholder`, used only by the ovagros decision. The full list is in the scratch output of `tags.js`.

## 4. Engine route per migration step

From `ks --help`, `ks write schema --all`, and plans:

| Step | Route | Status | Evidence |
|---|---|---|---|
| Move a whole document between nodes | `narrative.rename` | **Unsupported** | Schema: "`from` and `target` both have to be documents … **in this one node**". A change-set writes one node (`node` envelope field). Plan cs1 (node `.`, `from: mods/sweep-zones/.context/domains/entities.md`) was refused: "does not exist; a rename needs a document to move". It resolved inside the root `.context/`. cs2 with `../` was refused: "'..' is not part of a node-relative path". |
| Move a section between nodes | `narrative.move` | **Unsupported** | Plan cs3 was refused the same way: "does not exist; a move needs a document to take the section out of". |
| Rename inside one node (e.g. into a subfolder) | `narrative.rename` | Supported | Plan cs4 (node `mods/sweep-zones`, `domains/entities.md` → `domains/sweep-zones/entities.md`) was planned as protected. It reports "domains/README.md (1), domains/glossary.md (2), overview.md (1) link to the old path … the apply is refused for each one they do not repoint". This does not help cross-node. |
| Copy content into root | `narrative.create` with `body` = source bytes | Supported (re-authoring, not a move) | Plan cs9 created `domains/sweep-zones/glossary.md` at root. The plan payload carries the source's 11 `blk-` ids unchanged (same set as the source). Frontmatter is composed from fields, so `doc_id` is not carried and `applies_to` is restated, e.g. `mods/sweep-zones/src/**`. Not verified on disk: whether the landed file keeps the ids. Until the source is removed in a second change-set (another node, not atomic), the same ids exist in two nodes. |
| Copy overview.md content | none for `overview.md` as source or destination of rename/move ("`overview.md`, `roadmap.md` and `tags.md` are refused at either end") | Re-author by hand | `overview.create/section/preamble` exist, but only for a node's own overview. |
| Fix coverage after the copy | `narrative.cover` (add/remove selectors) + `narrative.witness` | Supported | Schema: `cover`, `witness` modes. `create` also takes `applies_to` and `witness` directly. |
| Delete a source narrative doc | `narrative.remove` naming every top-level section | Supported (protected) | Plan cs7: "remove .context/domains/glossary.md (this change-set's own plan emptied it of its last section (#157))". It did **not** flag the 3 inbound links (README, entities, overview) the way `rename` does. |
| Delete a node's `tags.md` | `tags.remove` all terms | Supported (protected) | Plan cs8: "remove .context/tags.md (… emptied it of its last section)". |
| Delete META.md, iconrc.json, overview.md, projects.md, decisions/README.md, retrospectives/shared.md, .gitignore, standards/README.md | `prune` | **Unsupported** | Plan cs5 refused each one: "… routing row declares no `removable_by` capability, so this write path may not remove it … the rows that declare a `removable_by` capability are canon/… and pins/…; silence denies". `decisions/README.md`: "not a destination with a writer of record (derived-destination)". |
| Delete a whole `.context/` dir / unwire a node | `prune` from the parent | **Unsupported** | Plan cs6 (`../mods/sweep-zones/.context/`): "invalid-target … Nothing was removed". There is no demote/unwire verb in `ks --help`. `integrate` is "Strictly additive: never deletes, demotes or reorders". In `lib/topology/nodes.mjs` a node is "a directory carrying its own `.context/`", so the node goes away only when the directory does, by `git rm`. Precedent: the 2026-10-18 friction entries record `git mv` "at the user's direction" for a retro log and a node folder. |
| Remove a parent roster row (`projects.md` rows `mods`, `common`, mod rows) | `projects` (add / repoint only) or `projects.repair` | No removal mode; only a protected full-file `repair` | Schema: "Rows are ADDED — an existing row is never rewritten". `projects.md` itself: "a row is never deleted or reordered on your behalf". |
| Merge tag dictionaries | `tags.section` with `create_section: true` per term at root (from `ks tags --help`), then `tags.remove` at the source | Supported term by term | Each term gets a new root `blk-` id. Tags have to be declared before a `create` can carry them ("Every term has to be admissible or … the create itself is refused"). The two gloss conflicts need a person's decision. |
| Move the decision record | `adr.ingest` with `number: 1` at root | Supported | Plan cs11: "create .context/decisions/001-ceiling-ovagro-… ; update decisions/README.md … ADR-001 (verbatim ingest)". |
| Remove the source decision | `prune` | **Unsupported** | Plan cs12 refused: the file is NNN-slug, not a migration-source, and has no `removable_by`. |
| Renumber | `adr.renumber` | Not needed | Only for "two decision files in one node whose names carry one number". |
| Move common's 6 lessons into the root log | `retro.replay` (log `icon`) | Supported | Plan cs10: "retrospectives/icon.md — OM-016: SaveRunner memory probe (2 rotated to retrospectives/archive/icon.md)". It prepends, so replayed older lessons land above newer root ones (out of date order), and each replay rotates entries to the archive (cap 10; root holds 11 now). Removing them from common is `retro.remove` (protected). |
| Per-mod `retrospectives/shared.md` | — | Nothing to move (0 entries) | Deletion is unsupported (see prune). |
| Rebuild generated artifacts | `adr.reindex`; `stub.regenerate`; `ks generated verify`; `ks merge-generated` | Supported | `ks generated list`. Only adr-index is in use. |
| Remove node `.gitattributes` beside each node | `gitattributes` row | **Unsupported** (additive "add the missing lines"; no `removable_by`) | Schema `gitattributes`. |
| Stop `integrate` re-proposing per-mod nodes | `iconrc.json#nodes` / `#excludes` | **Unclear / likely unsupported** | `lib/scaffold/discover.mjs`: "The governing node itself cannot be declared: it is a node already", so `nodes: ["."]` is not available. `excludes` is read by the walk, but its effect on coverage and briefs is unverified. Editing an existing iconrc is protected. |
| `migrate-plan` / `migrate-apply` | — | Not a route | `migrate-plan --target .` reports "0 item(s) needing a plan action" for every node. It converges legacy layouts and does not collapse nodes. |
| Task folders | `prune` of `tasks/<id>/` | Supported for deletion (scratch lane class). Copying is plain file work (tasks are write-path exempt, IF-1.C) | `prune` schema: "a scratch lane directory (`tasks/<id>/`…)". |

**Summary.** The engine supports re-authoring content at root (create, cover, witness, tags.section, adr.ingest, retro.replay) and emptying narrative docs and tags.md at the source. It has no supported route to move a document or section across nodes, to delete the descriptor files (META, iconrc, overview, projects, decisions/README, shared.md, .gitignore, standards/README), to delete a source decision, to remove a roster row, or to remove a node. The only way to remove a node is `git rm` of its `.context/` (plus `.gitattributes`) outside the write path, which needs Jeremy's explicit direction under the 2026-10-18 precedent. Doing that also makes the per-node create/remove sequences mostly unnecessary: copy at root, then `git rm` the node.

## 5. Decision-number collisions

There are none. The whole tree holds one decision file: `find . -path "*/.context/decisions/*.md" ! -name README.md` returns only `mods/ovagros-overhead/.context/decisions/001-…`. Root `decisions/` holds only README (with an index region), and common holds none. `adr.ingest number:1` at root plans cleanly (cs11).

Task-id collisions do exist. Root has `.context/tasks/OM-012-u60-readiness` and `OM-013-fanout-gate`. Common has `OM-012-onimoono-harness` and `OM-013-onimoono-other-tools`. The folder names differ by slug, so nothing collides on disk, but the ids repeat. The same holds for retro headings `### OM-012:` and `### OM-013:` in the two logs. `ks resolve` already reports "counted with the nested store common (own git repository, same prefix, separate counter)", and `ks check` advises on it.

## 6. Task folders under nested nodes

No mod node and no `mods` node has `tasks/`. Only two `tasks/` exist: the root one (16 folders, OM-001 … OM-022) and common `.` (8 folders: OM-003, 004, 005, 012, 013, 014, 016, 018).

## 7. What common's own repo needs

- `common/.context` is committed in oni-mods-common: `git ls-files | grep -c .context/` = 459 tracked, 98 outside `tasks/`. It is on branch `main` at `7787574`, with uncommitted `tools/TestRunner/Harness.cs` and `Kit/TestContext.cs` that belong to someone else.
- Taking its knowledge out means a commit in oni-mods-common that deletes 8 `.context/` dirs and 7 `.gitattributes`, then a submodule pointer bump in ONI-Mods. Both are outside the write path (prune refuses, see §4).
- `C:/dev/supply-closet-unlocked/.gitmodules` also includes oni-mods-common, so that repo would lose common's knowledge once it updates its submodule.

## 8. Risks

1. **The root store cannot govern `common/**`.** The store climb stops at `common/.git`. After the move, root records that declare `applies_to: common/...` will not be reached by a brief over common paths. `ks brief --store . --for common/...` is refused today, and with no `common/.context` those paths would sit in no store. The root's `game-updates.md` already declares `common/tools/TestRunner/**`. Only `--tag` queries would reach the common knowledge. Reaching it by path needs an engine change (friction 2026-10-17 "a submodule inside the repository becomes its own store").
2. **No write-path route to remove nodes.** It has to be `git rm` (protected-equivalent, irreversible in the working tree), so Jeremy must direct it explicitly. `ks check` and `ks sweep` should run before and after to show nothing dangles.
3. **Coverage rewrite.** 109 docs have node-relative `applies_to`, and 23 docs have witnesses. Copied bytes keep the old selectors, and `src/**` at root would cover nothing useful. Every copy needs `cover` plus `witness`.
4. **Link breakage.** 402 relative links inside nodes have to be repointed for whatever layout is chosen. `narrative.remove` does not warn about inbound links (cs7).
5. **Ids.** Byte copies carry the `blk-` ids. They stay unique only if the source is removed. Between the per-node change-sets (not atomic), the same id lives in two nodes. Doc ids are re-minted.
6. **Path collisions at root:** `domains/tooling-friction.md` (root vs common), and every mod's `standards/*.md`, `domains/entities.md`, `glossary.md` and `overview.md`. Root needs a per-mod/per-tool subfolder or a merged-doc layout.
7. **Tag merge.** 87 new terms are minted one at a time, and 2 gloss conflicts need a person's call. Briefs collapse only if the 17 standards copies become one body plus per-mod specifics. Copying 17 standards bodies to root would keep the duplication that caused the OM-012/015/020/021 friction.
8. **Retro order.** `retro.replay` prepends and rotates. Common's lessons (OM-004…OM-016) would land above root's newer ones and push root entries into the archive.
9. **Re-scaffolding.** `ks integrate` at root proposes a node for every `mods/*` folder, including 6 that have none today. Without a supported "this store is one node" setting, a later integrate or init could re-create per-mod nodes.
10. **Scope label.** Mod nodes declare `scope: aggregator` in META. After the collapse, the root's `projects.md` must still name the projects or `ks members` loses them. Whether `members` keeps finding csproj projects with no mod node is untested.
11. **Submodule hygiene.** common has someone else's uncommitted TestRunner edits, and supply-closet-unlocked consumes common.

## 9. Brief feedback (packet §2)

- **Applied:** `domains/game-updates.md`. The 11 root lessons and 6 common lessons were matched by node only. Most are not about this task (e.g. Jumper Bridges joint plates) and were not opened.
- **Missing:** `.context/domains/tooling-friction.md`. The spec names it, and it holds the duplication history and the 2026-10-17 submodule entry (`blk-535873fcc26c`). Also missing are the 2026-10-18 entries on `git mv` precedent and node renames (`blk-513a68d2b02d`, `blk-df578066c6b1`), and the root `overview.md` text "Each mod is its own node under it", which the migration must rewrite.
- **Wrong reasons:** none. The reasons ("unpruned lesson in the governing node") were accurate but say nothing about topic.

## 10. ICON friction (for the coordinator to record)

1. `ks write plan` with a `narrative.rename` or `narrative.move` whose `from` names another node's document (cs1, cs3) was refused with "… does not exist". Expected: a refusal saying cross-node moves are not supported. Done instead: confirmed from the schema text "in this one node".
2. No verb or prune class removes a node or its descriptor files (cs5, cs6). Expected: a supported node-retire/collapse route. Done instead: documented `git rm` as the only route.
3. `narrative.remove` emptying a document (cs7) planned the deletion without naming the 3 documents that link to it. `rename` does name its inbound links. Expected: the same link report on removal.
4. `ks tags --node mods/bitshifter/` (trailing slash) was refused: "names no node". Expected: the slash normalised. Done instead: reran without it.
5. `retro.replay` always prepends and rotates, so carrying older lessons into a log breaks newest-first order. Expected: a way to place a replayed entry by date. Done instead: noted as risk 8.
6. The handoff brief left out `domains/tooling-friction.md` (no tags, no coverage), even though it is the governing history for this task (§9).

Scratch evidence: `C:/Users/thegr/AppData/Local/Temp/claude/10c6dea4b3666197/3dfa4e15-7d4b-49db-8f8c-2e22e29952ab/scratchpad/` holds `map-root.json`, `map-common.json`, `tags-*.json`, `ctags-*.json`, `help.txt`, `schema-all.json`, `dup.js`, `tags.js`, and `om22/cs1..cs12.json`.
