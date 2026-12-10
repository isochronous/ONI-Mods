# Retrospectives

Newest first. Each entry is a `### ` block naming the task it came from, appended by the write
path — `learned:` on the change-set that produced the lesson, never a closing ceremony.


### OM-020: No Magic Fridges back in service on live U60
**Id:** blk-56c8d371727c

- **Avoid**: Treating a testing-branch fix as final: the store marked No Magic Fridges retired from the U60 testing build (762230), and the live release (766861) shipped without `CoolingOnly`. Also asked Jeremy for Workshop wording he had already sent in a message queued mid-turn; read queued messages before asking.
- **Repeat**: Retiring a mod only in the store, not deleting its code, made the revival a build-and-test check: one explore unit confirmed the revert in decompiled code and every patch target, and the 8 in-game tests passed unchanged (`Invoke-OniTests.ps1 -Mods NoMagicFridges`, 68 s).
- **Updated**: domains/game-updates.md (U60 section): the Fridges bullet now says the live release dropped the fix, the mod is back in service, and to check it again on each update.
### OM-021: Slicksters Aren't Special
**Id:** blk-02c274641a71

- **Avoid**: The first patch on `GravityComponents.IsLandableFakeFloor` gated on door cells only, and the review found falling Duplicants reach the same hover branch (MinionNavGrid's jet-suit hover layer), so they dropped through doors too; and a Slickster on a horizontal open airlock over ground ended inside the door cell. A patch on a method shared by every faller needs a test for each kind of faller it can see, Duplicants included. Separately, the manager ran `ks integrate --at .` because a unit report said the new mod had no node; a report's remark is not Jeremy's instruction.
- **Repeat**: Red-then-green on the tests: units disabled the patch and showed each behaviour test fail before the final green run (7/7, also 7/7 with Critters Fall Through Open Doors loaded). Answering a 'like Hatches' scope with the Hatch's own `FloorValidator.IsWalkableCell` instead of a blanket false.
- **Updated**: Nothing promoted: Jeremy plans to collapse the store to one node after this merges, which will rehome per-mod notes.


### OM-017 / OM-018: Smart Storage thresholds after load; Save Runner on Moono
**Id:** blk-2c4c83b8107c

- **Avoid**: Theorising from code before measuring: two rounds of code reading named the wrong cause (a power window on a locker that takes no power since U60, then the opposite spawn order), and only the logging-only build run in Jeremy's save on Moono settled it. For a bug in his save, build the logging probe and run it first. Also: minting a task id from the superproject's tasks/ alone collided with common/'s OM-016; the store spans common/, so read the highest id across both. And do not ask again before each test run once Jeremy has said go in a task: the runs waited through his absence.
- **Repeat**: A logging-only diagnostic as its own commit (reverted before the fix), with per-building sweeps at 2 s and 20 s that print ok/MISMATCH, turned 'feels wrong after load' into '11 of 16 lockers wrong, vanilla body ran at spawn' in one run. The round-trip test pair with a fix-off variant (Harmony.Unpatch behind a process marker) proved the test catches the bug and that the fix comes back in a reused game.
- **Updated**: testing/integration-testing.md: Launching with oni-moono (Save Runner has -Runtime; launch line no longer fixed at line 2), Reproducing a Report in a Save (-Runtime Moono, logging-probe workflow), new section Load-order bugs ([MyCmpGet] spawns the target first)


### 2026-11-18 session: Jumper Bridges saved links, two releases, unpublished marker
**Id:** blk-f40a55f5b7e6

- **Avoid**: Passing the /release-mods argument (comma-separated) straight to release_mods.py: it was read as one folder and refused as "not a mod repo". And reading a Workshop k_EResultNotLoggedOn as a sign-in problem: Steam was signed in but its client was disconnected (connection_log "Logged Off"); it only needed to go online.
- **Repeat**: For state carried by an object the game does not save (Jumper Bridges' BridgeEndNode), save it on the owning building ([Serialize] fields filled in [OnSerializing]) and hand it back when the node is recreated; prove it with TestKit SaveFile.Capture/Restore of both bridges rather than a whole-colony save. Retrying only the Workshop and Discord steps with a script that imports release.py kept the change note and description check identical to a full release.
- **Updated**: workflows/ci-cd.md (5. Release: names as separate arguments, unpublished/retired markers; Retry a Workshop update: real path, JPEG preview, import-release.py retry; Common Failures: k_EResultNotLoggedOn, unpublished, comma list); workflows/branching.md (Task Work: merge order, gitlink conflicts, squash vs merge commits); domains/tooling-friction.md (ks merge submodule refusal); mods/jumper-bridges/.context/domains/entities.md (saved links); mods/bitshifter/.context/domains/entities.md (one-lamp gate art)


### OM-015: Fast Wireless Automation+ second-load fix
**Id:** blk-d4b1d39342e6

- **Avoid**: Trusting a unit's claim about the harness: unit 02 said TestRunner cannot load a second save, and Jeremy had to point at FridgeThresholdsExtended's FreshSave round trip. Launching OniMoono.exe --game by hand outside the runner: it started Moono's window and the stock game through Steam (Steam asked Jeremy to approve the custom launch), with his full mod list; I then misdescribed the two windows as one game and twice said OniMoono processes were running from a stale listing. A test whose setup runs in a cleanup step passes vacuously, because the harness only notes cleanup errors (review M1).
- **Repeat**: Reproducing a second-load bug with a WriteSave / LoadAgain pair (FreshSave = true), asserting the setup in the test body plus a marker the reload checks, then proving the test with a fix-off run (patches commented out, Mod.cs restored from bytes in a finally): it failed with the exact NRE from Jeremy's Player-prev.log. Patching another Workshop mod by reflecting its method in OnAllModsLoaded (OM-011 pattern). Splitting submodule changes by the branch whose code they fix (the -Runtime fix on common's OM-014 branch, load capture on a branch from main's 5078e10).
- **Updated**: testing/integration-testing.md (new: Second-load bugs); domains/tooling-friction.md (brief duplication again); common/tools/TestRunner/.context/domains/entities.md (TestContext gains LoadErrors, separate change-set in the common store).


### OM-013: Bitshifter Fan-out Gate
**Id:** blk-7a0366dc2e90

- **Avoid**: Patching a shared vanilla side screen for one building leaks to every other target of that screen: the gate-only scroll wrap stayed on LogicBitSelectorSideScreen and would have reached Digital CPU's Reader/Writer while Bitshifter yields; review caught it, fixed with UnwrapRows. Also: the TestRunner -Filter value is split at a space on the Steam launch line, so "Bitshifter: Fan-out*" matched 0 tests; write ? for spaces ("Bitshifter:?Fan-out*"). And compare new art with vanilla buildings of the same footprint (Buffer/Filter 2 x 1 are 528 x 236, the gate's exact size) before calling it oversized: the Ribbon Writer was the wrong reference.
- **Repeat**: Reusing the vanilla bit selector through ILogicRibbonBitSelector plus one RefreshToggles postfix gave multi-select with no UI code; baked-colour art (one anim per lamp pattern) needs only Play(name); make_art.py's build_export pattern took the second artist export with no change to the panel's output.
- **Updated**: mods/bitshifter/.context/domains/entities.md (Key Code Paths: Toolkit folder, panel, gate, yield-aware wrap, art build, tests), landed earlier in this task


### OM-012: U60 readiness on the testing branch
**Id:** blk-b5506fc84692

- **Avoid**: Specifying a per-mod minimal loadout for a multi-mod smoke test: TestRunner reuses the game only for an identical loadout, so every suite relaunched the game until Jeremy pointed it out. Also reading a Player.log warning without the test running at that moment: unit 06 took Smooth Borders' fail-safe test warning ("DrawWorldBorder has changed") for a U60 break and a whole unit went to disproving it. And the first sweep relied on a build plus patch resolution; the second compile error in Ovagro's Overhead tests and the bool→BuildableState callback change in Upgrade Planner only showed once the first errors were fixed.
- **Repeat**: Running each mod's Harmony patch classes for real in a scratch .NET 8 host against the new DLLs, plus a decompile diff of every patched method against the frozen previous build (F:\ONI-Frozen\APP), found every real break before a launch. Splitting fixes into a ship-now lane (works on both builds; checked with a Cecil member-reference scan against the previous build) and a held lane stacked on it kept the live-build releases unblocked. Gating the test unit on a save-safety check first (before/after listing of all save folders) made an overnight unattended smoke test safe.
- **Updated**: domains/game-updates.md (new: build locations, breakage checks including the reference scan and log-reading rule, the two lanes, what U60 changed); testing/integration-testing.md "Smoke-testing many mods" (one -Mods call, one shared loadout); domains/tooling-friction.md (briefs filled with one duplicated block).


### OM-011: Fridge Thresholds Extended: thresholds for Freezer and Industrial Revolution fridges
**Id:** blk-ff9a0da9320e

- **Avoid**: Starting an in-game run without checking how the game is launched: Steam's launch options now go through oni-moono, which made the first approved run test nothing. Also giving Jeremy a guess as the cause twice (the food filter, then a fresh colony per test) before the code was read; both were wrong. The real cause, items stored by a test are never discovered and are dropped on load, came from reading TreeFilterable. Recurring friction, already in domains/tooling-friction.md: handoff briefs for a mod path repeat each sibling mod's copy of the shared standards sections.
- **Repeat**: Settling 'mod or environment?' by reading both mods' code before any run: the Freezer slider was a gap between two Workshop mods, not oni-moono. A vanilla Refrigerator next to the modded one as a control in the same test. Reading other mods' types only by reflection, bound in OnAllModsLoaded, with no foreign type in any patch signature, so the mod loads with any target missing.
- **Updated**: testing/integration-testing.md gains 'Launching with oni-moono' (the harness cannot start the game through Moono; Jeremy clears the launch options for a run) and 'Save round trips and undiscovered items' (discover a test's items before a reload, or filtered storage drops them).


### OM-010: Workshop review fixes in five mods
**Id:** blk-e0ae710e477a

- **Avoid**: Three of the four outside claims were only partly right and one described a different symptom (Salty Surf adds a tag, not an element; the missing string is in the Properties line), so checking each claim against the code first saved building the wrong fix. Two explore units never wrote their report files and an implement spec then pointed at one; a spec should name the report file and the manager should check it exists before citing it. A test that needs another Workshop mod (`ByHand.CancelledRebuild`) failed instead of skipping; every test that turns on All buildings must call `BuildingSettings.RequireBlueprints(t)`.
- **Repeat**: One explore unit per mod in parallel, then implement units that build only their own projects and never commit, with the manager committing once; no index or build-lock collisions across five mods. A review per change found real behaviour gaps (Sweep Zones cancel tagging every cancel, merges) that the user then decided in two questions. Running the Blueprints Expanded tests with `-Steam 3468585385` and a ';'-separated `-Filter` confirmed the skipped paths.
- **Updated**: entities.md in mods/upgrade-planner (highlight cache key), mods/vent-freeze-fix (watcher on every vent), mods/just-fall-already (log gate, critter lookup), mods/sweep-zones (player-cancel rule, six patches) and mods/salty-surf (hidden tag); root domains/tooling-friction.md.


### OM-009: reopen: shared ends, heavi-watt art, fixture clear
**Id:** blk-2d96fd4e2f71

- **Avoid**: A new test (`JointPlates.WireBridgeOnPlateEnd`) left a wire bridge on no object layer, and `FixtureArea.Clear` only cleared what `Grid.Objects` names, so the bridge leaked into `Power.LampOntoBridgeEnd` and failed it (circuit 21 vs 22). A test that changes which object holds a cell's layer slot can outlive the clear; the harness now sweeps buildings by placement cells and warns on survivors. One full run was also killed by Claude Code under system memory pressure (Discord and VS Code held ~14 GB); check free memory before a long in-game run.
- **Repeat**: On an unexplained failure in an untouched test, a read-only debug unit traced it from the run's Player.log (object counts per clear, missing cleanup lines) to the harness before any mod code changed; the fix went into the harness, not the test, and the rerun was 25/25 with a Duplicant-box suite included to cover the harness change.
- **Updated**: common `tools/TestRunner` `domains/entities.md` FixtureArea now states the placement-cell sweep, the kept previews and life support, and the survivor warning; mods/jumper-bridges `domains/entities.md` (BridgeEndNode art rule, Harmony patches, Business Rules) and `domains/glossary.md` (Joint plate) state shared ends and heavi-watt art.


### OM-009: Jumper Bridges heavy-watt joint plates
**Id:** blk-2c58c8c2a081

- **Avoid**: The task was framed as a long-span bridge with a solid middle; Jumper Bridges never changes a bridge's span, so the plate keeps its one vanilla solid cell and the real work was at the end cells. Read the mod's overview record (`blk-2d2edc3c3db1`) before writing an explore spec's questions, so the spec does not carry a wrong premise. Implement units also widened scope (tooltip rewording, self-written zh/ko/ru lines, an extra crash guard); a spec should say whether player-visible strings may change.
- **Repeat**: Explore and review units decompiled the vanilla methods (`ilspycmd -t <Type>` against the game's Assembly-CSharp.dll) and checked each patch against them; that caught the `BuildingDef.MarkArea` prefix that would have stripped the plate's footprint marks, a real pre-existing NullReferenceException in `IsValidTileLocation` on bridge end node cells, and a tooltip that overclaimed what may share a cell. Running the whole mod suite after a change to shared code (20/20 in one 40 s session) confirmed the wire bridges were untouched.
- **Updated**: mods/jumper-bridges `domains/entities.md` (BridgeKind, Harmony patches, Business Rules, Key Code Paths), `domains/glossary.md` (Joint plate), `overview.md` (What this is) now describe the plates as Power-kind jumper bridges with a solid centre; root `domains/tooling-friction.md` records the brief crowding by other mods' code-style sections.
