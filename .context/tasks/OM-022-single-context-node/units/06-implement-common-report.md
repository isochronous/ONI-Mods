# Unit 06 report: common store collapsed to one node

**Branch:** `OM-022-single-context-node` in `C:/dev/ONI-Mods/common`, cut from `origin/main` at `619dc5c`. It tracks `origin/main` as its upstream because of the `git switch -c` form. Nothing was pushed.
**Commit:** `eb29ec6520dc4b88b6dda509ea303ff6d75b54a3` `OM-022: one context node` (105 files, +1763 −2594), with the Co-Authored-By trailer.
**Engine:** ICON 3.2.0. **Scratch:** `C:\Users\thegr\.claude\jobs\73b6bf75\tmp\om22-common` holds `build.js` (the change-set generator, which reads `git show HEAD:` bytes), the `c*.json` change-sets, every plan and apply output, and the pre/post baselines.

## Step 0
- Before the switch, `git status` on common `main` said "nothing to commit, working tree clean".
- Ran `git fetch`, then `git switch -c OM-022-single-context-node origin/main`.
- Baselines, captured before C1:
  - `pre-check.json`: exit 0, 509 records, 8 nodes.
  - `pre-check-strict.txt`: exit 0.
  - `pre-sweep.json`: 28 findings.
  - `pre-coverage.txt`, `pre-map.json`, `pre-brief-tr.txt`.
- All counts were re-derived from branch bytes:
  - 51 distinct terms.
  - Exactly two gloss conflicts: `code-style` and `exception-handling`, split 3 against 3 as the design said.
  - The 18 standards hold 174 block ids.
  - G2 covers 97 files, not the design's 98 (see below).

## Change-sets

| # | Ops | Plan | Applied | New or changed paths |
|---|---|---|---|---|
| C1 | 1 × `create` `tags.md`, body of 51 `## term` blocks with no Id lines; the writer minted 51 ids. The `code-style` and `exception-handling` glosses use the design's reworded text. | exit 0. The only warnings were the expected "mints X, which shares a token with Y (0)" advisories. | y, exit 0. "narrative tags.md created; validated against 23 rule(s) … complete" | `.context/tags.md` |
| G2 | `git rm -r` of `tools/.context`, the 6 tool `.context/` folders and the 7 `tools/**/.gitattributes` | — | staged; committed with the rest | **97 files**: 90 `.context` files and 7 `.gitattributes`. All 7 `.gitattributes` held only ICON lines. |
| C2 | 4 × `create`: `standards/README.md`, `code-style.md`, `error-handling.md`, `naming-conventions.md` | exit 0 | y, exit 0. All four "created" | Each standard has one `## <Tool>` section per tool. The writer minted each section's id, and each section carries ``**Applies to:** `tools/<Tool>/**` ``. Old headings are demoted one level (fence-aware). The document level has tags only (`code-style` / `exception-handling` / `code-style`) and no `applies_to`. All 60 + 67 + 47 old block ids are present. The 6 "See also" domain links were turned into plain text ("the WorkshopUpload entities", and so on). |
| C3 ×6 | 3 × `create` per tool: `domains/<Tool>/{overview,entities,glossary}.md` | 6 × exit 0 | y, 6 × exit 0 | 18 files, for ModCheck, SaveRunner, TestRunner, StringsTemplate, WorkshopUpload and WorldgenDriver. Overviews get `tools/<Tool>/**` (StringsTemplate: `tools/Translations/StringsTemplate/**`). Entities selectors are prefixed (for example `tools/TestRunner/Kit/**/*.cs`). Document tags are kept, and `../standards/` became `../../standards/`. Git sees all 18 as renames. |
| C4 | `describe` + `section` "Where things are" + `section` "Tools" (`create_section`) on `overview.md` | exit 0. "Where things are updated; 2 lines removed, +2 added"; "Tools created; +19 lines" | y, exit 0 | `.context/overview.md` |
| C5 | 1 × `projects` add, 6 rows | exit 0. "6 pointer row(s) added" | y, exit 0 | `.context/projects.md`. The `tools` row is kept, as the design said. |
| C6 | `iconrc.json` `fields: {excludes: ["tools"]}`, with this reason: "OM-022, approved by Jeremy: common is one node; tools/** is governed by the store's one node through applies_to, so the scaffold walk must not propose tool nodes again" | exit 0. Protected; printed the `--confirm sha256:cfb95487…21c0` command | y, `--apply --confirm sha256:cfb95487ea5931b7340edc0e3be91ab3eb7eb319d1549b68a73037d80eb621c0`, exit 0 | `.context/iconrc.json`. It now holds `excludes: ["tools"]` and, added by the writer, `conformance_version: "2.0"`. |

No apply was refused.

## V2

1. **`ks check --store common --strict --baseline pre-check.json`:** exit 0. "28 checks · 18 ran · 0 block · 2 advise · 0 inform"; "31 files, 438 records, 1 node"; "baseline 0 new blocking findings introduced against this baseline · 0 standing blockers disregarded". Both advisories were already in the baseline:
   - `domains/tooling-friction.md` is orphaned;
   - `META.md` declares `scope: aggregator` but has the shape of a root.

   Re-run after the commit: same result, exit 0.
2. **Sweep:** 28 findings before, 32 after. There is no `witness.drift` and no `selector-matches-nothing`.
   - The 2 `tag-coverage` advisories from before are gone.
   - `coverage-statistics` inform went from 25 to 31: one "names the work it governs and makes no claim…" per unwitnessed record, covering 18 tool sections, 6 entities and 6 overviews.
   - `orphaned-documents` stayed at 1 (tooling-friction).
3. **`ks generated verify --store common`:** "every generated artifact matches the sources it is generated from (4 registered)", exit 0.
4. **`ks map --store common --json`:** `{"records":438,"reference":432,"lesson":6,"nodes":1,"files_read":31}`.
6. **`ks brief --store common --for …/tools/TestRunner/Harness.cs`:** exit 0, 16 candidates, matching the design's simulation:
   - `domains/TestRunner/{entities,overview,glossary}.md`;
   - the three TestRunner sections: `blk-ec0c86d568a6` (code-style#testrunner), `blk-1b2fec46174b` (error-handling#testrunner) and `blk-a3476ad49feb` (naming-conventions#testrunner), each matched by `tools/TestRunner/**`;
   - `standards/README.md` and the three standards documents;
   - the 6 lessons.

   No other tool's domain documents or sections appear. The only other tool name in the output is a lesson title.
8. **`ks tags --store common`:** 51 terms.
9. **`ks integrate --at common`** (plan only, not applied): "tools — excluded at this node or an ancestor", then "1 node(s) to write, in this order: .".
10. **File checks (common):**
    - `find . -name .context -type d` gives `./.context` only.
    - `git ls-files '*.gitattributes'` gives `.gitattributes` only.
    - `git diff --cached --name-only | grep -v '\.context/\|\.gitattributes$'` printed nothing.

## Deviations from the design and why

- **G2 is 97 files, not 98.**
  - *What:* the removal covers 97 files, against the design's 98.
  - *Why:* this count was re-derived from `619dc5c`. Each tool node holds 14 files and `tools/.context` holds 6, so 6 × 14 + 6 = 90, plus the 7 `.gitattributes`.
- **The tool overviews' "Where things are" changed.**
  - *What:* the `.gitattributes` bullet was dropped, because that file is removed in G2. The closing ".context/ documents of this node: [domains](domains/README.md) … [standards](standards/README.md)" line was replaced with: "The documents about <Tool> in this store: [entities](entities.md) and [glossary](glossary.md) beside this overview, and the `<Tool>` section of each of the [standards](../../standards/README.md)."
  - *Why:* the design's simulation only repointed these links. Kept as they were, the bullet and line would have described files that no longer exist.
- **C4 content.**
  - *What:* the new "Tools" section is the removed `tools/.context/overview.md` "What this is" paragraph (which tools call which) plus its tool bullets. Each of the 6 documented tools gets an overview link, and the `tools/.gitattributes` bullet and the child-node paragraph are dropped. "Where things are" now says "Each is described under Tools below." instead of "It is this node's one child node." The `.context/` line was rewritten for the one-node layout. The overview `description` was updated with `describe` to drop "its one child node".
  - *Why:* this keeps the content of the removed `tools/` overview. None of its block ids is cited by a durable record in either store (checked with `git grep`, excluding `tasks/`).
- **New `doc_id`s.**
  - *What:* the created documents got new `doc_id`s. Block ids are kept.
  - *Why:* `create` has no `doc_id` field, and `rename` only works within one node. None of the 42 old `doc_id`s is cited in either store outside `tasks/`.
- **Scaffold files dropped.**
  - *What:* the per-tool `domains/README.md` and `standards/README.md` indexes were dropped. Three of the domain READMEs carried document tags: ModCheck (`type-load-check, jit-check, game-update-compatibility`), SaveRunner (`mod-entry-point, harmony-patching, probe, game-launch`) and StringsTemplate (`translations, translation-template, mod-strings`).
  - *Why:* the design lists these READMEs as scaffold. The new `standards/README.md` is a short index tagged `code-style, exception-handling`, like the old READMEs.
- **The C6 write also stamped `conformance_version: "2.0"`.**
  - *What:* `iconrc.json` gained `conformance_version: "2.0"` alongside `excludes`.
  - *Why:* the writer adds it; the plan reported "excludes, conformance_version".
- **Not done (outside this unit):**
  - `META.md`'s stale `scope: aggregator` was already a baseline advisory, so I left it alone.
  - The PR and push were out of scope.
  - The pointer bump in ONI-Mods is a later step.

## ICON friction (report only; the coordinator records it)

1. **`ks brief --for <relative path>` resolves against the shell's cwd, not `--store`.**
   - *Invocation:* `ks brief --store C:/dev/ONI-Mods/common --for tools/TestRunner/Harness.cs`, run from the scratch directory.
   - *What it did:* refused with "these targets are inside no knowledge store … C:/Users/…/om22-common/tools/TestRunner/Harness.cs".
   - *Expected:* a relative `--for` resolves against the `--store` root.
   - *Done instead:* passed an absolute path.
2. **The protected iconrc write adds a field the change-set did not name.**
   - *Invocation:* C6, a change-set naming only `excludes`.
   - *What it did:* the plan said "iconrc.json — excludes, conformance_version", and the apply wrote `conformance_version: "2.0"` as well.
   - *Expected:* either the writer adds only the named fields, or the plan line says why it adds the extra one.
   - *Done instead:* accepted it, since the plan disclosed it.
3. **`ks tags --store common` showed "(no terms — nothing declared, nothing carried)" before the migration.**
   - *What:* the store's tags lived only in the 6 tool nodes, and `ks tags` read only the governing node.
   - *Expected:* nothing different; this is the documented "the listing only reaches this node" behaviour. It is noted only because it makes a multi-node store's vocabulary invisible from its root.

Packet brief feedback (§2 of handoff-6):
- *Applied:*
  - The tool-node pointers named what moved.
  - Lesson `blk-2fd7612e80b0` (whole-tool terms at document level): document tags were kept on each tool's overview, entities and glossary.
- *Not applicable:* the other 5 lessons are about tool features.
- *Missing:* nothing that governed this work.
- *Wrong reasons:* none.
