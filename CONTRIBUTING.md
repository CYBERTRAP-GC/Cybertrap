# Contributing to CYBERTRAP

These rules apply to everyone, lead included.

## In short

1. A board task (`T020`) gives a branch, then a PR, then a review, then a **squash merge** into `main`.
2. Nobody pushes on `main`. Everything goes through a PR (enforced by the GitHub ruleset).
3. `main` compiles and stays playable at all times.

## Branches

Format: `<type>/<task>-<short-description>`

```
feat/T020-host-state-automaton
perf/T044-batch-host-updates
chore/ci-cache-library          (no board task)
```

- Types: `feat`, `fix`, `docs`, `refactor`, `perf`, `test`, `build`, `ci`, `chore`, `revert`.
- Lower case letters, digits, dashes (only the `T` of the task id is upper case). No accents or spaces.
- Short-lived branches (a few days), deleted after the merge.

## Commits

[Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/) format: `type(scope): description`

- **Types**: `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `build`, `ci`, `chore`, `revert`.
- **Scopes** (optional but recommended):

| Scope      | Covers                                     |
| ---------- | ------------------------------------------ |
| `core`     | clock, event bus, game state, commands     |
| `sim`      | IT model, propagation, actions, attacker   |
| `scenario` | acts, triggers, events                     |
| `eco`      | stock price, budget, score, end conditions |
| `floors`   | 3D Floors screen                           |
| `netmap`   | Network screen                             |
| `soc`      | SOC screen                                 |
| `crisis`   | crisis cell, communications                |
| `ui`       | navigation, menus, theme, accessibility    |
| `debrief`  | debriefing and results                     |
| `multi`    | team mode, networking, trainer tools       |
| `audio`    | sounds, music, cutscenes                   |
| `assets`   | art, models, UI assets, audio              |
| `data`     | data and content files                     |
| `ci`       | workflows, quality                         |
| `docs`     | documentation                              |
| `build`    | build, packages, project settings          |
| `deps`     | dependencies                               |

- **Description**: in English, imperative mood, lower case first letter, no trailing period, 72 characters max.
- Breaking change: `feat(core)!: change the game state format` with a `BREAKING CHANGE:` footer.
- **One commit = one logical change** (atomic) that compiles. No "wip", "fix" or "update".
- Examples:
  - `feat(sim): add the host state automaton`
  - `fix(netmap): correct the zoom on a VLAN detail`
  - `refactor(core): extract the simulation clock`

The CI checks the **PR title** and the **branch name**. Since we squash merge, the PR title becomes the commit on `main`, so it follows the same format. Intermediate commit messages are on the honor system.

## Pull requests

- **One PR = one topic.** Target: 1,000 changed lines at most, excluding `.meta`, scenes, prefabs and binary assets. The CI warns above 1,000 and fails above 2,500, unless the `size-approved` label is set (lead's decision, justified in the PR).
- Open the PR as a **draft** until it is ready, and fill in the template. Unity tests are skipped on drafts and start when you mark the PR as ready for review.
- Link the board task (`T020`) and the story (`US08`).
- Add a screenshot or GIF for any visible change.
- Scenes and prefabs: their YAML conflicts are painful. Warn before touching a shared scene, and prefer one scene per screen (additive loading).
- Update your branch with `main` before the review if there are conflicts.

## Reviews

- **1 human approval required.** The lead is requested as a reviewer on every PR automatically (`.github/CODEOWNERS`). For sensitive paths (`Core`, `Simulation`, `Multiplayer`, `.github`, `ProjectSettings`, `Packages`), their review is expected. This is a convention, not enforced by GitHub: the ruleset does not require code owner approval, so the lead's own PRs are not blocked.
- No self-approval. A new push dismisses the approval. Conversations must be resolved before the merge.
- **AI agents** (Copilot, Claude, etc.): they comment, do not block and do not count as an approval. The author answers or fixes their useful remarks. The human reviewer reads the diff and stays responsible for what they approve.
- Turnaround: first answer within 1 working day. Waiting PRs are mentioned at the daily (Monday to Thursday, 11:30).
- The reviewer checks: it answers the task, it is readable and modular, no magic number or hardcoded player text, tests for logic, no useless file (`.meta` present, nothing from `Library`).
- **AI-generated code** is the author's code. They read it, understand it and test it before pushing.

## Merge

- **Squash merge only**, title in Conventional Commits format, branch deleted afterwards.
- The author merges, once the PR is approved and the CI is green.

## CI

| When                  | What                                                                                     |
| --------------------- | ---------------------------------------------------------------------------------------- |
| On every PR           | title, branch name and size (re-checked when the title or labels change)                 |
| On every PR           | dotnet tests of the engine-free modules, with coverage and the Sonar analysis            |
| On every non-draft PR | Unity tests, on code changes only (if the license is available)                          |
| On `main`             | Windows build, published as an artifact; dotnet tests and Sonar analysis                 |

A red CI is not bypassed: fix it, or open a `ci:` PR if the CI itself is at fault.

## Public repo: never commit

Secrets, keys, passwords, Unity license files (`*.ulf`), paid or restrictively licensed assets (the repository is public: a license must allow redistribution).

## Definition of done

Each task has its own DoD on the board. In addition: the CI is green, the PR is approved and the task is updated on the board.
