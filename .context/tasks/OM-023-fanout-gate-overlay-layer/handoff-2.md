# Handoff — OM-023-fanout-gate-overlay-layer

**Scope:** `mods/bitshifter/src/Bitshifter/Toolkit`, `mods/bitshifter/src/Bitshifter.Tests`
**Store:** `C:/dev/ONI-Mods-OM-023`
**Task scratch:** `C:/dev/ONI-Mods-OM-023/.context/tasks/OM-023-fanout-gate-overlay-layer/` — tracked, write-path exempt, never authoritative ([IF-1.C]).

You are reading this because a coordinator passed you its PATH. It is a file, it stays a file, and you can
re-read it after anything truncates your context. Nothing below was passed to you as a payload.

## 1. Task spec

Source: `.context/tasks/OM-023-fanout-gate-overlay-layer/units/02-implement.md`

```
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
```

## 2. What applies here

The next hop is `ks read`: read the pointer, not the file it sits in.

POINTERS, not contents — ids, one line each, and why each matched. Open what the task needs; the budget was
spent selecting these so yours can be spent reading them.

mods/bitshifter:domains/entities.md · reference
  The classes and Harmony patches of the Bitshifter mod (src/Bitshifter): entry point and compati…
  mods/bitshifter/.context/domains/entities.md · src/Bitshifter/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from domains/glossary.md
mods/bitshifter:domains/glossary.md · reference
  Glossary for the Bitshifter mod: abbreviations such as BAO and ONICPU, terms to avoid like Bit…
  mods/bitshifter/.context/domains/glossary.md · src/Bitshifter/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from domains/entities.md
mods/bitshifter:standards/code-style.md · reference
  C# code style for the Bitshifter mod: formatting, toolchain, imports, comments, Harmony patch a…
  mods/bitshifter/.context/standards/code-style.md · src/** → mods/bitshifter/src/Bitshifter.Tests · src/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from standards/error-handling.md · linked from standards/naming-conventions.md
mods/bitshifter:standards/error-handling.md · reference
  Error handling conventions for the Bitshifter mod: guarding Harmony patches and transpilers, tr…
  mods/bitshifter/.context/standards/error-handling.md · src/** → mods/bitshifter/src/Bitshifter.Tests · src/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from standards/code-style.md · linked from standards/naming-conventions.md
mods/bitshifter:standards/naming-conventions.md · reference
  Naming conventions for the Bitshifter mod: files, namespaces, variables, methods, strings and i…
  mods/bitshifter/.context/standards/naming-conventions.md · src/** → mods/bitshifter/src/Bitshifter.Tests · src/** → mods/bitshifter/src/Bitshifter/Toolkit · linked from standards/code-style.md · linked from standards/error-handling.md
blk-4ed03be05da6 · reference
  Other mods
  .context/testing/integration-testing.md#test-environment/other-mods · names mods/bitshifter/src/Bitshifter.Tests/Compatibility.cs → mods/bitshifter/src/Bitshifter.Tests
domains/game-updates.md · reference
  How ONI-Mods gets ready for an Oxygen Not Included update: where the new and previous game buil…
  .context/domains/game-updates.md · mods/** → mods/bitshifter/src/Bitshifter.Tests · mods/** → mods/bitshifter/src/Bitshifter/Toolkit
tags: this brief answered the path question only. A record about a subject rather than a place is reached by `--tag <term>`; the terms are listed by: ks tags --store C:/dev/ONI-Mods-OM-023

⚠ 1 record(s) in this node declare no coverage and no tags and name no source path, so a brief reaches them only when a target or a matched record cites them: mods/bitshifter:tags.md. Give them `applies_to` or tags through the write path.

**Report back, don't write.** You have no write path here — what follows goes back to the coordinator in your report, not into `.context/`. Once you have opened what this work needed: did anything above turn out not to apply once you opened it (nothing above, if nothing was shown)? Did anything that actually governs this work fail to appear here at all — the miss only you can see? Did any pointer's stated one-line reason not match what its record actually says (nothing above, if nothing was shown)?

## 3. Checkpoint contract

**No checkpoints.** The coordinator sized this work at zero deliberately: this unit owes no progress file, because its only deliverable is its report. Zero is a number that was chosen, not a flag that was forgotten.

Write no checkpoint file, and do not invent one under another name — a file this contract does not name is scratch that nothing will read.

Do the work to its end and report. If you cannot finish, your report is what survives this lane: say in it what is done, what is not, and what you would do next.

## 4. Read-beyond licence

This is a strong default, not a cage — read beyond it whenever the task needs it.
