# Handoff — OM-026-anyall-detector

**Scope:** `.context/domains/bitshifter`, `.context/standards`, `mods/bitshifter/src/Bitshifter`
**Store:** `C:/dev/ONI-Mods`
**Task scratch:** `C:/dev/ONI-Mods/.context/tasks/OM-026-anyall-detector/` — tracked, write-path exempt, never authoritative ([IF-1.C]).

You are reading this because a coordinator passed you its PATH. It is a file, it stays a file, and you can
re-read it after anything truncates your context. Nothing below was passed to you as a payload.

## 1. Task spec

Source: `.context/tasks/OM-026-anyall-detector/units/02-implement-store-fixes.md`

```
# Unit 02 — implement (store writes): correct the stale Bitshifter records

## Objective
Unit 01 found Bitshifter store records that are wrong against the code today (before the Any/All Detector exists). Correct them now through the write path, so later units are not misled.

## Scope
- IN (root store `C:/dev/ONI-Mods`): the records listed in `.context/tasks/OM-026-anyall-detector/units/01-explore-report.md` under its "store records that are wrong" findings:
  - `domains/bitshifter/entities.md`: "adds no buildings" (it has the ribbon toolkit: Fan-out Gate, Ribbon Diagnostic Panel), "No PLib, no options, no strings", `PatchAll`, the "Disabled:" log line — make each match the code.
  - `domains/bitshifter/overview.md`: version 1.2.0 → what `mod_info.yaml`/the csproj says now.
  - `standards/code-style.md` Bitshifter specifics block: "OnLoad only logs", "no PLib, no translations".
  - `standards/error-handling.md` Bitshifter specifics block: the log line it names.
  - `standards/naming-conventions.md` Bitshifter block and `domains/bitshifter/glossary.md`: kanim lists that name only the Reader and Writer (add the toolkit kanims).
  Verify each claim against the code yourself (cite file:line in your report) before writing; describe the mod as it is today, not with the detector.
- OUT: `mods/bitshifter/README.md` and `mod.yaml` (not store records; the implementation unit updates them); any record not listed; commits other than the one below; pushes.
- Acceptance: plan and apply outputs; `ks check --store C:/dev/ONI-Mods --strict` exit 0 with 0 block; commit on branch OM-026-anyall-detector staging only the changed `.context/` files and your report, one line `OM-026: correct stale Bitshifter records`, then the trailer line `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.

## Context the packet does not carry
- Engine: `node C:/Users/thegr/.claude/plugins/cache/isochronous/ICON/3.2.0/bin/ks.mjs`. Scratch under `C:\Users\thegr\.claude\jobs\73b6bf75\tmp\om26-store`. Write files with the Write tool, not heredocs.

## Report
- File: .context/tasks/OM-026-anyall-detector/units/02-implement-store-fixes-report.md
- Must contain: each block changed (id, old claim, new text, the code evidence), apply/check output, commit sha, any friction you hit (report, don't record).
- Model tier: default
```

## 2. What applies here

The next hop is `ks read`: read the pointer, not the file it sits in.

POINTERS, not contents — ids, one line each, and why each matched. Open what the task needs; the budget was
spent selecting these so yours can be spent reading them.

blk-064a58168248 · reference
  Braces
  .context/standards/code-style.md#formatting/braces · names mods/bitshifter/src/Bitshifter/Mod.cs → mods/bitshifter/src/Bitshifter
blk-1d9ad5f30869 · reference
  Indentation
  .context/standards/code-style.md#formatting/indentation · names mods/bitshifter/src/Bitshifter/Mod.cs → mods/bitshifter/src/Bitshifter
blk-2fe104dbf053 · reference
  Key Code Paths
  .context/domains/bitshifter/entities.md#key-code-paths · names mods/bitshifter/src/Bitshifter/Mod.cs, mods/bitshifter/src/Bitshifter/OverlayLabelGuard.cs, mods/bitshifter/src/Bitshifter/Patches.cs and 1 more → mods/bitshifter/src/Bitshifter
blk-6090624fb2d7 · reference
  When to Comment
  .context/standards/code-style.md#comments/when-to-comment · names mods/bitshifter/src/Bitshifter/Mod.cs → mods/bitshifter/src/Bitshifter
blk-976bcafad5d2 · reference
  The `UserMod2` entry point. Applies the patches in `OnAllModsLoaded` (not `OnLoad`) so the comp…
  .context/domains/bitshifter/entities.md#key-entities/bitshiftermod · names mods/bitshifter/src/Bitshifter/Mod.cs → mods/bitshifter/src/Bitshifter
blk-b6b09cef65e5 · reference
  Yielding to Other Mods
  .context/standards/error-handling.md#yielding-to-other-mods · names mods/bitshifter/src/Bitshifter/Mod.cs → mods/bitshifter/src/Bitshifter
blk-e0fdf1ca5ef2 · reference
  Harmony Patches
  .context/standards/code-style.md#harmony-patches · names mods/bitshifter/src/Bitshifter/Mod.cs, mods/bitshifter/src/Bitshifter/Patches.cs → mods/bitshifter/src/Bitshifter
blk-e187959e96f3 · reference
  2026-10-19 brief and handoff: other mods' standards reach a Bitshifter brief because they cite…
  .context/domains/tooling-friction.md#2026-10-19-brief-and-handoff-other-mods-standards-reach-a-bitshifter-brief-because-they-cite-its-mod-cs-as-an-example · names mods/bitshifter/src/Bitshifter/Mod.cs → mods/bitshifter/src/Bitshifter
blk-4919a4967bb1 · reference
  When Better Automation Overlay (Workshop 1878896484) is enabled, prefixes every `GetSetting` on…
  .context/domains/bitshifter/entities.md#key-entities/overlaylabelguard · names mods/bitshifter/src/Bitshifter/OverlayLabelGuard.cs → mods/bitshifter/src/Bitshifter
blk-52d2797f1664 · reference
  Missing data: warn, continue
  .context/standards/error-handling.md#guarding-patches/missing-data-warn-continue · names mods/bitshifter/src/Bitshifter/Patches.cs → mods/bitshifter/src/Bitshifter
blk-5f2b3567543d · reference
  A transpiler on `LogicGate.UpdateState` replaces the single `& 15` (four-bit mask) with `Mask`…
  .context/domains/bitshifter/entities.md#key-entities/not-gate-mask · names mods/bitshifter/src/Bitshifter/Patches.cs → mods/bitshifter/src/Bitshifter
blk-645f2ba277e7 · reference
  Transpiler: count the match
  .context/standards/error-handling.md#guarding-patches/transpiler-count-the-match · names mods/bitshifter/src/Bitshifter/Patches.cs → mods/bitshifter/src/Bitshifter
blk-cd081718a091 · reference
  Shared draw code for both buildings. Replaces the vanilla four bit lights with a two-digit seve…
  .context/domains/bitshifter/entities.md#key-entities/display · names mods/bitshifter/src/Bitshifter/Patches.cs → mods/bitshifter/src/Bitshifter
blk-d5c2d70c3f11 · reference
  `LogicRibbonReader.GetBitDepth` and `LogicRibbonWriter.GetBitDepth` are postfixed to return `Bi…
  .context/domains/bitshifter/entities.md#key-entities/reader-and-writer-bit-depth · names mods/bitshifter/src/Bitshifter/Patches.cs → mods/bitshifter/src/Bitshifter
blk-e66420a087a1 · reference
  General Rules
  .context/standards/naming-conventions.md#files-and-directories/general-rules · names mods/bitshifter/src/Bitshifter/Patches.cs → mods/bitshifter/src/Bitshifter
blk-3546b9b4bcd4 · reference
  A postfix on `LogicBitSelectorSideScreen.SetTarget` wraps the rows' container in a `KScrollRect…
  .context/domains/bitshifter/entities.md#key-entities/logicbitselectorsidescreen-scroll-view · names mods/bitshifter/src/Bitshifter/SideScreen.cs → mods/bitshifter/src/Bitshifter
domains/bitshifter/entities.md · reference
  The classes and Harmony patches of the Bitshifter mod (src/Bitshifter): entry point and compati…
  .context/domains/bitshifter/entities.md · mods/bitshifter/src/Bitshifter/** → mods/bitshifter/src/Bitshifter · linked from domains/bitshifter/glossary.md · linked from domains/bitshifter/overview.md
domains/bitshifter/glossary.md · reference
  Glossary for the Bitshifter mod: abbreviations such as BAO and ONICPU, terms to avoid like Bit…
  .context/domains/bitshifter/glossary.md · mods/bitshifter/src/Bitshifter/** → mods/bitshifter/src/Bitshifter · linked from domains/bitshifter/entities.md · linked from domains/bitshifter/overview.md
blk-3e9cd9430502 · reference
  Bitshifter specifics
  .context/standards/naming-conventions.md#project-specific-conventions/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/src/Bitshifter
blk-61aafbf82371 · reference
  Bitshifter specifics
  .context/standards/error-handling.md#project-specific-patterns/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/src/Bitshifter
blk-7a89bf1fb99c · reference
  Bitshifter specifics
  .context/standards/code-style.md#project-specific-rules/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/src/Bitshifter
domains/bitshifter/overview.md · reference
  What the Bitshifter mod does (31-bit selection on the Ribbon Reader and Writer, amber display,…
  .context/domains/bitshifter/overview.md · mods/bitshifter/** → mods/bitshifter/src/Bitshifter
domains/game-updates.md · reference
  How ONI-Mods gets ready for an Oxygen Not Included update: where the new and previous game buil…
  .context/domains/game-updates.md · mods/** → mods/bitshifter/src/Bitshifter
domains/game-interfaces.md · reference
  Rules for implementing the game's own interfaces in this repo's mods, which build against net48…
  .context/domains/game-interfaces.md · mods/*/src/** → mods/bitshifter/src/Bitshifter
standards/code-style.md · reference
  C# code style for every mod in mods/: formatting, imports, comments, Harmony patch and game com…
  .context/standards/code-style.md · mods/*/src/** → mods/bitshifter/src/Bitshifter · linked from standards/error-handling.md · linked from standards/naming-conventions.md
standards/error-handling.md · reference
  Error handling and logging rules for every mod in mods/: guarding patches, try/catch use, yield…
  .context/standards/error-handling.md · mods/*/src/** → mods/bitshifter/src/Bitshifter · linked from standards/code-style.md · linked from standards/naming-conventions.md
standards/naming-conventions.md · reference
  Naming rules for every mod in mods/: files, namespaces, patch classes, variables, ModStrings ke…
  .context/standards/naming-conventions.md · mods/*/src/** → mods/bitshifter/src/Bitshifter · linked from standards/code-style.md · linked from standards/error-handling.md
testing/integration-testing.md · reference
  How ONI-Mods tests a mod inside the whole running game: the TestRunner launcher options, input-…
  .context/testing/integration-testing.md · mods/*/src/** → mods/bitshifter/src/Bitshifter · linked from testing/unit-testing.md
testing/unit-testing.md · reference
  How ONI-Mods writes [OniTest] coroutines run in the real game by TestRunner: tool list, test pr…
  .context/testing/unit-testing.md · mods/*/src/** → mods/bitshifter/src/Bitshifter · linked from testing/integration-testing.md
domains/game-storage.md · reference
  What the game assumes about stored items (one holder per object, Pickupable.storage and the Sto…
  .context/domains/game-storage.md · mods/**/src/**/*.cs → mods/bitshifter/src/Bitshifter
standards/README.md · reference
  Index of the standards every mod in mods/ follows, linking the code-style, error-handling, nami…
  .context/standards/README.md · linked from domains/bitshifter/overview.md
tags: this brief answered the path question only. A record about a subject rather than a place is reached by `--tag <term>`; the terms are listed by: ks tags --store C:/dev/ONI-Mods

**Truncated.** 11 further candidate(s) matched and are not listed above (7994 of 8192 bytes; the whole selection is 9739). See the rest with:

    ks brief --at C:/dev/ONI-Mods --for .context/domains/bitshifter .context/standards mods/bitshifter/src/Bitshifter --budget 9739

1 decision record(s) matched and were excluded — ADR-002. A brief leaves decision records out unless `--decisions` is passed, whatever their rank. `--decisions` includes them (`ks brief --at C:/dev/ONI-Mods --for .context/domains/bitshifter .context/standards mods/bitshifter/src/Bitshifter --decisions`), or open one with `ks read --store C:/dev/ONI-Mods`.

⚠ 1 record(s) in this node declare no coverage and no tags and name no source path, so a brief reaches them only when a target or a matched record cites them: tags.md. Give them `applies_to` or tags through the write path.

**Report back, don't write.** You have no write path here — what follows goes back to the coordinator in your report, not into `.context/`. Once you have opened what this work needed: did anything above turn out not to apply once you opened it (nothing above, if nothing was shown)? Did anything that actually governs this work fail to appear here at all — the miss only you can see? Did any pointer's stated one-line reason not match what its record actually says (nothing above, if nothing was shown)?

## 3. Checkpoint contract

**No checkpoints.** The coordinator sized this work at zero deliberately: this unit owes no progress file, because its only deliverable is its report. Zero is a number that was chosen, not a flag that was forgotten.

Write no checkpoint file, and do not invent one under another name — a file this contract does not name is scratch that nothing will read.

Do the work to its end and report. If you cannot finish, your report is what survives this lane: say in it what is done, what is not, and what you would do next.

## 4. Read-beyond licence

This is a strong default, not a cage — read beyond it whenever the task needs it.
