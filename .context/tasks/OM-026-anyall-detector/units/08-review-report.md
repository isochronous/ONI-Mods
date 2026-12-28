# Unit 08 review report: changes after the first review

Commits reviewed: f50abfc, 115e845, ced4bd4 on OM-026-anyall-detector.
Verdict: READY. No critical or moderate findings; two minor.

## Findings

Critical: none.
Moderate: none.

Minor
1. `mods/bitshifter/src/Bitshifter/translations/ko.po` (ANYALLDETECTOR OUTPUT_PORT_ACTIVE msgstr): "고른 비트 중 하나라도(하나라도) 또는 모두(전체)" repeats the word inside its own parentheses. The English "(Any)" labels the mode; here the label equals the phrase, so it reads redundantly. Fix: drop the parenthetical for Any, e.g. "고른 비트 중 하나라도 또는 모두(전체) ...", or write "(하나라도 모드)" and "(전체 모드)". Low weight.
2. `mods/bitshifter/src/Bitshifter.Tests/AnyAllDetector.cs:79-104` TopBit: the Any branch only checks bit 31 on. It never checks Any with bit 31 off and the other 30 bits on, which would stay off. The test does fail if bit 31 is ignored (see below), so this is a gap in symmetry, not a hole. Fix: after the Any switch, feed `top - 1` and assert output 0.

## Checks asked for

- `make_art.py --check`, run with TEMP and TMP set to the scratch folder: the output ended "the committed kanims match a fresh build", exit 0. The REPAINT path is inside `build_export`, so --check covers it. Working tree stayed clean.
- Deterministic: `repainted()` has no randomness. The colour is the most common opaque pixel, found with np.unique (stable). The crop is from the centre. The PNG is saved by PIL. The check compares byte-for-byte against the committed texture, and it matched.
- Only the ampersand cells differ: I diffed the export `logic_anyall_detector_0.png` against the committed `anyall_detector_0.png`. Both are 256x512. 5088 pixels differ, and 0 of them are outside the two ampersand cells read from the build file (350..436 x 0..88 and 374..462 x 88..176). Other kanims are untouched: the commit changes only the one texture, and --check matches the other four kanims.
- Test would fail with bit 31 ignored: the mask is `bits & Mask` in `Toolkit/AnyAllDetector.cs:83`, and input is masked with `& Mask` at line 75. If Mask dropped bit 31, `SetBits(top)` would give Bits 0, and the "bit 31 is picked, and kept" Eq at line 87 would fail. Also the All case with bit 31 on would read 0 and fail the "on" assertion. The test asserts values (Bits, OutputValue, AlarmInput, CurrentMode), not just no-throw. `1 << 30` is bit 31 (1-based), matching the test name.
- Wording: README "copy-settings carries the mode and the picked bits" matches `OnCopySettings` (mode and `SetBits`). "The Reader and Writer changes stand down" matches `WhyYield` and `Yielded`. The Panel, Fan-out Gate and Detector stay available, which is consistent with the Yielded flag being read only by the side screen patch. The mod.yaml description matches the README.
- Korean: "하나라도" is a natural mode label for "at least one" and pairs with "전체". No "임의" remains in `ko.po`. "하나라도 모드에서는 고른 비트 중 하나라도 ..." is slightly repetitive but grammatical.

## Passes run (ICON:code-quality-rules)

Correctness (art diff, mask logic, test logic), determinism/tooling (--check, byte diff), test quality (assertions bite), docs/wording accuracy, localisation, scope (only the three commits; the commit 115e845 also adds three 06-*.png task screenshots under `.context/tasks/.../units/`, which is fine as task scratch).

## Store feedback

- Nothing in the packet's pointers was wrong; none were needed beyond the standards, and I did not open them. No governing record seemed missing.
- Friction: none.
