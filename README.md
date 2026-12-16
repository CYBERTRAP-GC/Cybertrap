# CYBERTRAP

Serious game about cyber-crisis management. Alone or in a team of 2 to 5, players run the IT department of a fictional financial group (Orséa Capital) facing a ransomware attack while the stock price falls in real time.

Course project by the Game Tech team, with the Cyber Security group.
The full design is in [`docs/GDD_CYBERTRAP.html`](https://cybertrap-gc.github.io/Cybertrap/GDD_CYBERTRAP.html), which remains the source of truth for game design (it is in French).
How the code is organised: [architecture page](https://cybertrap-gc.github.io/Cybertrap/architecture/).

## Status

Pre-production. Planned milestones: vertical slice (S4), solo alpha (S8), beta (S12), delivery (S16).

## Requirements

- Unity **6.3 LTS**, patch `6000.3.30f1` (the one in `ProjectSettings/ProjectVersion.txt`), with the Windows and WebGL modules. Render pipeline: **URP** (Universal Render Pipeline). Why: [ADR 0001](docs/decisions/0001-unity-6-3-lts-and-urp.md).
- Git and [Git LFS](https://git-lfs.com). Run `git lfs install` **before** the first clone.

## Getting started

```bash
git lfs install
git clone https://github.com/CYBERTRAP-GC/Cybertrap.git
cd Cybertrap
```

Then open the folder with Unity Hub (the first open is slow: asset import).

## Tests

In Unity: _Window > General > Test Runner_ (EditMode and PlayMode).
From the command line:

```bash
"<path to Unity>" -batchmode -nographics -projectPath . \
  -runTests -testPlatform EditMode -testResults TestResults/editmode.xml
```

## Layout

```
Assets/_Project/     game code, data and scenes (see CONVENTIONS.md)
docs/                GDD, architecture, mockups, decision records (published with GitHub Pages)
.github/             CI, contribution rules, templates
```

## Documentation

The `docs/` folder is published at <https://cybertrap-gc.github.io/Cybertrap/>:

- [`docs/GDD_CYBERTRAP.html`](https://cybertrap-gc.github.io/Cybertrap/GDD_CYBERTRAP.html): game design (French), the source of truth.
- [`docs/architecture/`](https://cybertrap-gc.github.io/Cybertrap/architecture/): how the code is organised.
- [`docs/mockups/`](https://cybertrap-gc.github.io/Cybertrap/mockups/): screens and art direction.
- [`docs/decisions/`](docs/decisions): one record per technical decision (`0000-template.md` to start a new one).
- [`docs/ASSET_REGISTRY.md`](docs/ASSET_REGISTRY.md): source and license of every third-party asset.

## Prototype assets (T011, T012)

3D assets needed for the vertical slice (S4), with free candidate packs compared two by two (T012). Nothing is imported until a row is marked **Validated**.
The repository is public, so a license must allow redistribution (see [`CONTRIBUTING.md`](CONTRIBUTING.md)). Only packs under a CC0 license are listed (as announced on the pack page, not yet read by the team). Pack 2 differs in style from pack 1; the triangle budget was ignored for that search, but packs stay low poly, in an office theme, with flat or stylized textures (no sci-fi, no realistic textures).
Statuses: _To validate_ (a pack is proposed), _To model_ (nothing found, to build in Blender), _Placeholder_ (later, a simple shape for now).
Budgets from mockup V2 (workstation 500 triangles at most, employee 700, server rack 300) apply to the final assets, to check on each model.

| Asset                 | Priority  | Status      | Candidate packs (1 and 2 differ in style)                                                                                                                                                                                                                                                                                    | License |
| --------------------- | --------- | ----------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------- |
| Walls                 | Prototype | To validate | 1) [Kenney Building Kit](https://kenney-assets.itch.io/building-kit); 2) [Modular Office by Forsunka](https://forsunka.itch.io/modular-office-3d-set) (low poly office walls)                                                                                                                                                | CC0     |
| Floors                | Prototype | To validate | 1) Kenney Building Kit; 2) Modular Office by Forsunka (one floor type)                                                                                                                                                                                                                                                       | CC0     |
| Glass partitions      | Prototype | To validate | Kenney Building Kit (windows), partition to model; no second office pack found                                                                                                                                                                                                                                               | CC0     |
| Doors                 | Prototype | To validate | 1) Kenney Building Kit; 2) Modular Office by Forsunka (2 door types)                                                                                                                                                                                                                                                         | CC0     |
| Ceiling and lighting  | Later     | To validate | 1) [Simple Ceiling Lamp by Djsedj](https://opengameart.org/node/75900); 2) [Ceiling Lamp by NotionHD](https://opengameart.org/content/ceiling-lamp)                                                                                                                                                                          | CC0     |
| Stairs and elevator   | Later     | To validate | 1) Kenney Building Kit (stairs); 2) [Low-poly Stairs by Clint Bellanger](https://opengameart.org/content/low-poly-stairs) (no elevator found, to model if needed)                                                                                                                                                            | CC0     |
| Desks                 | Prototype | To validate | 1) [Kenney Furniture Kit](https://kenney.nl/assets/furniture-kit); 2) [Quaternius Furniture Low Poly](https://opengameart.org/content/furniture-low-poly)                                                                                                                                                                    | CC0     |
| Office chair          | Prototype | To validate | 1) Kenney Furniture Kit (check that a desk chair is included); 2) Quaternius Furniture Low Poly                                                                                                                                                                                                                              | CC0     |
| Workstation           | Prototype | To validate | 1) Kenney Furniture Kit (monitor, keyboard); 2) [Office Low Poly Pack by mreliptik](https://mreliptik.itch.io/office-low-poly-pack) (laptop, keyboard, mouse)                                                                                                                                                                | CC0     |
| Standalone monitor    | Later     | To validate | 1) Kenney Furniture Kit; 2) [Office Low Poly Pack by mreliptik](https://mreliptik.itch.io/office-low-poly-pack) (corner desktop, laptop; check for a monitor)                                                                                                                                                                | CC0     |
| Ambient props         | Later     | To validate | 1) [KayKit Furniture Bits](https://kaylousberg.itch.io/furniture-bits); 2) Office Low Poly Pack by mreliptik (printer, tablet, laptop)                                                                                                                                                                                       | CC0     |
| Meeting table         | Later     | To validate | 1) Kenney Furniture Kit; 2) KayKit Furniture Bits                                                                                                                                                                                                                                                                            | CC0     |
| Server rack           | Prototype | To model    | none found in an office theme (sci-fi packs rejected), to build in Blender with 3 variants                                                                                                                                                                                                                                   |         |
| Server room           | Prototype | To validate | Racks to model; floor: 1) Kenney Building Kit, 2) Modular Office by Forsunka                                                                                                                                                                                                                                                 | CC0     |
| Network gear          | Later     | Placeholder | none, box with ports to model                                                                                                                                                                                                                                                                                                |         |
| Generic employee      | Prototype | To validate | 1) [Kenney Blocky Characters](https://opengameart.org/content/blocky-characters) (blocky); 2) Quaternius Animated Characters Pack (flat-shaded low poly, [OpenGameArt collection](https://opengameart.org/content/all-cc0-uploader-quaternius); check for civilian or suit characters)                                       | CC0     |
| Employee animations   | Later     | To validate | 1) [Quaternius Universal Animation Library](https://quaternius.itch.io/universal-animation-library) (sitting, locomotion; humanoid rig); 2) [KayKit Character Animations](https://opengameart.org/content/kaykit-character-animations) (idle, walk, wave; for KayKit characters). Standing, worried and phone poses to check | CC0     |
| NPC portraits         | Later     | To validate | 1) [Kenney Modular Characters](https://kenney.nl/assets/modular-characters) (2D vector); 2) [Interfaces by cjdowner](https://www.github.com/cjdowner/interfaces) (illustrated avatars)                                                                                                                                       | CC0     |
| Host state colors (5) | Prototype | To model    | none, palette of mockup V2 (healthy `#8FB7D9`, suspect `#F0BE5A`, infected `#F2733A`, encrypted `#A3172B`, isolated `#8E7CE0`)                                                                                                                                                                                               |         |

## Contributing

Read [`CONTRIBUTING.md`](CONTRIBUTING.md) (branches, commits, PRs, reviews) and [`CONVENTIONS.md`](CONVENTIONS.md) (code, constants, UI).
AI assistants: see [`AGENTS.md`](AGENTS.md).

Quick reference:

- Branch: `type/T020-short-description` (the task id is the board task, `T` upper case).
- Commit and PR title: `type(scope): description`, in English.
- No push on `main`: one approval and a green CI are required, then squash merge.

## CI

| Workflow                | Duration                                      |
| ----------------------- | --------------------------------------------- |
| Windows build on `main` | _to be filled once the CI exists (task T032)_ |

## License

_To be decided by the team._ Without an explicit license, public code stays "all rights reserved".
