# Retrospectives

Newest first. Each entry is a `### ` block naming the task it came from, appended by the write
path — `learned:` on the change-set that produced the lesson, never a closing ceremony.


### OM-026: Bitshifter Any/All Detector
**Id:** blk-7341fc4db177

- **Avoid**: Promising Jeremy an art technique before checking the export: "pre-rotated frames in the texture" was proposed from the kanim listing alone, and unit 01 then found no room in 3GuB's 512x256 texture and no runtime API that picks a symbol's frame. Before proposing how art will be changed, measure the export (texture free space, frame cells) and check what the kanim runtime can select (anims and symbol overrides, never a frame index). Also: running `translations.py` with no mod argument regenerates every mod's .pot and leaves line-ending noise in unrelated mods; pass the mod name (`translations.py bitshifter`).
- **Repeat**: Turning a glyph through baked anims (the element matrix rotated against the building's orientation, one anim per mode × state × rotation) kept the artist's texture byte for byte and needed only Play(name) in code; the inferred rotation direction was confirmed by an orientation test that screenshots all four turns. Replacing a single unreadable glyph through make_art's REPAINT table (our PNG painted into the symbol's existing cells) left every other pixel of the export unchanged and needed no code change. Asking Jeremy the two semantic edge cases (unwired input, one port wired) before implementing avoided rework.
- **Updated**: domains/bitshifter/entities.md (detector, IPickedBits, baked anims, REPAINT, business rules), domains/bitshifter/overview.md, domains/bitshifter/glossary.md, standards/naming-conventions.md and standards/code-style.md Bitshifter blocks; stale Bitshifter records corrected first (version, PLib/strings, log line, toolkit kanims, Where things are); domains/tooling-friction.md (section writes drop Applies to).


### OM-022: one context node per store
**Id:** blk-e71ab89c7ef0

- **Avoid**: A migration plan built on a stale branch: the task branch was 30 commits behind main (53 `.context` files changed, including new mods docs), and only the design unit noticed. Run `ks merge origin/main` before any explore or design unit that inventories the store. Also: `ks write plan` passed copies that keep their `blk-` ids, but apply refuses them while the source exists (store-wide duplicate-id check runs only at apply). For any cross-node copy, stage the `git rm` of the source first and commit only after `ks check --strict` and `ks sweep` are clean. And `common/` cannot join the root store: the store climb stops at `common/.git`, so a submodule stays its own store.
- **Repeat**: Simulate the end state before writing: the design unit built both target layouts in throwaway clones outside the repo and ran `ks check --strict`, `ks map` and live briefs over them, which found the duplicate-id refusal and the per-tool section shape before anything was applied. Id-level accounting in review (every old `blk-` id either carried or in a named dropped class) made 'nothing lost' a checked claim instead of a hope.
- **Updated**: decisions/002 (one node per store; never apply an integrate/init plan proposing nodes under mods/ or tools/), overview.md (one-node layout, Mods section), standards/* (one body plus per-mod specifics), domains/<mod>/*, projects.md, domains/tooling-friction.md (OM-022 units 01, 03, 05, 06, 07, 09 entries); in common: tags.md, standards/*, domains/<Tool>/*, overview.md, projects.md, iconrc excludes, META scope.


### OM-023: Fan-out Gate and Diagnostic Panel draw behind logic wires
**Id:** blk-6644b2fc268f

- **Avoid**: Copying a vanilla building config wholesale (the Fan-out Gate took the Ribbon Writer's) copies its overlay tag too: `OverlayInFrontOfConduits` put a gate in front of the wires, and the report blamed Better Automation Overlay, which touches no depth. Check `OverlayBehindConduits`/`OverlayInFrontOfConduits` against the vanilla building the new one acts like, not the one it was copied from. Also: a TestRunner `-Filter` with spaces matches nothing and the run ends 0 of 0 (exit 1); write a space as `?`.
- **Repeat**: Decompiling the suspected third-party mod before touching our code cleared it in one explore unit. Red-then-green by reverting the one tag for a single filtered run (z -13.7 vs wires -13.5) proved the new depth tests discriminate. A separate git worktree kept another task's uncommitted tree untouched.
- **Updated**: mods/bitshifter domains/entities.md Business Rules (overlay tags of the toolkit buildings); common/tools/TestRunner domains/entities.md and standards/naming-conventions.md (OniAssert.Near)


### OM-025: Sweep Zones supports Forbid Items
**Id:** blk-63fe9d954fee

- **Avoid**: Rewriting files with a Python io.open(..., newline='') round trip turned the CRLF working copies of CHANGELOG.md, README.md and workshop-description.txt into LF (git normalised it, but the files churned); read with newline='' too, or use the Edit tool. The review also found that the Workshop writing style and changelog style the spec told it to check against are not in the store, only in the manager's own memory, so a unit cannot reach them.
- **Repeat**: Decompiling the other mod before proposing anything found the exact loop (Forbid Items cancels a sweep only when its tag goes on, so the zone re-marked the item every pass) and turned "add support" into a three-line change Jeremy could approve in one reply. In the tests, pressing the other mod's own Forbid and Reclaim through reflection on its component exercised its real tag and CancelClearing; a with-mod and a without-mod test, each skipping in the other loadout, copied the Pumping.cs pattern and needed one filter for both runs.
- **Updated**: mods/sweep-zones:domains/entities.md (Overview, ZoneStore, SweepZoneTool, Business Rules, Key Code Paths: Forbid Items, plus the pump zones the record had missed since 1.7.0); domains/tooling-friction.md (brief budget spent on per-node copies)


### OM-024: rail capacity exceeded on a vanilla rail: Visual Fixes and Tweaks' refinery storage
**Id:** blk-cf8ee802e81e

- **Avoid**: Theorising before reproducing: unit 01 ranked an upstream high-pressure source first, which Jeremy ruled out in one sentence (a 10-tile rail fed by one loader). I also told Jeremy another mod patched Storage.Store when the _Patch1 frames were our own probe's; check whose patch a frame is before naming a culprit. And at the end I ran green, red, then a third green for a stopgap carrying a fix already proven in two colony runs: Jeremy stopped it as overkill.
- **Repeat**: A probe mod that logs object ids at Storage.Store, Pickupable.TryAbsorb and the rail's add/remove, run on the player's own save with -With/-Without, found a cause no code reading would have (one object with two holders). Before proposing a change to another author's code, an explore unit established why each argument was there (history, the author's other call sites, the game's own idiom) and the side effects; it turned up the save-duplication and Piped Everything cases. Swapping in a patched Workshop mod through a new mods\local folder plus -Without left the Steam folder untouched.
- **Updated**: Created mods:domains/game-storage.md (one holder per object; block_events on a fresh object; the symptoms). Added common/tools/SaveRunner:domains/entities.md section 'Runs on a player's own colony' (.live symlink, Moono launcher takeover, patched-build swap, the game logs nothing for a double-held item). Tooling-friction entry for the unrelated briefs.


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
