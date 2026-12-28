---
tags: knowledge-store
doc_id: doc-62bc27b793da
description: Dated entries recording friction met with ICON's ks engine, skills and hooks in the ONI-Mods repository, each giving the invocation, what happened, what was expected and the workaround
witness: none
---

# Tooling friction

Each entry is one dated section naming the task, the invocation, what it did, what was expected, and what was done instead. An entry is not a ticket.

## 2026-10-17 icon-init: an interrupted apply left a tree neither init nor integrate could plan over
**Id:** blk-f80f26653b94

An earlier `ks init --apply` run at 13:23 stopped partway: 11 of 17 mod nodes were fully written, and the root, `mods/`, `common/` and the other 6 mods held an empty `.context/` directory (the root one holding only `.ks/`). A fresh `ks init --at . --task-prefix OM` then refused ("11 .context/ stores already exist here") and routed to `ks integrate --at C:/dev/ONI-Mods --task-prefix OM`. That integrate plan classified every empty `.context/` directory as "leaf, already a node", proposed leaf files for the root and `mods/`, and could place no roster row for any node ("no connective node above it"), so applying it would have produced an unwired tree. Expected: either verb recognises an empty `.context/` as no node and plans a coherent tree, or `init` offers to resume an interrupted apply. Done instead: moved the 110 pristine leftover files and the empty directories out of the repository by hand, then ran `init` on the clean tree, which planned and applied correctly.

## 2026-10-17 icon-init: --exclude does not drop a top-level folder from the node set
**Id:** blk-37372ca436a2  

`ks init --at . --task-prefix OM --exclude common` reported `common` under "not walked — excluded at this node or an ancestor" yet still listed it in the proposed tree and in "20 node(s) to write", with `common/.context/` among the files to write. `--nodes "mods/*"` with the same exclude made no difference, and neither did a trailing slash. `common` is a git submodule (oni-mods-common), so the node written there lands inside a different repository and cannot be committed from this one. Expected: an excluded directory is neither walked nor written, or the help text says exclusion only limits the walk. Done instead: applied the plan without `--exclude` so the `common` node at least carries its real project roster, and left `common/.context/` and `common/.gitattributes` for the owner to commit in the submodule's own repository or remove.

## 2026-10-17 populate-context: every mod node is aggregator scope, so the leaf-only standards rule matches no node
**Id:** blk-bffbb3a20912

populate-context seeds `standards/` only where the node is not `root` or `aggregator` scope. `ks resolve mods/sweep-zones/src --json` reports `scope: aggregator`, declared in the node's META.md, with the signal "projects.md below the governing node": each mod's projects.md lists its csproj folders (`src/SweepZones`, `src/SweepZones.Tests`), and `ks write plan` labels every mod node `[aggregator]`. Those csproj folders are not nodes, so read literally the rule leaves no node in the store eligible for standards, while `icon-init` gave every mod node a `standards/README.md`. Expected: a node with no child nodes is a leaf for populate-context, or the skill's rule names the deepest node rather than the declared scope. Done instead: landed the three standards documents at all 17 mod nodes, the deepest nodes holding code.

## 2026-10-17 populate-context: briefs fill with near-identical sections of a body repeated across nodes
**Id:** blk-88e2ff500324  
**Tags:** unit-spec

After OM-001 landed the same shared standards body (code style, error handling, naming) at all 17 mod nodes, `ks handoff --scope .context/workflows .context/testing mods ...` composed briefs whose budget went to near-duplicate sections of those standards: the review unit reported 30 of 496 candidates listed, all of them copies of one section, and the fix unit reported the same. The documents the units actually needed, such as the ICON templates the task-plan review was measured against, never appeared. Expected: the brief ranks one copy of a repeated block and spends the rest of the budget elsewhere, or says it collapsed duplicates. Done instead: the units found what they needed by path.

## 2026-10-17 populate-context: a cover op's refusal does not name the missing witness, and a section and a cover cannot share a change-set
**Id:** blk-9ebf6bc063df

Adding `applies_to` to an existing document with a `cover` operation that lacked `witness`, `ks write plan` refused with text saying "`cover` is the mode that declares it", although the operation already was `cover`, and it never named `witness` as the missing field. Separately, Jumper Bridges' `domains/entities.md` needed a section edit and a coverage claim; the writer refuses two operations on one destination in one change-set, so the coverage went into a second change-set applied after the first. Expected: the refusal names the missing field, and a section edit and a coverage change on one document compose in one transaction. Done instead: set `witness: loose` on every cover op and split the Jumper Bridges change into two change-sets.

## 2026-10-17 tag-backfill: a library and a brief, but no command to run
**Id:** blk-4e42b38452ab

The tag-backfill skill describes a seven-step run and ships `lib/backfill/*.mjs` (surveyStore, chunkDocuments, taggingInput, beginPass/completePass, validateResponse, generateOperations, runBackfill) plus the tagging brief, but no CLI that drives them. Running it over 18 nodes took a 150-line driver (`.context/tasks/OM-002-store-backfills/work/tags/tagwork.mjs`): split the store-wide survey per node because each node needs its own dictionary, write one input per chunk, open and close passes, validate each chunk against its own chunk survey (a part chunk's expectation differs from its whole document's), merge, check every term against the node's `tags.md`, refuse when the node changed since its survey, then generate and run rounds. Expected: a `ks tag-backfill` verb with survey, chunk, intake and write steps, node-aware. Done instead: wrote the driver in the task folder.

## 2026-10-17 coverage-backfill: nothing to propose, and no door for documents that cover nothing
**Id:** blk-a378f3fb67b5

`coverage.mjs survey` exited 0 at all 19 nodes: 45 undeclared documents, every one no candidate (root workflow and testing documents: spread or one target only; README indexes: no resolved token). The door declares `witness: none` only when a proposal is rejected on question 2 or 3, so a practice document that never gets a proposal stays undeclared, and every sweep keeps listing it as uncovered. Hand-declaring `witness: none` would work, but no write-path mode removes a witness, so it can only be undone through git. Expected: a way to record "considered, covers no place" for a no-candidate document through the door. Done instead: left the 45 documents undeclared.

## 2026-10-17 resolve: a submodule inside the repository becomes its own store, outside the root's node graph
**Id:** blk-535873fcc26c

`common/` is a git submodule (oni-mods-common) inside this repository, and the root's `projects.md` lists it as a member. `ks resolve common --json` still reports `store_root C:/dev/ONI-Mods/common` with its own checkout key and a chain that stops at `common/` itself, and `ks map`, `ks check --all` and `ks sweep` at the root cover 19 nodes without it. Nothing in `iconrc.json` or any verb's options lets the parent store adopt a nested checkout. OM-001 and OM-002 therefore left `common/` out of populate-context and of every backfill. Expected: a directory inside the repository is a node of the repository's store, a submodule included, with writes there committed in the submodule and the pointer bumped in the root. Done instead: nothing yet; including `common/` needs a resolver change in ICON's engine.

## 2026-10-17 icon-integrate: inserting a tier relabels one roster row and leaves the rest pointing past it
**Id:** blk-19571747a73c

`ks init --at common --task-prefix OM` refused (a store already exists) and routed to `ks integrate --at common`. Its plan inserted a `tools` aggregator between `common` and its six tool projects. Applying it wrote a correct `tools/.context/projects.md`, but rewrote `common/.context/projects.md` so the row named `ModCheck` pointed at `tools` while the other five rows still pointed at `tools/SaveRunner` and the rest, through the new aggregator. `ks check --store common` reported nothing. Expected: the parent's rows for the moved members re-pointed into one `tools` row, the way the `projects` writer's `repoints` describes. Done instead: replaced `common/.context/projects.md` with a single `tools` row through a `repair` of kind `correction`, ratified by its digest. A change-set naming `common` from the root was refused as a second store, so the repair ran with `--at common`.

## 2026-10-17 write schema: the narrative section mode does not name overview.md as a target
**Id:** blk-239a99f5f959

OM-005 (in common). `ks write schema --row narrative --mode section` lists the narrative row's targets as domains, standards, architecture, testing, styling, workflows and team-home paths; `overview.md` is not among them. Both drafting units read that as a reason to doubt their overview change-sets. `ks write plan --at common` accepted every `section` op on `overview.md` under the narrative writer. Expected: the schema's target list to include `overview.md`, since the engine routes it there. Done instead: went by the plan output and applied the change-sets.

## 2026-10-17 tag-backfill brief: no answer for empty headings and link lists in an untagged document
**Id:** blk-a2457b938b06

OM-005 (in common). Eight of ten tagging passes over common's tool nodes reported the same hole in `skills/tag-backfill/tagging-brief.md`. `inherits` is defined as the document's tags or an enclosing heading covering the section, and `no-good-match` requires a missing concept. A heading with no body of its own, or a Related section holding only links, inside a document that got no document tags, fits neither: passes split between `inherits` (against its definition) and `no-good-match` with invented suggestions ("links to related documents"), which then reach the gap list. The same passes split on sub-topics of a term the document carries (Indentation, Braces, Comments under a `code-style` document): the `inherits` rule and the "vocabulary too coarse" warning give opposite answers. The brief's Output section also says to append in batches, which does not fit one JSON object; the manager's note said to rewrite the whole object. Expected: the brief to name the empty-heading and link-list case, and to say which rule wins for sub-topics of a document term. Done instead: triaged every such gap to no new term by hand.

## 2026-10-17 tags and sweep: term counts include records matched through a shared word
**Id:** blk-6cad7a7c6aea

OM-005 (in common), review unit 06. `ks tags --store C:/dev/ONI-Mods/common --node tools/WorkshopUpload` printed 17 for `item-description`, which 3 records carry; the count includes records carrying any term that shares a word with it (`item-visibility`, `item-download`). `ks sweep --store C:/dev/ONI-Mods/common` flagged `screenshots` and `player-log` in TestRunner as single-carrier terms but not `mod-entry-point`, which one record carries, apparently because other terms share the word `mod`. tag-discipline reads the count to check the 3-record floor, so a shared word hides a term under it. Expected: the count of records that declare the term. Done instead: parsed the `**Tags:**` lines with a script and grep.

## 2026-10-17 write plan: a describe and a document tag on one document cannot share a change-set
**Id:** blk-222fa626090f

OM-005 (in common), fix unit 07. `ks write plan --at common` refused a change-set holding a `describe` and a document-level `tag` op on the same document, since both replace its frontmatter, and one holding a `section` rewrite and a `tag` removal on the same heading block, since both replace that block (a section write's `tags` field adds terms but cannot remove them). Expected: two edits to different lines of one region to compose in one change-set. Done instead: split each node's fixes into two files (`fix07-<node>.json` and `fix07-b-<node>.json`) applied one after the other.

## 2026-10-17 write plan: a protected plan's confirm digest goes stale when an earlier change-set edits the same file
**Id:** blk-1c65d7dab6e8

OM-005 (in common). The fix unit planned `fix07-rmterm-TestRunner.json` (a protected `remove` on `tools/TestRunner/.context/tags.md`) while `fix07-mint-TestRunner.json`, which edits the same file, was still unapplied. The digest the plan printed could not ratify the removal after the mint landed, and the plan output gave no warning that a pending write to the same target would invalidate it. Expected: a note in the plan that the confirm digest binds the target's current bytes. Done instead: planned the removal again after the mint and applied it with the new digest.

## 2026-10-17 brief: tag dictionaries listed as records that declare no coverage and no tags
**Id:** blk-31711a20c7d2

OM-005 (in common), confirmation review unit 08. `ks brief --at C:/dev/ONI-Mods/common` over the eight nodes warned that the six `tags.md` dictionaries declare no coverage and no tags, and suggested giving them `applies_to` or tags through the write path. A dictionary is read through `ks tags`, and the tag-backfill skill excludes it from its own backfill by destination. Expected: no coverage warning for a `tags.md`. Done instead: left them undeclared, as the OM-002 dictionaries are, and recorded the decision in OM-005's plan.

## 2026-10-17 resolve: the highest task id ignores the same prefix in the common submodule store
**Id:** blk-c75a87585b6c

Opening OM-006, `ks resolve mods --explain` printed `task ids prefix OM · highest OM-002 (.context/tasks/OM-002-store-backfills)`. The `common/` submodule's own store already holds `OM-003-integrate-common`, `OM-004-populate-common` and `OM-005-common-backfills` under the same `OM` prefix, so taking the next number from resolve would have minted OM-003 a second time. This is the same boundary as the earlier entry on the submodule becoming its own store (the submodule is its own store, outside the root's node graph), seen from the task-id side. Expected: the highest id counts every store that shares the prefix inside the checkout, or resolve warns that a nested store uses the prefix too. Done instead: listed `common/.context/tasks/` by hand and took OM-006.

## 2026-10-17 write plan: a slash in a new section heading is read as a nested address
**Id:** blk-b32f774e33ce

Recording the task-id entry, `ks write plan` refused a `create_section` op whose heading contained `common/ submodule`: it read the `/` as a block address separator and asked for a parent section named everything before the slash. Expected: `create_section` takes the heading text literally, or the schema says a heading may not contain `/` and how to escape one. Done instead: reworded the heading without the slash.

## 2026-10-17 handoff: a scope spanning several mod nodes fills the brief with per-mod copies of one record
**Id:** blk-80598ce7fbc3

OM-006 unit 02 (how a new mod is scaffolded) got a packet from `ks handoff --scope ONI-Mods.sln Directory.Build.props mods/just-fall-already mods/vent-freeze-fix mods/detect-any-element common/tools common/README.md --decisions`. Its 47 pointers were mostly each mod's own `standards/code-style.md` and `domains/entities.md` sections (nine from detect-any-element's `entities.md` alone, two code-style sections from each of eight mods); none pointed at `workflows/ci-cd.md`, `testing/unit-testing.md` or common's TestRunner and release records, which answer the unit's questions. The unit also reported that the code-style pointers gave one-line reasons naming detect-any-element's `Patches.cs` for records belonging to other mods. The unit read four pointers with `ks read` and answered the rest from files. Expected: records that are near-identical across sibling nodes collapse to one pointer, so the budget reaches the records the scope's own question needs. Unit 01, scoped to `Directory.Build.props mods` for a question answered only by decompiled game code, got 27 of 508 candidates, all per-mod error-handling and code-style standards, and read none. Done instead: nothing in the tool; the manager's scope was also wider than the question (three sample mods and all of `common/tools`), so later packets name only the folders a unit will touch and pass `--tag` for subject records.

## 2026-10-17 brief: a tag disjunction widens through shared words, and a path packet reaches no subject records
**Id:** blk-6c43aeeca587

OM-006 design unit 03 ran `ks brief --tag 'mod-compatibility || save-files || game-update-compatibility'`. `game-update-compatibility` pulled in every `in-game-testing` record, so the answer was the same broad testing set the unit already had. That is documented behaviour, not a defect: `ks brief --help` says a term matches any record whose tags share a token with it. The cost is that a hyphenated term sharing a common word (`game`, `testing`) reaches far wider than its dictionary entry; narrowing takes an `&&` with a second term, not a longer `||` list. The unit read only the records whose own tags fit.

The same unit's packet (`ks handoff --scope mods/just-fall-already/src .github/workflows/label-mod.yml --decisions`) spent its 8 KB on per-mod copies of the code-style sections and returned no decision records; the records that governed the design (the new-mod architecture trigger `blk-c8ecd5229a93`, the testing records) came only from tag queries the unit ran itself. Expected: a packet for a design unit reaches the subject records its spec names. Done instead: the manager passes a grouped `--tag` expression into later packets and names governing record ids in the unit's prompt.

## 2026-10-17 handoff and brief: several --tag arguments are refused once one of them holds &&
**Id:** blk-0d476b3d9191

Not an engine fault: a caller error, kept here with its correction. `ks handoff ... --tag 'in-game-testing && test-pacing' 'mod-build' 'release-process && steam-workshop'` was refused as malformed, correctly. `ks brief --help` documents the grammar: terms union unless `&&` conjoins them, `||` spells the union, parentheses group, and `&&` binds tighter than `||`. Ungrouped, those arguments read as one expression with two terms side by side. The right form is one grouped expression, `--tag '(in-game-testing && test-pacing) || mod-build || (release-process && steam-workshop)'`, which the next run used and which composed. Lesson: read the verb's `--help` before composing a `--tag` expression, and group every `&&` clause with parentheses when it sits beside other terms.

The real friction from that run: with `--budget 16384`, the packet still gave 66 of its 70 pointers to per-mod `code-style.md` and `entities.md` sections (each mod's dictionary tags its code-style sections `mod-build`) and 4 to the root's testing and release records. The manager named the governing root ids in the unit's prompt.

## 2026-10-17 integrate: a root run re-adds the tool rows the common roster repair removed
**Id:** blk-f52a5dcb40e8

To wire the new mods/ovagro-overhead node, `ks integrate --at .` planned and applied (confirm digest `sha256:4b26549a...`). It did the expected work: a new `mods/ovagro-overhead/.context/` node and one row in `mods/.context/projects.md`. It also appended `ModCheck`, `SaveRunner`, `TestRunner`, `StringsTemplate`, `WorkshopUpload` and `WorldgenDriver` rows to `common/.context/projects.md` — the rows the OM-003 repair (entry "icon-integrate: inserting a tier relabels one roster row") replaced with a single `tools` row — although the same plan listed `common` under "not walked — a nested git repository is a different store". The plan also listed `.gitattributes` and `.gitignore` under every existing node, none of which changed on disk. Expected: a root run leaves a nested store's roster alone, and the plan lists only bytes it will change. Done instead: restored `common/.context/projects.md` with `git -C common checkout`, kept the two intended writes.

## 2026-10-18 write: a retrospective log cannot be renamed
**Id:** blk-513a68d2b02d

The root's retrospective entries (OM-001, OM-002, OM-006) had been appended to `retrospectives/shared.md`, the log `retro append` writes when no `log` is named; this repository's log is `retrospectives/icon.md`. A narrative `rename` from `retrospectives/shared.md` to `retrospectives/icon.md` was refused: "retro has no `rename` mode" (its modes are append, remove, repair, replay, revise, scaffold). The only write-path route was re-appending each entry to the `icon` log and removing it from `shared` (protected), which mints new entry ids and drops the old ones. Expected: a rename of a whole log that keeps its bytes and ids, or a node setting naming the default log. Done instead: `git mv` of the file at the user's direction, bytes unchanged; `ks map --kind lesson` lists all three entries under `retrospectives/icon.md` and `ks check` reports no block. Later retro writes name `log: "icon"`.

## 2026-10-18 renaming a project: no door for a node's folder, and rename --check refuses on a submodule
**Id:** blk-df578066c6b1

Renaming the unreleased mod `mods/ovagro-overhead` to `mods/ovagros-overhead` (OM-006) moved its store node with the folder. No verb moves a node: `projects` `repoint` rewrites a row's path cell but keeps its name cell, so the parent's row would have kept the name `ovagro-overhead`, and the node's own scaffold names itself in `META.md`, `overview.md`, the README descriptions and `tags.md`. Done instead: the folder moved with `git mv`, then one protected `repair` (kind `correction`) per file in each node (`mods/ovagros-overhead`, `mods`, root), each the file with only the names changed, ratified by its digest; the decision record kept its text and gained an addendum. Afterwards `ks rename --check ovagro-overhead` refused: "could not read 1 file: common (EISDIR: illegal operation on a directory, read)" — the submodule's gitlink is a tracked path the sweep tries to read as a file. Expected: a node move that repoints the parent row (name and path) and renames the node's own self-references, and a sweep that skips gitlinks. Done instead: `git grep` over the tracked files, history excluded.

## 2026-10-19 brief and handoff: other mods' standards reach a Bitshifter brief because they cite its Mod.cs as an example
**Id:** blk-e187959e96f3

OM-008 (Ribbon Diagnostic Panel in Bitshifter). `ks brief --decisions --for mods/bitshifter/src/Bitshifter mods/bitshifter/tools/make_art.py` and the packets from `ks handoff --scope mods/bitshifter ... --decisions` filled their budget with the `source-mention` class: about 140 of 193 candidates were other mods' copies of one standards body (indentation, braces, when to comment, Harmony patches, yielding), each matched because its prose names `mods/bitshifter/src/Bitshifter/Mod.cs` as an example. Bitshifter's own records (`domains/entities.md`, `glossary.md`) sat below them. `--decisions` returned no decision records and did not say the Bitshifter, TestRunner and tools nodes hold none. Expected: a record in another node that only cites a path as an example ranks below the target node's own records, or repeated sections collapse to one copy (the 2026-10-17 populate-context entry asked for the same); and `--decisions` says when no decision record exists in the nodes asked. Done instead: the manager read `ks map --applies-to` and named the two Bitshifter records in the unit spec; the design unit filtered a saved brief with `awk` and read Bitshifter's own ids with `ks read`.
## 2026-10-21 brief: other mods' code-style sections crowd out the target mod's records
**Id:** blk-2dfcc5b0839b

`ks brief --for mods/jumper-bridges` (8192-byte budget) returned 36 of 49 candidates; 22 of the shown pointers were other mods' `standards/code-style.md` "Line Length" and "Harmony Patches" sections, matched by source-mention because each names a jumper-bridges file as an example. They spent the budget and the brief was truncated before the jumper-bridges glossary record on joint plates (`blk-279f9dc39e51`), the record most relevant to the task. Expected: the target node's own records to rank above sibling nodes' mentions of its paths. Done instead: the explore unit grepped the glossary to find it. `ks read` with several ids in one call worked cleanly.

## 2026-10-22 write: a section body starting with a field line reshapes the block's metadata
**Id:** blk-f755cc056946

OM-010 store updates used `write plan`/`apply` section ops whose bodies began with the block's `**Description**:` line (the `**Id:**` and `**Tags:**` lines left out, as the skill says). The writer kept the Tags line but dropped its trailing two-space line break and inserted a blank line before `**Description**`, so the metadata lines now render as separate paragraphs (seen in mods/just-fall-already `domains/entities.md` FallPoke). Expected: the field lines under the heading to keep their shape. Left as written; it renders and `ks check` reports no block. Also recurring: handoff briefs for any mod path fill with each sibling mod's copy of the same standards sections (try/catch, Game Components), crowding out the target mod's `entities.md` (see the 2026-10-21 entry).

## 2026-11-07 OM-012: handoff briefs filled with one duplicated block
**Id:** blk-ebf7301e99d4

- Invocation: `ks handoff --task OM-012-u60-readiness --scope mods/<several mods> ... --checkpoints 0` (units 02-09, and the review unit with `--decisions`).
- What it did: 17 of the review packet's 21 pointers were the same try/catch error-handling standard, copied once per mod node; the other packets were the same. The budget went to that block, and nothing about game updates, the frozen previous build, event subscriptions or `mods:domains/game-interfaces.md` (reported unreachable) made it in.
- Expected: one pointer for a block that every scoped node carries a copy of, leaving the budget for records that differ.
- Instead: every unit worked from the spec and its own reading of the code and game DLLs; none ran `ks read` on the brief.

## 2026-11-11 OM-015: handoff briefs filled with one duplicated block, again
**Id:** blk-c79f8b154c51

- Invocation: `ks handoff --task .context/tasks/OM-015-fast-wireless-automation-fix --scope mods --spec .../units/01-explore.md --checkpoints 0 --decisions`.
- What it did: the brief was 27 of 510 candidates in 8026 of 8192 bytes, and its pointers were copies of each mod node's `error-handling.md`; the explore unit used none of them. Same failure as the 2026-11-07 OM-012 entry.
- Expected: one pointer for a block every scoped node carries a copy of, leaving the budget for records that differ.
- Instead: later packets were scoped to the files a unit touches (`mods/fast-wireless-automation-fix`, `common/tools/TestRunner`), and the units worked from the spec.

## 2026-11-18 merge: a submodule conflict stops ks merge with no route through it
**Id:** blk-12f7dbb48fb8

- Invocation: `ks merge origin/main` on `OM-013-fanout-gate` (and again on the OM-015 and OM-012-u60-only branches), where `main` and the branch had both moved the `common` submodule pointer.
- What it did: "human sources merged ... 1 path(s) left conflicted", then `refused  generated conflict stages cleared  0 cleared, 1 left to a person` and "refused: 1 conflicted path(s) are not this workflow's to resolve: common. Resolve them, then run `ks merge-generated` and commit". The merge was left open, uncommitted.
- Expected: the refusal to say how a gitlink conflict is resolved (pick a commit containing both sides), since every task that changes `common/` meets it after the common PR lands.
- Instead: checked out common's `main` in `common/`, `git add common`, `ks merge-generated`, `git commit --no-edit`; recorded in `workflows/branching.md` (Task Work).

## 2026-12-10 OM-020: handoff brief for one mod filled with sibling mods' duplicated blocks
**Id:** blk-4799dc4849db

`ks handoff --task .context/tasks/OM-020-revive-no-magic-fridges --scope mods/no-magic-fridges --spec <spec> --checkpoints 0 --decisions` built a brief of 33 of 40 candidates whose pointer list was mostly near-identical "Game Components" and "Missing member" blocks copied across sibling mod nodes, and it left out the TestRunner testing docs the explore unit needed. Expected: duplicated bodies collapse to one pointer, so the budget reaches the scope's own testing and domain records. Done instead: the unit found the test command by reading the TestRunner script. Third occurrence after the OM-012 and OM-015 entries.
## 2026-12-10 OM-021: handoff briefs spent their budget on per-mod standards copies
**Id:** blk-23e1d87f18aa

`ks handoff --scope mods common/tools/TestRunner ...` and `--scope mods/just-fall-already common/tools/TestRunner ...` filled the 8 KB brief with near-identical per-mod error-handling and code-style blocks (17 near-identical try/catch blocks in one) and left out the in-game testing docs every unit needed. Expected: one pointer per duplicated body, so the testing docs fit. Done instead: units ran `ks brief --tag in-game-testing`, which found them among 48 mostly ci-cd results. `ks tags --store C:/dev/ONI-Mods/common` returned no terms. Same failure as the OM-012, OM-015 and OM-020 entries; Jeremy's planned collapse to one node removes the per-mod copies.

## 2026-12-22 OM-022 unit 01: a cross-node rename or move is refused as a missing document
**Id:** blk-766547e50703

`ks write plan` with a `narrative.rename` or `narrative.move` whose `from` names another node's document (`mods/sweep-zones/.context/domains/entities.md` from node `.`) was refused with "does not exist; a rename needs a document to move". Expected: a refusal saying a cross-node move is not supported. Done instead: confirmed it from the schema text that `from` and `target` both have to be documents "in this one node", and planned the migration as copy-at-root rather than move.

## 2026-12-22 OM-022 unit 01: no verb or prune class retires a node or its descriptor files
**Id:** blk-1d3212384271

`ks write plan` with `prune` naming `META.md`, `iconrc.json`, `overview.md`, `projects.md`, `decisions/README.md`, `retrospectives/shared.md`, `.gitignore` and `standards/README.md`, and `prune` of `../mods/sweep-zones/.context/`, was refused: the routing rows declare no `removable_by` capability, and `..` is not a node-relative path. `ks --help` has no demote or unwire verb, and `integrate` is strictly additive. Expected: a supported route to retire or collapse a node. Done instead: documented `git rm` of the node's `.context/` as the only route, which needs Jeremy's direction under the 2026-10-18 precedent.

## 2026-12-22 OM-022 unit 01: narrative.remove does not report the documents that link to the one it deletes
**Id:** blk-0751f7286ed8

`ks write plan` with a `narrative.remove` naming every section of `domains/glossary.md` planned the deletion as protected but did not name the 3 documents that link to it (`domains/README.md`, `domains/entities.md`, `overview.md`). `narrative.rename` does name its inbound links and refuses to apply until they are repointed. Expected: the same inbound-link report on removal. Done instead: listed the inbound links by hand from the document set before sequencing the removals.

## 2026-12-22 OM-022 unit 01: a trailing slash on --node is refused as naming no node
**Id:** blk-d377860eee9a

`ks tags --node mods/bitshifter/` was refused with "names no node". Expected: the trailing slash normalised, as a path argument elsewhere is. Done instead: reran with `--node mods/bitshifter`.

## 2026-12-22 OM-022 unit 01: retro.replay prepends and rotates, so older lessons land above newer ones
**Id:** blk-e2f0211358a7

`ks write plan` with `retro.replay` into log `icon` for common's six lessons planned each one as a prepend to the root `retrospectives/icon.md` and rotated two older entries to `retrospectives/archive/icon.md` (cap 10, the root already holds 11). Expected: a way to place a replayed entry by its date, so the log stays newest-first. Done instead: recorded the out-of-order landing as a risk in the unit 01 report and left the ordering to a later decision.

## 2026-12-22 OM-022 unit 01: the handoff brief omitted this document, the governing history for the task
**Id:** blk-7868084cd747

`ks handoff` for the unit 01 scope composed a brief of 11 root and 6 common lessons matched by node only, and left out `domains/tooling-friction.md`, which holds the duplication history, the 2026-10-17 submodule entry (`blk-535873fcc26c`) and the 2026-10-18 entries on the `git mv` precedent (`blk-513a68d2b02d`, `blk-df578066c6b1`). The document carries no tags and no `applies_to`, so no target matched it. Expected: a record the task spec names reaches the brief. Done instead: the unit found it by path.
## 2026-12-20 OM-024: handoff briefs carried only unrelated retrospective lessons
**Id:** blk-e51ab1ba261c

- **Invocation**: `ks handoff --task .context/tasks/OM-024-rail-capacity-exceeded --scope .context/tasks/OM-024-rail-capacity-exceeded --spec <unit spec> --checkpoints 0 [--decisions]`, for five units (explore, probe, analyse, explore, test).
- **What it did**: every packet's brief held about 11 pointers, all retrospective lessons from unrelated tasks, matched by node rather than by target; units 01-03 also reported 17 near-identical generic try/catch sections. `ks read` worked for all of them; none applied.
- **Expected**: what governed the work: the game's storage, fetch and save invariants, and how to run a save on the player's own colony (the `.live` symlink, the Moono launcher taking over a launch).
- **What I did instead**: put that knowledge in each unit spec by hand, and at close wrote it to `mods:domains/game-storage.md` and `common/tools/SaveRunner:domains/entities.md#runs-on-a-player-s-own-colony`. A scope of the task folder alone gives the brief nothing to match; a unit investigating a player's colony has no repo path to name.

## 2026-12-22 OM-025: brief budget spent on per-node copies of one standards block
**Id:** blk-d77ddef3a057

- **Invocation**: `ks handoff --task .context/tasks/OM-025-sweep-zones-forbid-items --scope mods/sweep-zones/src/SweepZones mods/sweep-zones/src/SweepZones.Tests --spec units/01-explore.md --checkpoints 0 --decisions` (and the manager's own `ks brief --for mods/sweep-zones/src/SweepZones`).
- **What it did**: 32 of the pointers were the same two standards blocks (error-handling `try/catch` and its sibling), one copy per mod node, each matched by source-mention of `mods/sweep-zones/src/SweepZones/ToolIcon.cs`; the 8 KiB budget ran out and 4 candidates were truncated.
- **Expected**: identical copies collapsed into one pointer, or the target node's own copy ranked first and the other nodes' copies dropped.
- **What I did instead**: the unit read the sweep-zones copies and `mods/sweep-zones:domains/entities.md` with `ks read` and ignored the rest. The copies themselves go away with OM-022's single-node collapse.

## 2026-12-22 OM-022 unit 03: ks write plan does not report the block finding apply refuses
**Id:** blk-ce2bfcb9baaa

`ks write plan --changeset tmp/cs-dup.json --at .` with a `narrative.create` at root whose body carried a sibling node's 11 `blk-` ids planned as `status "planned"`, `problems []`. Apply refuses it under `blocks.duplicate-id`, because `validateStagedResult` runs only inside `runTransaction`. Expected: the help says plan prints the plan exactly as apply would, so the plan should report the block finding apply will refuse. Done instead: proved the refusal with `ks check` over a hand-built scratch store.

## 2026-12-22 OM-022 unit 03: iconrc excludes does not stop solution-declared nodes
**Id:** blk-9d6a298d1b11

`ks integrate --at .` on the collapsed scratch store with `excludes: ["mods"]` in `iconrc.json` printed "mods - excluded at this node or an ancestor" and still planned "25 node(s) to write", because the per-mod solution folders in `ONI-Mods.sln` declare those nodes and `excludes` does not filter declarations. `iconrc.json#nodes` only adds nodes, and the governing node itself cannot be declared. Expected: an exclude applies to solution-declared groups too, or a store can declare that it is one node. Done instead: left `excludes` unwritten at root and recorded the rule in the decision record, never to apply an `integrate` or `init` plan that proposes nodes under `mods/`. Same shape as the 2026-10-17 entry "--exclude does not drop a top-level folder".

## 2026-12-22 OM-022 unit 03: link-hop follows links from the whole document, not the matched block
**Id:** blk-f1686c6b9a49

`ks brief --for tools/TestRunner/Harness.cs` over a merged standards file with one section per tool returned 22 candidates (4427 B): the entities and glossary of StringsTemplate, WorkshopUpload and WorldgenDriver came in because other tools' sections in the same file link to them. Expected: link hops start from the matched block's own extent. Done instead: turned the 6 "See also" links into plain text, after which the same brief returned 16 candidates (2983 B), all TestRunner records or shared standards.

## 2026-12-22 OM-022 unit 03: block coverage does not cascade to nested blocks
**Id:** blk-d29b11121685

Reading `records.mjs#effectiveRecord`: every OVERRIDE field resolves from the document alone (`ancestors[0]`), so a `####` block under a `###` section that declares `**Applies to:**` inherits the document's selectors and not the section's. Expected: nested blocks inherit the nearest enclosing declaration, as `tags` already does. Done instead: gave common's merged per-tool standards documents no document-level selector, so the nested blocks inherit nothing and the tool section's own pointer covers them.

## 2026-12-22 OM-022 unit 03: the handoff brief missed the tooling-friction entries and the main-only mods docs
**Id:** blk-1f024acfe01a

`ks handoff` for the unit 03 scope composed a brief of root and common lessons matched by node only. It left out the tooling-friction entries that govern the collapse: `blk-37372ca436a2` (init `--exclude`), `blk-f52a5dcb40e8` (integrate re-adds rows), `blk-df578066c6b1` (git mv precedent), `blk-e187959e96f3` and `blk-2dfcc5b0839b` (source-mention floods). It also left out `mods/.context/standards/player-facing-text.md` and `mods/.context/domains/game-storage.md`, which exist only on main, so a brief over the stale task branch cannot see them. Of what it did carry, `domains/game-updates.md` and common lesson `blk-2fd7612e80b0` applied and the other 10 root and 5 common lessons did not. Expected: the records the task spec names reach the brief. Done instead: the unit found them by path and merged main before building any change-set.

## 2026-12-22 OM-022 unit 06: ks brief --for resolves a relative path against the shell cwd
**Id:** blk-bac67899b952

`ks brief --store C:/dev/ONI-Mods/common --for tools/TestRunner/Harness.cs`, run from a scratch directory, refused with "these targets are inside no knowledge store" and a path under the shell's cwd. Expected: a relative `--for` resolves against the `--store` root. Done instead: passed an absolute path.

## 2026-12-22 OM-022 unit 06: the protected iconrc write also wrote conformance_version
**Id:** blk-77a8deae3a1b

C6, a change-set naming only `excludes`, planned as "iconrc.json - excludes, conformance_version" and the apply wrote `conformance_version: "2.0"` as well. Expected: the writer adds only the named fields, or the plan line says why it adds the extra one. Done instead: accepted it, since the plan disclosed it.

## 2026-12-22 OM-022 unit 06: ks tags at a store root listed no terms before the migration
**Id:** blk-da5df20bcf8d

`ks tags --store common` before the migration printed "(no terms - nothing declared, nothing carried)": the vocabulary lived only in the 6 tool nodes and `ks tags` read only the governing node. Expected: nothing different; the listing only reaches its own node, which makes a multi-node store's vocabulary invisible from its root. Done instead: noted it, then the migration merged the vocabulary into the one node (51 terms).

## 2026-12-22 OM-022 unit 05: narrative.create cannot keep a migrated document's doc_id
**Id:** blk-2bf4558260d6

A create carrying a migrated document's body got a new `doc_id`: `narrative.create` has no field for one, unlike `adr.ingest`, which lands bytes verbatim. Expected: a migration copy keeps its document identity, as it keeps its `blk-` ids. Done instead: accepted the new ids; nothing in either store cited the old ones outside `tasks/`.

## 2026-12-22 OM-022 unit 05: a witness digest cannot be carried across a copy
**Id:** blk-00d65620fac8

The witness digest is derived and never supplied, so a migrated record's drift history resets on copy. Expected: a copy keeps the digest it had. Done instead: accepted it; the 3 baseline `witness.drift` findings disappeared.

## 2026-12-22 OM-022 unit 05: ks members list at root counts the nested store's tool rows
**Id:** blk-737a16b8f4ae

`ks members list` at root printed "32 members, 2 stores": common's tool rows came in through the nested common store while it still had tool nodes, mixed with the root's own. Expected: the root lists the members it owns. Done instead: read the count knowing common's rows were in it.

## 2026-12-22 OM-022 unit 07: the meta scope text points at a route that refuses
**Id:** blk-22b4c10660ab

`ks write schema --row meta`: the `scope` property text says a declared scope is changed through `fields`, while the `fields` description says a different value is refused (read from the schema, not run). Expected: a documented route to change a declared scope. Done instead: a protected `repair` (kind `correction`) on the META, which replaces the whole file; evidence in `units/07-implement-followups-report.md`.

## 2026-12-22 OM-022 unit 09: an existing decision cannot be given coverage
**Id:** blk-5710239a2e42

Giving ADR-002 `applies_to: .context/**` after it was filed: the `adr` row has no mode that sets `applies_to` or `witness` on an existing decision, and a `witness` op on it was refused because the decision declares no claim. Expected: a coverage mode on `adr` (the adr-discipline operation table lists `witness` as if it were reachable). Done instead: a protected `repair` (kind `correction`) that replaced the whole file to add one frontmatter line; evidence in `units/09-implement-review-fixes-report.md`.

## 2026-12-28 OM-026 unit 02: a section write drops the block's Applies to line
**Id:** blk-6beac1894ec7

Correcting the Bitshifter specifics blocks in `standards/code-style.md`, `error-handling.md` and `naming-conventions.md` with `narrative` `section` ops: a body that did not restate the block's `**Applies to:**` line would have removed it, so the block would lose its coverage. The plan does flag it ("lost Applies to"), but neither the section schema text nor dispatch-context-write says the line is part of the replaced body, the way they say the heading and `**Id:**` line are kept. Expected: `**Applies to:**` kept like `**Id:**`, or the skill saying it must be restated. Done instead: restated the line in each body and re-planned; evidence in `.context/tasks/OM-026-anyall-detector/units/02-implement-store-fixes-report.md`.
