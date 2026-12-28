# 0010. Screen navigation on top of the boot scene

- **Date**: 2026-12-23
- **Status**: proposed
- **Deciders**: dev lead
- **Board task**: T024, T025 (stories US42, US43)

## Context

[0002](0002-architecture-decisions.md) (D6) puts one scene per screen on top of a boot scene. The GDD gives four screens opened by the keys 1 to 4, a banner that stays, and a crisis cell that is locked until the ransom demand (act 3). [0003](0003-hosts-network-scope-and-role-views.md) keeps a player of a team session on the screen of their role, with the keys and the tabs off. This record says how the switch is built.

## Options considered

1. Load a screen scene in place of the previous one at each switch. Simple, but every switch loads again and the screen loses its state (zoom, filter, selection).
2. Load every screen at start. No wait later, but a longer start and scenes held in memory that a team player never opens.
3. Load a screen the first time it is asked for, keep it, and only hide it. Chosen.

How a kept screen is hidden cannot be the same for all: a `UIDocument` throws away the elements built in code when it is disabled. So each screen is responsible for how it hides.

## Decision

- The boot scene (`App/Boot.unity`) holds the clock, the shared interface in its own panel, the only audio listener and event system, and a camera that clears the window.
- One line per screen in `Data/Screens/screens.json`: id, scene name, number key, roles, unlock act, text keys. Adding a screen is a scene in the build list and a line in this file.
- A screen scene is loaded additively on first visit, then kept. It becomes the active scene while it is shown, so its own lighting applies.
- Each screen implements `IShellScreen`: it shows and hides itself, and is told how much of the window the banner and the bar cover. The Network screen switches its objects and camera off, the SOC screen stops displaying its elements. A scene that has no screen script yet is switched on and off as a whole.
- Screens load nothing. Once a screen scene is loaded, `App` gives its screen what it reads, from one session that starts with the game: alerts rise even before the SOC is first opened.
- Which screens a player sees and which are locked is `ScreenNavigator`, in `Core`. The bar is in `UI`, scene loading and keys in `App`.
- A screen change is not a command: it changes nothing in the game.
- A locked screen stays in the bar, greyed with a padlock. Choosing it shows a short message and keeps the current screen.

## Consequences

- The Network and SOC screens are connected. The SOC plays the demo alert script of T023 until the act sequencer exists. Their prototype scenes still open on their own.
- The 3D floor scene is shown as it is, and gets its own `IShellScreen` when it gets code. The crisis cell is an empty scene.
- **Open question, neither the GDD nor 0003 answers it**: in team mode the crisis lead and the communication player only have the crisis cell, which is locked before act 3. Today they see the banner and the locked message. Other choices: open the cell to them from act 1 (an unlock act per role in the table, about half a day), or give them another screen to watch until act 3 (about half a day).
- Not covered here: `Tab` for the sites (T035), notifications that open a screen (T052), the change from the day to the crisis palette (T111), the icons of the tabs (T040).
