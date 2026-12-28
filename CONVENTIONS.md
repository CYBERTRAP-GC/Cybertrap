# Code conventions

## 1. Project structure

```
Assets/_Project/
  Core/          clock, event bus, game state, commands, step loop
  Simulation/    IT model, propagation, actions, attacker
  Scenario/      acts, triggers, events
  Economy/       stock price, budget, score, end conditions
  Content/       loading and checking of data files, text table
  Session/       game session (local), recorder, save and load
  Multiplayer/   network transport and network session (team mode)
  App/           boot scene, wiring, settings
  DevTools/      developer overlay (Editor and development builds only)
  Screens/
    Floors3D/  NetworkMap/  Soc/  CrisisCell/  Debrief/
  UI/            shared components, theme, navigation (Editor/: editor-only tools, such as the palette texture builder)
  Sandbox/       throwaway dev scenes and tools (style tests...), never referenced by another module; removed once their task is closed
  Audio/
  Data/          content files (JSON, CSV) and Unity-side assets
    Balance/     balance values (JSON, one file per domain)
    Scenario/    acts, messages, alerts, logs
    Localization/ game texts
    Screens/     the screen table (ADR 0010)
  Tests/
    EditMode/    PlayMode/
```

Assets produced by the team go in `Assets/_Art/<type>/`, third-party packs in `Assets/ThirdParty/<pack name>/` (both outside `_Project`, so excluded from Sonar). `<type>` is `3D`, `2D`, `Icons` or `Sound`; third-party packs are filed by pack, not by type. Source files (`.blend`, SVG, audio projects) go in `Art/Source/<type>/` at the repository root, outside `Assets/`. Formats, budgets and import settings: [`docs/ASSET_PIPELINE.md`](docs/ASSET_PIPELINE.md). Sources and licenses: [`docs/ASSET_REGISTRY.md`](docs/ASSET_REGISTRY.md).

## 2. Architecture

- **One assembly definition (`.asmdef`) per module**: `Cybertrap.Core`, `Cybertrap.Simulation`, etc. It enforces modularity and speeds up compilation.
- **Dependency direction**: `App` depends on everything. `Screens` depend on `UI`, `Core` and the session interface only. `Session` and `Multiplayer` depend on `Simulation`, `Scenario`, `Economy` and `Content`, which depend on `Core`. **Never the reverse**: the simulation knows neither the UI nor the 3D. The full picture, with diagrams and the open decisions, is on the [architecture page](https://cybertrap-gc.github.io/Cybertrap/architecture/).
- **The simulation is plain C#**, testable without a scene. Screens are views of the game state. This makes team mode realistic.
- **Player actions are commands** (`ICommand`), serializable, run through a command bus. A single path then applies the action, logs it (decision registry, debrief replay) and synchronizes it over the network.
- **Time**: the simulation uses the game clock (pausable and accelerable), never `Time.deltaTime` directly.
- **Randomness**: a seeded generator (`SimRandom`) fed by the game seed, never `UnityEngine.Random` in the simulation. Same seed, same game.
- **Events**: systems talk through the event bus, not through direct references between modules.

### Assembly definitions

Each module folder holds one `.asmdef` named after its assembly (`Assets/_Project/Core/Cybertrap.Core.asmdef`). Copy an existing one to start a new module, then:

- `rootNamespace` is the assembly name, `autoReferenced` is `false`.
- `noEngineReferences` is `true` for `Core`, `Simulation`, `Scenario`, `Economy`, `Content` and `Session`. `Content` reads JSON with `Newtonsoft.Json.dll` (`overrideReferences` and `precompiledReferences`), only there.
- A module references only what the table allows. Screens reference `Core` and `UI` only.

| Assembly | May reference |
| -------- | ------------- |
| `Cybertrap.Core` | nothing |
| `Cybertrap.Simulation`, `Scenario`, `Economy`, `Content`, `UI` | `Core` |
| `Cybertrap.Screens.*`, `Cybertrap.UI.Editor`, `Cybertrap.Sandbox.*` | `Core`, `UI` |
| `Cybertrap.Screens.*.Editor` | `Core`, `UI`, its own screen |
| `Cybertrap.Session` | `Core`, `Simulation`, `Scenario`, `Economy`, `Content` |
| `Cybertrap.Multiplayer` | the same, `Session`, and Netcode for GameObjects |
| `Cybertrap.DevTools` | `Core`, `Simulation`, `Content` |
| `Cybertrap.App`, tests | anything |

`Cybertrap.DevTools` holds the developer overlay (clock controls for now). Its `defineConstraints` is `UNITY_EDITOR || DEVELOPMENT_BUILD`, so a release build does not compile it, and **no other module may reference it**: the overlay finds what it shows by itself. It is not player UI, so it does not use the theme or the text table.

`AsmdefRulesTests` (EditMode) reads the `.asmdef` files and fails on a wrong reference, on a missing `noEngineReferences`, on a module missing from its table, or on anything referencing `DevTools`. A new module is added to the table above and to that test in the same PR. An assembly with no script yet makes Unity print a warning until its first file arrives.

An engine-free module also gets a project in `dotnet/`, with the same name and references, listed in `dotnet/Cybertrap.Dotnet.slnx`. That is what runs its tests without Unity and what Sonar analyses (D1).

## 3. C# style

- Types, methods, properties, constants: `PascalCase`. Parameters and locals: `camelCase`. Private fields: `_camelCase`. Interfaces: `IPascalCase`.
- Fields exposed to the inspector: `[SerializeField] private`, never `public`.
- One file = one main type, file name identical to the type.
- Namespace = assembly (`Cybertrap.Simulation.Propagation`).
- Short methods, one responsibility. No catch-all "manager" class.
- Comments: the **why**, not the what. Code and identifiers are in English, game texts in French (see §6).
- No `Find`, `FindObjectOfType` or `GetComponent` in a loop or an `Update`.

## 4. Constants and values: zero magic numbers

Each literal value has a place depending on its nature:

| Nature                          | Where                                                      | Example                                                                  |
| ------------------------------- | ---------------------------------------------------------- | ------------------------------------------------------------------------ |
| Technical constant, never tuned | `const` or `static readonly` in a module `Constants` class | buffer size, channel name                                                |
| Balance or gameplay value       | JSON file in `Data/Balance/` (see below)                   | action duration, propagation probability, defeat threshold, stock impact |
| Visual value                    | central theme (`UITheme`, see §5)                          | state color, font size, animation duration                               |
| Text shown to the player        | localization table (see §6)                                | button label, crisis message                                             |

The only tolerated exceptions: `0`, `1`, `-1` and `2` in obvious contexts (index, comparison, half).
Balance values go in data rather than constants: they are tuned without recompiling.

### Balance files (ADR 0005)

- One JSON file per domain in `Data/Balance/` (`clock.json`, `propagation.json`...), with a `schemaVersion`.
- A key carries its unit: `stepsPerGameSecond`, `durationGameSeconds`, `thresholdPercent`.
- The immutable settings type (`ClockSettings`) is in `Cybertrap.Core` and checks its values in its constructor. The JSON reading and the file-level checks are in `Cybertrap.Content`.
- A module receives its settings from the session or the boot code. It never reads a file and never holds a default value of its own.
- The loader rejects an unknown key, a missing key, a wrong type and an out-of-range value. A test loads the real files.
- An optional overlay file keeps only the keys it changes, for difficulty levels and scenario variables. It can only change a key the base file has.
- ScriptableObjects stay for Unity-side data that no engine-free module reads (theme, audio, prefab references), never for balance.

## 5. Interface and art direction

- **All visual values** (palette, fonts, spacing, animation durations) live in a single theme: `Assets/_Project/UI/Theme/`. No hardcoded color or size in a script or a screen prefab.
- Host states (healthy, suspect, infected, encrypted, isolated) are defined **once** in the theme, with a color **and** a pictogram.
- **State must never rely on color alone** (color blindness). The crisis shift to red is a palette change in the theme, not screen code.
- Shared UI components live in `UI/`. A screen does not recreate a button.
- Interface technology (ADR 0002, D3): UI Toolkit for list and text screens, uGUI or world-space overlays on the 3D view. A single theme asset feeds both, so the rule above holds either way.

### Using the theme

- A screen or a prefab holds a reference to the theme asset (`[SerializeField] private UITheme _theme;`) and reads its colors: `_theme.Day.Slate`, `_theme.HostStates.Infected`. It never copies a value.
- The day and crisis palettes have the same slots. The shift between them is the one rule above (palette change, not screen code).

### The 3D palette

- `Assets/_Art/3D/T_Palette.png` is **generated from the theme**, never edited by hand (menu `Cybertrap > Art > Build palette texture`). One cell (4 x 4 px) per color: the day row, the crisis row and the 3D kit row (`KitTones`). A model maps each face onto the center of a cell.
- A new tone (a desk variant, a floor type, a plant...) is **a new cell in the same texture**, not a second texture or material (`docs/ASSET_PIPELINE.md`, one palette material for the whole kit). To add one: a field in `KitTones` (or a new color group in the theme), its cell in `PaletteLayout`, rebuild the texture, commit the new PNG with the theme.
- Free cells today: the whole fourth row and columns 12 to 15 of the three used rows, counted from 0 as in `PaletteLayout` (28 cells). If the kit needs more, ask the lead: the size of the texture is a pipeline value (T042, T043).
- The kit tones are first values read on the mockups. The art charter (T042) confirms them.

## 6. Texts and localization

- **No hardcoded player text** in code or prefabs. Reference a key (`Loc.Get("crisis.ransom_note.title")`).
- Tables live in `Data/Localization/`. French by default (board story US46), but the structure allows adding a language.
- The mechanism is our own thin wrapper over a CSV table of keys and texts (ADR 0002, D7). Use it from the first screen: the board only schedules text externalization in sprint 13 (T168), and doing it that late means rewriting every screen.

## 7. Performance

The GDD aims at several thousand simulated hosts.

- The simulation is data-oriented: arrays and structs, **no `MonoBehaviour` or `GameObject` per host**. The 3D shows a subset using GPU instancing.
- No allocations in hot loops (no LINQ, no `foreach` over non-struct collections, no string concatenation).
- Pooling for frequently created objects (notifications, log lines).
- Target to hold and measure (task T044): more than 3,000 simulated hosts at 60 frames per second on a classroom PC.

## 8. Tests

- All simulation and economy logic has **EditMode** tests, with a **fixed seed**.
- Naming: `Method_Condition_ExpectedResult` (for example `Propagate_IsolatedVlan_DoesNotInfectNeighbors`).
- PlayMode tests validate screen integration.
- A test of a screen goes in the folder of that screen. EditMode tests outside `NetworkMap/`, `Soc/`, `Theme/`, `UI/` and `Floors3D/` also run under `dotnet test`: no engine API in them, data files are read through `DataFiles`, and only what Unity's NUnit 3.5 offers.
- A fixed bug first gets a test that catches it.

## 9. Unity: team practices

- `.meta` files are **always** committed with their asset.
- Avoid several people editing the same scene. One scene per screen, loaded additively over `App/Boot.unity` (ADR 0010): play the game from that scene. A screen scene has no audio listener or event system of its own, and leaves the top of the window to the banner and the screen bar.
- Prefer prefabs and prefab variants over scene edits.
- ScriptableObjects hold Unity-side **data** (theme, audio, prefab references), never game state (runtime state lives in the serializable game state) and never balance (JSON, see §4).
- Never change the Unity version or packages in a feature PR: dedicated PR, announced to the team.
- Unity YAML is merged by `unityyamlmerge` (see `.gitattributes`).
- The project uses URP. Check that an asset pack supports URP before adding it: Built-in-only materials render pink and need the Render Pipeline Converter (see ADR 0001).
