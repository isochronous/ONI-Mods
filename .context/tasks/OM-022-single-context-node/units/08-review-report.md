# Unit 08 report: review of both store migrations

**Verdict: fix first.** No critical findings. There is one moderate finding: a live common standard still points into a removed `.context/`. The fix is a one-line write. Two minor wording leftovers sit in the same store and can go in the same change-set. Everything else checks out: nothing was lost, coverage is right, links resolve, ids are unique, and all three engine checks pass on both stores.

Reviewed:
- ONI-Mods `876c63f..HEAD`, which is b825ab9 on OM-022-single-context-node.
- common `origin/main (619dc5c)..OM-022-single-context-node` (eb29ec6, 83febbc).

Judged against `units/03-design-report.md`, plan.md `## Decisions`, and units 05, 06 and 07. The review used passes 1, 3, 4 and 5 of code-quality-rules. Pass 2 (security) has nothing to act on: the diffs hold only docs and `.gitattributes`, and contain no secrets.

Scratch, with all scripts and outputs: `C:\Users\thegr\.claude\jobs\73b6bf75\tmp\om22-review\` (`ids.js`, `lines.js`, `tags.js`, `links.js`, `check-*.txt`, `sweep-*.txt`, `gen-*.txt`, `brief-1..5.txt`).

## Findings

### Critical
None.

### Moderate

**M1. The common naming standard still names a removed `.context/` as ModCheck's store.** Found by Pass 1, under check items 3 and 5.
- Evidence: `common/.context/standards/naming-conventions.md:20`, block `blk-8ff7fead9871` (`## ModCheck` › `### Files and Directories`), reads: "The ICON store for the tool is `common/tools/ModCheck/.context`."
- That folder was `git rm`'d in eb29ec6. The line was carried over verbatim.
- It is the only live record in either store that points into a removed `.context/`. `git grep` outside `tasks/`, the friction log and the retrospectives finds no other.
- Suggested fix: one `section` write on that block. Either drop the bullet, or say "Its knowledge is in the common store's one node (`common/.context`), in the ModCheck sections and `domains/ModCheck/`." It lands on common's branch as a third commit, before its PR.

### Minor

**m1. Two common blocks still say "node" where they mean the tool's folder.** Found by Pass 4, under check item 5.
- `common/.context/domains/StringsTemplate/overview.md:24` (block `blk-04261b4be94e`): "`tools/Translations/translations.py`, one folder up and outside this node". The file is now inside the store's one node.
  - Fix: "one folder up, outside this tool's folder".
- `common/.context/standards/code-style.md:97` (`## SaveRunner` › `### Layout`, `blk-233f0aed6e04`): "One concern per file, all in the node root".
  - Fix: "all in `tools/SaveRunner/`".
- Both can go in the same common change-set as M1.

**m2. Jeremy's auto-memory still names the old path.** Found by Pass 3. This was carried as a risk from the design.
- `C:\Users\thegr\.claude\projects\C--dev-ONI-Mods\memory\player-facing-text-in-store.md:3` and `MEMORY.md:23` say `mods/.context/standards/player-facing-text.md`. The file is now `.context/standards/player-facing-text.md`.
- This is outside both stores and outside this unit's write scope. The coordinator updates the memory note, or tells Jeremy to.

**m3. ADR-002, the record that governs this layout, does not reach a brief over `.context/**`.** Found by Pass 3; this is also packet feedback.
- `decisions/002-…md` has `tags: knowledge-store` and no `applies_to`.
- The handoff-8 brief over `.context/standards` and `.context/domains` did not list it. Neither did any of my five source-file briefs.
- A later session that edits the layout reaches it only through `--tag knowledge-store` or the decisions index.
- Suggested fix: a `cover` op that gives ADR-002 `applies_to: [".context/**"]`, or `.context/standards/**` and `.context/domains/**`.
- Optional: common has no decision record of its own one-node ruling. Its overview says "its only node", and `iconrc.json` has `excludes: ["tools"]`. A short common ADR that cites the root ADR-002 would make the separate repo self-explaining.

**m4. Wording slip in unit 05's report, not in any record.** Unit 05 says "275 under `mods/.context`". The real split is 9 files in `mods/.context` and 266 in the 18 mod nodes: 275 `.context` files plus 24 `.gitattributes` were removed. The total is right, and this needs no fix outside the task scratch.

## Check results

### 1. Nothing lost

**Removal is complete.** `git ls-tree -r HEAD` has no `.context/` outside the root, and no `.gitattributes` but the root one. Exactly 275 `.context` files and 24 `.gitattributes` were deleted. In common, only `.context/` and the 7 `tools/**/.gitattributes` were deleted.

**Id-level count** (`ids.js`; declared `**Id:**` lines in the removed nodes against the new stores, excluding `tasks/`):

| Store | Old ids | Carried | Not carried | Accounted for as |
|---|---|---|---|---|
| root | 1658 | 552 | 1106 | 848 standards copies (320 + 336 + 192, merged by design), 218 per-node `tags.md` terms (merged into root `tags.md`, which minted new ids), 18 + 18 `domains/` and `standards/` READMEs (scaffold), 2 old `mods/` overview, 2 ovagros TODO overview |
| common | 443 | 334 | 109 | 95 per-tool `tags.md` terms (merged into the new 51-term dictionary), 12 READMEs (scaffold), 2 `tools/.context/overview.md` |

**Content level.** `lines.js` checked every content line of every removed file against the new store, after normalising links. Every miss falls into a class the design or the unit reports already explain:
- per-node frontmatter: `doc_id`, `witness_digest`, unprefixed selectors;
- scaffold: README, META, projects, iconrc, empty `retrospectives/shared.md`, `decisions/README.md`;
- the rewritten `.context/` line in each overview (unit 05 deviation 3, unit 06's matching deviation);
- the 6 "See also" links turned into plain text (approved);
- the old `mods/` overview's mod lines, which are now link lines in the root "Mods" section (all 17 present, plus 6 new);
- the ovagros `placeholder` term (approved not to mint).

None of the removed nodes' retrospectives held an entry, and the only decision was ovagros ADR-001, now root ADR-001.

**Standards tags.** In the old per-mod copies, the `**Tags:**` lines differed between mods. `tags.js` checked them against the merged blocks: 1003 (root) and 183 (common) heading matches, and 0 tags missing from the merged block. The merge took the union.

**Spot checks in full** (`diff` old against new, bodies):
- Mods: sweep-zones, bitshifter, jumper-bridges and upgrade-planner. Entities and glossary bodies are identical. The only frontmatter changes are `doc_id` and the prefixed selector. Each overview differs in one line, the `.context/` pointer, which now links entities, glossary and `../../standards/README.md`.
- Tools: TestRunner and ModCheck. Each standard section carries every old line, with headings demoted one level. Overviews drop the `.gitattributes` bullet and the old `.context/` line (unit 06 deviation; correct, because both files are gone).

**Term dictionaries.** `comm` over the `## ` terms:
- root: 60 old mod-node terms, all present except `placeholder`; 86 terms in total;
- common: 51 of 51.

**Main's late documents are present:**
- `.context/standards/player-facing-text.md` (R097 from `mods/.context/standards/`);
- `.context/domains/game-storage.md` (R098);
- injury-report: its row is in `projects.md` and its line is in the root overview's Mods section. It never had a node; only its `.gitattributes` was removed, in 8caab43.

### 2. Coverage

Every selector is repo- or store-relative and matches files. Sweep reports `coverage.selector-matches-nothing` 0 on both stores.

Root:
- 17 × entities and glossary: `mods/<mod>/src/<Mod>/**`.
- 17 × overview: `mods/<mod>/**`.
- 51 specifics blocks, each with `**Applies to:** mods/<mod>/**`.
- Standards documents: `mods/*/src/**`. player-facing-text: `mods/*/{CHANGELOG.md,README.md,publish/**}`.
- ADR-001: `mods/ovagros-overhead/**`.

Common:
- Overviews: `tools/<Tool>/**` (StringsTemplate: `tools/Translations/StringsTemplate/**`).
- Entities: the old narrow selectors, prefixed. TestRunner's are `*.cs, Kit/**/*.cs, *.ps1, *.csproj, *.yaml`, all five kept.
- Glossaries: none, as before.
- 18 tool sections with `**Applies to:** tools/<Tool>/**`.

Briefs, all exit 0:

| Target | Candidates | Own records | Foreign mod or tool docs |
|---|---|---|---|
| `mods/bitshifter/src/Bitshifter/Mod.cs` | 35 of 35 | `domains/bitshifter/{overview,entities,glossary}`, 3 Bitshifter specifics | none |
| `mods/upgrade-planner/src/UpgradePlanner/Mod.cs` | 27 of 27 | `domains/upgrade-planner/*`, 3 Upgrade Planner specifics | none |
| `mods/natural-backwalls-everywhere/src/NaturalBackwalls/BiomeGroups.cs` | 27 of 27 | `domains/natural-backwalls-everywhere/*`, 3 specifics | none |
| `common/tools/SaveRunner/Mod.cs` | 16 of 16 | `domains/SaveRunner/*`, the 3 `#saverunner` sections | none |
| `common/tools/WorldgenDriver/Driver.cs` | 17 of 17 | `domains/WorldgenDriver/*`, the 3 `#worldgendriver` sections | none |

Each mod brief also carries each standards document once, plus the testing docs, game-updates, game-interfaces and game-storage. No brief carries the 17-copy repetition of before.

### 3. Links

- `links.js` over all tracked `.md` files:
  - root: 571 files, 5 dangling links, all in `tasks/OM-022…/units/06-implement-common-report.md:68`. They are quoted link text inside the report, not records.
  - common: 171 files, 0 dangling.
- Sweep "every internal citation resolves to exactly one record": 0 findings on both stores.
- Pointers into a removed `.context/`: only M1. `.gitattributes` and `.github` mention `.context` only as the root's own path.

### 4. Ids and tags

- Duplicate `**Id:**` ids: 0 in root (839 declared), 0 in common (413 declared). `ks check` reports "no two heading blocks claim one block id" 0 / 0.
- `ks read --store C:/dev/ONI-Mods blk-279f9dc39e51` gives `domains/jumper-bridges/glossary.md#cross-domain-terms/joint-plate-heavy-watt`, exit 0.
- `ks read --store C:/dev/ONI-Mods blk-2d2edc3c3db1` gives `domains/jumper-bridges/overview.md#what-this-is`, exit 0.
- Ids cited in live root records but not declared there: one, `blk-2fd7612e80b0`, in root `tooling-friction.md:247`. It is a common-store lesson id, cited correctly from unit 04's friction entry, and is not a regression. Common has none.
- Glosses:
  - root `code-style`: "…a mod's C# source code". `exception-handling`: "…where a mod catches exceptions".
  - common `code-style`: "…a tool's C# source code, including the parts of TestRunner, SaveRunner and WorldgenDriver that run inside the game as a mod". `exception-handling`: "…where a tool catches exceptions, in its own process or inside the game".
  - No gloss in either dictionary says "this node", "this mod" or "this tool".
- Every tag used in root is declared (`comm` of used against declared: empty). `ks check` reports "every tag on a record names a term" 0 / 0.

### 5. Prose

- **Root `overview.md`:** "23 mods"; "this node covers them through `applies_to`, not through nodes of their own"; "`.context/` — this store's one node"; `common/` "is its own store, with its own `.context/`".
- **ADR-002:** states the one-node ruling for both stores, why the store climb stops at `common/.git`, why the root `integrate` still proposes 25 nodes, and "never applied". It matches the plan Decisions.
- **Mod overviews:** none says "node".
- **Common `overview.md`:** "this store, its only node"; the Tools section lists all 10 tools and links the 6 documented ones.
- **READMEs:** no tracked README outside the stores mentions `.context`.
- **Leftover node wording:** a `git grep` for "own node", "child node", "mod/tool node(s)", "this node's" and `(mods|tools)/…/.context` outside `tasks/`, the friction logs and the retrospectives finds only M1 and m1.
- **Still mentions "node", correct as written:**
  - `META.md` and `decisions/README.md` scaffold lines in both stores (unchanged scaffold);
  - `workflows/commit-conventions.md:37,123`, which are historical commit-message examples;
  - Jumper Bridges' game "end nodes".

### 6. Hygiene

Non-`.context` committed files:
- ONI-Mods: 24 `D .gitattributes`. These are `mods/`, the 18 node files, the 4 approved strays, and injury-report (8caab43, the same class, recorded in plan Progress).
- common: 7 `D tools/**/.gitattributes`.
- All 31 held only the 7 ICON lines (one md5 for all 24 at root; 0 non-ICON lines in common's 7).

Other checks:
- `git diff --stat 876c63f..HEAD -- mods/corner-build-anything/publish` is empty. That folder's two modifications are uncommitted working-tree changes from before this task, and remain untouched.
- New `.context` files outside `tasks/`: only the planned ones (ADR-002, the 4 standards).
- Scratch json (`units/02-cs.json`, `units/04-changeset.json`) is under `tasks/` only.
- The submodule pointer is unchanged in HEAD (`160000 … 619dc5c common`). The `M common` in `git status` is the submodule's checkout on its own branch, which is expected until the pointer bump.
- common `git status`: clean. The repair backup sits under `.context/.ks/`, which git ignores.
- Commit messages: one terse line plus the Co-Authored-By trailer.

### 7. Engine checks (run 2026-12-22, ICON 3.2.0)

**ONI-Mods**
- `ks check --store C:/dev/ONI-Mods --strict`: exit 0.
  - "82 files, 914 records, 1 node". All checks 0 block.
  - Advisories: 8 × linked-tree reachability (the 8 `workflows/` documents, all in the baseline) and 1 × "no nested store spends task ids under this store's own prefix" (`common`, in the baseline).
  - Note: "2 while reading: text before the first `### ` entry belongs to no record". This was already in unit 05's `pre-check.json`.
- `ks sweep --store C:/dev/ONI-Mods`: exit 0.
  - "could not see" 69; citations 0; reachability 8; "not recorded twice" 11; tag-carrying 0; term-use 0; "recorded coverage still matches" 0.
  - The 11 "recorded twice" findings are the specifics trios that share `mods/<mod>/**`, the advisories unit 05 expected.
  - Coverage: "112 of 126 records declare `applies_to`".
- `ks generated verify --store C:/dev/ONI-Mods`: exit 0, "every generated artifact matches the sources it is generated from (4 registered)."

**common**
- `ks check --store C:/dev/ONI-Mods/common --strict`: exit 0.
  - "31 files, 438 records, 1 node". All checks 0 block.
  - Advisory: 1 × reachability (`domains/tooling-friction.md`, in the baseline).
  - "a node's declared scope agrees with the structure it actually has — 0 block, 0 advise". The META fix from unit 07 holds.
- `ks sweep --store C:/dev/ONI-Mods/common`: exit 0.
  - "could not see" 31; citations 0; "not recorded twice" 0; tag-carrying 0; term-use 0.
  - Coverage: "30 of 43 records declare `applies_to`".
- `ks generated verify --store C:/dev/ONI-Mods/common`: exit 0, "every generated artifact matches the sources it is generated from (4 registered)."

**Integrate, plan only, nothing applied**
- common: "tools — excluded at this node or an ancestor", "1 node(s) to write, in this order: .".
- root: "25 node(s) to write, … → mods → ." This is the documented limit, recorded in ADR-002.

## Judging the deviations in the unit reports

- **Unit 05**
  - Accepted: 1 (23 mods), 3 (overview pointer line), 4 (describe), 5 (R22b links clear the orphans), 6 (6 unlinked lines), 9, 10.
  - 2 is resolved by 8caab43.
  - 7 and 8 (new `doc_id`s, digests re-derived): accepted. No live record cites an old `doc_id`. The 3 old drift findings are gone, but the re-derived digests now witness the current source, so nothing that should be caught is hidden.
- **Unit 06**
  - Accepted: 97 files, overview rewrites, C4 content, scaffold dropped, `conformance_version` stamped by the writer.
  - The dropped README document tags (ModCheck, SaveRunner, StringsTemplate) are not lost: those terms still tag each tool's overview, entities and glossary, and all 51 terms are in the dictionary.
  - The one miss is M1: a verbatim carry that the unit's own `.context/` sweep of the overviews did not extend to the standards bodies.
- **Unit 07:** the scope repair is accepted, and the check confirms it.

## Packet feedback (handoff-8 §2)

- **Did not apply once opened:** none. The sweep-zones pointers and the TestRunner pointers were the sample records the briefs had to reproduce. `blk-d77ddef3a057` is the OM-025 friction entry this migration answers.
- **Missing:**
  - ADR-002, the record that governs `.context/` layout (m3).
  - The design report and plan Decisions, which came by path in the spec, as intended.
- **Wrong reasons:** none.

## ICON friction for the receiver to record

None new. `ks brief --for` with a relative path from a scratch cwd is already recorded (blk-bac67899b952), so I passed absolute paths from the start.
