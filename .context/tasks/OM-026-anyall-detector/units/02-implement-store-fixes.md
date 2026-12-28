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
