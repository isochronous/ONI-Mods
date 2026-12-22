# Unit 03 report: design for one node per store

Engine: ICON 3.2.0 (`ks` = `node C:/Users/thegr/.claude/plugins/cache/isochronous/ICON/3.2.0/bin/ks.mjs`). I wrote nothing to either store and ran no `--apply`.

Evidence comes from three places:
- **Plans** on the live stores (`ks write plan`).
- **Engine source**, quoted where its behaviour decides something.
- **Two hand-built simulations** of the end state, in local clones outside the repo: `C:\Users\thegr\.claude\jobs\73b6bf75\tmp\scratch` (ONI-Mods at `83a761d`) and `...\tmp\scratch-common` (oni-mods-common at `7787574`). Each clone was laid out by script the way the change-sets below would leave it: mod and tool nodes removed with `git rm`, documents re-homed, coverage and links rewritten, tags merged. Read-only `ks` verbs were then run over them.

The scripts are `tmp/sim-root.js` and `tmp/sim-common.js`. The change-set probes are `tmp/cs-*.json`.

## Recommendation: Approve with modifications

The approach in plan.md works on both stores. In the simulation, `ks check --strict` exits 0, `ks map` shows 1 node, and a mod brief returns only that mod's records. Five changes are needed:

1. **Merge `origin/main` first.** The task branch is 30 commits behind it, and main has changed 53 `.context` files since the branch was cut. Among them are a new `mods/.context/standards/player-facing-text.md` and a new `mods/.context/domains/game-storage.md`, plus edits to the sweep-zones and bitshifter `entities.md`. In common, local `main` (`7787574`) is 7 commits behind `origin/main` (`619dc5c`), which also changed three tool documents. Every change-set has to be built from the merged bytes.
2. **Stage the `git rm` before the copies, not after.** Committing it after a clean `ks check`/`ks sweep` still honours Jeremy's ruling. The reason is that the engine refuses a copy that keeps its `blk-` ids while the source is still in the store (point 8). This changes the order Jeremy approved, so it is open question 1.
3. **Split the tags by store.** Root gets 57 new terms. Common gets its own new dictionary of 51 terms. The "87 new to root" count folded common's tool terms into root, which no longer applies now that common is its own store.
4. **Common's standards keep Jeremy's shape, with one adjustment.** Each standard is one file with a `## <Tool>` section per tool. There is almost no shared body to factor out. Six "See also" links from the standards into tool domain documents become plain text (point 2).
5. **No `excludes` at root.** It does not stop re-scaffolding there (point 9). Common does get `excludes: ["tools"]`, which does work.

## The 12 points

### 1. Target layout

**Root store (`C:/dev/ONI-Mods/.context/`), one node:**

| Path | From |
|---|---|
| `standards/README.md` | new index of the four standards |
| `standards/code-style.md`, `error-handling.md`, `naming-conventions.md` | one body plus 17 `### <Mod> specifics` blocks (point 2) |
| `standards/player-facing-text.md` | `mods/.context/standards/` (on main) |
| `domains/game-interfaces.md`, `domains/game-storage.md` | `mods/.context/domains/` (game-storage is on main) |
| `domains/<mod>/overview.md` | each mod's `overview.md`: "What this is" and "Where things are", with the `.context/` bullet dropped |
| `domains/<mod>/entities.md`, `domains/<mod>/glossary.md` | each mod's `domains/` |
| `decisions/001-ceiling-ovagro-…md` | ovagros-overhead `decisions/001`, through `adr.ingest number: 1` (planned: "ADR-001 … (verbatim ingest)") |
| `overview.md` | rewritten in place (below) |
| `projects.md` | 22 mod rows added (point 10) |
| `tags.md` | gains 57 terms (point 5) |
| `domains/game-updates.md`, `domains/tooling-friction.md`, `testing/`, `workflows/`, `retrospectives/`, `tasks/` | unchanged, except for the coverage changes in point 3 |

Five other folders from the old nodes are not carried over:
- `mods/<mod>/.context/{META,iconrc,projects,.gitignore}`
- `domains/README.md`
- `standards/README.md` (17 copies)
- `decisions/README.md`
- `retrospectives/shared.md`

All of these are scaffold with no authored content (unit 01, §2). The ovagros-overhead `overview.md` is all `TODO(owner)`, so it is dropped as well.

**Root overview rewrite.** Three section writes through `overview.section`, all planned unprotected (`tmp/cs-ov.json`):
- "What this is": the mod count becomes 22 (it says 17 today).
- "Where things are": drop "Each mod is its own node under it"; describe `common/` as its own store, not "a node of its own".
- A new "Mods" section: one line per tracked mod, taken from `mods/.context/overview.md`, each linking to `domains/<mod>/overview.md`. The 5 mods that never had a node get a line with no link.

The links in the new section clear the `docs.orphaned` advisories that the simulation shows for 11 of the per-mod overviews.

**`mods/.context/domains/game-interfaces.md`** goes to root `domains/game-interfaces.md`. It gains `applies_to: ["mods/*/src/**"]`, which it lacks today: it is one of the four documents the packet flags as unreachable.

**The ovagros decision.** It lands as root ADR-001. It is the only decision in the tree, and the cross-node check says equal numbers in different nodes are not a defect (`cross-node-id-uniqueness.mjs`: "ADR NUMBER COLLISIONS ACROSS NODES ARE NOT THIS CHECK'S SUBJECT"). An ADR has no block ids, so it can land before the `git rm`.

Its `tags: placeholder` cannot stay. The term's gloss is "belongs to this node", which means nothing at root, and the simulation flags it as `tags.unknown-term`. Proposal: `tags: harmony-patching, saved-state` and `applies_to: ["mods/ovagros-overhead/**"]` in the ingested frontmatter (planned, `tmp/cs-adr.json`). See open question 3.

**Task folders** stay where they are: root `tasks/` (16) and common `tasks/` (8). No mod or tool node has a `tasks/` folder.

**Common store (`common/.context/`), one node:**
- `standards/README.md` plus the three standards, one `## <Tool>` section per tool.
- `domains/<Tool>/{overview,entities,glossary}.md` for ModCheck, SaveRunner, TestRunner, StringsTemplate, WorkshopUpload and WorldgenDriver.
- `tags.md`: new, 51 terms.
- `overview.md`: the "Where things are" section is rewritten, because the `tools/` bullet says "It is this node's one child node". It gains a tools list that links each `domains/<Tool>/overview.md`.
- `projects.md`: 6 tool rows added.
- `iconrc.json`: gains `excludes: ["tools"]`.
- `domains/tooling-friction.md`, `retrospectives/`, `tasks/`: unchanged.

### 2. Standards merge

**Mods: the shape works as ruled.** I compared every heading block of the 17 copies with `Id:` and `Tags:` lines and blank lines removed (`tmp/var.js`). The three shared bodies are byte-identical in every block. The only differences are block-level `**Tags:**` lines in 10 blocks, for example "Game Components" tagged `saved-state` in 10 copies and untagged in 7.

The merged documents are built like this:
- **Shared body:** one copy of the body, keeping the sweep-zones copy's block ids. Each block's tags are the union of its 17 copies.
- **Specifics:** each mod's `### <Mod> specifics` block is kept whole, with its own `blk-` id, in place under `## Project-Specific Rules` / `Patterns` / `Conventions`. The line ``**Applies to:** `mods/<mod>/**` `` is added right after its `**Id:**` line.
- **Document level:** `applies_to: ["mods/*/src/**"]`, the old `src/**` with `mods/*/` in front, and the existing doc tag (`code-style` or none).

No specifics block has child headings, so the inheritance limit described under common below does not affect the mods.

The probe (`tmp/cs-std.json`) planned the three documents at root: "status planned, 17 `**Applies to:**` lines, 37 block ids". The simulated documents have 37, 38 and 29 blocks (22 KB, 19 KB, 15 KB). The specifics blocks of the other 16 mods drop out of the brief because the engine resolves a block's own `applies_to` ahead of the document's: `records.mjs#effectiveRecord`, "its own where it declared them, its document's where it did not — OVERRIDE".

**Common's tools: the same shape, adapted.** The tool standards share almost nothing (`tmp/var2.js`). Of the code-style headings, only "Formatting" has an identical body in 5 of 6 tools. "Principles", "Anti-Patterns" and "Files and Directories" have 6 variants in 6 tools. A shared body would be close to empty.

So each standard becomes one file:
- a one-line preamble;
- then one `## <Tool>` section per tool, with a new minted id and ``**Applies to:** `tools/<Tool>/**` ``;
- under it, that tool's existing blocks, one heading level deeper and with their ids kept.

The document itself declares no `applies_to`, and this matters. `effectiveRecord` says "Every OVERRIDE field below still resolves from `ancestors[0]` (the document) alone". A `####` block under a tool section inherits the document's selectors, not the section's. Without a document-level selector, the nested blocks inherit nothing, and the tool section's pointer, which covers all its nested blocks, is what a brief returns. In the simulation, a brief for `tools/TestRunner/Harness.cs` returned the three `TestRunner` sections and no other tool's section.

**One adjustment.** Three tools' error-handling and naming "See also" lines link to `../domains/<Tool>/entities.md` and `glossary.md`. With all tools in one file, the brief's `link-hop` class follows every link in the document. The TestRunner brief then pulled the entities and glossary of StringsTemplate, WorkshopUpload and WorldgenDriver: 22 candidates, 4427 B. With those 6 links turned into plain text (the domain documents still link to the standards), the same brief returned 16 candidates in 2983 B, all of them TestRunner records or shared standards. The mod standards have no such links: their only links point at sibling standards.

The fallback, if Jeremy prefers it, is per-tool files (`standards/<Tool>/code-style.md`). That is lossless and needs no heading demotion, but it is not the shape he asked for.

### 3. Coverage

All 109 node-relative selectors move to repository-relative (store-relative) form:

- **Mods, 85 documents.** The 51 standards `src/**` collapse into the 3 merged documents at `mods/*/src/**`, plus the 17 × 3 specifics blocks at `mods/<mod>/**`. The 34 entities and glossary selectors get `mods/<mod>/` in front (`src/SweepZones/**` → `mods/sweep-zones/src/SweepZones/**`).
- **Tools, 24 documents.** The 18 tool standards become the 18 tool sections at `tools/<Tool>/**`. The 6 entities selectors get `tools/<Tool>/` in front, for example `*.cs`, `Kit/**/*.cs` → `tools/TestRunner/*.cs`, `tools/TestRunner/Kit/**/*.cs`.
- **23 witnesses.** All are `loose`, all on mod entities and glossary documents (common has none). Each is re-declared in its create (`witness: "loose"`). The schema says "The digest itself is DERIVED … never supplied here", so each record is born witnessed. With the old digests carried over, the simulated sweep showed the same 2 `witness.drift` it shows live.

New coverage:
- each `domains/<mod>/overview.md` gets `mods/<mod>/**`, and each tool overview gets `tools/<Tool>/**`;
- `game-interfaces.md` gets `mods/*/src/**`;
- `game-storage.md`: `**/src/**/*.cs` becomes `mods/**/src/**/*.cs`;
- `player-facing-text.md`: `*/CHANGELOG.md`, `*/README.md`, `*/publish/**` become `mods/*/…`;
- `testing/integration-testing.md` and `unit-testing.md` get `narrative.cover add ["mods/*/src/**"], witness: none`. They have no coverage today, so no path brief reaches them. That is the OM-021 failure.
- `domains/game-updates.md` loses its dead selector with `narrative.cover remove ["common/tools/TestRunner/**"]`. The root store cannot govern `common/**`.

The last two are planned in `tmp/cs-tags.json`: "applies_to (+1) recorded", "applies_to (-1) recorded". Both are unprotected.

Each `create` carries its own `applies_to` and `witness`. That sidesteps the 2026-10-17 friction where a section write and a cover could not share a change-set.

### 4. Links

The 402 relative links fall into four groups:

| Group | Count | What happens |
|---|---|---|
| Sibling links inside one domain folder (`glossary.md` ↔ `entities.md`) | ~63 | Unchanged: the folder moves whole to `domains/<x>/` |
| Links between standards and from the README indexes | ~250 | Collapse with the copies they sit in: 17 × 8 mod standards links become 8 in the merged files; the 51 + 34 README index links become 3 in root `standards/README.md`; per-node `domains/README.md` and `decisions/README.md` go away, and the ADR index is regenerated by the adr writer |
| Overview links | 37 mods + 12 tools | Repointed: `domains/X.md` → `X.md`, `standards/X.md` → `../../standards/X.md`, `domains/README.md` → `entities.md` |
| Tool domain to standards (`../standards/`) | 8 | Repointed to `../../standards/` |

The 6 standards-to-tool-domain links become plain text (point 2).

**A dangling link refuses the apply.** `dangling-references.mjs` is a `block` check: "`block` for a citation that resolves to NOTHING". The staged validation refuses block findings a change-set introduces. Two rules follow: a link's target must already exist or land in the same change-set, and the standards must land before the domain documents that link to them.

The simulation caught one: overviews linking `domains/README.md` gave 6 `block` "links to README.md, and there is no such file". That is why the overview repoint row above sends those links to `entities.md`.

Node-qualified prose mentions (`mods/ovagro-overhead:decisions/001`) sit in backticks, and checks do not police them ("Bare-prose and backtick mentions are out of scope"). The simulated `check --strict` stayed clean with them in place.

### 5. Tags

**Root.** The mod nodes hold 60 distinct terms. Two are already in root (`in-game-testing`, `mod-compatibility`), 57 are new, and `placeholder` is not minted.

There is no gloss conflict among the mods. The two conflicts unit 01 found sit between mods and tools. Once the tools are in their own store, root keeps the mod wording unchanged:
- `code-style`: "A record earns this term when it is about the house style in which a mod's C# source code is written."
- `exception-handling`: "…where a mod catches exceptions and what it does once it has caught one."

The terms are written with `tags.section` and `create_section: true`. Many ops into one `tags.md` in one change-set planned unprotected (`tmp/cs-tags.json`: "toolbar-tool created … cleaning-errands created"). The writer mints new ids for the term blocks, so this change-set can land before the `git rm`. Root ends with 86 terms (simulation).

Terms must land in a change-set of their own before any create that carries them. The plan refused: "no `tags.md` at this node declares `cleaning-errands` … mint the term first — a `section` write into `tags.md`, in a change-set of its own".

**Common.** The six tools hold 51 distinct terms. Common's root has no `tags.md`, so it is created first. The conflict is 3 against 3: "the tool's" in ModCheck, StringsTemplate and WorkshopUpload; "a mod's" in SaveRunner, TestRunner and WorldgenDriver. The latter three are tools whose in-game half runs as a mod. Proposed wording:
- `code-style`: "A record earns this term when it is about the house style in which a tool's C# source code is written, including the parts of TestRunner, SaveRunner and WorldgenDriver that run inside the game as a mod."
- `exception-handling`: "A record earns this term when it is about where a tool catches exceptions, in its own process or inside the game, and what it does once it has caught one."

Common's whole-tool terms stay at document level on each tool's overview, entities and glossary, as OM-005 decided (lesson `blk-2fd7612e80b0`).

### 6. Retrospectives

Nothing needs replaying:
- `grep -c '^### '` returns 0 for every mod and tool `retrospectives/shared.md`.
- Common's 6 lessons stay in common.
- Root's `icon.md` and its archive stay as they are.

This also removes unit 01's risk 8, that `retro.replay` prepends and rotates entries out of date order.

### 7. `tooling-friction.md`

I confirm both stores keep their own. Common's file has one entry (OM-014, `ks read` on a handoff packet in common), and both repositories declare `merge=union` for the file. There is no path collision any more because nothing moves between the stores.

### 8. Id uniqueness while copying: refused at apply, invisible at plan

- **The plan does not see it.** A `narrative.create` at root carrying the 11 `blk-` ids of `mods/sweep-zones/.context/domains/glossary.md` plans `status "planned"`, `problems []`. Its target content holds exactly the source's 11 ids (`tmp/plan-dup.json`).
- **The apply refuses it.** `lib/check/checks/duplicate-block-id.mjs` is `tiers: ['block']`, scoped "THE WHOLE STORE": "the write path still gates on it — `lib/write/validate.mjs` runs this registry over the STAGED result and refuses the `block` findings a change introduces". The seam runs inside `runTransaction` (`lib/write/changeset.mjs` line 3115, `transaction.mjs`: "planned → validated → locked …"), so it fires on apply and not on plan.
- **The check sees it.** With the copy placed by hand in the scratch clone, `ks check` reported 11 × `block … 2 sections declare the same identity blk-090e762eefa7: .context/domains/sweep-zones/glossary.md#terms-to-avoid, mods/sweep-zones/.context/domains/glossary.md#terms-to-avoid`.

So "copy first, `git rm` after, keep the ids" cannot land. There are three ways round it:

- **(a) `git rm` first, in the working tree, then the creates. Recommended.** The source bytes come from `HEAD` and the change-set files are built before the removal. The commit happens only after `ks check --strict` and `ks sweep` come back clean, and if anything fails, `git checkout HEAD -- mods/.context mods/*/.context` restores the sources. Ids and citations survive: `blk-279f9dc39e51` (jumper-bridges glossary) and `blk-2d2edc3c3db1` (jumper-bridges overview) are cited from root's `tooling-friction.md` and `retrospectives/icon.md`.
- **(b) Empty the sources through the write path first.** This is blocked for overviews: "overview has no `remove` mode". The two overview blocks of each mod would still collide, and the other documents would need 18 protected confirms.
- **(c) Strip the `**Id:**` lines so the writer mints new ones.** This keeps Jeremy's order but breaks the 2 cited ids and loses block identity for about 900 blocks.

### 9. Stopping re-scaffolding

**Root: no supported setting works.** In the root simulation, after the collapse, `ks integrate --at .` planned "25 node(s) to write". That is a node for each of the 22 mods, plus `mods`, `common` and `.`.

I then gave root's `iconrc.json` `excludes: ["mods"]`. The plan reported "not walked — mods — excluded at this node or an ancestor" and still proposed the same 25.

I traced the cause by elimination. Taking the mod rows out of `projects.md` changed nothing. With `ONI-Mods.sln` moved aside, the plan dropped to "1 node(s) to write, in this order: ." with the exclude, and to 24 without it. So the per-mod nodes come from the solution's per-mod solution folders (`Project("{2150E333-…}") = "bitshifter"`), which `discover()` treats as declarations ("A NODE BY DECLARATION RATHER THAN BY MANIFEST EVIDENCE"), and `excludes` does not filter those.

`iconrc.json#nodes` cannot help either. It only adds nodes, and "The governing node itself cannot be declared". The `excludes` write itself plans as protected (`tmp/cs-excl.json`) and buys nothing here, so I recommend not writing it at root. The mitigation is the decision record (point 11): never apply an `integrate` or `init` plan at root that proposes nodes under `mods/`. This is reported below as ICON friction.

**Common: `excludes: ["tools"]` works.** There is no solution file there. After the collapse the simulation planned 8 nodes without it, and "1 node(s) to write, in this order: ." with it. Brief and check were unchanged (4427 B, exit 0). The write is protected and needs `reason` and `--confirm`.

### 10. `projects.md` and `ks members`

The root still lists the mods, but only through rows in root `projects.md`. Today's 66 members come from the 18 mod rosters plus their csproj rows.

In the simulation, with 22 mod rows added, `ks members list` gave "23 members · 1 store", and `ks members find sweep-zones` printed `mods/sweep-zones`. csproj names are lost: `ks members find SweepZones` exits 1 with "no member … is named "SweepZones"".

Recommendation:
- **Root:** add the 22 tracked mod rows (`mods/<mod>`) with the unprotected `projects` add. Use `git ls-files mods`, not `ls`: `u60-mod-fixes` is excluded locally in `.git/info/exclude`.
- **Common:** add the 6 tool rows (planned: "6 pointer row(s) added", `tmp/cs-cproj.json`).
- **Tier rows:** leave the old `mods` and `tools` rows. They name real folders, and removing them takes a protected `projects.repair`, which also planned (`tmp/cs-rproj.json`) if Jeremy wants a cleaner roster.

### 11. Order, batching and git

**Step 0: preparation, outside the write path.**
- In ONI-Mods: `ks merge origin/main` into `OM-022-single-context-node`.
- In common: fetch, then `git switch -c OM-022-single-context-node origin/main`, which puts the branch on `619dc5c`.
- Capture baselines: `ks check --json`, `ks sweep --json` and `ks check --coverage` for both stores, saved outside the repo.
- Generate every change-set file from the merged `HEAD`, outside the repo.

**Root store (ONI-Mods):**

| # | Change-set | Ops | Size | Protected | Before or after the `git rm` |
|---|---|---|---|---|---|
| R1 | tags: 57 terms | 57 × `tags.section` | ~7 KB | no | before |
| R2 | ADR-001 ingest (retagged, `applies_to`) | 1 `adr.ingest` | ~5 KB | no | before |
| G1 | `git rm -r` of `mods/.context` and the 18 mod `.context/` folders, plus `mods/.gitattributes` and the 18 node `.gitattributes`, staged only | git | 302 files | Jeremy-approved | — |
| R3 | standards: README, code-style, error-handling, naming-conventions, player-facing-text | 5 creates | ~60 KB, 104 blocks plus player-facing-text | no | after |
| R4 | mods-wide domains: game-interfaces, game-storage | 2 creates | ~5 KB | no | after |
| R5–R21 | one per mod: `domains/<mod>/{overview,entities,glossary}` | 3 creates each | 10–20 KB each, 235 KB and 439 blocks in total | no | after R3 |
| R22 | root overview: "What this is", "Where things are", new "Mods" | 3 × `overview.section` | ~3 KB | no | after R5–R21 (the links need their targets) |
| R23 | coverage: the two testing docs (add), game-updates (remove) | 3 × `cover` | — | no | any time |
| R24 | projects: 22 mod rows | 1 `projects` | ~1 KB | no | any time |
| V1 | verify (point 12), then commit | — | — | — | — |

The 17 change-sets for R5–R21 keep each plan readable, and a failure costs one mod. They could be batched four or five mods to a change-set, since nothing in them is protected.

Commits follow the one-line style. The first covers R1–R24 and G1, for example `OM-022: collapse the mods nodes into the root node`. There is no separate "rm" commit, because the removal and the copies are one move.

**Common store (oni-mods-common), on its own branch:**

| # | Change-set | Size | Protected |
|---|---|---|---|
| C1 | create `tags.md` with 51 terms (reworded `code-style` and `exception-handling`) | ~6 KB | no |
| G2 | `git rm -r` of `tools/.context` and the 6 tool `.context/` folders, plus their 7 `.gitattributes`, staged only | 98 files | Jeremy-approved |
| C2 | standards: README plus 3 files with per-tool sections | 77 KB, 193 blocks | no |
| C3 | 6 change-sets, one per tool: `domains/<Tool>/{overview,entities,glossary}` | 9–23 KB each | no |
| C4 | common overview: "Where things are" rewritten, tools list added | ~2 KB | no |
| C5 | projects: 6 tool rows | — | no |
| C6 | `iconrc.json` `excludes: ["tools"]` | — | **yes** (`reason` and `--confirm`) |
| V2 | verify, then commit | — | — |

**Committing in common.** Stage by path only: `git add -- .context` plus the `git rm`'d paths, then `git status --short` to confirm, and never `-A`. The uncommitted `tools/TestRunner/Harness.cs` and `Kit/TestContext.cs` named in plan.md are no longer present: `git -C common status` reports "nothing to commit, working tree clean" today. The same path-limited staging still applies, in case anything reappears. Then push and open a PR in oni-mods-common, with a merge commit, not a squash, so the pointer commit stays reachable.

**Pointer bump.** After the common PR merges, run `ks merge origin/main` in ONI-Mods again, then `git -C common checkout <merged sha>`, `git add common`, and commit `common: one context node`. Bump only after the merge: the 2026-11-18 friction records that a submodule conflict stops `ks merge`.

**Decision record.** One `adr.create` at root, landing as ADR-002, records the ruling:
- one node per store;
- common is its own store;
- knowledge is scoped by `applies_to`;
- the single-store layout;
- never apply an `integrate` or `init` plan that proposes nodes under `mods/` or `tools/`.

Common gets a short note through its overview, or its own ADR-001 if Jeremy wants one there.

### 12. Verification

Run each of these on both stores unless marked; the simulation results are in brackets:

1. `ks check --store . --strict --baseline <pre.json>` and `ks check --store common --strict --baseline <pre-common.json>`: exit 0, no `new_blocking`. [sim: exit 0 on both, 0 block]
2. `ks sweep --store . --json` and `--store common`, diffed against the baseline: no new `witness.drift` (2 live) and no new `coverage.selector-matches-nothing`. The new advisories expected are about 12 `records.promote-candidate` ("3 records … say close to the same thing about mods/<mod>/**" across a mod's three specifics blocks) and orphans until R22 lands. [sim: as described]
3. `ks generated verify --store .` and `--store common`: "every generated artifact matches". [sim: matched, 4 registered]
4. `ks map --store . --json` should report `nodes: 1` and `decision: 1`. `ks map --store common --json` should report `nodes: 1` and `lesson: 6`. [sim: root 881 records, 1 decision, 14 lessons, 1 node; common 437 records, 1 node. The merged main adds a few.]
5. `ks brief --store . --for mods/sweep-zones/src/SweepZones/ZoneStore.cs` should return:
   - `domains/sweep-zones/{entities,glossary,overview}.md`;
   - the three "Sweep Zones Redux specifics" blocks (`blk-e3db311484c0`, `blk-5e96eee2377c`, `blk-0d8ba70b7c33`);
   - the three standards once each;
   - `testing/integration-testing.md` and `testing/unit-testing.md`;
   - `game-updates.md`, `game-interfaces.md`, `game-storage.md`;
   - no other mod's `domains/`.

   [sim with R23: 26 candidates, 5684 B. Live today: 23 candidates, 5752 B, of which 17 are copies of one "Game Components" block from other mods' nodes, and no testing docs.]
6. `ks brief --store common --for tools/TestRunner/Harness.cs` should return `domains/TestRunner/{entities,glossary,overview}.md`, the three `TestRunner` sections and the standards, and no other tool's domain documents. [sim with the 6 links unlinked: 16 candidates, 2983 B]
7. `ks members list` at root should list `common` plus 22 mods, and `ks members find sweep-zones` should print `…/mods/sweep-zones`. [sim: 23 members]
8. `ks tags --store .` should give 86 terms and `ks tags --store common` 51.
9. `ks integrate --at common` (plan only) should give "1 node(s) to write, in this order: .". `ks integrate --at .` (plan only) will still propose 25 nodes. That is the documented limit, and the plan must not be applied.
10. File checks:
    - `find . -name .context -type d -not -path '*/.git/*'` should list exactly `./.context` and `./common/.context`.
    - `git ls-files '*.gitattributes'` should list only the root's, `common/.gitattributes`, and any Jeremy keeps (open question 4).
    - `git -C common diff --cached --name-only | grep -v '\.context/\|\.gitattributes$'` should print nothing.

## Risks and mitigations

1. **Stale base.** Root is 30 commits behind main and common 7. Mitigation: merge first, then build the change-sets from the merged `HEAD`, never from this report's numbers.
2. **The plan does not show the refusal (point 8).** A change-set that plans cleanly can still be refused at apply. Mitigation: `git rm` first, and read any apply refusal for `blocks.duplicate-id` or `refs.dangling-link`.
3. **A partial apply leaves the working tree half-migrated.** Mitigation: nothing is committed until V1 or V2 is clean. `git checkout HEAD -- <paths>` plus `git clean` on the new root paths restores the start, and `ks write status`/`recover` cover an interrupted transaction.
4. **Widening witnessed selectors would add drift noise** (open question 2). Mitigation: keep the prefixed narrow selectors on witnessed documents.
5. **Re-scaffolding at root (point 9).** Mitigation: the ADR, plus the friction entry for an engine fix.
6. **Stale external references.** User memory "Player-facing text rules in the store" points at `mods/.context/standards/player-facing-text.md`, which becomes `.context/standards/player-facing-text.md`. The coordinator should tell Jeremy; the memory is his. `C:/dev/supply-closet-unlocked` consumes common and will see the one-node layout on its next submodule update, with no knowledge lost.
7. **Unit 02 is changing root `domains/tooling-friction.md` in the working tree right now.** Mitigation: land unit 02's write, and merge main (which changes the same file; `merge=union`), before R1.
8. **Very large merged documents** (code-style 22 KB at root, error-handling 32 KB in common). Briefs point at blocks, so cost stays low. Units should read the pointed block, not the whole file.

## Alternatives rejected

- **Copy first and `git rm` after with ids kept.** The apply refuses it (point 8).
- **Re-mint ids to keep that order.** It breaks 2 cited ids and loses identity for about 900 blocks.
- **Empty the sources through the write path first.** Overview has no `remove` mode, and it would take 18 protected confirms.
- **Per-mod standards files at root.** These keep the 17-copy duplication behind OM-012/015/020/021. The live brief above shows 17 copies of one block.
- **Keep `mods/` as an aggregator node.** It still needs everything else in this design and keeps a second node for 6 small documents.
- **Root `excludes: ["mods"]`.** No effect on proposals while `ONI-Mods.sln` declares per-mod solution folders (point 9).
- **Per-tool standards files in common.** Viable and simpler, but not the shape Jeremy asked for, and the per-tool section shape checks clean once the 6 links are unlinked. It stays as the fallback.
- **One store governing `common/**`.** Ruled out by Jeremy on 2026-12-22, because the engine stops at `common/.git`.

## Open questions only Jeremy can settle

1. **Order.** The engine refuses kept ids while the source exists, so the `git rm` has to be staged before the copies. It would be committed only after `ks check --strict` and `ks sweep` are clean. Is that acceptable as the form of "git rm after a clean check"? The alternative is new ids for everything copied, which breaks 2 cited ids.
2. **Entities and glossary coverage.** Keep their current narrower, witnessed selectors, prefixed (`mods/<mod>/src/<Mod>/**`, `loose`)? Or use `mods/<mod>/**` as the 2026-12-22 note says? The wider form makes every README, publish or CHANGELOG edit drift their witnesses. The per-mod overview takes `mods/<mod>/**` either way.
3. **ADR-001 tags.** Replace `placeholder` with `harmony-patching, saved-state` (or other terms of his choice) and add `applies_to: mods/ovagros-overhead/**`?
4. **Four leftover `.gitattributes`.** The tracked files in fast-wireless-automation-fix, fridge-thresholds-extended, slicksters-arent-special and smooth-borders hold ICON lines for a `.context/` those folders never had (u60-mod-fixes has one too, untracked). Remove them with the rest? His approval covered the emptied nodes' own files.

## ICON friction (report only; the coordinator records it)

1. **`ks write plan` does not run the staged validation.**
   - *Invocation:* `ks write plan --changeset tmp/cs-dup.json --at .`, a `narrative.create` at root whose body carries a sibling node's 11 `blk-` ids.
   - *What it did:* `status "planned"`, `problems []`. Apply would refuse it under `blocks.duplicate-id`, because `validateStagedResult` runs only inside `runTransaction`.
   - *Expected:* the help says plan prints "the plan exactly as `apply` would", so the plan should report the block finding apply will refuse.
   - *Done instead:* proved the refusal with `ks check` over a hand-built scratch store.
2. **`iconrc.json#excludes` does not stop solution-declared nodes, and there is no single-node setting.**
   - *Invocation:* `ks integrate --at .` on the collapsed scratch store with `excludes: ["mods"]`.
   - *What it did:* printed "mods — excluded at this node or an ancestor" and still "25 node(s) to write", because the per-mod solution folders in `ONI-Mods.sln` declare them.
   - *Expected:* an exclude applies to solution-declared groups too, or the store can declare that it is one node. `nodes` only adds, and "The governing node itself cannot be declared".
   - *Done instead:* recommend an ADR and never applying such a plan. This is the same shape as the 2026-10-17 entry "--exclude does not drop a top-level folder".
3. **`link-hop` follows links from the whole document, not from the matched block.**
   - *Invocation:* `ks brief --for tools/TestRunner/Harness.cs` over a merged standards file with per-tool sections.
   - *What it did:* added 6 sibling tools' entities and glossary because other tools' sections in the same file link to them.
   - *Expected:* hops from the matched block's own extent.
   - *Done instead:* unlinked the 6 "See also" links.
4. **Block coverage does not cascade to nested blocks.**
   - *Invocation:* reading `records.mjs#effectiveRecord`.
   - *What it says:* "Every OVERRIDE field below still resolves from `ancestors[0]` (the document) alone", so a `####` under a `###` that declares `**Applies to:**` inherits the document's selectors.
   - *Expected:* nested blocks inherit the nearest enclosing declaration, as `tags` already does.
   - *Done instead:* gave common's standards documents no document-level selector.
5. **Packet brief feedback (§2 of handoff-3).**
   - *Applied:* `domains/game-updates.md` applies; its `common/tools/TestRunner/**` selector is dead in the root store. Common lesson `blk-2fd7612e80b0` (OM-005, whole-tool terms at document level) applies.
   - *Not applicable:* the other 10 root and 5 common lessons are about mods and tool features, matched by node only.
   - *Missing:* the root `tooling-friction.md` entries `blk-37372ca436a2` (init `--exclude`), `blk-f52a5dcb40e8` (integrate re-adds rows), `blk-df578066c6b1` (git mv precedent), and `blk-e187959e96f3` and `blk-2dfcc5b0839b` (source-mention floods). Also missing are `mods/.context/standards/player-facing-text.md` and `domains/game-storage.md`, which exist only on main, so a brief over this stale branch cannot see them.
   - *Wrong reasons:* none.

Scratch: `C:\Users\thegr\.claude\jobs\73b6bf75\tmp\`, which holds the simulation clones `scratch/` and `scratch-common/` (committed locally there, never pushed), `sim-root.js`, `sim-common.js`, `var.js`, `var2.js`, `cs-*.json`, `plan-*.json`, `sim-*.txt` and `simc-*.txt`.
