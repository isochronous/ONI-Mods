## Task: OM-022
## Branch: OM-022-single-context-node
## Objective: Collapse the ONI-Mods `.context` store from one node per mod (root, mods/, common/, 18 mods) to a single node at the repository root. Most mods are too small to warrant a node; per-mod nodes duplicate standards and flood handoff briefs (friction entries OM-012, OM-015, OM-020, OM-021), and new mods get no node at all.
## Folder: .context/tasks/OM-022-single-context-node/

## Phase State
- **Phase plan**: investigation → architecture → implementation → testing → completion
- **Completed**: investigation
- **Current**: architecture   (status: in-progress)
- **Next**: implementation
- **Loaded skill**: task-plan-phase-architecture
- **Branch**: OM-022-single-context-node
- **Attempts (current phase)**: 1

## Decisions
- One node, `common/` included (Jeremy, 2026-12-10, after weighing a separate common/ node). Mod- and tool-specific knowledge stays, scoped by `applies_to` paths rather than by node.
- 2026-12-22 (Jeremy, after unit 01): the root store cannot govern common/** (store climb stops at common/.git), so common/ stays its own store collapsed to ONE node at common/ (its 8 nodes → 1). Two nodes in total. No engine change.
- 2026-12-22 (Jeremy): emptied nodes are removed with `git rm` (their `.context/` and `.gitattributes`) after the root copy plus `ks check`/`ks sweep` come back clean; it shows in the PR.
- 2026-12-22 (Jeremy): standards land as one body per standard plus one `### <Mod> specifics` section per mod with `**Applies to:** mods/<mod>/**`; entities/glossary go to `domains/<mod>/{entities,glossary}.md` covered by `mods/<mod>/**`. Same shape inside common/ for the tools.

## Key Files
- .context/ (root node), mods/.context/, common/.context/ (inside the oni-mods-common submodule), mods/*/.context/ (18 mods)

## Phase Handoff Log

### Handoff: investigation → architecture
- Units: units/01-explore.md → units/01-explore-report.md (packet handoff-1.md). Review: N/A (read-only inventory).
- Evidence: `ks map --json` (root 20 nodes / 2032 records; common 8 nodes / 508), `ks check` 0 block / 14 advise, `ks generated verify` clean, plans cs1–cs12 (refusals and plans quoted in the report §4).
- Findings that shape the design: no cross-node rename/move (copy via `narrative.create` with source bytes, keeps `blk-` ids); no prune of descriptors or nodes (git rm); 109 docs with node-relative `applies_to` + 23 with witnesses to re-cover; 402 relative links to repoint; 87 tag terms new to root, 2 gloss conflicts (`code-style`, `exception-handling`: mod vs tool wording); only one decision (ovagros-overhead 001, `adr.ingest number:1`); `retro.replay` prepends and rotates; `tooling-friction.md` collides root vs common; `ks integrate` would re-propose per-mod nodes.
- Decisions delta: Jeremy's three 2026-12-22 answers (see ## Decisions).
- What the next phase needs: a migration design for two stores (root: 1 + mods + 18 mod nodes → 1; common: 8 → 1) covering layout, link/coverage rewrite, tag merge and the 2 gloss calls, retro order, id uniqueness across the non-atomic copy→git rm window, how to stop re-scaffolding, the overview/projects rewrite, change-set ordering and batching, and the verification commands.

## Progress
- [x] Investigate — units/01-explore-report.md: root store 20 nodes / 2032 records; common/ is a SEPARATE store (8 nodes / 508 records) because the engine stops at common/.git, so root records cannot govern common/** paths. 17 mod nodes repeat one standards body plus one "<Mod> specifics" block each; entities/glossary/overview per mod are unique. Engine: copy into root supported (create, cover, witness, tags, adr.ingest, retro.replay); no route to move across nodes or remove a node (needs git rm outside the write path). Decisions: only ovagros-overhead/001, no collision. 109 docs with node-relative applies_to, 402 relative links.
- [x] Jeremy: common/ → one node in its own store; git rm approved; one standards body + per-mod specifics
- [x] Record unit 01's 6 ICON friction entries — unit 02 landed blk-766547e50703, -1d3212384271, -0751f7286ed8, -d377860eee9a, -e2f0211358a7, -7868084cd747; `ks check` 0 block (14 advise, same counts as unit 01)
- [ ] Architecture: migration design — unit 03 (handoff-3.md), running ← CURRENT
- [ ] Migrate through the write path
- [ ] Verify: icon-audit clean, briefs for a mod path return its records and the testing docs
- [ ] common/ submodule: remove its .context in its own repo (its own branch/PR), bump the pointer here
- [ ] Review, retro, PR

## Open Questions / Blockers
- common/ has uncommitted TestRunner edits (Harness.cs, TestContext.cs, from 2026-12-04, not this session's); the submodule commit must not sweep them in.

## Constraints
- Everything under `.context/` changes only through the ks write path; nothing hand-edited.
- Folder defines the node graph: common/ stays covered by the store.
- Decision records keep their ids (or are superseded through adr-discipline), never silently renumbered.
