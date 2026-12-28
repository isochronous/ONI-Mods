# Unit 07 report: bit 31 test and re-run after the new ampersand

14 passed, 0 failed. No fixes needed, no product bug found.

## The new test

`AnyAllDetector.TopBit` ("Bitshifter: Any/All Detector honours bit 31, the top of the mask", Layer 1, Timeout 90) in `mods/bitshifter/src/Bitshifter.Tests/AnyAllDetector.cs`. Source Diagnostic Panel feeds the ribbon, as the other tests do; every step waits 0.5 game seconds. Bit 31 is `1 << 30` (0-based 30).

- All mode, only bit 31 picked: `Bits` reads back `1 << 30` (not masked away).
- Feed bit 31: output 1 and the alarm behind it sees it.
- Feed every other bit (`(1 << 30) - 1`), bit 31 off: output 0 and the alarm goes quiet.
- Switch to Any, feed bit 31: output 1.

## Commands

```
pwsh common/tools/TestRunner/Invoke-OniTests.ps1 -Mods Bitshifter -Filter "*Any/All?Detector*"
```
Build 0 warnings, 0 errors; ModCheck passed; vanilla (Stock confirmed in Player.log), TestRunner + Bitshifter only, no -KeepGame, one run, no crash. Run folder `common/tools/TestRunner/runs/run-20261228-162622`.

## Summary output

```
PASS AnyAllDetector.AnyMode (3.7 s)
PASS AnyAllDetector.AllMode (3.6 s)
PASS AnyAllDetector.TopBit (3.6 s)
PASS AnyAllDetector.NoBitsPicked (3.1 s)
PASS AnyAllDetector.UnwiredInput (4.6 s)
PASS AnyAllDetector.OneTickDelay (2.7 s)
PASS AnyAllDetector.SavedAndLoaded (4.6 s)
PASS AnyAllDetector.CopySettings (2.0 s)
PASS AnyAllDetector.BuildMenuAndResearch (0.0 s)
PASS AnyAllDetector.AnimPerOrientation (4.9 s)
PASS AnyAllDetector.SideScreens (5.4 s)
PASS AnyAllDetector.YieldedStillWraps (1.1 s)
PASS OverlayLayer.AnyAllDetectorTags (0.0 s)
PASS OverlayLayer.AnyAllDetectorDepth (4.1 s)
Session done: 14 passed, 0 failed, 0 errors, 0 timeouts, 0 skipped; 60.2 s real time
Player's folders: nothing new in save_files, cloud_save_files, RetiredColonies
```

## Screenshots (1280 px wide JPG, in units/; I opened all four)

Layout in each: four detectors at Neutral (bottom left, output right), R90 (bottom centre, output below), R180 (bottom right, output left), R270 (top right, output above), under the 31-lamp source panel.

- `07-AnimPerOrientation-any_1.jpg`: green plain "≥1" glyph, upright and centred at all four turns; output bulbs green.
- `07-AnimPerOrientation-any_0.jpg`: red "≥1", upright and centred at all four; bulbs red.
- `07-AnimPerOrientation-all_1.jpg`: green "&", upright and centred at all four; bulbs green.
- `07-AnimPerOrientation-all_0.jpg`: red "&", upright and centred at all four; bulbs red.

The new ampersand is the plain Roboto-style "&" (no flourish), readable at every turn.

## ICON friction

- `python -I` (isolated mode, per the environment note) cannot import Pillow, which is in the user site; I ran the downscale script without `-I` from the repo root, reading only trusted run output.
- Nothing from the packet's pointers was needed beyond the spec, unit 04's report and the integration-testing doc; nothing in the briefs proved misleading. No governing record was missing.
