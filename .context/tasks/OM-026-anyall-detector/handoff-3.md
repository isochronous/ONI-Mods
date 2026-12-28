# Handoff — OM-026-anyall-detector

**Scope:** `mods/bitshifter/src/Bitshifter/Toolkit`, `mods/bitshifter/tools`, `mods/bitshifter/src/Bitshifter.Tests`, `mods/bitshifter/publish`, `mods/bitshifter/README.md`
**Store:** `C:/dev/ONI-Mods`
**Task scratch:** `C:/dev/ONI-Mods/.context/tasks/OM-026-anyall-detector/` — tracked, write-path exempt, never authoritative ([IF-1.C]).

You are reading this because a coordinator passed you its PATH. It is a file, it stays a file, and you can
re-read it after anything truncates your context. Nothing below was passed to you as a payload.

## 1. Task spec

Source: `.context/tasks/OM-026-anyall-detector/units/03-implement.md`

```
# Unit 03 — implement: the Any/All Detector

## Objective
Build Bitshifter's Any/All Detector end to end, minus the in-game test run: code, art build, strings and translations, docs, and the in-game tests written and compiling. Plan step "Implement the detector" of OM-026.

## Scope
- IN: everything plan.md `## Key Files` lists for the detector, following `units/01-explore-report.md` §1–§9 and EVERY line of plan.md `## Decisions` (the 2026-12-28 rulings and the superseding glyph-rotation and unwired rulings win over anything the report says otherwise). In short:
  - **Building**: `AnyAllDetectorConfig.cs` (2x1, ribbon input at (0,0), 1-bit output at (1,0), R360, overlay tag, uses `anyall_detector_kanim`), `AnyAllDetector.cs` (mask bits 0-30 and mode saved; Any/All formulas; input unwired → output 0 and anim `off`; otherwise `Play("{any|all}_{0|1}_r{k}")` with k from the building's orientation; copy settings for mask and mode; defaults Any, no bits), registered in `Toolkit.cs` next to the Fan-out Gate with the same tech.
  - **Side screen**: `AnyAllDetectorSideScreen.cs`, a PLib screen at sort order 1 above the vanilla bit selector, with an Any / All toggle; within 280 px wide.
  - **Shared bit selector**: widen `ToolkitPatches.cs` multi-highlight and scroll wrap to the gate and the detector through a small shared interface; keep the yield unwrap working for other targets.
  - **Art**: commit nothing under `anim/assets` by hand; extend `tools/make_art.py` with the detector's EXPORTS row and a detector-only step that writes the 16 baked anims by turning the glyph element's matrix (0.55 · R(90°·k)) about the glyph's centre, dropping the other mode's glyph, before the bounds loop. The artist's texture stays byte for byte. Update the docstring. Run it; `make_art.py --check` must pass. Render the four rotations of one anim per mode with `common/tools/Kanim/kanim.py render` and look at them: a glyph turned so that, after the building's own clockwise turn of 90°·k, it reads upright. Put those renders in the task folder's units/ (PNG) for the manager.
  - **Strings**: ModStrings name, description, effect, side-screen labels and tooltips; `Bitshifter.pot` and all three `.po` files (ko, ru, zh) translated; the translations checker passes. Player-facing wording follows `.context/standards/player-facing-text.md`.
  - **Docs**: README (also fix its stale "No PLib, no options, no strings" line), CHANGELOG under `## Unreleased`, `publish/workshop-description.txt` (short, player-facing; see the standard), `mod.yaml` if it describes the buildings.
  - **Tests** (written, built, NOT run): `src/Bitshifter.Tests/AnyAllDetector.cs` plus rig changes — one test per behaviour (comprehensive = representative): Any on/off, All on/off, All with no bits on, input unwired → off even in All with no bits, the 1-tick delay, saved state survives save/load if the gate's tests do that, copy settings, the anim name per mode/state at all four orientations, the side-screen toggle sits above the bit selector, overlay layer if the gate has that test. Pace steps at game time between actions, as the existing tests do.
- OUT: running the game or any in-game test; releasing; pushing; store records (report what should change instead).
- Acceptance (quote the actual output for each):
  - `dotnet build` of the mod and the tests project: 0 errors (warnings listed).
  - `python mods/bitshifter/tools/make_art.py --check`: passes.
  - the translations checker over bitshifter: passes.
  - `git status --short` clean after the commits; commit everything this unit created or changed, in a few one-line commits (e.g. `Bitshifter: Any/All Detector`, `Bitshifter: Any/All Detector art build`, `Bitshifter: Any/All Detector tests`), each ending with the trailer line `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Stage by path; never `-A`.
- If a decision cannot be honoured as written (e.g. the anim-matrix turn misplaces the glyph), stop at that point and report the evidence rather than choosing another design.

## Context the packet does not carry
- Branch `OM-026-anyall-detector` is checked out. Don't switch or push.
- Write files with the Write/Edit tools, not Bash heredocs (they collapse backslashes and get cut near 8k chars).
- How to run the in-game tests later (for the report): `common/tools/TestRunner` docs; `-Filter` is a glob on the full test name, `?` for spaces.

## Report
- File: .context/tasks/OM-026-anyall-detector/units/03-implement-report.md
- Must contain: diff summary per file, the build / make_art --check / translations outputs, the render file names and what they show, the test list with what each asserts, the exact TestRunner command to run only the new tests, deviations and why, store records that should change, ICON friction (report, don't record).
- Model tier: complex
```

## 2. What applies here

The next hop is `ks read`: read the pointer, not the file it sits in.

POINTERS, not contents — ids, one line each, and why each matched. Open what the task needs; the budget was
spent selecting these so yours can be spent reading them.

blk-4ed03be05da6 · reference
  Other mods
  .context/testing/integration-testing.md#test-environment/other-mods · names mods/bitshifter/src/Bitshifter.Tests/Compatibility.cs → mods/bitshifter/src/Bitshifter.Tests
standards/player-facing-text.md · reference
  How the mods' player-facing text is written: Steam Workshop descriptions (what to include and d…
  .context/standards/player-facing-text.md · mods/*/README.md → mods/bitshifter/README.md · mods/*/publish/** → mods/bitshifter/publish
domains/bitshifter/entities.md · reference
  The classes and Harmony patches of the Bitshifter mod (src/Bitshifter): entry point and compati…
  .context/domains/bitshifter/entities.md · mods/bitshifter/src/Bitshifter/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from domains/bitshifter/glossary.md · linked from domains/bitshifter/overview.md
domains/bitshifter/glossary.md · reference
  Glossary for the Bitshifter mod: abbreviations such as BAO and ONICPU, terms to avoid like Bit…
  .context/domains/bitshifter/glossary.md · mods/bitshifter/src/Bitshifter/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from domains/bitshifter/entities.md · linked from domains/bitshifter/overview.md
blk-3e9cd9430502 · reference
  Bitshifter specifics
  .context/standards/naming-conventions.md#project-specific-conventions/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/README.md · mods/bitshifter/** → mods/bitshifter/publish · mods/bitshifter/** → mods/bitshifter/src/Bitshifter.Tests · mods/bitshifter/** → mods/bitshifter/src/Bitshifter/Toolkit · mods/bitshifter/** → mods/bitshifter/tools
blk-61aafbf82371 · reference
  Bitshifter specifics
  .context/standards/error-handling.md#project-specific-patterns/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/README.md · mods/bitshifter/** → mods/bitshifter/publish · mods/bitshifter/** → mods/bitshifter/src/Bitshifter.Tests · mods/bitshifter/** → mods/bitshifter/src/Bitshifter/Toolkit · mods/bitshifter/** → mods/bitshifter/tools
blk-7a89bf1fb99c · reference
  Bitshifter specifics
  .context/standards/code-style.md#project-specific-rules/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/README.md · mods/bitshifter/** → mods/bitshifter/publish · mods/bitshifter/** → mods/bitshifter/src/Bitshifter.Tests · mods/bitshifter/** → mods/bitshifter/src/Bitshifter/Toolkit · mods/bitshifter/** → mods/bitshifter/tools
domains/bitshifter/overview.md · reference
  What the Bitshifter mod does (31-bit selection on the Ribbon Reader and Writer, amber display,…
  .context/domains/bitshifter/overview.md · mods/bitshifter/** → mods/bitshifter/README.md · mods/bitshifter/** → mods/bitshifter/publish · mods/bitshifter/** → mods/bitshifter/src/Bitshifter.Tests · mods/bitshifter/** → mods/bitshifter/src/Bitshifter/Toolkit · mods/bitshifter/** → mods/bitshifter/tools
domains/game-updates.md · reference
  How ONI-Mods gets ready for an Oxygen Not Included update: where the new and previous game buil…
  .context/domains/game-updates.md · mods/** → mods/bitshifter/README.md · mods/** → mods/bitshifter/publish · mods/** → mods/bitshifter/src/Bitshifter.Tests · mods/** → mods/bitshifter/src/Bitshifter/Toolkit · mods/** → mods/bitshifter/tools
domains/game-interfaces.md · reference
  Rules for implementing the game's own interfaces in this repo's mods, which build against net48…
  .context/domains/game-interfaces.md · mods/*/src/** → mods/bitshifter/src/Bitshifter.Tests · mods/*/src/** → mods/bitshifter/src/Bitshifter/Toolkit
standards/code-style.md · reference
  C# code style for every mod in mods/: formatting, imports, comments, Harmony patch and game com…
  .context/standards/code-style.md · mods/*/src/** → mods/bitshifter/src/Bitshifter.Tests · mods/*/src/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from standards/error-handling.md · linked from standards/naming-conventions.md
standards/error-handling.md · reference
  Error handling and logging rules for every mod in mods/: guarding patches, try/catch use, yield…
  .context/standards/error-handling.md · mods/*/src/** → mods/bitshifter/src/Bitshifter.Tests · mods/*/src/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from standards/code-style.md · linked from standards/naming-conventions.md
standards/naming-conventions.md · reference
  Naming rules for every mod in mods/: files, namespaces, patch classes, variables, ModStrings ke…
  .context/standards/naming-conventions.md · mods/*/src/** → mods/bitshifter/src/Bitshifter.Tests · mods/*/src/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from standards/code-style.md · linked from standards/error-handling.md
testing/integration-testing.md · reference
  How ONI-Mods tests a mod inside the whole running game: the TestRunner launcher options, input-…
  .context/testing/integration-testing.md · mods/*/src/** → mods/bitshifter/src/Bitshifter.Tests · mods/*/src/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from testing/unit-testing.md
testing/unit-testing.md · reference
  How ONI-Mods writes [OniTest] coroutines run in the real game by TestRunner: tool list, test pr…
  .context/testing/unit-testing.md · mods/*/src/** → mods/bitshifter/src/Bitshifter.Tests · mods/*/src/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from testing/integration-testing.md
domains/game-storage.md · reference
  What the game assumes about stored items (one holder per object, Pickupable.storage and the Sto…
  .context/domains/game-storage.md · mods/**/src/**/*.cs → mods/bitshifter/publish · mods/**/src/**/*.cs → mods/bitshifter/src/Bitshifter.Tests · mods/**/src/**/*.cs → mods/bitshifter/src/Bitshifter/Toolkit · mods/**/src/**/*.cs → mods/bitshifter/tools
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

**Report back, don't write.** You have no write path here — what follows goes back to the coordinator in your report, not into `.context/`. Once you have opened what this work needed: did anything above turn out not to apply once you opened it (nothing above, if nothing was shown)? Did anything that actually governs this work fail to appear here at all — the miss only you can see? Did any pointer's stated one-line reason not match what its record actually says (nothing above, if nothing was shown)?

## 3. Checkpoint contract

**No checkpoints.** The coordinator sized this work at zero deliberately: this unit owes no progress file, because its only deliverable is its report. Zero is a number that was chosen, not a flag that was forgotten.

Write no checkpoint file, and do not invent one under another name — a file this contract does not name is scratch that nothing will read.

Do the work to its end and report. If you cannot finish, your report is what survives this lane: say in it what is done, what is not, and what you would do next.

## 4. Read-beyond licence

This is a strong default, not a cage — read beyond it whenever the task needs it.
