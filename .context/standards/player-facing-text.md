---
doc_id: doc-2bdc33d77f08
description: "How the mods' player-facing text is written: Steam Workshop descriptions (what to include and drop, Compatibility, footer), CHANGELOG entries that become release and Steam change notes, no hedging or disclaimers, and Workshop preview images"
applies_to:
  - "mods/*/CHANGELOG.md"
  - "mods/*/README.md"
  - "mods/*/publish/**"
witness: none
---
# Player-facing text

Rules Jeremy set by rewriting drafts himself. Write the first draft at this length and level; if a sentence explains how something works rather than what it does for the player, cut it.

## No hedging
**Id:** blk-f27856f8da6a

No disclaimer or ass-covering language anywhere a player reads it: UI strings, READMEs, Workshop descriptions, changelogs. No "not the game itself", "unverified", "baselined on build ..." or similar clauses that exist to limit blame. Say what the feature does, and credit a source with its name and a link. Engineering caveats go in code comments or in the reply to Jeremy, not in the product.

## Workshop descriptions
**Id:** blk-97978a9393b2

The text is `mods/<name>/publish/workshop-description.txt`, in Steam BBCode. Short and player-facing.

- **Include**: one plain line saying what the mod does; what the player can change and the one consequence they need to know, in a casual voice; the defaults.
- **Drop**: how it works inside (patches, transpilers, algorithms); every range and default value; edge cases a player never meets; "new worlds only / remove any time" unless it matters for this mod; the DLC list (the Workshop tags already say which DLCs are supported). Even one clause of how-it-behaves is too much when the mod's name already says it.
- **Compatibility** section: real interactions with other mods, named, and the build number ("on build 744825 (U59) or newer").
- **Footer**, the same on every mod (Jeremy, 2026-12-22), each line its own paragraph:

  ```
  Made by a professional software developer with assistance from Claude Code. Comes with a no slop guarantee.

  Source and issue tracker: https://github.com/isochronous/ONI-Mods
  ```

  A mod may add a credit or thanks inside or after the first line (Vent Freeze Fix: "Claude Code (and Sgt_Imalas)"; Smooth Borders thanks 3GuB for the preview image); keep those. Add the translation line ("Translations done via artificial intelligence. Please submit corrections via GitHub issues.") only when the mod ships translations of its display strings.

Jeremy's own Smooth Borders description (2026-10-21) shows the length and voice:

> Makes map borders perfectly smooth.
>
> Also allows customizing the border thickness - if you for some reason want 16 tile thick walls, go nuts, but going beyond vanilla thickness may affect POI placement (they still get placed just not where they would be with vanilla settings). Different asteroid types have different default thicknesses, so you can customize each. Defaults for everything are vanilla.

## Changelog entries
**Id:** blk-a5d25f643d4a

`mods/<name>/CHANGELOG.md` entries become the GitHub release notes and the Steam change note, which are read at a glance; detail belongs in the README.

- New work goes under `## Unreleased`. The release script turns it into `## X.Y.Z - <date>`, adds the version line and turns `### Changed` into `[b]Changed[/b]`; only the wording needs care (`workflows/ci-cd.md` in the root node, section Release).
- A few short plain bullets in the player's words saying what changed, not how it works. Group related changes into one bullet; two or three bullets at most for a normal release.
- Art changes are one short line ("New tool cursor and tool icon"). When someone else made the art, credit them in that line ("New preview image by <name>"); ask who made it if the commits do not say.

Jeremy's rewrite of Upgrade Planner v0.4.0 (2026-10-15), replacing five long bullets on hover text, highlights and art:

```
- Made changes to how apply & close work. You can now close the dialog via the X button without exiting the tool. Applied settings stay applied until you apply new ones or hit one of the clear buttons.
- New tool cursor and tool icon
```

## Workshop preview images
**Id:** blk-ff2c53b3459a

The preview uploaded to the Workshop is a JPEG; only something a JPEG cannot do (an animated GIF) stays as it is. The zip's `preview.png`, shown in the game's mod list, stays PNG. The release script converts the staged preview to a quality-92 JPEG; a preview-only change uploads a JPEG with `WorkshopUpload update <id> --preview <jpg>`. Preview folders keep `final.jpg` next to `final.png`.
