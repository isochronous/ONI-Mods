## Task: OM-019
## Branch: OM-019-sweep-zones-pump-zones
## Objective: Sweep Zones Redux gets pump zones when ONI:RetroEdition (Workshop 3655492674, staticID RetrONI) is enabled: painted cells where liquid automatically gets that mod's "Pumping Tool" errand (SlurpPlacer) at the painted priority, next to the existing sweep and mop zones. Requested by a player; Jeremy asked for it 2026-12-06.
## Folder: .context/tasks/OM-019-sweep-zones-pump-zones/

## Phase State
- **Phase plan**: implementation → testing → completion
- **Completed**: (none)
- **Current**: implementation   (status: in progress)
- **Next**: testing
- **Branch**: OM-019-sweep-zones-pump-zones

## Decisions
- Detection: Retro Edition is present when the prefab "SlurpPlacer" exists (Assets.TryGetPrefab). No reference to its DLL; the placer is instantiated by tag like the vanilla MopPlacer.
- Pump zone cells: any non-solid cell (Retro's pump tool accepts any non-solid liquid cell, no floor and no 150 kg cap), so a zone can cover a pool's whole volume. Mop/sweep keep the floor rule.
- Placement mirrors Retro's SlurpTool.OnDragTool: not solid, ObjectLayer.MopPlacer (8) empty, liquid. Mop and pump placers share that layer; mop zones are applied first, so a cell in both gets a mop errand when it can be mopped and a pump errand otherwise.
- Without Retro Edition the pump modes are hidden and saved pump cells are kept untouched (re-enabling the mod brings them back).
- Pump zone tint: violet, lavender (0.80, 0.60, 1.00) at 1 to purple (0.50, 0.10, 0.90) at 9, yellow alert (1.00, 0.70, 1.00) (Jeremy, 2026-12-06).
- Dupery Fixed (3172734005) was subscribed with it; Retro Edition ships personalities.json, presumably needs it. Tests load both.

## Key Files
- mods/sweep-zones/src/SweepZones/ZoneStore.cs: pump cells, validity, placement
- mods/sweep-zones/src/SweepZones/SweepZoneTool.cs: two modes, colours, labels
- mods/sweep-zones/src/SweepZones/ModStrings.cs + translations/*.po, *.pot
- mods/sweep-zones/src/SweepZones.Tests/: pump zone test with -Steam 3655492674,3172734005
- Retro Edition decompile (scratchpad retro-src/OniRetroEdition.SlurpTool): SlurpTool, Slurpable, SlurpPlacerConfig

## Progress
- [x] Read Retro Edition's pump tool and Sweep Zones' mop zones
- [x] Implement pump zones
- [x] Strings and translations (zh, ko, ru; translations.py: 21/21, all checks passed)
- [x] In-game tests: with Retro Edition run-20261206-125450 19 pass / 1 skip (NoRetroEdition); without it run-20261206-125202 all pump-related pass
- [x] README, Workshop text, changelog Unreleased
- [x] Pre-existing test breakage fixed in the task: PriorityKeys sent Action.Plan3/Plan10, which U60 tools no longer read (DragTool.TryConsumePriorityKey uses Action.Priority1..10); ZonesSerialize now replays the type directory like a real save (the fixture's directory predates pumpCells)

## Open Questions / Blockers
- (none)

## Constraints
- Workshop/README style: short, player-facing; compatibility section names the other mod.
