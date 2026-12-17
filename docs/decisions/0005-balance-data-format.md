# 0005. Balance data in JSON for the engine-free modules

- **Date**: 2026-12-16
- **Status**: accepted
- **Deciders**: dev lead
- **Board task**: T304 (story US05)

## Context

Decision D2 (record 0002) put balance values in ScriptableObjects. It was taken before the first balance value existed. Framing T017 (game clock) showed a conflict with D1 in the same record:

- `Core`, `Simulation`, `Scenario` and `Economy` are engine-free (`noEngineReferences`). A ScriptableObject is a `UnityEngine` type, so none of them can read one.
- The clock, the propagation, the economy and the end conditions all take tuned values (steps per second, speeds, probabilities, the defeat threshold). They are all in these modules.
- The `dotnet/` test project of D1 compiles the same files without Unity. It cannot load a ScriptableObject either, so any logic that needs balance would stay untested there.
- Every ScriptableObject needs a plain C# twin so the engine-free code can read it, plus a conversion between the two, kept in step by hand. That is the cost of option 1 below, paid for every balance domain.

The decision has to be taken before the first balance file is written (T017 is the first), otherwise it means a migration. T034 (propagation) and T039 (economy) will add more.

## Options considered

1. **ScriptableObject twins.** Designers edit in the Inspector. Each domain needs a plain type, a ScriptableObject and a converter. Diffs of `.asset` files are hard to read. Partners need Unity. Unusable from `dotnet/`.
2. **JSON, validated by `Content`.** The same format as the IT model (record 0004): readable diffs, editable in any text editor, readable from plain .NET. The loader and validator are ours, but the machinery is written once and each domain adds a small mapping. Designers lose the Inspector.
3. **Hybrid.** JSON for the engine-free modules and ScriptableObjects for the rest. This is option 2, since the rest (UI theme, audio) is not balance.

## Decision

| Topic | Choice |
| ----- | ------ |
| Format | Balance of the engine-free modules is JSON in `Assets/_Project/Data/Balance/`, read with Newtonsoft by `Content` only, like the IT model. |
| Granularity | One file per domain (`clock.json`, `propagation.json`, `economy.json`...), each with a `schemaVersion`, like the IT model file. |
| Where the types live | The immutable settings types (`ClockSettings`...) are in `Cybertrap.Core`, because `Content` references only `Core` and must build them. Their constructor checks the values and throws on an invalid one. The JSON objects, the reading and the file-level checks are in `Cybertrap.Content`. |
| Who reads the file | Only the session or the boot code calls the loader, then passes the settings to the module that needs them. A module never reads a file and never holds a default value of its own. |
| Checks | At load time and in a test over the real files: unknown key (a typo must fail, not be ignored), missing key, wrong type, value out of range, unknown `schemaVersion`. |
| Naming | A key carries its unit (`stepsPerGameSecond`, `durationGameSeconds`, `thresholdPercent`), so a value is never read in the wrong unit. |
| Overrides | A base file can be completed by optional overlay files with the same shape, keeping only the keys they change. Overlays apply in a fixed order. An overlay can only change a key the base file has, and an array is replaced as a whole. This is the mechanism for difficulty levels (US57) and for scenario variables (US56). Which overlays exist and where they live is settled by those stories, but the loader must be written for it from the first file. |
| ScriptableObjects | Still allowed for Unity-side data that no engine-free module reads (UI theme, audio, prefab references). Never for balance, and never for game state. |

## Consequences

- D2 of record 0002 changes only for balance. The rest of D2 stays: JSON for the IT model, CSV for tables, one theme, one text table. The status of record 0002 points here.
- `AGENTS.md`, `CONVENTIONS.md` (sections 1, 4 and 9) and the architecture page ("Where data lives", the data box and D2) are updated in the same pull request.
- T017 does not need a `Cybertrap.App` module or a ScriptableObject any more: it brings `clock.json`, `ClockSettings` in `Core` and a small reader in `Content`. T034 and T039 follow the same pattern.
- Designers edit balance in a text editor, not in the Inspector. The loader reports the file, the key and the allowed range, so a bad value is easy to find. Nothing is lost for the team: nobody had made a ScriptableObject yet.
- Unity imports `.json` as a text asset, so the files ship in the build and work in WebGL, like the IT model.
- The `dotnet/` test project (D1) can load the real balance files and test the logic with them.
- The loader gets a small generic part (read, check unknown keys, merge overlays) written once in T017, so a new domain is a settings type and a mapping, not a new loader. If it grows too heavy, we write a new record.
- To revisit when US57 and US56 are framed: the overlay layout, and whether a player-visible difficulty choice needs more than overlays.
- The team is told when the pull request is opened (CONVENTIONS section 9).
