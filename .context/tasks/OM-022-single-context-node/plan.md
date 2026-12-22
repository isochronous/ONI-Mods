## Task: OM-022
## Branch: OM-022-single-context-node
## Objective: Collapse the ONI-Mods `.context` store from one node per mod (root, mods/, common/, 18 mods) to a single node at the repository root. Most mods are too small to warrant a node; per-mod nodes duplicate standards and flood handoff briefs (friction entries OM-012, OM-015, OM-020, OM-021), and new mods get no node at all.
## Folder: .context/tasks/OM-022-single-context-node/

## Phase State
- **Phase plan**: investigation → architecture → implementation → testing → completion
- **Completed**: investigation, architecture
- **Current**: implementation   (status: in-progress)
- **Next**: testing
- **Loaded skill**: task-plan-phase-implementation
- **Branch**: OM-022-single-context-node (ONI-Mods); OM-022-single-context-node from origin/main (oni-mods-common)
- **Attempts (current phase)**: 0

## Decisions
- One node, `common/` included (Jeremy, 2026-12-10, after weighing a separate common/ node). Mod- and tool-specific knowledge stays, scoped by `applies_to` paths rather than by node.
- 2026-12-22 (Jeremy, after unit 01): the root store cannot govern common/** (store climb stops at common/.git), so common/ stays its own store collapsed to ONE node at common/ (its 8 nodes → 1). Two nodes in total. No engine change.
- 2026-12-22 (Jeremy): emptied nodes are removed with `git rm` (their `.context/` and `.gitattributes`) after the root copy plus `ks check`/`ks sweep` come back clean; it shows in the PR.
- 2026-12-22 design (unit 03, Approve with modifications), with Jeremy's answers: (1) stage the `git rm` before the copies and commit only after `ks check --strict` + `ks sweep` are clean, keeping `blk-` ids, because apply refuses a duplicate id while the source exists; (2) entities/glossary keep their narrow witnessed selectors, prefixed (`mods/<mod>/src/<Mod>/**`), and the per-mod overview takes `mods/<mod>/**`; (3) ADR-001 is retagged `harmony-patching, saved-state` with `applies_to: mods/ovagros-overhead/**`, and `placeholder` is not minted; (4) the 4 tracked stray `.gitattributes` (fast-wireless-automation-fix, fridge-thresholds-extended, slicksters-arent-special, smooth-borders) are git rm'd and the untracked one in u60-mod-fixes is deleted. Tags split by store (root +57, common a new 51-term dictionary with reworded `code-style`/`exception-handling`). Common standards are one file each with a `## <Tool>` section per tool carrying `**Applies to:** tools/<Tool>/**`, and the 6 "See also" links to tool domain docs become plain text. Root gets no `excludes`, which has no effect there; ADR-002 records the one-node ruling and "never apply an integrate/init plan proposing nodes under mods/ or tools/". Common gets `excludes: ["tools"]` (protected). Root `projects.md` gets 22 mod rows, common's gets 6 tool rows.
- 2026-12-22 (Jeremy): standards land as one body per standard plus one `### <Mod> specifics` section per mod with `**Applies to:** mods/<mod>/**`; entities/glossary go to `domains/<mod>/{entities,glossary}.md` covered by `mods/<mod>/**` (coverage narrowed by the design decision above). Same shape inside common/ for the tools.

## Key Files
- .context/ (root node), mods/.context/, common/.context/ (inside the oni-mods-common submodule), mods/*/.context/ (18 mods)

## Phase Handoff Log

### Handoff: investigation → architecture
- Units: units/01-explore.md → units/01-explore-report.md (packet handoff-1.md). Review: N/A (read-only inventory).
- Evidence: `ks map --json` (root 20 nodes / 2032 records; common 8 nodes / 508), `ks check` 0 block / 14 advise, `ks generated verify` clean, plans cs1–cs12 (refusals and plans quoted in the report §4).
- Findings that shape the design: no cross-node rename/move (copy via `narrative.create` with source bytes, keeps `blk-` ids); no prune of descriptors or nodes (git rm); 109 docs with node-relative `applies_to` + 23 with witnesses to re-cover; 402 relative links to repoint; 87 tag terms new to root, 2 gloss conflicts (`code-style`, `exception-handling`: mod vs tool wording); only one decision (ovagros-overhead 001, `adr.ingest number:1`); `retro.replay` prepends and rotates; `tooling-friction.md` collides root vs common; `ks integrate` would re-propose per-mod nodes.
- Decisions delta: Jeremy's three 2026-12-22 answers (see ## Decisions).
- What the next phase needs: a migration design for two stores (root: 1 + mods + 18 mod nodes → 1; common: 8 → 1) covering layout, link/coverage rewrite, tag merge and the 2 gloss calls, retro order, id uniqueness across the non-atomic copy→git rm window, how to stop re-scaffolding, the overview/projects rewrite, change-set ordering and batching, and the verification commands.

### Handoff: architecture → implementation
- Units: units/03-design.md → units/03-design-report.md (packet handoff-3.md). Friction units 02 and 04 landed 11 entries in root `domains/tooling-friction.md` (unit 04: blk-ce2bfcb9baaa, -9d6a298d1b11, -f1686c6b9a49, -d29b11121685, -1f024acfe01a; `ks check` 0 block).
- Design recommendation (quoted): "**Approve with modifications.** The approach in plan.md works on both stores. In the simulation, `ks check --strict` exits 0, `ks map` shows 1 node, and a mod brief returns only that mod's records." The five modifications: merge `origin/main` first (done: 876c63f); stage the `git rm` before the copies; split tags by store (root +57, common 51); common standards one file with a `## <Tool>` section per tool, with 6 "See also" links made plain text; no `excludes` at root, `excludes: ["tools"]` in common.
- Evidence: simulation clones outside the repo, `ks check --strict` exit 0 and `ks map` 1 node on both; live vs simulated brief for `mods/sweep-zones/src/SweepZones/ZoneStore.cs`: today 23 candidates (17 copies of one "Game Components" block), then 26 candidates with only sweep-zones records plus the testing docs.
- Required modifications: all of the above; Jeremy settled the 4 open questions (see ## Decisions).
- Risks carried: plan does not show the duplicate-id refusal (read apply refusals for `blocks.duplicate-id`/`refs.dangling-link`); nothing is committed until verification is clean (`git checkout HEAD -- <paths>` + clean of new paths restores); root `integrate` still proposes 25 nodes (ADR-002); very large merged docs (read blocks, not files); stale reference in Jeremy's memory to `mods/.context/standards/player-facing-text.md`.
- What the next phase needs: execute the design's §11 order. Root: R1 tags, R2 ADR-001 ingest, G1 staged git rm (+ 4 stray .gitattributes), R3 standards, R4 mods-wide domains, R5–R21 per-mod domains, R22 overview, R23 coverage, R24 projects, ADR-002, V1. Common, on its own branch from origin/main: C1 tags, G2 git rm, C2 standards, C3 per-tool domains, C4 overview, C5 projects, C6 iconrc excludes, V2. Verification is the design's §12 list (items 1–10). The common PR is merged with a merge commit, then the pointer bump runs here after `ks merge origin/main`.

## Progress
- [x] Investigate — units/01-explore-report.md: root store 20 nodes / 2032 records; common/ is a SEPARATE store (8 nodes / 508 records) because the engine stops at common/.git, so root records cannot govern common/** paths. 17 mod nodes repeat one standards body plus one "<Mod> specifics" block each; entities/glossary/overview per mod are unique. Engine: copy into root supported (create, cover, witness, tags, adr.ingest, retro.replay); no route to move across nodes or remove a node (needs git rm outside the write path). Decisions: only ovagros-overhead/001, no collision. 109 docs with node-relative applies_to, 402 relative links.
- [x] Jeremy: common/ → one node in its own store; git rm approved; one standards body + per-mod specifics
- [x] Record unit 01's 6 ICON friction entries — unit 02 landed blk-766547e50703, -1d3212384271, -0751f7286ed8, -d377860eee9a, -e2f0211358a7, -7868084cd747; `ks check` 0 block (14 advise, same counts as unit 01)
- [x] Architecture: migration design — unit 03 → units/03-design-report.md: Approve with modifications (kept ids are refused at apply while the source exists → stage git rm before copies; common tools get per-tool sections; root +57 tags, common new 51-term dictionary; integrate re-proposal at root has no fix → ADR; 22 projects rows at root)
- [x] Merged origin/main (876c63f, ks merge clean); corner-build-anything publish WIP stashed and restored unchanged (not ours)
- [x] Record unit 03's ICON friction — unit 04 landed 5 entries
- [x] Jeremy: design's 4 open questions settled (see ## Decisions)
- [x] Migrate root store (R1–R24, G1, ADR-002, V1) — unit 05: 0a0c3f5 (311 files). G1 298 files; 57 tags; ADR-001 retagged and covered, ADR-002 filed; 23 mods (injury-report came with main) → 23 project rows; `ks check --strict` 0 new block, sweep 0 drift / 0 empty selectors, 11 promote-candidate advisories (expected); map 1 node / 908 records / 2 decisions; ZoneStore brief matches design §12.5; cited ids blk-279f9dc39e51, blk-2d2edc3c3db1 survive. Deviations: mod overviews link entities/glossary/standards instead of the removed `.context/` bullet; new doc_ids; old witness drift history reset. Root `integrate` still proposes 25 nodes (documented limit, ADR-002).
- [x] git rm mods/injury-report/.gitattributes (same class as the approved strays; arrived with main) — 8caab43
- [x] Unit 07: 6 friction entries landed (blk-bac67899b952 … blk-737a16b8f4ae), ONI-Mods 2863976; common META `scope: aggregator` → `scope: root` via protected repair (kind correction), common 83febbc; checks 0 block on both. New friction to record at close: meta schema's `scope` text says change through `fields` while `fields` says a different value is refused (read only, not run); `repair` replaces the whole file.
- [ ] Unit 08: review both migrations (handoff-8.md), running ← CURRENT
- [x] Migrate common store on its own branch (C1–C6, G2, V2) — unit 06: oni-mods-common branch OM-022-single-context-node @ eb29ec6 (from origin/main 619dc5c), not pushed. G2 97 files; 174 standards block ids kept; `ks check --strict` 0 new block; `ks map` 1 node / 6 lessons / 438 records; 51 tags; TestRunner brief 16 candidates, no other tool's docs. Deviations: tool overviews drop the removed-file lines; C6 also wrote `conformance_version: "2.0"` (disclosed in plan); new doc_ids (none cited outside tasks/). Leftover: META.md still says `scope: aggregator` (baseline advisory, stale) → fix in this task. 3 friction entries to record.
- [ ] Verify: icon-audit clean, briefs for a mod path return its records and the testing docs
- [ ] common/ submodule: remove its .context in its own repo (its own branch/PR), bump the pointer here
- [ ] Review, retro, PR

## Open Questions / Blockers
- common/'s uncommitted TestRunner edits are gone (working tree clean per unit 03); staging there is still by path only.
- mods/corner-build-anything/publish/{preview.png,workshop-description.txt} carry someone else's uncommitted edits: never stage them.

## Constraints
- Everything under `.context/` changes only through the ks write path; nothing hand-edited.
- Folder defines the node graph: common/ stays covered by the store.
- Decision records keep their ids (or are superseded through adr-discipline), never silently renumbered.
