# Prototype assets

What the prototype needs (task T011), and the candidate packs for each need (T012, T013). It replaces the workbook `Assets_du_prototype_CYBERTRAP_V4.xlsx`, now a Markdown file so that changes can be reviewed line by line in a PR.

- **17** assets have the priority *Prototype*. **0** is validated.
- This file is a working list: needs, candidates, state. What is actually imported, and the packs already rejected, are in [ASSET_REGISTRY.md](ASSET_REGISTRY.md). A pack is imported only after its license is read and its registry line written.
- Formats, budgets and import settings: [ASSET_PIPELINE.md](ASSET_PIPELINE.md).

**Priority**: *Prototype* = needed for the first playable version. *Later* = after.
**Status**: *To validate* = candidates found, nothing chosen. *To model* = no pack found, to make in Blender. *Placeholder* = a stand-in is enough for now.
**License notes**: "verified" = read in the pack or repository. "stated on the page" = announced by the author, not yet read in detail.

## Building structure

| Asset | Detail | Priority | Status | Candidates and license | Notes |
|---|---|---|---|---|---|
| Walls | Solid, with opening, corner | Prototype | To validate | 1. [Kenney Building Kit](https://kenney-assets.itch.io/building-kit): CC0 (verified)<br>2. Modular Office by Forsunka, low poly office walls ([page](https://forsunka.itch.io/modular-office-3d-set)): CC0 (stated on the itch.io page) | Base of the modular kit. House style, to recolor with the slate palette. |
| Floors | Carpet or light tile, dark variant for the server room | Prototype | To validate | 1. Kenney Building Kit: CC0 (verified)<br>2. Modular Office by Forsunka, one floor type: CC0 (stated on the itch.io page) | Server room technical floor: a simple recoloring. |
| Glazing | Glass partition (executive floor, Paris) | Prototype | To validate | Kenney Building Kit (windows), partition to model: CC0 (verified) | The partition of the mockup is a frame and a plane, 5 minutes in Blender. No second office pack found. |
| Doors | Plain, glazed | Prototype | To validate | 1. Kenney Building Kit (doors): CC0 (verified)<br>2. Modular Office by Forsunka, 2 door types: CC0 (stated on the itch.io page) | |
| Ceiling and lighting | Neon tubes or light panels (top-down view: optional) | Later | To validate | 1. [Simple Ceiling Lamp](https://opengameart.org/node/75900) by Djsedj: CC0 (stated on the OpenGameArt page)<br>2. [Ceiling Lamp](https://opengameart.org/content/ceiling-lamp) by NotionHD: CC0 (stated on the OpenGameArt page) | Top-down view: the ceiling is not visible. |
| Stairs and elevator | | Later | To validate | 1. Kenney Building Kit (stairs): CC0 (same pack as above)<br>2. [Low-poly Stairs](https://opengameart.org/content/low-poly-stairs) by Clint Bellanger, up and down, `.blend` without texture: CC0 (stated on the OpenGameArt page) | Not needed for the slice. Elevator: no source found, to model if needed. |

## Furniture and workstations

| Asset | Detail | Priority | Status | Candidates and license | Notes |
|---|---|---|---|---|---|
| Desk | Simple, in an island of 4 | Prototype | To validate | [Kenney Furniture Kit](https://kenney.nl/assets/furniture-kit); alternative [Quaternius Furniture Low Poly](https://opengameart.org/content/furniture-low-poly): CC0 (verified for both) | Desks and tables to group in an island of 4. |
| Office chair | | Prototype | To validate | 1. Kenney Furniture Kit: CC0 (verified)<br>2. Quaternius Furniture Low Poly: CC0 (verified) | Check that an office chair is in the archive. |
| Workstation | Tower or laptop with screen, very low poly (thousands of instances) | Prototype | To validate | 1. Kenney Furniture Kit (screen, keyboard): CC0 (verified)<br>2. [Office Low Poly Pack](https://mreliptik.itch.io/office-low-poly-pack) by mreliptik (laptop, keyboard, mouse): CC0 (stated on the itch.io page) | Sized for the player's click. Merge desk, chair, case and screens into one model of 500 triangles or less (mockup budget). |
| Standalone screen | For the trading room (London) | Later | To validate | 1. Kenney Furniture Kit: CC0 (verified)<br>2. Office Low Poly Pack by mreliptik (corner desk, laptop; screen to check): CC0 (stated on the itch.io page) | For the trading room (a wall of six screens, to assemble). |
| Ambient props | Low partition, plants, printer, water cooler | Later | To validate | 1. [KayKit Furniture Bits](https://kaylousberg.itch.io/furniture-bits): CC0 (stated on the itch.io page)<br>2. Office Low Poly Pack by mreliptik (printer, tablet, laptop): CC0 (stated on the itch.io page) | Check what the archives contain before validating. |
| Meeting table | Crisis cell, executive room | Later | To validate | 1. Kenney Furniture Kit (tables): CC0 (verified)<br>2. KayKit Furniture Bits: CC0 (stated on the itch.io page) | |

## Infrastructure

| Asset | Detail | Priority | Status | Candidates and license | Notes |
|---|---|---|---|---|---|
| Server rack | With variants (indicator lights) | Prototype | To model | None | To model in Blender (300 triangles or less): case and lights, 3 variants. No free office pack with a compatible license found. Sci-fi packs rejected (off theme). |
| Server room | Technical floor, aligned racks | Prototype | To validate | Racks to model. Floor: 1. Kenney Building Kit, 2. Modular Office by Forsunka: CC0 | ARIA server room, Paris. |
| Switch, router, firewall | Simple 3D version (the Network screen is 2D, icons are separate) | Later | Placeholder | None | No pack found. The "network box" of the 15-piece kit is to model (a cube and ports). |

## Characters

| Asset | Detail | Priority | Status | Candidates and license | Notes |
|---|---|---|---|---|---|
| Generic employee | Low poly silhouette, 3 to 4 color variants (static) | Prototype | To validate | 1. [Kenney Blocky Characters](https://opengameart.org/content/blocky-characters): CC0 (Kenney's CC0 collection on OpenGameArt)<br>2. [Quaternius Animated Characters Pack](https://opengameart.org/content/all-cc0-uploader-quaternius), flat-color low poly (civilian or suit characters to check): CC0 (stated on the OpenGameArt page) | Style 1: blocks (Kenney). Style 2: flat low poly (Quaternius). Triangle budget ignored, 4 color variants to check. Kenney Animated Characters 3 dropped: same style as 1. |
| Employee animations | Sitting, standing, worried, on the phone | Later | To validate | 1. [Quaternius Universal Animation Library](https://quaternius.itch.io/universal-animation-library) (sitting, movement; humanoid rig): CC0 (stated on the itch.io page)<br>2. [KayKit Character Animations](https://opengameart.org/content/kaykit-character-animations) (idle, walk, wave; for KayKit characters): CC0 (stated on the OpenGameArt page) | Standing, worried and phone: not confirmed in the lists seen, to check. The rig must be retargeted on the chosen character. KayKit: the author asks not to resell unmodified copies. |
| NPC portraits | CEO, CIO, lawyer, contractor, journalist: avatars or silhouettes (see US87) | Later | To validate | 1. [Kenney Modular Characters](https://kenney.nl/assets/modular-characters) (2D vector, modular characters): CC0 (stated on the kenney.nl page)<br>2. [Interfaces](https://www.github.com/cjdowner/interfaces) by cjdowner (illustrated avatars): CC0 (stated in the GitHub repository) | 2D avatars or silhouettes (US87). |

## Host states

| Asset | Detail | Priority | Status | Candidates and license | Notes |
|---|---|---|---|---|---|
| 5 materials or colors | Healthy, suspect, infected, encrypted, isolated | Prototype | To model | None | Healthy `#8FB7D9`, suspect `#F0BE5A`, infected `#F2733A`, encrypted `#A3172B`, isolated `#8E7CE0`. A state is data per instance, not one material per state. |

## Icons

**Default icon set: [Lucide](https://github.com/lucide-icons/lucide)** (ISC, with a few icons derived from Feather under MIT; ship both license texts with the game). It is the set the mockups look drawn with (thin outline, about 2 px stroke, rounded ends), and it covers the interface, the host states and the network equipment in one coherent style. The other sets stay listed as alternatives.

| Asset | Detail | Priority | Status | Candidates and license | Notes |
|---|---|---|---|---|---|
| Interface icons | Menus, actions, emails, press, legal, ransom | Prototype | To validate | **Default:** [Lucide](https://github.com/lucide-icons/lucide): ISC, a few icons under MIT (verified in the repository license)<br>1. [Phosphor Icons](https://github.com/phosphor-icons/core), "fill" style: MIT (verified)<br>2. [Tabler Icons](https://github.com/tabler/tabler-icons): MIT (verified)<br>3. Kenney Game Icons and its [expansion](https://opengameart.org/content/game-icons-expansion) ([base](https://opengameart.org/content/game-icons)): CC0 (stated on the OpenGameArt page) | One style per interface layer: do not mix a filled and an outline set. SVG, recolorable. MIT and ISC: ship the license text with the game. |
| Host state icons | Healthy, suspect, infected, encrypted, isolated | Prototype | To validate | **Default:** Lucide: `shield-check`, `circle-question-mark`, `bug` or `virus`, `lock`, `ban` or `unplug`<br>1. Phosphor "fill": shield-check, warning, virus, lock-key, plugs<br>2. Tabler: shield-check, alert-triangle, virus, lock, plug-connected-x | Colors of the Host states row. One shape per state helps color-blind players. Encrypted `#A3172B` stands out badly on a dark background: plan a light background or an outline. |
| Network screen icons | Switch, router, firewall, server, workstation, cloud (2D) | Later | To validate | **Default:** Lucide: `network` (switch, router, as in the mockups), `router`, `server`, `brick-wall-fire` (firewall), `monitor`, `cloud`<br>1. [Affinity](https://github.com/ecceman/affinity) by ecceman (network topology symbols, round or square): Unlicense, public domain (verified)<br>2. [Material Design Icons](https://github.com/Templarian/MaterialDesign): switch, router, wall-fire, server: Apache 2.0 (verified) | Lucide has no dedicated switch icon. Affinity has a white background and some symbols stay grey: to recolor in the SVG. Tabler dropped here: its "switch" is not a network switch. Phosphor has no router, switch or firewall. The "alert triangle" icon was not found in the Lucide file list: check at import. |

## Fonts

The mockups are drawn with **IBM Plex Sans** (reading) and **IBM Plex Mono** (data, logo, clock, logs), both under the SIL Open Font License 1.1 (verified in the IBM/plex repository). **This is the default of the mockups, not a validated choice**: the boards are marked "proposal". It is listed first on each row. Other candidates are kept as alternatives.

| Asset | Detail | Priority | Status | Candidates and license | Notes |
|---|---|---|---|---|---|
| Titles and logo | CYBERTRAP, screen titles | Later | To validate | **Mockup default:** [IBM Plex Mono](https://github.com/google/fonts/tree/main/ofl/ibmplexmono) 600 (logo, display), [IBM Plex Sans](https://github.com/google/fonts/tree/main/ofl/ibmplexsans) 600 (screen titles): SIL OFL 1.1<br>1. [Rubik](https://github.com/google/fonts/tree/main/ofl/rubik): SIL OFL 1.1 (verified)<br>2. [Lexend](https://github.com/google/fonts/tree/main/ofl/lexend): SIL OFL 1.1 (verified)<br>3. [Kenney Fonts](https://kenney.nl/assets/kenney-fonts): CC0 (stated on the kenney.nl page) | The rounded corners of 1 are close to the Kenney blocks. Full French accents for 1 and 2, to check for 3. OFL: ship the `OFL.txt` file, do not sell the font alone. |
| Text and counters | Interface, dialogs, numbers | Prototype | To validate | **Mockup default:** IBM Plex Sans 400 and 500 (body, labels), IBM Plex Mono 600 (clock, price): SIL OFL 1.1<br>1. [Inter](https://github.com/google/fonts/tree/main/ofl/inter): SIL OFL 1.1 (verified)<br>2. Rubik: SIL OFL 1.1 (verified) | French accents verified for 1 and 2. Tabular digits (`tnum`) optional in both: useful for counters, to test in the engine. Plex Sans: the glyphs ▲ ▼ → ⇄ and the accents are to check in the final fonts (note on mockup board 03). |
| Terminal and ransom note | Logs, technical alerts, countdown | Prototype | To validate | **Mockup default:** IBM Plex Mono 400 (logs, data): SIL OFL 1.1<br>1. [JetBrains Mono](https://github.com/google/fonts/tree/main/ofl/jetbrainsmono): SIL OFL 1.1 (verified)<br>2. IBM Plex Mono: SIL OFL 1.1 (verified) | Fixed width: the countdown does not jump. Accents and the ₿ symbol are present in 1 and 2. IBM Plex Mono is both the mockup default and candidate 2. |

## Sound

| Asset | Detail | Priority | Status | Candidates and license | Notes |
|---|---|---|---|---|---|
| Interface sounds | Click, hover, open, confirm, error | Prototype | To validate | 1. [Kenney Interface Sounds](https://kenney.nl/assets/interface-sounds) (100 sounds): CC0 (verified)<br>2. [Kenney UI Audio](https://github.com/Calinou/kenney-ui-audio) (50 sounds): CC0 (verified) | Same author as the selected 3D kits. |
| Alerts and infection | Detection, spread, encryption, isolation | Prototype | To validate | 1. Kenney Interface Sounds: error, glitch, switch: CC0 (verified)<br>2. [Short alarm](https://opengameart.org/content/short-alarm) by yd: CC0 (stated on the OpenGameArt page)<br>3. [Sirens and Alarm Noise](https://opengameart.org/content/sirens-and-alarm-noise) by aquinn: CC0 (stated on the OpenGameArt page) | Idea: suspect = question, infected = glitch, encrypted = error, isolated = switch. Sound 3 for the general crisis, to be mixed low. |
| Office ambience | Open space: distant voices, keyboards | Later | To validate | 1. [The Office](https://freesound.org/people/qubodup/sounds/211945/) by qubodup (10 min): CC BY, credit required (3.0 in the description, 4.0 on the page)<br>2. [Room tone with computer noise](https://freesound.org/s/192529) by stomachache (55 s, mono): CC0 (stated on the Freesound page) | Credit for 1: "The Office" by Iwan Gabovitch (qubodup), CC BY, with the link. 2 avoids any credit but has no voices. |
| Equipment sounds | Keyboard, phone, printer | Later | To validate | 1. Keyboard: [Keyboard Soundpack #1](https://opengameart.org/content/keyboard-soundpack-1-typing-and-single-keystrokes) by unicaegames: CC0 (stated on the OpenGameArt page)<br>2. Phone: [Office_phone ring](https://freesound.org/people/vrodge/sounds/119555/) by vrodge: CC0 (stated on the Freesound page)<br>3. Printer: [sound](https://freesound.org/people/SamuelGremaud/sounds/455375/) by SamuelGremaud: CC0 (stated on the Freesound page) | Freesound: a free account is needed to download. |
| Server room | Ventilation, continuous hum | Later | To validate | [Room Tone, Sci Fi, Large Hall](https://freesound.org/s/353159) by Kinoton: CC0 (stated on the Freesound page) | Soft ventilation, the author cites a server room as a use. Loop to check. Rejected: Data_Center_Singing_Servers (Sampling+ license). |
| Calm music | Menu, normal day | Later | To validate | 1. [Calm Ambient 1 (Synthwave 4k)](https://opengameart.org/node/97098) by cynicmusic: CC0 (stated on the OpenGameArt page)<br>2. [Mandatory Overtime](https://opengameart.org/content/mandatory-overtime) by Joth (a more uneasy loop): CC0 (stated on the OpenGameArt page) | 2 can serve as a transition before the attack. |
| Crisis music | Attack in progress, crisis cell | Later | To validate | 1. [Dark Sci-Fi Audio Pack](https://opengameart.org/content/dark-sci-fi-audio-pack) by SRG774 (tracks Pulse and Urgent): CC0 (stated on the OpenGameArt page)<br>2. [Perpetual Tension](https://opengameart.org/node/15536) by Zander Noriega: CC BY 3.0, credit required | 1 is presented as sci-fi: check by ear that it stays in the office theme. Credit for 2: "Perpetual Tension" by Zander Noriega, CC BY 3.0, with the link. |
