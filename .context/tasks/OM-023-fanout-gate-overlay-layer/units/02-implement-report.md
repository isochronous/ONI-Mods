# Unit 02 implement report

## Changes
- mods/bitshifter/src/Bitshifter/Toolkit/FanoutGateConfig.cs: tag `OverlayInFrontOfConduits` -> `OverlayBehindConduits`; summary now says it draws behind the wires like vanilla gates.
- mods/bitshifter/src/Bitshifter/Toolkit/RibbonDiagnosticPanelConfig.cs: same tag change; summary no longer says it sits in front.
- New mods/bitshifter/src/Bitshifter.Tests/OverlayLayer.cs (4 tests).
- common/ submodule was uninitialised; ran `git submodule update --init` (checked out 778757452).

## Tests (not run; game not launched)
- Layer 0: "Bitshifter: the Fan-out Gate is tagged to draw behind the wires, like an AND gate"
- Layer 0: "Bitshifter: the Ribbon Diagnostic Panel is tagged to draw behind the wires, like an AND gate"
- Layer 1: "Bitshifter: the Fan-out Gate draws behind the logic wires in the automation overlay"
- Layer 1: "Bitshifter: the Ribbon Diagnostic Panel draws behind the logic wires in the automation overlay"
- Filter glob for only these four: `-Filter "*behind the*wires*"` (the filter is a glob on the full test name).
Layer 1 test: builds the building and an AND gate each with a wire across, asserts start depth = LogicGates layer z, centres camera, opens Logic overlay (cleanup to None), asserts z > LogicWires z and equals AND gate z, closes overlay, asserts depth back.

## Harness gaps
- OniAssert has no float-tolerance assert (Near); used `t.Assert.True(Mathf.Abs(a - b) < 0.01f, ...)`. Adding `Near` to common/tools/TestRunner/Kit/OniAssert.cs is a possible harness change (common is a submodule, left alone).

## Build
`dotnet build ONI-Mods.sln -c Release -p:ModDeployFolder=none` from the worktree: 0 Error(s), 295 Warning(s) on the first full build (pre-existing CS0618/CS0649 in other mods), Time Elapsed 00:00:08.88; the incremental rerun: Bitshifter.Tests -> ...\Bitshifter.Tests.dll, 6 Warning(s), 0 Error(s), 00:00:03.37. Bitshifter.dll built and merged.

## ICON/ks friction
None. Worktree needed `git submodule update --init` before the solution built (handoff anticipated it).

## Follow-up: Near assert in the harness

Added OniAssert.Near(expected, actual, tolerance, message) in common/tools/TestRunner/Kit/OniAssert.cs (uncommitted in common/). OverlayLayer.cs now uses it in place of Mathf.Abs checks. Build tail:
```
    6 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.02
```
Harness diff:
```diff
diff --git a/tools/TestRunner/Kit/OniAssert.cs b/tools/TestRunner/Kit/OniAssert.cs
index 67ecb8c..f791ae4 100644
--- a/tools/TestRunner/Kit/OniAssert.cs
+++ b/tools/TestRunner/Kit/OniAssert.cs
@@ -29,6 +29,13 @@ namespace Isochronous.TestKit
 				throw new OniAssertException(message + " (expected " + Show(expected) + ", got " + Show(actual) + ")");
 		}
 
+		/// <summary>A float within <paramref name="tolerance"/> of the expected value.</summary>
+		public void Near(float expected, float actual, float tolerance, string message)
+		{
+			if (Math.Abs(expected - actual) > tolerance)
+				throw new OniAssertException(message + " (expected " + Show(expected) + " within " + Show(tolerance) + ", got " + Show(actual) + ")");
+		}
+
 		public void NotEq<T>(T unexpected, T actual, string message)
 		{
 			if (EqualityComparer<T>.Default.Equals(unexpected, actual))
```
