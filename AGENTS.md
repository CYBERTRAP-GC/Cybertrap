# AGENTS.md

CYBERTRAP: a cyber-crisis management serious game, in Unity (C#).
Context and vision: `README.md`. Design: `docs/GDD_CYBERTRAP.html` (French). Detailed rules: `CONTRIBUTING.md` and `CONVENTIONS.md` (read them, do not copy them here).
Architecture: `docs/architecture/index.html`. Decisions already taken: `docs/decisions/`.

## Environment

- Unity version: Unity 6.3 LTS, patch `6000.3.30f1` (`ProjectSettings/ProjectVersion.txt`). Never change it in a feature PR.
- Render pipeline: URP (Universal Render Pipeline). Materials and shaders must be URP-compatible (URP Lit, URP Unlit, Shader Graph). Never add Built-in-only shaders or asset packs.
- EditMode tests from the command line:
  `"<path to Unity>" -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults TestResults/editmode.xml`
- PlayMode tests: same command with `-testPlatform PlayMode`.
- Without Unity, for the engine-free modules: `dotnet test Cybertrap.Dotnet.slnx` from `dotnet/`. It does not replace the EditMode run.

## Principles (from the GDD and the board)

- **Content is data, not code**: scenario, messages, alerts and balance live in data files.
- **No hardcoded player-facing text**: use a localization key.
- **Real time**: the simulation advances on the game clock, not on player input (GDD: "nothing waits for the player").

## Non-negotiable rules

- **No magic numbers.** Balance values in JSON files (`Data/Balance/`, ADR 0005), visual values in the theme (`UI/Theme/`), technical constants in a `Constants` class.
- **The simulation (`Core`, `Simulation`, `Economy`) never depends on the UI, the 3D or the network.** It stays plain, testable C#.
- In the simulation: game clock (not `Time.deltaTime`) and `SimRandom` (not `UnityEngine.Random`).
- Player actions go through serializable commands.
- No `GameObject` or `MonoBehaviour` per simulated host.
- Modular code: one assembly definition per module, short methods, one responsibility per class.
- Any logic code comes with EditMode tests using a fixed seed.
- **Every third-party asset has a line** in `docs/ASSET_REGISTRY.md` (path, pack, author, license, link, date): one line per pack folder if unmodified, one line per file if modified or made by the team, or one line for the folder of a kit (files that share the same source, author, license and change). Third-party packs go in `Assets/ThirdParty/<pack name>/` and only under a license that allows redistribution (the repo is public). No file without a source and a license.

## Do not touch

- `Library/`, `Temp/`, `Logs/`, `UserSettings/` (ignored by Git).
- `.meta` files: never delete or hand-edit them.
- `ProjectSettings/` and `Packages/`: only in a dedicated PR requested by the lead.
- No secret, key or license file (`*.ulf`) in the repo: it is public.

## Commits, branches, PRs

- Commits: `type(scope): description`, in English, imperative, lower case first letter, no trailing period. One commit = one atomic change.
- Branches: `type/T020-short-description`.
- Small PRs, a single topic, title in Conventional Commits format. 1,000 changed lines is the target, not a blocker: the CI warns above 1,000 and fails above 2,500 (CONTRIBUTING).
- Squash merge only. Never push on `main`.

## Before proposing a change

1. Read the board task (T020) and its Definition of Done.
2. Check that it compiles and the tests pass.
3. Check there is no magic number, no hardcoded text, no forbidden dependency between modules.
