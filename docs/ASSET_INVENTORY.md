# Asset inventory

What it takes to make the assets of the game, and whether it fits the two students who make them, G and H (task T030). Needs and candidate packs are in [ASSET_NEEDS.md](ASSET_NEEDS.md), formats and budgets in [ASSET_PIPELINE.md](ASSET_PIPELINE.md).

**Status: proposed (2026-12-26).** The figures are orders of magnitude, set before any asset had gone through the pipeline. The level proposed for each asset is not a team or GDD decision.

## 1. Result

At the proposed level, the two asset students need 130.2 days out of 160. The load is uneven: **H is 0.6 days over capacity** and G has 30.4 days left.

| Days, proposed level | G | H | Total |
|---|---:|---:|---:|
| Production | 32.75 | 58.55 | 91.3 |
| Production with 30 % contingency | 42.6 | 76.1 | 118.7 |
| Other board tasks | 7.0 | 4.5 | 11.5 |
| **Total** | **49.6** | **80.6** | **130.2** |
| Capacity (16 weeks × 5 days) | 80 | 80 | 160 |
| **Margin** | **30.4** | **-0.6** | **29.8** |

| Scenario | Contingency | G | H | Total | Margin on 160 |
|---|---:|---:|---:|---:|---:|
| Board as planned | none | 28.5 | 26.0 | 54.5 | 105.5 |
| Everything basic | 20 % | 26.5 | 40.6 | 67.1 | 92.9 |
| Proposed level | 30 % | 49.6 | 80.6 | 130.2 | 29.8 |
| Everything polished | 30 % | 49.6 | 113.2 | 162.8 | -2.8 |

Two ways to bring H under capacity. The choice is the team's.

| Option | G | H |
|---|---:|---:|
| Characters and animations (nice to have) back to basic | 49.6 | 74.2 |
| Characters and animations moved to G | 60.0 | 70.2 |

## 2. Method

- **Days** are working days of one student. For each line: quantity × days per unit at the chosen level.
- **Basic**: readable and consistent. Flat colors, icons and sounds from free libraries lightly reworked, simple poses, few transitions, no outline.
- **Polished**: icons on one grid; hover, disabled and focus states; transitions and variants; reworked and mixed sounds; outline and contact shadows.
- **Proposed level**: polished for the 3D, the characters, the identity and icons, the UI components, the touch-ups and five screens (Floors, Network, SOC, open crisis cell, Debrief). Basic elsewhere.
- **Owners**: G has the 3D kit, the sites, states and effects, the block out and the 3D touch-ups. H has everything else, including the screens with no board task.
- **Contingency** applies to production only.
- **Other board tasks** are the asset tasks with no line below, at their board estimate: T011, T012, T015, T029, T042 and T055 for G; T013, T014, T028, T030 and T166 for H.
- **Not counted**: integration code by the developers, voice (out of scope), mobile.
- **Not deducted**: work already done (palette texture, theme, block out meshes, render test T029).
- Task numbers, estimates and owners are the defaults of the board. Later reassignments and statuses are not reflected.

## 3. Inventory

*Basic* and *Polished* are days per unit. † = not drawn in the [mockups](mockups/index.html).

### 3D kit (G): 11.25 days

| Asset | Qty | Basic | Polished | Level | Days | Priority | Board |
|---|---:|---:|---:|---|---:|---|---|
| Floor tile | 1 | 0.25 | 0.5 | Polished | 0.5 | Must | T043 |
| Solid wall | 1 | 0.25 | 0.5 | Polished | 0.5 | Must | T043 |
| Wall with windows | 1 | 0.5 | 1 | Polished | 1 | Must | T043 |
| Glass partition | 1 | 0.5 | 1 | Polished | 1 | Must | T043 |
| Desk | 1 | 0.25 | 0.75 | Polished | 0.75 | Must | T057 |
| Workstation screens (×1, ×2, ×3) | 1 | 0.5 | 1 | Polished | 1 | Must | T057 |
| Chair | 1 | 0.25 | 0.5 | Polished | 0.5 | Must | T057 |
| Computer tower | 1 | 0.25 | 0.5 | Polished | 0.5 | Must | T057 |
| Server rack, also used as backup bay | 1 | 0.5 | 1 | Polished | 1 | Must | T071 |
| Server room platform and ARIA marker | 1 | 0.5 | 1 | Polished | 1 | Must | T071 |
| Network box | 1 | 0.25 | 0.5 | Polished | 0.5 | Must | T071 |
| Plant | 1 | 0.25 | 0.5 | Polished | 0.5 | Must | T072 |
| Meeting table | 1 | 0.25 | 0.5 | Polished | 0.5 | Must | T072 |
| Wall of stock price screens | 1 | 0.5 | 1.5 | Polished | 1.5 | Must | T085 |
| Sunlight patch on the floor | 1 | 0.25 | 0.5 | Polished | 0.5 | Must | T098 |

### Sites, states and effects (G): 15 days

| Asset | Qty | Basic | Polished | Level | Days | Priority | Board |
|---|---:|---:|---:|---|---:|---|---|
| Site variant (light, tints, props): Paris, London, Stockholm, Istanbul | 4 | 0.5 | 1.25 | Polished | 5 | Must | T072, T085, T098 |
| Palette, single material, 5 host states | 1 | 1 | 2 | Polished | 2 | Must | T058 |
| State halos, selection, host label | 1 | 0.5 | 1 | Polished | 1 | Must | T058 |
| Render: contact shadows (basic), outline and shadows (polished) | 1 | 0.5 | 2 | Polished | 2 | Must | T058 |
| Effects: encryption, isolation, restoration, crisis shift † | 4 | 0.5 | 1.25 | Polished | 5 | Nice to have | T125, T140 |

### Characters (H): 8 days

| Asset | Qty | Basic | Polished | Level | Days | Priority | Board |
|---|---:|---:|---:|---|---:|---|---|
| Employee: base model, 4 color variants, executive variant | 1 | 1.5 | 4 | Polished | 4 | Nice to have | T086 |
| Animations: sitting, standing, worried, on the phone † | 4 | 0.4 | 1 | Polished | 4 | Nice to have | T099 |

### Identity and icons (H): 11 days

| Asset | Qty | Basic | Polished | Level | Days | Priority | Board |
|---|---:|---:|---:|---|---:|---|---|
| CYBERTRAP logo and application icon | 1 | 0.75 | 2.5 | Polished | 2.5 | Must | T059 |
| Title screen picture | 1 | 0.75 | 2.5 | Polished | 2.5 | Must | T073 |
| IBM Plex fonts and day / crisis theme | 1 | 1 | 2 | Polished | 2 | Must | T040 |
| Icons seen in the mockups | 25 | 0.03 | 0.1 | Polished | 2.5 | Must | T040, T090 |
| Icons still to draw (actions, budget, bosses) † | 15 | 0.03 | 0.1 | Polished | 1.5 | Must | T040, T090 |

### UI components (H): 10.8 days

18 components, each 0.25 days basic and 0.6 days polished. All polished, *Must*, task T040.

Stock price banner, screen bar, site tabs, panel with header, buttons (4 variants), notification, state and severity badge, list row, key and value table, text field, slider and switch, segmented selector, mood gauge, contact chip, legend, veil and modal window, host distribution bar, command field.

### Screen skinning (H): 17 days

Layout and style of each screen. Its code is a developer task.

| Screen | Basic | Polished | Level | Days | Priority | Board |
|---|---:|---:|---|---:|---|---|
| Mode choice | 0.25 | 0.75 | Basic | 0.25 | Must | none |
| Lobby and roles | 0.25 | 1 | Basic | 0.25 | Nice to have | none |
| Briefing | 0.5 | 1 | Basic | 0.5 | Must | none |
| Options | 0.25 | 0.75 | Basic | 0.25 | Must | none |
| Trainer dashboard | 0.25 | 0.75 | Basic | 0.25 | Nice to have | none |
| Floors: panels and counters | 0.5 | 1.5 | Polished | 1.5 | Must | none |
| Network: nodes, VLANs, flows, links | 1.5 | 3 | Polished | 3 | Must | T090 |
| SOC | 1 | 2.5 | Polished | 2.5 | Must | T104 |
| Crisis cell, locked | 0.25 | 0.5 | Basic | 0.25 | Must | none |
| Crisis cell, open | 1.5 | 3 | Polished | 3 | Must | none |
| Debrief: curve, areas, milestones | 1 | 2.5 | Polished | 2.5 | Must | none |
| Boss dialogues † | 0.5 | 2 | Basic | 0.5 | Must | none |
| Writing and choosing messages † | 0.5 | 1 | Basic | 0.5 | Must | none |
| Budget and power-ups † | 0.25 | 0.75 | Basic | 0.25 | Nice to have | none |
| End screens (victory, defeats) † | 0.5 | 1.5 | Basic | 0.5 | Must | none |
| Guided onboarding † | 0.25 | 0.75 | Basic | 0.25 | Must | none |
| Pause menu † | 0.25 | 0.5 | Basic | 0.25 | Must | none |
| Credits † | 0.5 | 1 | Basic | 0.5 | Must | T177 |

### Portraits and cinematics (H): 4.3 days

| Asset | Qty | Basic | Polished | Level | Days | Priority | Board |
|---|---:|---:|---:|---|---:|---|---|
| Portraits: CEO, CIO, lawyer, Nexalys, journalist, customer, employee | 7 | 0.25 | 1 | Basic | 1.75 | Must | T124 |
| Portrait mood variants † | 7 | 0.15 | 0.6 | Basic | 1.05 | Nice to have | T139 |
| Cinematic: ransom note † | 1 | 0.75 | 2.5 | Basic | 0.75 | Must | T161 |
| Cinematic: news flash † | 1 | 0.75 | 2.5 | Basic | 0.75 | Must | T161 |

### Sound (H): 2.45 days

| Asset | Qty | Basic | Polished | Level | Days | Priority | Board |
|---|---:|---:|---:|---|---:|---|---|
| Open space ambience † | 1 | 0.25 | 0.75 | Basic | 0.25 | Must | T149 |
| Music: tension, crisis, way out † | 3 | 0.25 | 1 | Basic | 0.75 | Must | T149 |
| Sound effects (alert, click, cut link...) † | 6 | 0.15 | 0.4 | Basic | 0.9 | Must | T134 |
| Phone ringtones † | 2 | 0.15 | 0.35 | Basic | 0.3 | Must | T134 |
| Mix and levels † | 1 | 0.25 | 1 | Basic | 0.25 | Must | T149 |

### Cross-cutting (G and H): 11.5 days

| Asset | Owner | Basic | Polished | Level | Days | Priority | Board |
|---|---|---:|---:|---|---:|---|---|
| Block out placeholders † | G | 1.5 | 1.5 | Polished | 1.5 | Must | T027 |
| Touch-ups after playtests, 3D † | G | 3.5 | 5 | Polished | 5 | Must | T185, T194 |
| Touch-ups after playtests, interface † | H | 2 | 5 | Polished | 5 | Must | T186 |

## 4. Coverage of the GDD

Counted above: the four sites with the server room, the executive floor and the trading floor; the employees and the portraits of the interlocutors; the game screens, menus and end screens; the ransom note and news flash sequences; ambience, music, effects and ringtones.

In the GDD but with no line here. Each is a developer task on the board, and the art it may need is not costed:

- the CEO phone call, third short sequence of the GDD (T162);
- the incident response playbook that can be read in game (T174);
- the file sheet of each non-player character (T143).

## 5. Open points

- **Calibration.** The figures predate the first kit pieces (hypothesis H14 of the mockups). Estimate again with what they took.
- **Planning.** The proposed level is 75.7 days above the board, contingency included, and is not spread over the sprints.
- **Screens with no board task.** 15 of the 18 screens to skin have none.
- **Draw calls.** The outline of [ADR 0009](decisions/0009-3d-render-style-outline.md) adds one draw call per object. The GPU Resident Drawer brings the heaviest test floor to 163 calls, under the budget of 250 ([pipeline](ASSET_PIPELINE.md), section 7). To confirm on the reference machine.
- **Sound sources.** Sounds of the [Sonniss GDC bundles](https://sonniss.com/gdc-bundle-license) cannot be committed: their license (v2.0, read on 2026-12-26) forbids supplying the effects as sound effects without written permission, and the repository is public.
- **CEO.** The mockups show a woman (*Directrice générale*) and the GDD writes both *le DG* and *la DG*. Settle it before the portrait (T124).
- **Cyber content.** The texts of the ransom note, the news flash, the alerts and the logs need the validation of a cyber expert before they go into the game.
- **Choices that may move the figures:** render style ([art charter](ART_CHARTER.md), proposed), title screen A or B, light or dark crisis cell.
