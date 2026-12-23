# Handoff — OM-022-single-context-node

**Scope:** `.context/standards`, `.context/domains`, `mods/sweep-zones/src`, `common/.context`, `common/tools/TestRunner`
**Stores:** `C:/dev/ONI-Mods` (the task's own store), `C:/dev/ONI-Mods/common` — one brief each, for the stores this scope reached.
**Task scratch:** `C:/dev/ONI-Mods/.context/tasks/OM-022-single-context-node/` — tracked, write-path exempt, never authoritative ([IF-1.C]).

You are reading this because a coordinator passed you its PATH. It is a file, it stays a file, and you can
re-read it after anything truncates your context. Nothing below was passed to you as a payload.

## 1. Task spec

Source: `.context/tasks/OM-022-single-context-node/units/08-review.md`

```
# Unit 08 — review: both store migrations

## Objective
Pre-completion review of OM-022's migration in both repositories before the PRs open.

## Scope
- IN (read-only):
  - ONI-Mods `git diff 876c63f..HEAD` on branch OM-022-single-context-node (876c63f is the merge of origin/main; everything after it is this task's). Main changes: 0a0c3f5 (root collapse), 8caab43, 2863976.
  - oni-mods-common at `C:/dev/ONI-Mods/common`, `git diff origin/main..OM-022-single-context-node` (eb29ec6, 83febbc).
  - Judge against the design (`units/03-design-report.md`) and plan.md `## Decisions` (Jeremy's rulings).
- Check, at least:
  1. **Nothing lost.** Every unique block or document in the removed nodes (snapshot them with `git show 876c63f:<path>` / `git show origin/main:<path>` in common) has a counterpart at the new root, apart from the scaffold the design lists as dropped. Spot-check at least 4 mods and 2 tools in full, and do an id-level count for all of them. Main's late docs (player-facing-text, game-storage, injury-report) are present.
  2. **Coverage.** Selectors are repo- or store-relative and match files: entities/glossary narrow (`mods/<mod>/src/<Mod>/**`), overview `mods/<mod>/**`, specifics blocks `mods/<mod>/**`, tools `tools/<Tool>/**`. Run briefs for one source file in 3 different mods and 2 tools; each returns its own records and no other mod's/tool's domain docs.
  3. **Links.** No dangling relative link, and nothing that points into a removed `.context/`.
  4. **Ids and tags.** No duplicate `blk-` ids; the cited ids blk-279f9dc39e51 and blk-2d2edc3c3db1 resolve; tag glosses read right for their store.
  5. **Prose.** Overviews, ADR-002 and READMEs describe the one-node layout correctly, with no leftover "each mod is its own node" text anywhere in either store (outside `tasks/` and dated friction/retro history).
  6. **Hygiene.** No staged or committed non-`.context` file other than the approved `.gitattributes` removals; `mods/corner-build-anything/publish/*` untouched; no scratch files committed (e.g. `units/02-cs.json`, `units/04-changeset.json` are task scratch and fine; anything outside `tasks/` is not).
  7. Run `ks check --strict`, `ks sweep`, `ks generated verify` on both stores and quote the summaries.
- OUT: any write or commit. Findings go in the report; fixes are another unit's.
- Use the ICON:code-quality-rules skill for how findings are graded.

## Context the packet does not carry
- Unit reports: units/05-implement-root-report.md, units/06-implement-common-report.md, units/07-implement-followups-report.md (deviations are listed there; judge them, don't just accept them).
- Engine: `node C:/Users/thegr/.claude/plugins/cache/isochronous/ICON/3.2.0/bin/ks.mjs`. Scratch under `C:\Users\thegr\.claude\jobs\73b6bf75\tmp\om22-review`.

## Report
- File: .context/tasks/OM-022-single-context-node/units/08-review-report.md
- Must contain: findings ranked critical / moderate / minor, each with evidence (command output or path:line) and a suggested fix; the check outputs; a verdict (ready / fix first).
- Model tier: complex
```

## 2. What applies here

The next hop is `ks read`: read the pointer, not the file it sits in.

**2 briefs**, one per store this scope reaches. Each is the selection a brief over that store's share of the scope returns, and each carries its own notices. The budget (8192 bytes) applies to EACH brief on its own, so this section can be as many times that as there are stores.

POINTERS, not contents — ids, one line each, and why each matched. Open what the task needs; the budget was
spent selecting these so yours can be spent reading them.

### Store `C:/dev/ONI-Mods`

Scope here: `.context/standards`, `.context/domains`, `mods/sweep-zones/src`

Open this store's pointers with `ks read --store C:/dev/ONI-Mods`: an id here is this store's own, and the same id can name a different record in another.

blk-d77ddef3a057 · reference
  2026-12-22 OM-025: brief budget spent on per-node copies of one standards block
  .context/domains/tooling-friction.md#2026-12-22-om-025-brief-budget-spent-on-per-node-copies-of-one-standards-block · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-ee3d8ea21939 · reference
  try/catch
  .context/standards/error-handling.md#try-catch · names mods/sweep-zones/src/SweepZones/ToolIcon.cs → mods/sweep-zones/src
blk-c603763d457b · reference
  Game Components
  .context/standards/code-style.md#game-components · names mods/sweep-zones/src/SweepZones/ZoneStore.cs → mods/sweep-zones/src
domains/sweep-zones/entities.md · reference
  The zone store, paint tool, toolbar icons, hotkey and Harmony patches of Sweep Zones Redux, wit…
  .context/domains/sweep-zones/entities.md · mods/sweep-zones/src/SweepZones/** → mods/sweep-zones/src · linked from domains/sweep-zones/glossary.md · linked from domains/sweep-zones/overview.md
domains/sweep-zones/glossary.md · reference
  Glossary for Sweep Zones Redux: abbreviations (U59, PLib, DLC), terms to avoid such as overlay…
  .context/domains/sweep-zones/glossary.md · mods/sweep-zones/src/SweepZones/** → mods/sweep-zones/src · linked from domains/sweep-zones/entities.md · linked from domains/sweep-zones/overview.md
blk-0d8ba70b7c33 · reference
  Sweep Zones Redux specifics
  .context/standards/naming-conventions.md#project-specific-conventions/sweep-zones-redux-specifics · mods/sweep-zones/** → mods/sweep-zones/src
blk-5e96eee2377c · reference
  Sweep Zones Redux specifics
  .context/standards/error-handling.md#project-specific-patterns/sweep-zones-redux-specifics · mods/sweep-zones/** → mods/sweep-zones/src
blk-e3db311484c0 · reference
  Sweep Zones Redux specifics
  .context/standards/code-style.md#project-specific-rules/sweep-zones-redux-specifics · mods/sweep-zones/** → mods/sweep-zones/src
domains/sweep-zones/overview.md · reference
  Overview of the Sweep Zones Redux mod: the toolbar paint tool with four drag modes, per-cell pr…
  .context/domains/sweep-zones/overview.md · mods/sweep-zones/** → mods/sweep-zones/src
domains/game-updates.md · reference
  How ONI-Mods gets ready for an Oxygen Not Included update: where the new and previous game buil…
  .context/domains/game-updates.md · mods/** → mods/sweep-zones/src
domains/game-interfaces.md · reference
  Rules for implementing the game's own interfaces in this repo's mods, which build against net48…
  .context/domains/game-interfaces.md · mods/*/src/** → mods/sweep-zones/src
standards/code-style.md · reference
  C# code style for every mod in mods/: formatting, imports, comments, Harmony patch and game com…
  .context/standards/code-style.md · mods/*/src/** → mods/sweep-zones/src · linked from standards/error-handling.md · linked from standards/naming-conventions.md
standards/error-handling.md · reference
  Error handling and logging rules for every mod in mods/: guarding patches, try/catch use, yield…
  .context/standards/error-handling.md · mods/*/src/** → mods/sweep-zones/src · linked from standards/code-style.md · linked from standards/naming-conventions.md
standards/naming-conventions.md · reference
  Naming rules for every mod in mods/: files, namespaces, patch classes, variables, ModStrings ke…
  .context/standards/naming-conventions.md · mods/*/src/** → mods/sweep-zones/src · linked from standards/code-style.md · linked from standards/error-handling.md
testing/integration-testing.md · reference
  How ONI-Mods tests a mod inside the whole running game: the TestRunner launcher options, input-…
  .context/testing/integration-testing.md · mods/*/src/** → mods/sweep-zones/src · linked from testing/unit-testing.md
testing/unit-testing.md · reference
  How ONI-Mods writes [OniTest] coroutines run in the real game by TestRunner: tool list, test pr…
  .context/testing/unit-testing.md · mods/*/src/** → mods/sweep-zones/src · linked from testing/integration-testing.md
domains/game-storage.md · reference
  What the game assumes about stored items (one holder per object, Pickupable.storage and the Sto…
  .context/domains/game-storage.md · mods/**/src/**/*.cs → mods/sweep-zones/src
standards/README.md · reference
  Index of the standards every mod in mods/ follows, linking the code-style, error-handling, nami…
  .context/standards/README.md · linked from domains/sweep-zones/overview.md
workflows/ci-cd.md · reference
  The ONI-Mods build, test and release pipeline, all run locally: dotnet build, in-game tests, Mo…
  .context/workflows/ci-cd.md · linked from testing/integration-testing.md
blk-02c274641a71 · lesson
  Slicksters Aren't Special
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-2c4c83b8107c · lesson
  OM-017 / OM-018: Smart Storage thresholds after load; Save Runner on Moono
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-56c8d371727c · lesson
  No Magic Fridges back in service on live U60
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-63fe9d954fee · lesson
  Sweep Zones supports Forbid Items
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-6644b2fc268f · lesson
  Fan-out Gate and Diagnostic Panel draw behind logic wires
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-7a0366dc2e90 · lesson
  Bitshifter Fan-out Gate
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-b5506fc84692 · lesson
  U60 readiness on the testing branch
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-cf8ee802e81e · lesson
  rail capacity exceeded on a vanilla rail: Visual Fixes and Tweaks' refinery storage
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-d4b1d39342e6 · lesson
  Fast Wireless Automation+ second-load fix
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-f40a55f5b7e6 · lesson
  2026-11-18 session: Jumper Bridges saved links, two releases, unpublished marker
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-ff9a0da9320e · lesson
  Fridge Thresholds Extended: thresholds for Freezer and Industrial Revolution fridges
  .context/retrospectives/icon.md · unpruned lesson in the governing node
tags: this brief answered the path question only. A record about a subject rather than a place is reached by `--tag <term>`; the terms are listed by: ks tags --store C:/dev/ONI-Mods

⚠ 1 record(s) in this node declare no coverage and no tags and name no source path, so a brief reaches them only when a target or a matched record cites them: tags.md. Give them `applies_to` or tags through the write path.

### Store `C:/dev/ONI-Mods/common`

Scope here: `common/.context`, `common/tools/TestRunner`

Open this store's pointers with `ks read --store C:/dev/ONI-Mods/common`: an id here is this store's own, and the same id can name a different record in another.

blk-3ca89d57dfde · reference
  What this is
  .context/domains/ModCheck/overview.md#what-this-is · names tools/TestRunner/Invoke-OniTests.ps1 → tools/TestRunner
blk-ce7fa1b580f1 · reference
  Tools
  .context/overview.md#tools · names tools/TestRunner/Invoke-OniTests.ps1 → tools/TestRunner
domains/TestRunner/entities.md · reference
  TestRunner's entities: TestRunnerMod, Session members, TestCase and TestResult, TestBehaviour,…
  .context/domains/TestRunner/entities.md · tools/TestRunner/*.cs, tools/TestRunner/Kit/**/*.cs, tools/TestRunner/*.ps1, tools/TestRunner/*.csproj, tools/TestRunner/*.yaml → tools/TestRunner · linked from domains/TestRunner/overview.md
blk-1b2fec46174b · reference
  TestRunner
  .context/standards/error-handling.md#testrunner · tools/TestRunner/** → tools/TestRunner
blk-a3476ad49feb · reference
  TestRunner
  .context/standards/naming-conventions.md#testrunner · tools/TestRunner/** → tools/TestRunner
blk-ec0c86d568a6 · reference
  TestRunner
  .context/standards/code-style.md#testrunner · tools/TestRunner/** → tools/TestRunner
domains/TestRunner/overview.md · reference
  What TestRunner is: the harness mod and Invoke-OniTests.ps1 launcher that run [OniTest] tests u…
  .context/domains/TestRunner/overview.md · tools/TestRunner/** → tools/TestRunner
domains/TestRunner/glossary.md · reference
  TestRunner glossary: the abbreviations ONI, SO, HUD and DLL, and definitions of harness, kit, f…
  .context/domains/TestRunner/glossary.md · linked from domains/TestRunner/entities.md · linked from domains/TestRunner/overview.md
standards/README.md · reference
  Index of the three standards documents, each with one section per tool
  .context/standards/README.md · linked from domains/TestRunner/overview.md
standards/code-style.md · reference
  Code style for each tool in tools/, one section per tool: C# and PowerShell formatting, toolcha…
  .context/standards/code-style.md · linked from standards/error-handling.md · linked from standards/naming-conventions.md
standards/error-handling.md · reference
  Error handling for each tool in tools/, one section per tool: exit codes, result and status lin…
  .context/standards/error-handling.md · linked from domains/TestRunner/entities.md · linked from standards/code-style.md
standards/naming-conventions.md · reference
  Naming for each tool in tools/, one section per tool: files, namespaces, types, patches, comman…
  .context/standards/naming-conventions.md · linked from domains/TestRunner/entities.md · linked from standards/code-style.md
blk-062fcdde7835 · lesson
  SaveRunner, WorldgenDriver and ModTest follow a game started through oni-moono
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-2fd7612e80b0 · lesson
  overviews and the description, coverage and tag backfills over common
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-8b9ccc27a1b6 · lesson
  TestRunner and ModTest on stock, oni-moono or both
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-a823ce0beb55 · lesson
  populate-context over common's six tool nodes
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-aa6fccf8d4a0 · lesson
  TestRunner follows a game started through oni-moono
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-bbf45d46a749 · lesson
  SaveRunner memory probe
  .context/retrospectives/icon.md · unpruned lesson in the governing node
tags: this brief answered the path question only. A record about a subject rather than a place is reached by `--tag <term>`; the terms are listed by: ks tags --store C:/dev/ONI-Mods/common

⚠ 2 record(s) in this node declare no coverage and no tags and name no source path, so a brief reaches them only when a target or a matched record cites them: domains/tooling-friction.md, tags.md. Give them `applies_to` or tags through the write path.

**Report back, don't write.** You have no write path here — what follows goes back to the coordinator in your report, not into `.context/`. Once you have opened what this work needed: did anything above turn out not to apply once you opened it (nothing above, if nothing was shown)? Did anything that actually governs this work fail to appear here at all — the miss only you can see? Did any pointer's stated one-line reason not match what its record actually says (nothing above, if nothing was shown)?

## 3. Checkpoint contract

**No checkpoints.** The coordinator sized this work at zero deliberately: this unit owes no progress file, because its only deliverable is its report. Zero is a number that was chosen, not a flag that was forgotten.

Write no checkpoint file, and do not invent one under another name — a file this contract does not name is scratch that nothing will read.

Do the work to its end and report. If you cannot finish, your report is what survives this lane: say in it what is done, what is not, and what you would do next.

## 4. Read-beyond licence

This is a strong default, not a cage — read beyond it whenever the task needs it.
