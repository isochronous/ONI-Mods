# Unit 09 report: Any/All Detector in the store

Commit ecfedd0 `OM-026: Any/All Detector in the store` (trailer `Co-Authored-By: Claude Opus 5.5`), five files by path. Nothing pushed. Other modified files in the tree (translations from the translations checker, `08-review-report.md`) belong to other units and were not staged.

## Blocks changed (one change-set, seven `narrative` `section` ops)

Code paths are in `mods/bitshifter/src/Bitshifter/Toolkit/` unless stated.

| Record | Change | Evidence |
|---|---|---|
| `domains/bitshifter/entities.md` Key Code Paths (blk-2fe104dbf053) | Ribbon toolkit bullet names the detector (`AnyAllDetector*.cs`: ribbon input, 1-bit output, saved mask and mode), `IPickedBits` shared by gate and detector for the `RefreshToggles` multi-highlight and the `SetTarget` wrap, the PLib mode screen at sort order 1, and the `{any\|all}_{0\|1}_r{0..3}` anim names. Art build bullet adds the detector row, the 16 baked anims turning the glyph element's matrix, and the REPAINT table painting `ampersand_replacement.png` as the one exception to byte-for-byte textures (exports unedited). Tests bullet adds `AnyAllDetector.cs`. | `AnyAllDetector.cs:25` (implements `IPickedBits`), `:112` `AnimName`, `:120-124` `Anim`; `IPickedBits.cs:8`; `ToolkitPatches.cs:75`, `:97`; `AnyAllDetectorSideScreen.cs:35` (sort order); `tools/make_art.py:96` `DETECTOR_GLYPHS`, `:98` `REPAINT`, `:389` `turned_glyph`, `:408` `baked_detector_anims`, `:474` repaint on build; `Bitshifter.Tests/AnyAllDetector.cs` |
| `entities.md` Business Rules (blk-de8c66751b82) | Adds the detector rule bullet: Any = `(in & mask) != 0`, All = `(in & mask) == mask`, All with no bits on, Any with none off, new detector Any with no bits, unwired input -> off and `off` anim, 1-tick delay from the logic tick (no code), copy settings carries both, bit 32 ignored. Overlay bullet names the detector; PLib bullet names its screen. | `AnyAllDetector.cs:103-109` `Detects`, `:75` input masked to bits 0-30, `:122` unwired -> `AnimOff`, `:59-62` `[Serialize]` mask and mode; `AnyAllDetectorConfig.cs:54` `OverlayBehindConduits`; test `OneTickDelay` at `Bitshifter.Tests/AnyAllDetector.cs:146` |
| `entities.md` Overview (blk-88f758ea7235) | One sentence: toolkit lists the detector. Not in the spec list; same file, same fact, avoided leaving "the Diagnostic Panel and the Fan-out Gate" stale. | `Toolkit.cs` row |
| `domains/bitshifter/overview.md` Where things are (blk-977e72b83a82) | Toolkit list adds `IPickedBits.cs` and the three `AnyAllDetector*.cs` files; tests line adds the any/all detector. | Toolkit/ directory listing |
| `domains/bitshifter/glossary.md` Abbreviations (blk-c32654e0f564) | kanim row adds `anyall_detector_kanim`. No Any/All terms added: the glossary holds abbreviations, terms to avoid and cross-domain terms of the whole mod, no per-building terms. | `AnyAllDetectorConfig.cs` names the kanim |
| `standards/naming-conventions.md` blk-3e9cd9430502 | Kanim list adds `anyall_detector_kanim` (named in `AnyAllDetectorConfig`). `**Applies to:**` line restated. | as above |
| `standards/code-style.md` blk-7a89bf1fb99c | Names `RibbonDiagnosticPanelSideScreen` and `AnyAllDetectorSideScreen` as the PLib-built screens. `**Applies to:**` line restated. | `AnyAllDetectorSideScreen.cs` |

## Output

- `write plan`: exit 0, 7 updates in 5 files, no "lost Applies to" warning, no protected operations.
- `write apply --apply`: exit 0, `complete`, 5 files replaced.
- `ks check --store C:/dev/ONI-Mods --strict`: exit 0 (run directly, redirected to a file, not piped); 0 block, 0 advise; 82 files, 918 records.
- Applies-to lines confirmed present after apply at `naming-conventions.md:102` and `code-style.md:173`.

## Friction (for the manager to record)

- None new. The 2026-12-28 OM-026 friction entry (a section write drops the `**Applies to:**` line) was handled as it advises; the plan raised no warning with the line restated.
- Not blocking: strict check prints "2 while reading: text before the first `### ` entry belongs to no record"; it is not from this change.

## Brief feedback

Applied: the three Bitshifter specifics records, `entities.md`, `overview.md`, `glossary.md`. Did not apply: lessons and the unrelated domain/testing records. Nothing governing was missing.
