---
tags: knowledge-store
applies_to:
  - ".context/**"
---

# 002 — Each knowledge store in ONI-Mods is one node, scoped by applies_to

**Status:** Accepted  
**Date:** 2026-12-22  
**Task:** OM-022

---

## Context

Until OM-022 the ONI-Mods store had a node at the root, one at `mods/` and one under each of 18 mods, and the common submodule's store had 8 more. The 17 mod nodes repeated one standards body plus one specifics block each, so a brief over a mod path returned up to 17 copies of the same block (friction entries OM-012, OM-015, OM-020, OM-021), and a mod added after the scaffold got no node at all. The root store cannot govern `common/**`: the engine's store climb stops at `common/.git`, so oni-mods-common is a store of its own. `ks integrate --at .` still proposes a node per mod after the collapse, because `ONI-Mods.sln` declares a solution folder per mod and `iconrc.json#excludes` does not filter solution-declared nodes; no setting makes a store declare itself one node.

## Decision

Each store has exactly one node: the ONI-Mods store at the repository root, and the oni-mods-common store at `common/`, which stays its own store. Mod and tool knowledge is scoped by `applies_to`, not by node: a mod's overview, entities and glossary live in `domains/<mod>/`, covered by `mods/<mod>/**` (overview) and by the mod's prefixed source selector (entities, glossary); each standard is one document with one `### <Mod> specifics` block per mod carrying `**Applies to:** mods/<mod>/**`. Common uses the same shape for its tools under `tools/<Tool>/**`. An `integrate` or `init` plan that proposes nodes under `mods/` or `tools/` is never applied.

## Consequences

A brief over a mod path returns that mod's documents, its specifics blocks and the shared standards once, and a new mod is covered by the shared standards from its first commit. The per-mod `projects.md` rosters are gone, so `ks members` finds a mod only by its folder row in root `projects.md`, not by its csproj name. Root `integrate` plans keep proposing per-mod nodes until the engine lets a store declare itself one node; each such plan has to be read and set aside. Knowledge about common's tools is written in the common store, never at root.
