# 0002. Architecture decisions D1 to D8

- **Date**: 2026-12-14
- **Status**: accepted. The balance part of D2 is superseded by 0005.
- **Deciders**: dev lead, confirmed by the team in the pull request
- **Board task**: T009 (story US05)

## Context

The architecture page (`docs/architecture/index.html`) proposes how the code is organised and lists eight open choices, D1 to D8, with their options and rough costs. This record keeps what was chosen and why. The options are not repeated here: see the page.

## Decision

| Id | Choice | Why |
| -- | ------ | --- |
| D1 | Core, Simulation, Scenario and Economy are engine-free from the first line of code (assemblies marked "No Engine References"). A `dotnet/` NUnit project that compiles the same files follows soon, target sprint 3. | Costs almost nothing now, keeps the second step open, and gives tests and Sonar coverage in CI without depending on a Unity licence. |
| D2 | Mixed data format: JSON for the IT model, CSV for tables, ScriptableObjects for balance, one central theme, one text table. | Readable diffs, and the Cyber Security group can edit its content in a spreadsheet. |
| D3 | UI Toolkit for list and text screens, uGUI or world space for overlays on the 3D view, after a one-day spike during the mock-ups (T010). | Style sheet for the theme and virtualised lists where they matter, familiar tools where they fit better. |
| D4 | Network: the multiplayer package or its transport used as a pipe, with our own messages for commands, events and snapshots, confirmed by a short test in T026. | There is no GameObject per host, so replicated objects fit badly. |
| D5 | Network map drawn in 2D world space with an orthographic camera. Prototype in T022. | Zoom and level of detail become camera moves. |
| D6 | One scene per screen, loaded on top of a boot scene. | Matches CONVENTIONS section 9 and avoids merge conflicts between people working on different screens. |
| D7 | Our own thin text wrapper over a CSV table, not the Unity Localization package. | A real translation may never happen after the project. The wrapper still keeps texts out of the code. |
| D8 | Dialogues are written in Ink. | With no artist, the team writes the dialogues itself, so ease for non-programmers matters less. Ink is the more complete tool and the boss scenes should feel alive. |

## Consequences

- A `dotnet/` test project task is added to the board for sprint 3. The `.gitignore` will need an exception for its project files.
- D3, D4, D5 and D6 are checked by the tasks named above (T010, T026, T022, T021). If a check fails, we write a new record that supersedes the line concerned.
- Dialogue choices go through commands like every other action, so Ink never changes the game directly. The tool is integrated in T069 (sprint 5). Check the licence of the Ink packages before adding them: the repository is public.
- The architecture page stays a living document. Changing a decision means a new record, not a silent edit here.
