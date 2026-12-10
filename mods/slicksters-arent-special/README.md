# Slicksters Aren't Special

An [Oxygen Not Included](https://www.klei.com/games/oxygen-not-included) mod: a falling Slickster drops through doors the same way a Hatch does, instead of landing on top of an open Mechanical Airlock.

## What it does

| Door | Falling Hatch | Falling Slickster, unmodded | Falling Slickster, with the mod |
|------|---------------|-----------------------------|---------------------------------|
| Mechanical Airlock, open | drops through | lands on top | drops through |
| Pneumatic Door, open or closed | drops through | lands on top | drops through |
| Mechanical Airlock, closed | lands on top | lands on top | lands on top |
| Mechanical Airlock, open and horizontal, lying on tiles | lands on top | lands on top | lands on top |

Dead Slicksters drop through the same doors, as dead Hatches do. Duplicants are not affected. Where Slicksters float and stand is unchanged: the mod changes only where a fall ends. Gantries, launch pads, Liquid Pumping Stations and other buildings that act as floor keep catching Slicksters.

## How it works

Doors mark their top row as floor for critters, open or closed. While a critter falls, the game asks `GravityComponents.IsLandableFakeFloor` whether such a cell catches it. The answer is yes when the cell is valid floor for the critter (how walkers land) or when the cell above it is valid hover. Slicksters, the only critter that hovers, land through the hover check; Duplicants reach it too, through the hover layer their navigation has for jet suits. The hover check counts any floor below as support, so an open airlock or a pneumatic door catches a Slickster where a Hatch drops through.

A Harmony postfix on that method acts for Slicksters only. When the cell belongs to a door and is not solid, it replaces the answer with the walker's floor test for that cell, so a Slickster lands on a door cell exactly where a Hatch would. Closed airlocks are solid, so the game never asks. If a game update removes the method, the mod logs a warning and leaves the game unchanged.

Tested with Sgt_Imalas's [Critters fall through open doors](https://steamcommunity.com/sharedfiles/filedetails/?id=3816086407): falling Slicksters drop through the same doors with it installed.

## Installing

As a local mod:

1. Download `SlickstersArentSpecial-<version>.zip` from the [releases](https://github.com/isochronous/ONI-Mods/releases) (tags `slicksters-arent-special-v<version>`).
2. Extract it into a new folder named `SlickstersArentSpecial` inside the game's local mods folder, so that `mod.yaml` ends up directly inside it (create `local` if it does not exist):
   - Windows: `Documents\Klei\OxygenNotIncluded\mods\local\SlickstersArentSpecial`
   - Linux: `~/.config/unity3d/Klei/Oxygen Not Included/mods/local/SlickstersArentSpecial`
3. Enable it in the game's Mods menu and restart.

## Building

```
git clone --recurse-submodules https://github.com/isochronous/ONI-Mods.git
dotnet build ONI-Mods/mods/slicksters-arent-special/src/SlickstersArentSpecial -c Release
```

In-game tests: `pwsh common/tools/TestRunner/Invoke-OniTests.ps1 -Mods SlickstersArentSpecial`.
