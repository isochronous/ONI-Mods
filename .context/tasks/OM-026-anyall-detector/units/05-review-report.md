# Unit 05 review report: the Any/All Detector

Scope: `git diff main..HEAD -- mods/bitshifter` on OM-026-anyall-detector (27 files). I read every changed source, test, string, translation and doc file. I compared them with plan.md `## Decisions` and with the Bitshifter standards from the packet (code-style blk-7a89bf1fb99c, error-handling blk-61aafbf82371 plus the general Guarding Patches section, naming blk-3e9cd9430502, player-facing-text) and lesson blk-7a0366dc2e90. Nothing was edited, built or launched.

## Verdict

**Ready.** I found no critical or moderate issues. The minor items below are optional polish that the manager or Jeremy can decide on. Three of them (m1, m2, m4) touch text that this diff wrote.

## Findings

### Critical
None.

### Moderate
None.

### Minor

- **m1 (Pass 4, player-facing text): `mods/bitshifter/src/Bitshifter/mod.yaml:2`.** The description now lists the panel, gate and detector, then says "Steps aside automatically when another mod already widens the reader or writer." That reads as if the whole mod steps aside, but the toolkit stays. The Workshop Compatibility paragraph was corrected for exactly this in e6ddec5. Suggested fix: "... and an Any/All Detector. The Reader and Writer changes step aside automatically when another mod already widens them."
- **m2 (Pass 4, docs): `mods/bitshifter/README.md:15-16`.** The new detector bullet sits right before "Copy-settings works as before; the selected bit is saved with the building", which is about the Reader and Writer. A reader can take it to mean the detector saves a single bit, and the README never says that copy settings carry the detector's mode and bits. Suggested fix: add "Copy settings carries its mode and bits." to the detector bullet, or move the bullet below the copy-settings one. Related, but older than this diff: README `## Compatibility` (line 20) still says "The mod stands down" with no word that the toolkit stays. This is the open question already put to Jeremy.
- **m3 (Pass 5, tests): `mods/bitshifter/src/Bitshifter.Tests/AnyAllDetector.cs:320-337` (`YieldedStillWraps`).** The test checks Writer → detector only. The leak in lesson blk-7a0366dc2e90 goes the other way: a Writer shown *after* the detector has to be unwrapped again. That else-branch in `ToolkitPatches.cs:97-100` does not depend on the target type, and `FanoutGate.YieldedWrapsGateOnly` already covers it, so this is not a hole in coverage. If wanted, the fix is to select the Writer again after the detector and call the same `AssertUnwrapped` check that `FanoutGate.cs:266` uses. The test also only counts `KScrollRect`s, which is a weaker check than that helper.
- **m4 (Pass 5, tests): `AnyAllDetector.cs:21` (`Watched`).** No detector test watches bit 31 (0-based 30), the top of the 0-30 mask (focus item 1). The Fan-out Gate and panel tests do (`FanoutGate.cs:23`, `DiagnosticPanel.cs:23`). Suggested fix: add `(1 << 30)` to `Watched`, or add a row for it in `AllMode`. Bit 32 cannot be put on a ribbon without Digital CPU, so the input `& Mask` stays defensive and untestable. That is fine.
- **m5 (Pass 5, tests): `AnyAllDetector.cs:174-189` (`CopySettings`).** The test checks the copy's mode and bits, but not that the copy then sends and draws for them (`OnCopySettings` goes through `SetBits` → `SendOutput`/`Redraw`). It also does not check that the mode screen's `Render200ms` refresh picks up a copy while the screen is open (unit 03 report, line 44). Optional: wire the copy's input and check its `OutputValue` and anim after the copy.
- **m6 (Pass 4, maintainability, optional): `mods/bitshifter/tools/make_art.py:370-378` (`sprite_centre`).** This repeats the "closest lower frame, pivot through the matrix" maths that `build_export` (lines 451-458) does inline. `build_export` could call `sprite_centre`. The same goes for `AnyAllDetector.cs`, which copies about 80 lines of `FanoutGate.cs` (the ILogicRibbonBitSelector block, mask handling, `Redraw`, `Render200ms`). That matches the existing toolkit pattern, so it is only worth a shared base if a third bit-picking building comes.
- **m7 (Pass 4, translation, low confidence): `translations/ko.po`, `STRINGS.BITSHIFTER.ANYALLDETECTOR.ANY` = "임의".** On its own as a button label, "임의" can read as "arbitrary/random". "하나라도" or "일부" may read better next to "전체". Leave it unless a Korean reader agrees.

## What was checked and found right

**Logic (focus 1).**
- `Detects()` (`AnyAllDetector.cs:103-109`): an unwired input gives false; Any is `(in & mask) != 0`; All is `(in & mask) == mask`, which is on with an empty mask.
- Input is masked to bits 0-30 through `InputValue` (`:75`, `Mask = FanoutGate.Mask` = 0x7FFFFFFF). `SetBits` masks the same way, and `TogglePicked` and `IsPicked` are bounded by `BitshifterMod.Bits`, so a click on the 32nd row is ignored.
- `Anim()`: an unwired input plays `off`; otherwise it plays `{any|all}_{0|1}_r{k}`, with k from `Rotatable.GetOrientation()` (0-3, falling back to 0). Output wiring plays no part, as the second-round ruling asks. The AnimPerOrientation detectors have their outputs unwired and still show the glyph.
- Saved state is `[Serialize] mask` and `mode`; the default `Mode.Any` = 0 and an empty mask match ruling 4. `OnCopySettings` copies the mode, then `SetBits` sends and redraws.
- The one-tick delay comes from the event-driven `SendOutput`, and `OneTickDelay` asserts exactly inputTick + 1.
- The side screen sorts at 1, above the vanilla screen at 0, and is built with PLib using the pink and blue button styles.
- Ports, menu spot after the Fan-out Gate, ParallelAutomation, overlay tag and highlight registration all match the rulings and the Fan-out Gate config. The only differences are the ports.

**Shared bit-selector patches (focus 2).** `ToolkitPatches.cs:75` (`___target is IPickedBits`) and `:97` (`GetComponent<IPickedBits>()`) widen to the gate and the detector only. `IPickedBits` is `internal`, so no other mod's building can match. The yielded `UnwrapRows` else-branch is unchanged, and vanilla Reader/Writer targets fall through to it as before. `SideScreen.cs` changed only in a comment.

**Patch safety (focus 3).** There are no new patches and no transpiler. The detector's PLib screen is registered in the existing `AddSideScreenContent` postfix. Null guards are on `ports`, `kbac`, `rotatable`, the copy source and the buttons (`Paint`). The `LogicValueChanged` unbox and port filter match the gate.

**make_art.py (focus 4).**
- I ran `python -B tools/make_art.py --check` with TEMP/TMP pointed at the job scratch folder. It printed "the committed kanims match a fresh build", and `git status` stayed clean.
- The texture is byte-identical: the sha256 of `anim-original/any-all_detector/logic_anyall_detector_0.png` and of `anim/assets/anyall_detector/anyall_detector_0.png` are both 236d2905…a325b.
- Under `anim/` the diff touches only the three `anyall_detector` files, so the other kanims are unchanged.
- `--check` covers the new folder through `EXPORTS`.
- `kanim.py list` shows the 5 artist anims plus the 16 baked `{any,all}_{0,1}_r{0..3}`.
- The rotation maths (R·M about the sprite centre, y down) matches the in-game screenshots. I opened `04-AnimPerOrientation-any_1` and `any_0`: the glyphs are upright and centred at all four turns.

**Tests (focus 5).**
- 13 tests; each asserts a result (output value, alarm input, anim name, saved fields, highlighted rows "2, 16", button style, sibling order, width under the header, scroll view count) rather than only that something was called.
- Each would fail with its feature broken: single highlight → "2" only; detector not recognised → 0 scroll views; same-tick output → tick mismatch; wrong unwired rule → all_1 in place of off.
- Steps wait game time (0.5-1 s). Builds and wire drags follow the existing rig pattern. `CutInput` removes three pieces at once, as a deconstruct drag does, and says so in its comment.

**Strings and translations (focus 6).** 15 new keys (9 prefab, 6 side screen). The .pot and ko/ru/zh each gain 15 entries (75 lines each), with tags and links preserved. The ru terms match the file ("Зеленый сигнал" ×17, "автоматической ленты"). CHANGELOG has one short bullet under `## Unreleased` with the art credit. The Workshop bullet is short and casual. The footer and translations line match the standard and the other mods. No hedging anywhere.

## Passes run

ICON:code-quality-rules, full multi-pass (a new feature that changes shared code):
1. Correctness & Logic: formulas, mask, unwired rule, anim choice, defaults, save/copy, tick delay. No findings.
2. Security & Trust Boundaries: no input boundary, secrets or logging of data. The only outside data is the save, and a bad enum value degrades to All with no crash. No findings.
3. Integration & Side Effects: shared patches, the side-screen registration, the Fan-out Gate change (interface only), the SideScreen.cs comment, the menu table. No findings.
4. Maintainability & Clarity: m1, m2, m6, m7.
5. Evidence & Completeness: m3, m4, m5. Evidence I saw: units/04 (13 passed, 59.2 s), my own `--check` run, the texture hash, two orientation screenshots and SideScreens-all.

## Packet feedback (for the coordinator; I have no write path)

- **Did not apply once opened:** `domains/game-storage.md`; lessons blk-02c274641a71, blk-2c4c83b8107c, blk-56c8d371727c, blk-63fe9d954fee (other mods); `domains/game-interfaces.md` (entity-config default methods, and this is an `IBuildingConfig`).
- **Missed:** lesson blk-7a0366dc2e90 (OM-013, the shared-screen leak), which governs focus item 2, was not in the brief. The spec named it by hand.
- **Stale records seen** (already listed in plan.md for close): entities Key Code Paths and the glossary kanim row name only the panel and gate; naming blk-3e9cd9430502 lacks `anyall_detector_kanim`; the overview's toolkit file list lacks the detector files and `IPickedBits.cs`.
- **ICON friction:** none.
