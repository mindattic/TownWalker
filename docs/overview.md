# TownWalker

A standalone Unity 6 (6000.4.3f1) project about **walking towns crossing the surface**: physics-driven walker
rigs (a four-legged "cow" and a 3–6-legged spider town) and the different ways to steer one across the map. It
started as a traversal lab for GridGameGaiden (formerly named GridGameCaravan) and is now its own project;
Gaiden has no world map.

The premise: mankind lives on towns that walk on giant legs, because the surface is overrun. The party is one of
the ground teams. They disembark to fight monsters and bring back fuel and resources, and the town is their hub.

Every demo plays the **same loop** through the shared `Lab.Core` model:

> scan → choose a site → walk the town and/or send the ground team by bike → battle (placeholder) → haul fuel/ore home

That makes the demos comparable on feel, **time-to-battle** and **taps per decision**. Battles stay the game;
traversal must be a quick beat between them.

| Demo | Idea |
|---|---|
| Route Map | Fogged node graph (FTL / Slay the Spire); walk the town along roads or send the bike |
| Horizon Strip | Side view; the walker strides across parallax landscapes |
| Isometric Expanse | 2.5D tap-to-walk over hilly iso terrain; the four-legged walker turns in place, then strides |
| Spider Town | The same iso terrain walked by a frontless spider town on 3–6 insect legs, rigid-body spring-leg physics |
| 3D Low-Poly Walker | Procedural terrain and an IK-legged walker |
| Radar Sectors | Real-time hex fog grid |

## Scope

The complete product, every epic, feature and story, built or not, is in [SPEC.md](SPEC.md). The current finish
line, the traversal lab verdict (MS-78), is in [RELEASE.md](RELEASE.md); after it comes TownWalker 1.0 (MS-139), the
chosen traversal with fuel, stranding and a town hub.

## Build, run and check

```
powershell -File tools/build.ps1                       # Windows dev build → Build/Windows/TownWalker.exe
python tools/labcheck.py [demo ...]                    # plays each demo's loop via automation, screenshots → artifacts/labcheck
dotnet test Tests/Core.Tests                           # the engine-free core (world, town, routing, hex)
python tools/make_lab_icons.py                         # pixel icons (game-icons.net, CC BY 3.0)
```

Last passing lab check: 2026-12-25, commit `9808a30`, Windows development build, 64/64 checks for all six demos.

Headless (scripted testing, off by default): `.\run.ps1 -Headless` runs the installed Release copy (`<Release folder>\TownWalker`; add `-Redeploy` to build and deploy first) as the player with no window through the shared launcher (`..\Unity.Shared\tools\Start-Headless.ps1`: `--headless -batchmode -nographics`), waits for the `MINDATTIC_HEADLESS_READY` log line, and opens the first demo instead of waiting at the menu. Without `--headless` nothing changes.

Everything is code-built (`Assets/Lab/App/LabApp.cs` boots it). The walker is drawn from
scratch (`Assets/Lab/App/Walker/WalkerRig2D.cs`): a small 3D model projected side-on or isometric with Painter2D.
The owner's mood board is a style reference only.

## Capture

[MindAttic.Media.Capture](../../MindAttic.Media.Capture) auto-starts in Editor Play sessions and development
builds (not gated by `-capture`). Currently disabled project-wide: `"enabled": false` in
`Assets/StreamingAssets/capture.json`. Flip it to `true` (or remove the key) to re-enable.
