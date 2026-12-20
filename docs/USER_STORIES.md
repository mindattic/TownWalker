---
codex: 1
project: TownWalker
code: GGC
layer: stories
status: living
updated: 2026-10-12
---
<!-- GENERATED from MindAttic.Tickets/data/Tickets.db by `tickets db render`. Do not edit: this file is rewritten from the database; change stories and tickets with the tickets CLI. -->

# TownWalker — User Stories
> ✅ done (shipped & tested) · 🟡 partial · ⬜ planned. Every ✅ cites the test.

## Priority backlog
_Nothing recorded yet._

## Tickets
> Permanent log of every change and fix — this repo's ticket system. Rows are append-only: never
> delete or reword one; only move its Status (open → closed / wont-do) and fill in Ref. Status is
> a word, not a glyph, so tickets don't count toward the story index. Keep this section last.

| ID | Date | Type | Status | Summary | Ref |
|---|---|---|---|---|---|
| GGC-T1 | 2026-10-12 | docs | closed | Start the permanent ticket log in USER_STORIES.md | — |
| GGC-T2 | 2026-10-14 | chore | closed | Move Tests/Core.Tests from xUnit to NUnit (swap xunit packages for NUnit + NUnit3TestAdapter, port the 6 LoopTests facts as-is) so the Lab core tests follow the workspace's NUnit standard and the other GGC test tickets land in one framework | 749002d |
| GGC-T3 | 2026-10-14 | chore | closed | NUnit tests for AStar and RouteGraph (Assets/Lab/Core/Routing.cs): AStar finds the cheapest path not just the first, returns [start] when start==goal, null when unreachable or when maxNodes is exhausted, skips infinite-cost edges; RouteGraph.Build keeps edges symmetric, caps each node at 'links' nearest, always links the nearest neighbour even beyond maxLen (so no isolated site), and node 0 is the start | 49e1a64 |
| GGC-T4 | 2026-10-14 | chore | open | NUnit tests for LabSession edge cases (Assets/Lab/Core/Town.cs): Scan with fuel < ScanCost returns 0 and spends nothing; WalkTo while stranded is a no-op; Tick returns true on the arrival frame and doesn't overshoot; Send returns null for null/cleared/out-of-bike-range sites and computes RoadFights=min(2,dist/11) and RideSeconds; EndBattle(false) gives no loot and still resets the phase/metric baselines; won fuel is capped at FuelMax; AverageTimeToBattle/AverageTapsToBattle are 0 with no battles | — |
| GGC-T5 | 2026-10-14 | chore | wont-do | NUnit tests for world generation (Assets/Lab/Core/World.cs WorldGen/World/Rng/Site): no two sites closer than minGap and none within 16 of Start, Danger always 1..5, each SiteKind gets its documented loot formula, Ids are 1..n, generation stops at the 5000 guard on a too-small map; Rng is deterministic and Range stays in [a,b); HeightAt stays in 0..1 and BiomeAt in 0..3; Site.Waves>=1 and HasBoss for Danger>=3 or Pass; V2.Normalized of zero is zero | portfolio reset: audit-generated test nice-to-have, outside the lab verdict milestone |
| GGC-T6 | 2026-10-14 | chore | wont-do | NUnit tests for Hex (Assets/Lab/Core/Routing.cs): Distance is symmetric and equals 1 for all six Neighbour(i) directions, FromPoint(Center(size)) round-trips across negative/positive q,r and lands in the right hex for points near cell edges (cube rounding fix-up), Key/FromKey round-trips across the -512..511 range, and Equals/GetHashCode agree | portfolio reset: audit-generated test nice-to-have, outside the lab verdict milestone |
| GGC-T7 | 2026-10-14 | chore | wont-do | Unity Test Framework (NUnit) EditMode tests for Lab.App pure math (Assets/Lab/App/Tween.cs, Walker/WalkerRig2D.cs): EaseOut/EaseInOut/Back hit 0 at t=0 and 1 at t=1 and EaseInOut is continuous at 0.5; WalkerRig2D's Ik keeps both bone lengths and falls back gracefully when the foot is out of reach; FootSnapshot/Step keep at least the planted feet grounded through a gait cycle - needs a Lab.App.Tests EditMode asmdef (none exists today) | portfolio reset: audit-generated test nice-to-have, outside the lab verdict milestone |
| GGC-T8 | 2026-10-15 | chore | closed | Remove duplicate command copies (/quickload, /quicksave) now centralized at the user level (~/.claude/commands) | M.FLOW-T14 |
| GGC-T9 | 2026-10-16 | chore | closed | install.ps1 adds this repo's 15 .prose/commands stubs for the shared global commands, so any LLM client finds them | mindattic-agent-standard/install.ps1 run 2026-10-16 |
| GGC-T10 | 2026-10-16 | chore | closed | Bug hunt: run an exhaustive /bughunt over the whole repo and fix every real bug found (each fix under its own fix ticket), then hunt again; close this only when a full pass finds nothing | 1bd97fa9ec717224ef4e287fe966e70a37ca8f8a |
| GGC-T11 | 2026-10-16 | chore | wont-do | Run the full unit test suite and fix every failure (each under its own fix ticket) until it passes; put the passing run in --ref. No test project: close this wont-do saying so | portfolio reset: generic re-run sweep |
| GGC-T12 | 2026-10-16 | chore | wont-do | Clean up code and docs: remove dead code, stale comments and outdated or duplicated docs, and simplify where behaviour doesn't change (/simplify); tests stay green | portfolio reset: generic cleanup sweep |
| GGC-T13 | 2026-10-16 | docs | wont-do | Bring README.md up to date with the code as it is now (what it is, setup, usage, commands, current state), following codex-standard/README-STYLE.md; README.htm regenerated if the repo has one | portfolio reset: generic README sweep; README current as of d081550 |
| GGC-T14 | 2026-10-16 | docs | closed | Update USER_STORIES.md | — |
| GGC-T15 | 2026-10-17 | feature | closed | Walker rig: per-leg terrain contact, flat stomping hooves, slow turn-in-place, and a chamfered hull base, so the isometric town reads as a heavy quadruped instead of developer art | manual play test, Isometric Expanse |
| GGC-T16 | 2026-10-18 | chore | closed | Add deploy.bat and project-owned /deploy, /run commands wrapping tools/deploy.ps1 so they run without a workflow ticket or pace-gate hold | — |
| GGC-T17 | 2026-10-19 | chore | closed | Back up the Walking Town Traversal Claude artifact into artifacts/ per HOUSE-LAW-12 | GridGameCaravan (7f8948b) |
| GGC-T18 | 2026-10-19 | feature | closed | Spider Town demo: the iso expanse walked by a radially symmetric spider town on 3-6 insect (/\) legs, rigid-body + spring-leg physics, a free gait with a static-stability check (tripod lurch, crawl, wave, alternating tripod), feet planting on every terrain step | — |
| GGC-T19 | 2026-10-19 | feature | closed | The cow walker's hull rides on simulated spring legs (rigid-body lift/roll/pitch) instead of a scripted bob/tilt, and in the iso expanse it turns in place to face its destination before it sets off | — |
| GGC-T20 | 2026-10-19 | chore | closed | Rename GridGameCaravan to TownWalker (owner 2026-10-19): it is now a standalone project, not GridGameGaiden's traversal lab. Product name, exe, deploy folder and shortcut, tools, docs and comments renamed; GitHub repo renamed; workflow repo key renamed; the owner renames the Windows folder. | — |
| GGC-T21 | 2026-10-19 | chore | wont-do | Convert tracked source files to LF line endings via .gitattributes, per HOUSE-LAW-13 (low priority) | — |
| GGC-T22 | 2026-10-20 | docs | closed | Publish TownWalker docs to GitHub Pages via the shared Agency DocFX pipeline: run adopt-docs-site.ps1 (README.md as home page, docs/*.md as articles, API reference only where the code builds in CI), enable Pages with build_type=workflow, set the repo homepage URL, retire tools/build-readme.ps1 and README.htm, confirm the docs Actions run is green and https://mindattic.github.io/TownWalker/ returns 200. Depends on MAT-T8. | — |
| GGC-T23 | 2026-10-20 | chore | closed | Update deploy.ps1 comment's sibling-repo reference from UnityEve to its new name Unity.Eve (Unity Fleet Rename) | deploy.ps1 comment text update |
| GGC-T24 | 2026-10-22 | docs | closed | Update USER_STORIES.md | — |
| GGC-T25 | 2026-10-24 | docs | closed | Update USER_STORIES.md | — |
| GGC-T26 | 2026-10-27 | fix | closed | Fix Desktop shortcut icon path: points at nonexistent C:\Apps\TownWalker\TownWalker.exe | tools/run.ps1@2e03be4 |
| GGC-T27 | 2026-10-27 | docs | closed | Update USER_STORIES.md | — |
| GGC-T28 | 2026-11-02 | docs | closed | Adopt MindAttic.Agency docs-site pipeline, publish README to GitHub Pages (HOUSE-LAW-14) | — |
| GGC-T29 | 2026-11-02 | fix | closed | Bughunt sweep, two passes: find and fix real bugs across tracked source (user request 2026-11-02) | — |
| GGC-T30 | 2026-11-02 | fix | closed | Command pointer in .agent/commands said a literal $source instead of its legacy path (install.ps1 escaping bug fixed in MAT-T84); point it at the real source, or the global command when the project copy is gone | — |
| GGC-T31 | 2026-11-02 | fix | closed | Fix the open items the 2026-11-02 bughunt left for decision (build.ps1 -Target Android, stale harness.py commands, track tools/point.png.meta, 3D drag not a tap) | — |
| GGC-T32 | 2026-11-06 | feature | closed | Adopt the shared off-by-default --headless launch mode (Unity.Shared) | f41e997 |
| GGC-T33 | 2026-11-10 | chore | closed | Crash recovery: commit the command-catalog sync (.agent/commands/*.md) and regenerated docs/USER_STORIES.md left uncommitted by the session crash | — |
| GGC-T34 | 2026-11-10 | chore | closed | Crash recovery: commit the command-catalog sync (.agent/commands/*.md) and regenerated docs/USER_STORIES.md left uncommitted by the session crash | — |
| GGC-T35 | 2026-11-10 | chore | closed | Crash recovery / fleet sync: commit the regenerated docs/USER_STORIES.md left uncommitted after other tickets closed elsewhere | — |
| GGC-T36 | 2026-11-10 | chore | closed | Adopt the shared docs-site pipeline: turn on GitHub Pages | — |
| GGC-T37 | 2026-11-17 | docs | closed | Update USER_STORIES.md | — |
| GGC-T38 | 2026-11-24 | fix | wont-do | Hunt the whole repo for real bugs with no time limit and fix every confirmed one | portfolio reset: open-ended bughunt (one done in db7d3aa) |
| GGC-T39 | 2026-11-24 | chore | closed | TownWalker uses the com.mindattic.media.capture Unity package | children done |
| GGC-T40 | 2026-11-24 | chore | closed | TownWalker: Packages/manifest.json (and lock file) point at com.mindattic.media.capture; README.md and tools/harness.py name MindAttic.Media.Capture; compiles | 1bd97fa |
| GGC-T41 | 2026-11-26 | feature | open | TownWalker: adopt (or confirm) the shared run menu over deploy-lib.ps1 Publish-Unity, run Redeploy, and confirm the Development (Debug) and Release Windows players land and start at R:\MindAttic\Apps\TownWalker\Debug and \Release; repoint anything in the repo still naming an old build path. Outcome: both players exist under R: and launch | — |
| GGC-T42 | 2026-11-27 | feature | open | Every demo plays the shared lab loop cleanly and the loop model is correct | — |
| GGC-T43 | 2026-11-27 | feature | open | The lab is deployed and its comparison handed to the owner to pick a traversal direction | — |
| GGC-T44 | 2026-11-27 | feature | open | labcheck passes for all six demos on the current build | — |
| GGC-T45 | 2026-11-27 | feature | open | The engine-free LabSession loop behaves correctly at its edges, pinned by NUnit tests | — |
| GGC-T46 | 2026-11-27 | feature | open | Debug and Release Windows players install through the shared run menu and launch | — |
| GGC-T47 | 2026-11-27 | feature | open | A written side-by-side comparison of all six demos with a recommendation, for the owner's pick | — |
| GGC-T48 | 2026-11-27 | chore | open | Build the Windows player and run python tools/labcheck.py for routemap, horizon, iso, spider, lowpoly3d and hex; look at the screenshots, file and fix a ticket per failing check until all six pass, and record the passing run in README | — |
| GGC-T49 | 2026-11-27 | docs | open | docs/COMPARISON.md: for each of the six demos (incl. Spider Town and the spring-leg cow since the 2026-10-10 comparison) time-to-battle, taps per decision, Windows frame time, labcheck screenshots and art/effort notes, ending with a recommended direction for the owner to sign off | — |
| GGC-T50 | 2026-11-27 | feature | wont-do | MS-78 check #2 (exists) fails: Release player on R: | portfolio reset: covered by the milestone's own tasks; the check passes when they are done (steward does not re-propose a declined check ticket) |
| GGC-T51 | 2026-11-29 | feature | closed | Replace the README-rendered GitHub Page with a marketing brochure (.github/brochure.json, shared Agency generator, MAT-T356) | 911f6c5 |
| GGC-T52 | 2026-11-29 | chore | open | COORDINATE: point TownWalker's references to GridGame.Unity (and GridGame.Studio, Assets/GridGame, the package id if changed) at the new Convergence names | — |
| GGC-T53 | 2026-11-29 | chore | closed | README.md becomes the standard short pointer to the repo's MindAttic docs wiki page; its full content moves to docs/overview.md, the wiki front page (MAT-T355) | — |
| GGC-T54 | 2026-11-30 | feature | closed | Towns walk on visible legs: a four-legged cow walker and a three-to-six-legged spider town, drawn and simulated from scratch | built: MAT-T385 spec |
| GGC-T55 | 2026-11-30 | feature | closed | A four-legged walking town with two-bone legs, planted hooves and spring-leg physics | built: MAT-T385 spec |
| GGC-T56 | 2026-11-30 | feature | closed | As a player, the town walks on four two-bone legs in a diagonal-pair gait with foot planting, bob and sway, drawn side-on or isometric with Painter2D | built: Assets/Lab/App/Walker/WalkerRig2D.cs |
| GGC-T57 | 2026-11-30 | feature | closed | As a player, each leg samples the terrain, hooves plant flat and the town turns gradually in place before striding | built: 5d97af5 (GGC-T15), 14abbef (GGC-T19) |
| GGC-T58 | 2026-11-30 | feature | closed | As a player, the hull rides on simulated spring legs with rigid-body lift, roll and pitch instead of a scripted bob | built: 14abbef (GGC-T19) |
| GGC-T59 | 2026-11-30 | feature | closed | A radially symmetric spider town on three to six insect legs | built: MAT-T385 spec |
| GGC-T60 | 2026-11-30 | feature | closed | As a player, a spider town on 3-6 legs walks the iso expanse with a static-stability-checked gait, feet planting on every terrain step | built: ffa6881 (GGC-T18) |
| GGC-T61 | 2026-11-30 | feature | closed | One engine-free loop every demo plays, so traversal styles compare like for like | built: MAT-T385 spec |
| GGC-T62 | 2026-11-30 | feature | closed | Scan, choose, walk or send, battle card and haul in pure C# | built: MAT-T385 spec |
| GGC-T63 | 2026-11-30 | feature | closed | As a player, I scan, pick a site, walk the town or send the team by bike, face a battle card and haul fuel home, the same in every demo | built: Assets/Lab/Core (Town.cs, World.cs), Tests/Core.Tests loop tests |
| GGC-T64 | 2026-11-30 | feature | closed | As a developer, A* routes over node graphs and hex grids with symmetric, capped route graphs and no isolated site | built: Assets/Lab/Core/Routing.cs, 49e1a64 (GGC-T3) |
| GGC-T65 | 2026-11-30 | feature | closed | Every demo reports time-to-battle and taps per decision | built: MAT-T385 spec |
| GGC-T66 | 2026-11-30 | feature | closed | As the owner, the lab menu scoreboard shows each demo time-to-battle and taps per decision | built: LabSession metrics, lab menu scoreboard (LabApp.cs) |
| GGC-T67 | 2026-11-30 | feature | closed | Six playable traversal styles behind one lab menu | built: MAT-T385 spec |
| GGC-T68 | 2026-11-30 | feature | closed | Route Map, Horizon Strip, Isometric Expanse, Spider Town, 3D Low-Poly Walker and Radar Sectors | built: MAT-T385 spec |
| GGC-T69 | 2026-11-30 | feature | closed | As a player, I walk the town along fogged node-graph roads or send the bike within its range ring | built: RouteMap demo (LabApp.cs) |
| GGC-T70 | 2026-11-30 | feature | closed | As a player, the walker strides across parallax side-view landscapes while I hold | built: Horizon demo |
| GGC-T71 | 2026-11-30 | feature | closed | As a player, I tap anywhere on hilly iso terrain and the town turns and walks there by A* | built: Iso demo, 14abbef |
| GGC-T72 | 2026-11-30 | feature | closed | As a player, an IK-legged walker climbs a procedural 3D terrain with a one-finger orbit that never counts as a tap | built: LowPoly3D demo, 64e926e (GGC-T31) |
| GGC-T73 | 2026-11-30 | feature | closed | As a player, the town walks a real-time hex fog grid toward the chosen hex and I can retarget anytime | built: Hex demo |
| GGC-T74 | 2026-11-30 | feature | closed | The lab checks itself and builds, deploys and runs from scripts | built: MAT-T385 spec |
| GGC-T75 | 2026-11-30 | feature | closed | An automation server, labcheck, builds and the shared run menu | built: MAT-T385 spec |
| GGC-T76 | 2026-11-30 | feature | closed | As a developer, labcheck plays each demo loop over the automation server and saves screenshots | built: LabAutomation.cs, tools/labcheck.py |
| GGC-T77 | 2026-11-30 | feature | closed | As a developer, tools/build.ps1 builds Windows and Android, and run.ps1 deploys to R: with a headless mode | built: 64e926e, 675cc2a, d081550, f41e997 |
| GGC-T78 | 2026-11-30 | feature | closed | As the owner, MindAttic.Media.Capture records sessions and the GitHub Page is the shared brochure | built: 1bd97fa (GGC-T40), 911f6c5 (GGC-T51) |
| GGC-T79 | 2026-11-30 | feature | closed | As the owner, five demos were timed and Isometric plus Route Map recommended (2026-10-10) | built: 237ee53 |
| GGC-T80 | 2026-11-30 | feature | open | Fuel makes every walk-or-send choice matter and running dry has a cost | — |
| GGC-T81 | 2026-11-30 | feature | open | Walking, scanning and bike sends spend fuel; hauls refill it | — |
| GGC-T82 | 2026-11-30 | feature | open | As a player, walking the town costs more fuel than sending the bike, scans cost fuel, and the route panel shows the cost before I commit | — |
| GGC-T83 | 2026-11-30 | feature | open | As a player, a won expedition hauls fuel and ore home, capped at the tank, and the gauge shows the change | — |
| GGC-T84 | 2026-11-30 | feature | open | An empty tank strands the town until the team recovers it | — |
| GGC-T85 | 2026-11-30 | feature | open | As a player, a town that runs dry stops walking and I can only send the team to a nearby site to bring fuel back | — |
| GGC-T86 | 2026-11-30 | feature | open | The recommended Isometric Expanse with a Route Map overview becomes the one game view, with the town as hub | — |
| GGC-T87 | 2026-11-30 | feature | open | Iso tap-to-walk is the main view and a one-tap Route Map overview plans long hops | — |
| GGC-T88 | 2026-11-30 | feature | open | As a player, the game opens in the Isometric Expanse with the cow walker, and the lab menu stays only as a developer option | — |
| GGC-T89 | 2026-11-30 | feature | open | As a player, one tap switches to a fogged Route Map of the same world to plan long walks, and one tap returns | — |
| GGC-T90 | 2026-11-30 | feature | open | Between expeditions the town is the hub the team returns to | — |
| GGC-T91 | 2026-11-30 | feature | open | As a player, after a haul the team boards the town and a one-hand hub screen shows fuel, ore and the next scan | — |
| GGC-T92 | 2026-11-30 | feature | open | A CC0 asset pass, Android build, docs current and the owner sign-off | — |
| GGC-T93 | 2026-11-30 | feature | open | As a player, terrain props and the town body use credited CC0 assets (Kenney, Quaternius) where the procedural look is too plain | — |
| GGC-T94 | 2026-11-30 | feature | open | As the owner, I play the 1.0 Release player and the Android build end to end and record the verdict, with the docs current | — |
| GGC-T95 | 2026-12-03 | fix | closed | Use the Release folder: one flat Release deploy, no C:\Apps or Debug/Release paths (MAT-T550) | db6d345 |
| GGC-T96 | 2026-12-03 | chore | open | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | — |
| GGC-T97 | 2026-12-03 | chore | closed | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | children done |
| GGC-T98 | 2026-12-03 | fix | wont-do | Use the Release folder: one flat Release deploy, no C:\Apps or Debug/Release paths (MAT-T550) | duplicate of GGC-T95 (db6d345) |
| GGC-T99 | 2026-12-17 | feature | closed | App icon in assets (icon.ico, icon.png, icon-1024.png), drawn by MindAttic.Agency shared/make-app-icon.ps1; part of MAT-T703 | 23eb7bc |
| GGC-T100 | 2026-12-17 | chore | closed | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | children done |
| GGC-T101 | 2026-12-17 | feature | open | Intake works as one: wire its features together and prove the epic's acceptance end to end | — |
| GGC-T102 | 2026-12-17 | feature | closed | Player icon set to Assets/icon-1024.png (Player Settings > Icon, every Standalone size), so the built game stops showing Unity's default icon; part of MAT-T703 | fa252a0 |
| GGC-T103 | 2026-12-17 | chore | closed | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | children done |
| GGC-T104 | 2026-12-18 | feature | closed | Tour flag (--tour) starts the attract tour (was -demo only), Esc quits, any key or tap hands back; run menu gets [3] Tour. Procedural SFX (the lab had no audio): button click, back, site select, radar scan, denied, town footsteps, settle, stranded alarm, bike rev, road/wave clash, boss hit, haul chime. | 178d760 |
| GGC-T105 | 2026-12-18 | chore | closed | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | children done |
| GGC-T106 | 2026-12-19 | fix | closed | TownWalker --tour shows a black screen for the whole 150 s tour (TourGroup run 20261218-221033): the tour must play the game visibly (part of MAT-T721) | 0d883b2 |
| GGC-T107 | 2026-12-19 | chore | closed | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | children done |
