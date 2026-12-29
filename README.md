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

Without Unity (.NET 10 SDK), for the modules that do not use the engine:

```bash
cd dotnet
dotnet test Cybertrap.Dotnet.slnx
```

`dotnet/` compiles the same `.cs` files as Unity: one project per engine-free assembly (`Core`, `Simulation`, `Content`) and the EditMode tests, except `NetworkMap/`, `Soc/`, `Theme/`, `UI/` and `Floors3D/`. It does not replace the Test Runner: the runtime and the NUnit version differ.

### Sonar coverage

The CI runs these tests with coverage and sends the analysis to SonarQube Cloud (`.github/workflows/dotnet-tests.yml`). What it costs:

- SonarQube Cloud's automatic analysis must stay off (it cannot import coverage).
- The CI uses secretless analysis: no token is stored, each run gets a short-lived one. It must be enabled in the SonarQube Cloud organization settings. A PR from a fork is tested but not analysed.
- Sonar sees only the C# that `dotnet/` compiles. `UI`, `Screens`, `App`, `DevTools`, `Sandbox` and the tests that need the engine are neither analysed nor counted, so the coverage percentage says nothing about them.
- A new engine-free module needs its own project in `dotnet/`, with the references of its `.asmdef`. `ProjectFilesTests` fails otherwise.

## Layout

```
Assets/_Project/     game code, data and scenes (see CONVENTIONS.md)
dotnet/              the engine-free modules and their tests, compiled outside Unity
docs/                GDD, architecture, mockups, decision records (published with GitHub Pages)
.github/             CI, contribution rules, templates
```

## Documentation

The `docs/` folder is published at <https://cybertrap-gc.github.io/Cybertrap/>:

- [`docs/GDD_CYBERTRAP.html`](https://cybertrap-gc.github.io/Cybertrap/GDD_CYBERTRAP.html): game design (French), the source of truth.
- [`docs/architecture/`](https://cybertrap-gc.github.io/Cybertrap/architecture/): how the code is organised.
- [`docs/mockups/`](https://cybertrap-gc.github.io/Cybertrap/mockups/): screens and art direction.
- [`docs/decisions/`](docs/decisions): one record per technical decision (`0000-template.md` to start a new one).
- [`docs/ASSET_REGISTRY.md`](docs/ASSET_REGISTRY.md): source and license of every asset in the repository.
- [`docs/ASSET_NEEDS.md`](docs/ASSET_NEEDS.md): the assets the game needs, the candidate packs for each, and the rejected ones.
- [`docs/ASSET_PIPELINE.md`](docs/ASSET_PIPELINE.md): formats, budgets, naming and Unity import of the assets.
- [`docs/ART_CHARTER.md`](docs/ART_CHARTER.md): the look of the game (colors, 3D, interface, host states).
- [`docs/ASSET_INVENTORY.md`](docs/ASSET_INVENTORY.md): the assets to make, their load and priority.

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
