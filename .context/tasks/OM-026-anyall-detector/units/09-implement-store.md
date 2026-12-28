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
