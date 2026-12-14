# Unit 02 — implement: Fan-out Gate and Diagnostic Panel draw behind logic wires

## Objective
In the automation overlay, the Fan-out Gate and the Ribbon Diagnostic Panel draw in front of logic wires because their configs add `GameTags.OverlayInFrontOfConduits`. Jeremy wants both behind the wires like vanilla gates (`LogicGateBaseConfig` uses `GameTags.OverlayBehindConduits`). Root cause and evidence: units/01-explore-report.md (read it first).

## Scope
- IN: mods/bitshifter/src/Bitshifter/Toolkit/FanoutGateConfig.cs (line ~52 tag; class summary lines ~12-13 that say the values are the Writer's), mods/bitshifter/src/Bitshifter/Toolkit/RibbonDiagnosticPanelConfig.cs (line ~53 tag; its summary that says it sits in front). New in-game tests in mods/bitshifter/src/Bitshifter.Tests/ (FanoutGate.cs and DiagnosticPanel.cs or wherever fits the existing pattern): a Layer(0) prefab-tag check for each building (behind tag present, front tag absent, same as an AND gate) and a Layer(1) check that, with the Logic overlay open, the building's z is behind `Grid.GetLayerZ(Grid.SceneLayer.LogicWires)` and matches an AND gate, and that depth returns to normal after leaving the overlay. Reuse the overlay toggle/cleanup pattern in Compatibility.cs:78 / DiagnosticPanelLook.cs:78. Pace steps at game speed (no frames-apart build/destroy).
- OUT: Reader/Writer; the BAO bit-label side finding; version bump/changelog; running the in-game tests (Jeremy has not said go — do NOT launch the game); commits.
- Acceptance: `dotnet build ONI-Mods.sln -c Release -p:ModDeployFolder=none` succeeds from C:\dev\ONI-Mods-OM-023 (include the actual output tail). Report the exact test names and the `-Filter` glob that would run only the new tests.

## Context the packet does not carry
- Work only in the worktree C:\dev\ONI-Mods-OM-023 (branch OM-023-fanout-gate-overlay-layer). Never touch C:\dev\ONI-Mods.
- If the worktree's common/ submodule is not initialised, run `git submodule update --init` in the worktree.
- If the test harness lacks something a test needs, say so in the report — harness changes are welcome but name them; no workarounds in test code.
- Comments follow the mod's code-style standard (no hedging; say what it does).

## Report
- File: .context/tasks/OM-023-fanout-gate-overlay-layer/units/02-implement-report.md
- Must contain: files changed with a short diff summary, build output, the new test names and the filter glob, any harness gaps.
- Model tier: default
