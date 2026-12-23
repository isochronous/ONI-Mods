# Unit 01 — explore: inventory the store and find the engine's route to one node

## Objective
Jeremy decided to collapse the ONI-Mods store into a single node at the repo root (common/ included). Produce what the architecture step needs to design the migration.

## Scope
- IN (read-only):
  - Inventory every node other than the root: mods/, common/ (a git submodule, oni-mods-common), and each mods/*/.context. Per node: document count by directory (domains, standards, decisions, retrospectives, tasks, testing, workflows…), tag dictionary terms, decision records (numbers, status, citations), retro logs, generated artifacts (overview, README indexes, projects.md, roster rows), anything with ids other records cite.
  - Duplication: which per-mod documents are copies of one body (standards seeded by populate-context, code-style, error-handling) and which hold mod-specific knowledge worth keeping.
  - Engine capabilities: from `ks --help` and each verb's `--help`, and the ICON skills (icon-upgrade, icon-toolbox, adr-discipline, dispatch-context-write, tag-discipline), find every supported way to move a document between nodes (`rename` op across nodes?), remove a node (prune classes, a demote/unwire verb?), merge tag dictionaries, move or renumber decision records, and rebuild generated artifacts. Say plainly which steps the engine supports and which have no supported route.
  - Decision-number collisions if all decisions land in one decisions/ directory.
  - Task folders under nested nodes (are there any?).
  - What the common/ submodule's own repo would need (its .context is in that repo; is it committed there?).
- OUT: any write (no `--apply`, no file edits, no commits). `write plan` and `integrate`/`upgrade` plans without `--apply` are fine for probing.
- Acceptance: counts and claims backed by command output; engine capability claims quote the help text or a plan output.

## Context the packet does not carry
- Friction log (domains/tooling-friction.md) has the history of per-mod duplication and the 2026-10-17 init/common issues.
- Branch OM-022-single-context-node is checked out; do not commit or switch branches. common/ has uncommitted TestRunner edits that are not ours; don't touch them.

## Report
- File: .context/tasks/OM-022-single-context-node/units/01-explore-report.md
- Must contain: inventory table; duplicate vs unique content per node; engine route per migration step (supported / unsupported, with evidence); decision-number collision list; risks.
- Model tier: complex
