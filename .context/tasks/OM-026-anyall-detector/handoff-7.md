# Handoff — OM-026-anyall-detector

**Scope:** `mods/bitshifter/src/Bitshifter.Tests`, `common/tools/TestRunner`
**Stores:** `C:/dev/ONI-Mods` (the task's own store), `C:/dev/ONI-Mods/common` — one brief each, for the stores this scope reached.
**Task scratch:** `C:/dev/ONI-Mods/.context/tasks/OM-026-anyall-detector/` — tracked, write-path exempt, never authoritative ([IF-1.C]).

You are reading this because a coordinator passed you its PATH. It is a file, it stays a file, and you can
re-read it after anything truncates your context. Nothing below was passed to you as a payload.

## 1. Task spec

Source: `.context/tasks/OM-026-anyall-detector/units/07-test.md`

```
# Unit 07 — test: bit 31, and a re-run after the new ampersand

## Objective
Close review finding m4 (no detector test watches bit 31, 0-based 30, the top of the mask) and re-run every Any/All Detector in-game test after the ampersand swap (115e845). Jeremy's go for this task's runs stands: run what this unit needs without asking again.

## Scope
- IN:
  - Add one representative test to `mods/bitshifter/src/Bitshifter.Tests/AnyAllDetector.cs` proving bit 31 is honoured: e.g. All with only bit 31 picked is on when bit 31 is on and off when it is off (drive the ribbon the way the existing tests do, e.g. a source Diagnostic Panel). Paced at game time like the others; assert the output, not just a call. Build the tests project (0 errors).
  - Run `pwsh common/tools/TestRunner/Invoke-OniTests.ps1 -Mods Bitshifter -Filter "*Any/All?Detector*"` (all detector tests, incl. the new one and the OverlayLayer pair). Rules on Jeremy's PC: vanilla, only Bitshifter and what the tests need; never `-KeepGame`; never stop a runner mid-run; one run at a time; copy `Player.log` before any relaunch after a crash.
  - Open the four `AnimPerOrientation-*` screenshots: the new & (plain, Roboto-style) and ≥1 upright and centred at all four turns. Copy them into `.context/tasks/OM-026-anyall-detector/units/` as `07-*.jpg`, downscaled to 1280 px wide (the 2560 px PNGs are 4–5 MB).
  - A test bug may be fixed and re-run; if the cause of a failure is unclear after one attempt, stop with screenshots and report.
  - Commit the test (and report + JPGs) by path, one-line messages ending with the trailer line `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- OUT: product code (report a product bug instead), art, README/Workshop text, pushing, store records.
- Acceptance: the runner's summary line quoted; per-test results; screenshot files and what they show; `git status --short` clean apart from the manager's plan.md.

## Context the packet does not carry
- units/04-test-report.md (first run: 13 passed) and units/03-implement-report.md (test list).

## Report
- File: .context/tasks/OM-026-anyall-detector/units/07-test-report.md
- Must contain: the new test and what it asserts, commands, summary output, screenshots, any fixes, ICON friction (report, don't record).
- Model tier: default
```

## 2. What applies here

The next hop is `ks read`: read the pointer, not the file it sits in.

**2 briefs**, one per store this scope reaches. Each is the selection a brief over that store's share of the scope returns, and each carries its own notices. The budget (8192 bytes) applies to EACH brief on its own, so this section can be as many times that as there are stores.

POINTERS, not contents — ids, one line each, and why each matched. Open what the task needs; the budget was
spent selecting these so yours can be spent reading them.

### Store `C:/dev/ONI-Mods`

Scope here: `mods/bitshifter/src/Bitshifter.Tests`

Open this store's pointers with `ks read --store C:/dev/ONI-Mods`: an id here is this store's own, and the same id can name a different record in another.

blk-4ed03be05da6 · reference
  Other mods
  .context/testing/integration-testing.md#test-environment/other-mods · names mods/bitshifter/src/Bitshifter.Tests/Compatibility.cs → mods/bitshifter/src/Bitshifter.Tests
blk-3e9cd9430502 · reference
  Bitshifter specifics
  .context/standards/naming-conventions.md#project-specific-conventions/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/src/Bitshifter.Tests
blk-61aafbf82371 · reference
  Bitshifter specifics
  .context/standards/error-handling.md#project-specific-patterns/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/src/Bitshifter.Tests
blk-7a89bf1fb99c · reference
  Bitshifter specifics
  .context/standards/code-style.md#project-specific-rules/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/src/Bitshifter.Tests
domains/bitshifter/overview.md · reference
  What the Bitshifter mod does (31-bit selection on the Ribbon Reader and Writer, amber display,…
  .context/domains/bitshifter/overview.md · mods/bitshifter/** → mods/bitshifter/src/Bitshifter.Tests
domains/game-updates.md · reference
  How ONI-Mods gets ready for an Oxygen Not Included update: where the new and previous game buil…
  .context/domains/game-updates.md · mods/** → mods/bitshifter/src/Bitshifter.Tests
domains/game-interfaces.md · reference
  Rules for implementing the game's own interfaces in this repo's mods, which build against net48…
  .context/domains/game-interfaces.md · mods/*/src/** → mods/bitshifter/src/Bitshifter.Tests
standards/code-style.md · reference
  C# code style for every mod in mods/: formatting, imports, comments, Harmony patch and game com…
  .context/standards/code-style.md · mods/*/src/** → mods/bitshifter/src/Bitshifter.Tests · linked from standards/error-handling.md · linked from standards/naming-conventions.md
standards/error-handling.md · reference
  Error handling and logging rules for every mod in mods/: guarding patches, try/catch use, yield…
  .context/standards/error-handling.md · mods/*/src/** → mods/bitshifter/src/Bitshifter.Tests · linked from standards/code-style.md · linked from standards/naming-conventions.md
standards/naming-conventions.md · reference
  Naming rules for every mod in mods/: files, namespaces, patch classes, variables, ModStrings ke…
  .context/standards/naming-conventions.md · mods/*/src/** → mods/bitshifter/src/Bitshifter.Tests · linked from standards/code-style.md · linked from standards/error-handling.md
testing/integration-testing.md · reference
  How ONI-Mods tests a mod inside the whole running game: the TestRunner launcher options, input-…
  .context/testing/integration-testing.md · mods/*/src/** → mods/bitshifter/src/Bitshifter.Tests · linked from testing/unit-testing.md
testing/unit-testing.md · reference
  How ONI-Mods writes [OniTest] coroutines run in the real game by TestRunner: tool list, test pr…
  .context/testing/unit-testing.md · mods/*/src/** → mods/bitshifter/src/Bitshifter.Tests · linked from testing/integration-testing.md
domains/game-storage.md · reference
  What the game assumes about stored items (one holder per object, Pickupable.storage and the Sto…
  .context/domains/game-storage.md · mods/**/src/**/*.cs → mods/bitshifter/src/Bitshifter.Tests
domains/bitshifter/entities.md · reference
  The classes and Harmony patches of the Bitshifter mod (src/Bitshifter): entry point and compati…
  .context/domains/bitshifter/entities.md · linked from domains/bitshifter/overview.md
domains/bitshifter/glossary.md · reference
  Glossary for the Bitshifter mod: abbreviations such as BAO and ONICPU, terms to avoid like Bit…
  .context/domains/bitshifter/glossary.md · linked from domains/bitshifter/overview.md
standards/README.md · reference
  Index of the standards every mod in mods/ follows, linking the code-style, error-handling, nami…
  .context/standards/README.md · linked from domains/bitshifter/overview.md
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
blk-cf8ee802e81e · lesson
  rail capacity exceeded on a vanilla rail: Visual Fixes and Tweaks' refinery storage
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-d4b1d39342e6 · lesson
  Fast Wireless Automation+ second-load fix
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-e71ab89c7ef0 · lesson
  one context node per store
  .context/retrospectives/icon.md · unpruned lesson in the governing node
blk-f40a55f5b7e6 · lesson
  2026-11-18 session: Jumper Bridges saved links, two releases, unpublished marker
  .context/retrospectives/icon.md · unpruned lesson in the governing node
tags: this brief answered the path question only. A record about a subject rather than a place is reached by `--tag <term>`; the terms are listed by: ks tags --store C:/dev/ONI-Mods

⚠ 1 record(s) in this node declare no coverage and no tags and name no source path, so a brief reaches them only when a target or a matched record cites them: tags.md. Give them `applies_to` or tags through the write path.

### Store `C:/dev/ONI-Mods/common`

Scope here: `common/tools/TestRunner`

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
