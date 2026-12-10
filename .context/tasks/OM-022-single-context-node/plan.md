## Task: OM-022
## Branch: OM-022-single-context-node
## Objective: Collapse the ONI-Mods `.context` store from one node per mod (root, mods/, common/, 18 mods) to a single node at the repository root. Most mods are too small to warrant a node; per-mod nodes duplicate standards and flood handoff briefs (friction entries OM-012, OM-015, OM-020, OM-021), and new mods get no node at all.
## Folder: .context/tasks/OM-022-single-context-node/

## Phase State
- **Phase plan**: investigation → architecture → implementation → testing → completion
- **Completed**: (none)
- **Current**: investigation   (status: in-progress)
- **Next**: architecture
- **Loaded skill**: task-plan-phase-investigation
- **Branch**: OM-022-single-context-node
- **Attempts (current phase)**: 1

## Decisions
- One node, `common/` included (Jeremy, 2026-12-10, after weighing a separate common/ node). Mod- and tool-specific knowledge stays, scoped by `applies_to` paths rather than by node.

## Key Files
- .context/ (root node), mods/.context/, common/.context/ (inside the oni-mods-common submodule), mods/*/.context/ (18 mods)

## Phase Handoff Log

## Progress
- [ ] Investigate: inventory every non-root node (documents, decisions, retro logs, tags, tasks, generated artifacts); which ks verbs can merge nodes (rename/move, prune, retire, a node-removal or demote door?) and what the engine regenerates; duplicates to fold (per-mod standards copies); ids and citations that must survive ← IN PROGRESS
- [ ] Update this plan with findings; propose the target layout and migration steps to Jeremy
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
