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
