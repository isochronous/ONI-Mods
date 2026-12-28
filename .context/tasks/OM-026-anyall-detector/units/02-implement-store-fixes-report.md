# Unit 02 report: stale Bitshifter records corrected

One change-set (scratch: `C:/Users/thegr/.claude/jobs/73b6bf75/tmp/om26-store/cs.json`), nine section operations over six documents, planned then applied through `ks write`. Paths below are under `mods/bitshifter/src/Bitshifter/`.

## Blocks changed

| Block id | Document | Old claim | New text | Code evidence |
|---|---|---|---|---|
| blk-88f758ea7235 (Overview) | domains/bitshifter/entities.md | "It adds no buildings of its own" | Adds the ribbon toolkit: Ribbon Diagnostic Panel and Fan-out Gate | `Toolkit/FanoutGateConfig.cs:22`, `Toolkit/RibbonDiagnosticPanelConfig.cs:22` (own kanims, building defs) |
| blk-976bcafad5d2 (BitshifterMod) | entities.md | patches applied in OnAllModsLoaded only; logs "Disabled: ..."; `harmony.PatchAll` | Toolkit applied in `OnLoad`; Reader/Writer patches in `OnAllModsLoaded`; logs "Reader and Writer left alone: ..."; `PatchAllUncategorized` | `Mod.cs:51-57` (OnLoad), `Mod.cs:66` (log), `Mod.cs:69` (PatchAllUncategorized) |
| blk-de8c66751b82 (Business Rules) | entities.md | "No PLib, no options, no strings." | Uses PLib and registers `ModStrings` translations; no options; yield bullet notes the toolkit stays | `Bitshifter.csproj:9-10` (`UsePLib`, `UseTranslations`), `Mod.cs:53-54`, `Toolkit/ToolkitPatches.cs:3` (`PeterHan.PLib.UI`); grep for POptions found nothing |
| blk-2fe104dbf053 (Key Code Paths) | entities.md | startup bullet: "then `PatchAll`" | "then `PatchAllUncategorized`" (only that wording changed) | `Mod.cs:69` |
| blk-037b09df0318 (What this is) | domains/bitshifter/overview.md | "Version 1.2.0 in mod_info.yaml" | "Version 1.4.0" | `mod_info.yaml:3` and `Bitshifter.csproj:8` both 1.4.0 |
| blk-c32654e0f564 (Abbreviations) | domains/bitshifter/glossary.md | kanim row: ships its own "for the reader and writer" | adds `diagnostic_panel_kanim` and `fanout_gate_kanim` | `Toolkit/*Config.cs:22` |
| blk-7a89bf1fb99c | standards/code-style.md | `PatchAll`; "`OnLoad` only logs"; "Patch classes ... live in Patches.cs"; "ReferenceUnityUI only: no PLib, no translations" | `PatchAllUncategorized`; OnLoad inits PLib, registers translations, applies toolkit category, logs version; patch classes also in `SideScreen.cs` and `Toolkit/ToolkitPatches.cs`; uses PLib and translations kit | `Mod.cs:51-57,69`, csproj, `ToolkitPatches.cs` |
| blk-61aafbf82371 | standards/error-handling.md | logs `Disabled: <reason>`, skips `PatchAll` | logs `Reader and Writer left alone: <reason>`, skips `PatchAllUncategorized`; toolkit stays | `Mod.cs:66,69` |
| blk-3e9cd9430502 | standards/naming-conventions.md | kanim list names only reader and writer | adds `diagnostic_panel_kanim`, `fanout_gate_kanim` | `Toolkit/*Config.cs:22` |

Tags and ids were carried across by the engine. The three standards blocks first planned as "lost Applies to"; I added the `**Applies to:**` line to those bodies and re-planned (the diff shows it kept, with `**Tags:**` now sitting above it, which is the engine's field order).

Left alone on purpose (scope): `overview.md` blk-977e72b83a82 "Where things are" still omits `Toolkit/`, `ModStrings.cs` and `translations/` (unit 01 listed it, this unit's scope names the version only); `mods/bitshifter/README.md`, `mod.yaml`. The Display block and the NOT gate block were not touched.

## Apply and check

- `ks write plan`: nine writer reports, no refusal, no protected operations (no digest step).
- `ks write apply --apply`: "complete", six files replaced.
- `ks check --store C:/dev/ONI-Mods --strict`: exit 0, no rule with a block count above 0 (917 records, 82 files).
- `git diff --stat`: 6 files, 18 insertions, 17 deletions, all under `.context/domains/bitshifter` and `.context/standards`.

## Commit

See the final handback for the sha (commit: `OM-026: correct stale Bitshifter records`, staging the six `.context/` files and this report).

## Friction

- Section writes drop a block's `**Applies to:**` line unless the body restates it; the plan says "lost Applies to" but the dispatch skill does not mention that body must carry metadata lines. Not blocking.
- `ks check` output ends with "nothing was written", so `| tail` hides the exit code; run it redirected to read `$?`.

## Brief feedback

- Nothing in the packet failed to apply for this unit. Pointers matched their records. Nothing governing was missing.
