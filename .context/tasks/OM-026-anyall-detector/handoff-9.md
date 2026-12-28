# Handoff — OM-026-anyall-detector

**Scope:** `.context/domains/bitshifter`, `.context/standards`, `mods/bitshifter/src/Bitshifter/Toolkit`
**Store:** `C:/dev/ONI-Mods`
**Task scratch:** `C:/dev/ONI-Mods/.context/tasks/OM-026-anyall-detector/` — tracked, write-path exempt, never authoritative ([IF-1.C]).

You are reading this because a coordinator passed you its PATH. It is a file, it stays a file, and you can
re-read it after anything truncates your context. Nothing below was passed to you as a payload.

## 1. Task spec

Source: `.context/tasks/OM-026-anyall-detector/units/09-implement-store.md`

```
# Unit 09 — implement (store writes): record the Any/All Detector in the store

## Objective
Bring Bitshifter's store records up to date with the Any/All Detector (OM-026), through the write path.

## Scope
- IN (root store `C:/dev/ONI-Mods`), each claim verified against the code on branch OM-026-anyall-detector (cite file:line in your report):
  - `domains/bitshifter/entities.md`: Key Code Paths "Ribbon toolkit" (add the detector: `AnyAllDetector*.cs`, its PLib mode screen at sort order 1 above the vanilla bit selector, `IPickedBits` shared by gate and detector for the multi-highlight and scroll-wrap patches); "Art build" (the detector row, the 16 baked `{any,all}_{0,1}_r{0..3}` anims that turn the glyph element's matrix to cancel the building's rotation, and the REPAINT table painting `ampersand_replacement.png` into the ampersand's cells — the one exception to copying an export's texture byte for byte; exports in `anim-original/` stay unedited); "Tests" (add `AnyAllDetector.cs`). Business Rules: Any/All formulas, All with no bits on, unwired input → off, the 1-tick delay from the logic tick, the overlay tag.
  - `domains/bitshifter/overview.md` "Where things are": the detector files in the Toolkit list.
  - `domains/bitshifter/glossary.md`: kanim row adds `anyall_detector_kanim`; add terms only if the store's glossary pattern calls for them (Any mode, All mode).
  - `standards/naming-conventions.md` Bitshifter block blk-3e9cd9430502: `anyall_detector_kanim`.
  - `standards/code-style.md` Bitshifter block blk-7a89bf1fb99c: name the detector's PLib mode screen.
  Section bodies must restate a block's `**Applies to:**` line or it is dropped (see the 2026-12-28 OM-026 friction entry).
- OUT: other records; retrospectives (the manager lands the retro); pushes.
- Acceptance: plan and apply outputs; `ks check --store C:/dev/ONI-Mods --strict` exit 0, 0 block (check the exit code directly, not through a pipe); commit by path, one line `OM-026: Any/All Detector in the store`, trailer line `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.

## Context the packet does not carry
- units/03-implement-report.md (store records to update), units/06-implement-ampersand-report.md, plan.md `## Decisions`.
- Engine: `node C:/Users/thegr/.claude/plugins/cache/isochronous/ICON/3.2.0/bin/ks.mjs`. Scratch under `C:\Users\thegr\.claude\jobs\73b6bf75\tmp\om26-store2`. Write files with Write, not heredocs.

## Report
- File: .context/tasks/OM-026-anyall-detector/units/09-implement-store-report.md
- Must contain: each block changed (id, new text summary, code evidence), apply/check output, commit sha, friction (report, don't record).
- Model tier: default
```

## 2. What applies here

The next hop is `ks read`: read the pointer, not the file it sits in.

POINTERS, not contents — ids, one line each, and why each matched. Open what the task needs; the budget was
spent selecting these so yours can be spent reading them.

domains/bitshifter/entities.md · reference
  The classes and Harmony patches of the Bitshifter mod (src/Bitshifter): entry point and compati…
  .context/domains/bitshifter/entities.md · mods/bitshifter/src/Bitshifter/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from domains/bitshifter/glossary.md · linked from domains/bitshifter/overview.md
domains/bitshifter/glossary.md · reference
  Glossary for the Bitshifter mod: abbreviations such as BAO and ONICPU, terms to avoid like Bit…
  .context/domains/bitshifter/glossary.md · mods/bitshifter/src/Bitshifter/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from domains/bitshifter/entities.md · linked from domains/bitshifter/overview.md
blk-3e9cd9430502 · reference
  Bitshifter specifics
  .context/standards/naming-conventions.md#project-specific-conventions/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/src/Bitshifter/Toolkit
blk-61aafbf82371 · reference
  Bitshifter specifics
  .context/standards/error-handling.md#project-specific-patterns/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/src/Bitshifter/Toolkit
blk-7a89bf1fb99c · reference
  Bitshifter specifics
  .context/standards/code-style.md#project-specific-rules/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/src/Bitshifter/Toolkit
domains/bitshifter/overview.md · reference
  What the Bitshifter mod does (31-bit selection on the Ribbon Reader and Writer, amber display,…
  .context/domains/bitshifter/overview.md · mods/bitshifter/** → mods/bitshifter/src/Bitshifter/Toolkit
domains/game-updates.md · reference
  How ONI-Mods gets ready for an Oxygen Not Included update: where the new and previous game buil…
  .context/domains/game-updates.md · mods/** → mods/bitshifter/src/Bitshifter/Toolkit
domains/game-interfaces.md · reference
  Rules for implementing the game's own interfaces in this repo's mods, which build against net48…
  .context/domains/game-interfaces.md · mods/*/src/** → mods/bitshifter/src/Bitshifter/Toolkit
standards/code-style.md · reference
  C# code style for every mod in mods/: formatting, imports, comments, Harmony patch and game com…
  .context/standards/code-style.md · mods/*/src/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from standards/error-handling.md · linked from standards/naming-conventions.md
standards/error-handling.md · reference
  Error handling and logging rules for every mod in mods/: guarding patches, try/catch use, yield…
  .context/standards/error-handling.md · mods/*/src/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from standards/code-style.md · linked from standards/naming-conventions.md
standards/naming-conventions.md · reference
  Naming rules for every mod in mods/: files, namespaces, patch classes, variables, ModStrings ke…
  .context/standards/naming-conventions.md · mods/*/src/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from standards/code-style.md · linked from standards/error-handling.md
testing/integration-testing.md · reference
  How ONI-Mods tests a mod inside the whole running game: the TestRunner launcher options, input-…
  .context/testing/integration-testing.md · mods/*/src/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from testing/unit-testing.md
testing/unit-testing.md · reference
  How ONI-Mods writes [OniTest] coroutines run in the real game by TestRunner: tool list, test pr…
  .context/testing/unit-testing.md · mods/*/src/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from testing/integration-testing.md
domains/game-storage.md · reference
  What the game assumes about stored items (one holder per object, Pickupable.storage and the Sto…
  .context/domains/game-storage.md · mods/**/src/**/*.cs → mods/bitshifter/src/Bitshifter/Toolkit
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

1 decision record(s) matched and were excluded — ADR-002. A brief leaves decision records out unless `--decisions` is passed, whatever their rank. `--decisions` includes them (`ks brief --at C:/dev/ONI-Mods --for .context/domains/bitshifter .context/standards mods/bitshifter/src/Bitshifter/Toolkit --decisions`), or open one with `ks read --store C:/dev/ONI-Mods`.

⚠ 1 record(s) in this node declare no coverage and no tags and name no source path, so a brief reaches them only when a target or a matched record cites them: tags.md. Give them `applies_to` or tags through the write path.

**Report back, don't write.** You have no write path here — what follows goes back to the coordinator in your report, not into `.context/`. Once you have opened what this work needed: did anything above turn out not to apply once you opened it (nothing above, if nothing was shown)? Did anything that actually governs this work fail to appear here at all — the miss only you can see? Did any pointer's stated one-line reason not match what its record actually says (nothing above, if nothing was shown)?

## 3. Checkpoint contract

**No checkpoints.** The coordinator sized this work at zero deliberately: this unit owes no progress file, because its only deliverable is its report. Zero is a number that was chosen, not a flag that was forgotten.

Write no checkpoint file, and do not invent one under another name — a file this contract does not name is scratch that nothing will read.

Do the work to its end and report. If you cannot finish, your report is what survives this lane: say in it what is done, what is not, and what you would do next.

## 4. Read-beyond licence

This is a strong default, not a cage — read beyond it whenever the task needs it.
