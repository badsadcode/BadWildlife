# BadWildlife

Game-ready animals from a recipe and a seed. Part of Bad Ideas Works, where bad ideas receive suspiciously serious engineering.

![Six animals in both styles](docs/images/animals.png)

Deer, fox, wolf, bear, boar and rabbit, each with:

- one mesh, one material and **no textures**; colours and soft shading live in the vertices
- a triangle budget you choose (150 to 12,000; the presets use 1,200 to 1,800)
- three levels of detail on one 31-bone skeleton
- looping idle, walk and run, with planted feet
- two styles: smooth *stylized* and faceted *low-poly*

The same recipe and seed always give the same animal. Another seed gives another individual; `Youth` turns it into a youngster.

| Running | Seeds 1–5 and a youngster | Levels of detail |
|---|---|---|
| ![Running](docs/images/run.png) | ![Individuals](docs/images/seeds.png) | ![Levels of detail](docs/images/lods.png) |

[Walking](docs/images/walk.png)

## App

```
dotnet run -c Release --project src/BadWildlife.App
```

![The editor](docs/images/app.png)

Pick an animal, move sliders, click a variation to breed the next batch from it, and press **Export GLB**. The lock beside a slider keeps that setting out of the variations.

## Command line

```
dotnet run -c Release --project src/BadWildlife.Cli -- export --species fox --seed 7 --out out
dotnet run -c Release --project src/BadWildlife.Cli -- export --species wolf --style lowpoly --budget 900 --variants 5 --out out
dotnet run -c Release --project src/BadWildlife.Cli -- export --recipe out/Fox.wildlife.json --out out
dotnet run -c Release --project src/BadWildlife.Cli -- sheet --view run --out run.png
```

An export writes one GLB per level of detail, a preview picture, and the `.wildlife.json` recipe that recreates the animal.

## Using the files

- Metres, +Y up, facing +Z, feet at the origin.
- Clips are `Idle-loop`, `Walk-loop` and `Run-loop`; Godot reads the ending and loops them.
- Clips play **in place**. Move the animal at the clip's `speed` (metres per second, in the animation's `extras`) and its feet will not slide.
- `--lods together` puts all three levels in one file. Viewers show them on top of each other: show one at a time, using the `maxDistance` in each mesh node's `extras`.

## How it works

`AnimalRecipe` → `Anatomy` (bones and legs) → `Flesh` (rounded cones melted into one distance field) → `Polygonizer` (dense surface) → `Simplifier` (down to the budget, minding colour and joints) → `Features` (ears, eyes, antlers, hooves…) → `Export`. `Motion` makes the clips by placing the feet and solving the legs.

A new four-legged animal is a new preset in [Species.cs](src/BadWildlife.Core/Species.cs).

## Tests

```
dotnet test -c Release
```

They take about a minute, and check budgets, closed surfaces, bone weights, repeatability, planted feet, smooth loops and the exported files.
