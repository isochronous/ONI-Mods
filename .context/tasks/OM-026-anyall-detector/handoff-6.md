# Handoff — OM-026-anyall-detector

**Scope:** `mods/bitshifter/tools`, `mods/bitshifter/anim-original`
**Store:** `C:/dev/ONI-Mods`
**Task scratch:** `C:/dev/ONI-Mods/.context/tasks/OM-026-anyall-detector/` — tracked, write-path exempt, never authoritative ([IF-1.C]).

You are reading this because a coordinator passed you its PATH. It is a file, it stays a file, and you can
re-read it after anything truncates your context. Nothing below was passed to you as a payload.

## 1. Task spec

Source: `.context/tasks/OM-026-anyall-detector/units/06-implement-ampersand.md`

```
# Unit 06 — implement: a plainer ampersand for the Any/All Detector

## Objective
Jeremy (2026-12-28) finds 3GuB's `ampersand` glyph too stylized to read as "&" out of context, and asked us to replace it. Make `tools/make_art.py` swap in a plainer, instantly readable ampersand that matches the look of 3GuB's `greaterequal_one` glyph, rebuild, and show the result.

## Scope
- IN:
  - Study 3GuB's `greaterequal_one` and `ampersand` frames in `mods/bitshifter/anim-original/any-all_detector/` (texture `logic_anyall_detector_0.png`, cells from the build file via `common/tools/Kanim/kanim.py`): stroke weight, rounded ends, exact green and red colours, any edge softness or outline, and how big the glyph sits in its 176x176 frame.
  - Draw a new `&` for both frames (green #0, red #1) in that style: a conventional, plainly readable ampersand. Fonts on this PC are fine as a source (pick by rendering candidates; the game's font "Graystroke" may be used locally, it is never shipped as a file — only the rendered pixels end up in the texture). Match the ≥1's visual weight and colours so the two read as a pair.
  - Make it part of the build: `make_art.py` paints the new glyph into the ampersand's existing texture cells (same rects, so the atlas layout and every frame's UVs stay), leaves every other pixel of 3GuB's texture as exported, and keeps the 16 baked anims. The artist's export in `anim-original/` is not edited. Keep the glyph source reproducible (a small PNG source under `mods/bitshifter/anim-original/any-all_detector/` named so it is clearly ours, e.g. `ampersand_replacement.png`, or drawn in code from a named font — prefer the PNG so the build does not depend on installed fonts). Update the docstring.
  - Run `make_art.py`, then `make_art.py --check` (must pass); confirm the other kanims are unchanged.
  - Renders for the manager: a candidates sheet (3–4 candidate ampersands next to the ≥1, on the detector's screen) and the chosen one on the detector in both colours, plus all four orientations of `all_1` turned the way the game turns the building — PNGs in `.context/tasks/OM-026-anyall-detector/units/` named `06-*.png`.
  - Commit by path, one line (e.g. `Bitshifter: Any/All Detector, a plainer ampersand`), ending with the trailer line `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- OUT: code changes outside `make_art.py` (the symbol name, frame count and size stay, so the detector code is untouched); the ≥1 glyph; running the game; pushing; store records.
- Acceptance: `make_art.py --check` output quoted; `git status --short` clean after the commit; the renders listed with what they show.

## Context the packet does not carry
- plan.md `## Decisions`: the 16 baked anims turn the glyph element's matrix; the texture was byte-identical until now — this change is the one deliberate exception, limited to the ampersand cells.
- A review unit is reading the branch at the same time (read-only); don't wait for it.
- Write files with Write/Edit, not heredocs.

## Report
- File: .context/tasks/OM-026-anyall-detector/units/06-implement-ampersand-report.md
- Must contain: the style measurements of the ≥1, the candidates and why the chosen one, the make_art change, the --check output, the render files, the commit sha.
- Model tier: default
```

## 2. What applies here

The next hop is `ks read`: read the pointer, not the file it sits in.

POINTERS, not contents — ids, one line each, and why each matched. Open what the task needs; the budget was
spent selecting these so yours can be spent reading them.

blk-3e9cd9430502 · reference
  Bitshifter specifics
  .context/standards/naming-conventions.md#project-specific-conventions/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/anim-original · mods/bitshifter/** → mods/bitshifter/tools
blk-61aafbf82371 · reference
  Bitshifter specifics
  .context/standards/error-handling.md#project-specific-patterns/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/anim-original · mods/bitshifter/** → mods/bitshifter/tools
blk-7a89bf1fb99c · reference
  Bitshifter specifics
  .context/standards/code-style.md#project-specific-rules/bitshifter-specifics · mods/bitshifter/** → mods/bitshifter/anim-original · mods/bitshifter/** → mods/bitshifter/tools
domains/bitshifter/overview.md · reference
  What the Bitshifter mod does (31-bit selection on the Ribbon Reader and Writer, amber display,…
  .context/domains/bitshifter/overview.md · mods/bitshifter/** → mods/bitshifter/anim-original · mods/bitshifter/** → mods/bitshifter/tools
domains/game-updates.md · reference
  How ONI-Mods gets ready for an Oxygen Not Included update: where the new and previous game buil…
  .context/domains/game-updates.md · mods/** → mods/bitshifter/anim-original · mods/** → mods/bitshifter/tools
domains/game-storage.md · reference
  What the game assumes about stored items (one holder per object, Pickupable.storage and the Sto…
  .context/domains/game-storage.md · mods/**/src/**/*.cs → mods/bitshifter/anim-original · mods/**/src/**/*.cs → mods/bitshifter/tools
domains/bitshifter/entities.md · reference
  The classes and Harmony patches of the Bitshifter mod (src/Bitshifter): entry point and compati…
  .context/domains/bitshifter/entities.md · linked from domains/bitshifter/overview.md
domains/bitshifter/glossary.md · reference
  Glossary for the Bitshifter mod: abbreviations such as BAO and ONICPU, terms to avoid like Bit…
  .context/domains/bitshifter/glossary.md · linked from domains/bitshifter/overview.md
standards/README.md · reference
  Index of the standards every mod in mods/ follows, linking the code-style, error-handling, nami…
  .context/standards/README.md · linked from domains/bitshifter/overview.md
standards/code-style.md · reference
  C# code style for every mod in mods/: formatting, imports, comments, Harmony patch and game com…
  .context/standards/code-style.md · linked from standards/error-handling.md · linked from standards/naming-conventions.md
standards/error-handling.md · reference
  Error handling and logging rules for every mod in mods/: guarding patches, try/catch use, yield…
  .context/standards/error-handling.md · linked from standards/code-style.md · linked from standards/naming-conventions.md
standards/naming-conventions.md · reference
  Naming rules for every mod in mods/: files, namespaces, patch classes, variables, ModStrings ke…
  .context/standards/naming-conventions.md · linked from standards/code-style.md · linked from standards/error-handling.md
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
