# Unit 03 review report: OM-023 overlay layer fix

Verdict: approve with two small follow-ups (one nit in the harness, one missing changelog line). No correctness bug in the tag change or the tests.

## Findings

1. important (release hygiene) - mods/bitshifter/CHANGELOG.md:3-5. The Unreleased section lists only the Fan-out Gate. The Ribbon Diagnostic Panel shipped in 1.3.0 and now draws behind the wires, a visible change for players, with no line. Scenario: 1.3.1 ships and players see no mention. Add one short bullet, e.g. "Ribbon Diagnostic Panel and Fan-out Gate draw behind the logic wires in the automation overlay, as the vanilla gates do."

2. nit (harness) - common/tools/TestRunner/Kit/OniAssert.cs, Near (new, ~line 32): `Math.Abs(expected - actual) > tolerance` is false for NaN, so `Near(x, float.NaN, ...)` passes silently. Scenario: a transform that goes NaN passes a depth check. Use `!(Math.Abs(expected - actual) <= tolerance)`. Also the harness docs list the assert methods and were not updated: common/tools/TestRunner/README.md:246, common/tools/TestRunner/.context/domains/entities.md:116, and the naming-conventions.md:39 list. Add `Near`.

3. nit (unverified, not a bug) - FanoutGateConfig.cs:14 and RibbonDiagnosticPanelConfig.cs:13-14 say "as every vanilla gate does (LogicGateBaseConfig)". The AND-gate equivalence is tested, but the Ribbon Writer/Reader are not LogicGateBaseConfig buildings, and I could not read the game code from this worktree (no decompiled source here; no read-only way to check). Say "as the vanilla AND gate does" to match what the test proves, or confirm the claim.

4. nit (coverage gap, decided design) - Digit/lamp readability. With the panel now behind the wires, its two ribbon ports sit on its face (top-left input, bottom-left output), so the wire ends draw over the lamp cells in the overlay. Nothing asserts or reviews this: DiagnosticPanelLook.cs:78-84 takes the "4b-hover-automation-overlay" screenshot but is Explicit, and no assertion reads it. Jeremy chose the move, so this is not a defect; recommend running that Look test once and viewing 4b before release. Compatibility.cs tests do not touch layers (OverlayLabelBeforeSpawn only toggles the overlay), and nothing else in src references OverlayInFrontOfConduits or depth (grep clean). README, glossary, entities do not mention front/behind. No reliance found.

## Checked, no issue

- Tag change: both configs keep `def.SceneLayer = LogicGates` and swap only the tag; the removed comment phrase "so the panel can sit in front of other buildings" is no longer true and is correctly gone. The other tag (SmartWeightPlate) is a different mod and untouched.
- Tests discriminate: Layer 0 tests compare against the AND gate's tags both ways, which fails on the old tag. Layer 1 tests assert start z = LogicGates z, then in the overlay z > LogicWires z and equal to the AND gate's z, then back to start z after closing. Your recorded run (old tag fails both gate tests, z -13.7 vs wires -13.5) confirms it. `LookAt` before opening the overlay is correct (overlay only moves on-screen objects).
- Pace: every step is WaitGameSeconds(1); no frame-adjacent build/destroy. Wire sessions are disposed. Buildings are tracked by FixtureArea (World.Build -> FixtureArea.Track), so no leftovers between tests. The overlay is closed by the test and again by Cleanup; closing twice is harmless (Compatibility.cs:79 does the same). If an assertion fails mid-overlay, Cleanup still closes it.
- Comments follow code-style.md: XML summaries on classes, plain sentences, tabs, Allman braces, using order (System, Isochronous, UnityEngine).
- OniAssert.Near: `using System` present; Show(float) goes through object overload and prints fine; message order (message last) matches naming convention.

## Store notes (for the coordinator)

- Pointers applied; none misdescribed. No governing record missed except: the TestRunner assert lists (README.md:246, entities.md:116, naming-conventions.md:39) are stale after Near, and the briefs did not surface them (they are about OniAssert but the scope path only reached Kit/**).
- Friction: none with ks (read of code-style.md worked first time). Both briefs warned that tags.md has no coverage (mods/bitshifter:tags.md, tools/TestRunner:tags.md); I did not open them.
