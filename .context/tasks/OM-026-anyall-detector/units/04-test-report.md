# Unit 04 report: Any/All Detector in-game tests

All 13 tests passed on the first run. No fixes, no commits, no failures.

## Command run (one run, vanilla Stock, TestRunner + Bitshifter only)

```
pwsh common/tools/TestRunner/Invoke-OniTests.ps1 -Mods Bitshifter -Filter "*Any/All?Detector*"
```
The glob took `/`; one filter reached the 11 detector tests and the 2 OverlayLayer ones. No game was running beforehand. Run folder: `common/tools/TestRunner/runs/run-20261228-161423` (build 0 warnings, 0 errors, ModCheck passed; Spaced Out fixture; Player.log showed Stock).

## Summary output

```
PASS Bitshifter.Tests/AnyAllDetector.AnyMode (3.7 s)
PASS Bitshifter.Tests/AnyAllDetector.AllMode (3.7 s)
PASS Bitshifter.Tests/AnyAllDetector.NoBitsPicked (3.1 s)
PASS Bitshifter.Tests/AnyAllDetector.UnwiredInput (4.6 s)
PASS Bitshifter.Tests/AnyAllDetector.OneTickDelay (2.8 s)
PASS Bitshifter.Tests/AnyAllDetector.SavedAndLoaded (4.6 s)
PASS Bitshifter.Tests/AnyAllDetector.CopySettings (2.0 s)
PASS Bitshifter.Tests/AnyAllDetector.BuildMenuAndResearch (0.0 s)
PASS Bitshifter.Tests/AnyAllDetector.AnimPerOrientation (5.0 s)
PASS Bitshifter.Tests/AnyAllDetector.SideScreens (5.5 s)
PASS Bitshifter.Tests/AnyAllDetector.YieldedStillWraps (1.1 s)
PASS Bitshifter.Tests/OverlayLayer.AnyAllDetectorTags (0.0 s)
PASS Bitshifter.Tests/OverlayLayer.AnyAllDetectorDepth (4.1 s)
Session done: 13 passed, 0 failed, 0 errors, 0 timeouts, 0 skipped; 59.2 s real time
Player's folders: nothing new in save_files, cloud_save_files, RetiredColonies
```
Per test: 13 pass, 0 fail.

## Screenshots (copied into units/, PNG, 2560x1440)

- `04-AnimPerOrientation-any_1.png`: four detectors at Neutral, R90, R180, R270 (building horizontal at the bottom left, pointing down at the bottom centre, mirrored left at the bottom right, pointing up at the top right), Any mode, bit 1 on. The green ≥1 reads upright and centred on its screen in all four, with the output port bulb on the matching side.
- `04-AnimPerOrientation-all_0.png`: same layout, All mode with bit 2 missing. The red & reads upright and centred in all four.
- `04-AnimPerOrientation-any_0.png`, `04-AnimPerOrientation-all_1.png`: the other two looks. Not opened; the test asserted each plays its `<look>_r<k>` anim.
- `04-SideScreens-any.png`, `04-SideScreens-all.png`: the side screen with Any and with All chosen. Not opened.

The rotation direction (orientation k turns the building clockwise by 90°·k) is confirmed by the two screenshots I opened. No glyph is upside down or sideways, so `make_art.py` needs no change.

## Failure analysis and fixes

None needed.

## Notes

- The game was still in its 15 s idle window when I finished; the runner's warden quits it and restores mods.json. I did not touch it. README.md and publish/* were not touched or staged. Nothing pushed, no branch switch, no commits.
- Only the any_1 and all_0 screenshots were looked at by me; the other four are for Jeremy to judge.

## ICON friction

None. `ks` was not needed beyond the handoff packet; I did not open the pointers beyond reading the TestRunner README and unit 03's report, as the task was a run.
