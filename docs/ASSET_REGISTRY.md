# Asset and license registry

Every third-party file added to the repository has a line here (task T014). **One line per file added**: source, author, license, link and date. No file without a source and a license at the freeze.
The repository is public: a license must allow redistribution (see [`CONTRIBUTING.md`](../CONTRIBUTING.md)). Third-party packs go in `Assets/ThirdParty/`, assets made by the team in `Assets/_Art/` (see [`CONVENTIONS.md`](../CONVENTIONS.md)).
What the prototype needs, and the candidate packs for each need: [`PROTOTYPE_ASSETS.md`](PROTOTYPE_ASSETS.md). Formats, budgets and import settings: [`ASSET_PIPELINE.md`](ASSET_PIPELINE.md).

## How to read the license column

"CC0 (announced)" means the author states CC0 on the pack page, as seen on 2026-12-15. It is **not** a validation: the team still has to read the license and check that use in a game distributed by a third party is allowed (task T012) before a pack is imported.

## Candidate packs (not imported yet)

| Pack                         | Author               | Link                                                         | License                 | License read by the team | Used for                                                                  | Conditions and notes                                                                                           |
| ---------------------------- | -------------------- | ------------------------------------------------------------ | ----------------------- | ------------------------ | ------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------- |
| Kenney Building Kit          | Kenney               | https://kenney-assets.itch.io/building-kit                   | CC0 1.0 (announced)     | No                       | Walls, floors, glass partitions, doors, stairs, server room floor         | Attribution not required. Stairs not checked in the archive.                                                   |
| Kenney Furniture Kit         | Kenney               | https://kenney.nl/assets/furniture-kit                       | CC0 (announced)         | No                       | Desks, office chair, workstation, standalone monitor, meeting table       | Check that a desk chair is in the archive.                                                                     |
| Quaternius Furniture Low Poly | Quaternius           | https://opengameart.org/content/furniture-low-poly           | CC0 (announced)         | No                       | Desks, office chair (second source)                                       |                                                                                                                |
| Office Low Poly Pack         | mreliptik            | https://mreliptik.itch.io/office-low-poly-pack               | CC0 (announced)         | No                       | Workstation (laptop, keyboard, mouse), ambient props (printer, tablet)    |                                                                                                                |
| KayKit Furniture Bits        | Kay Lousberg (KayKit) | https://kaylousberg.itch.io/furniture-bits                   | CC0 (announced)         | No                       | Ambient props, meeting table (second source)                              | The author asks not to resell unmodified copies nor claim the assets as one's own. Content not checked (printer, plants, tables).                             |
| Kenney Blocky Characters     | Kenney               | https://opengameart.org/content/blocky-characters            | CC0 (announced, Kenney) | No                       | Generic employee                                                          | The OpenGameArt page is in a collection of Kenney's CC0 assets; its own license field was not seen. Triangle budget (700) to check. |
| Low-poly Stairs | Clint Bellanger | https://opengameart.org/content/low-poly-stairs | CC0 (announced) | No | Stairs (second source) | Blend files, up and down, no texture. |
| Simple Ceiling Lamp | Djsedj | https://opengameart.org/node/75900 | CC0 (announced) | No | Ceiling and lighting (second source) | OBJ file. |
| Animated Characters Pack | Quaternius | https://opengameart.org/content/all-cc0-uploader-quaternius | CC0 (announced) | No | Generic employee (second style) | Known only from the author's CC0 collection list on OpenGameArt: page and content to check (civilian or suit characters, triangle count). |
| Universal Animation Library | Quaternius | https://quaternius.itch.io/universal-animation-library | CC0 (announced) | No | Employee animations | Free Standard version. Sitting and locomotion listed; standing, worried and phone poses to check. Retarget on the chosen character. |
| KayKit Character Animations | Kay Lousberg (KayKit) | https://opengameart.org/content/kaykit-character-animations | CC0 (announced) | No | Employee animations (second source) | For KayKit characters. The author asks not to resell unmodified copies nor claim the assets as one's own. |
| Kenney Modular Characters | Kenney | https://kenney.nl/assets/modular-characters | CC0 (announced) | No | NPC portraits (2D) | 2D vector, 425 files. |
| Modular Office | Forsunka | https://forsunka.itch.io/modular-office-3d-set | CC0 (announced) | No | Walls, floors, doors, server room floor (second source) | 30+ low poly office pieces: one floor and wall type, 2 door types, furniture. Credit desirable, not required. Windows not listed. |
| Ceiling Lamp | NotionHD | https://opengameart.org/content/ceiling-lamp | CC0 (announced) | No | Ceiling and lighting (second source) | One modern ceiling lamp with a bulb. |
| Interfaces | cjdowner | https://www.github.com/cjdowner/interfaces | CC0 (announced in the repository) | No | NPC portraits (second source, 2D) | Illustrated avatars. Style and content to check. |

## Files added to the repository

_None yet._ Add one line per imported file:

| File | Pack | Author | License | Link | Date added | Modified (yes/no) |
| ---- | ---- | ------ | ------- | ---- | ---------- | ----------------- |

## Assets made by the team

_None yet._ Same columns, with the author and a license chosen by the team.

## Rejected packs

Kept so that nobody proposes them again.

| Pack                                                | Author     | Link                                                           | Reason                                                                         |
| --------------------------------------------------- | ---------- | -------------------------------------------------------------- | ------------------------------------------------------------------------------ |
| VNB Low Poly Office Set                             | VNB        | https://vnbp.itch.io/low-poly-3d-office-set-vnb                | No license information on the page.                                            |
| Low Poly Office Pack: Characters & Props            | (Asset Store publisher) | https://assetstore-fallback.unity.com/packages/3d/characters/low-poly-office-pack-characters-props-119386 | Standard Asset Store license, not suited to a public repository.               |
| Ultimate Modular Women Pack                         | Quaternius | https://bazaar.blendernation.com/listing/ultimate-modular-women-pack/ | Free for commercial use according to the page, but CC0 not confirmed.          |
| Lo-fi Computer Desk Asset Pack                      | hauntedgato | https://hauntedgato.itch.io/lo-fi-computer-desk-asset-pack     | Not free (minimum 2.99 USD).                                                   |
| Kenney Mini Characters 1, Prototype Kit, Nature Kit, Furniture Kit (props row) | Kenney | https://kenney.nl/assets/mini-characters-1 | Invalidated by the team for their rows (style).                               |
| Kenney Animated Characters 3 | Kenney | https://kenney-assets.itch.io/animated-characters-3 | Same author and style family as Kenney Blocky Characters: T012 asks for two different styles. |
| Universal Base Characters | Quaternius | https://quaternius.itch.io/universal-base-characters | About 13,000 triangles per character: not low poly. |
| Low Poly + Realistic Electronics - Tech Props | Romandy Development | https://www.fab.com/listings/0a04f831-55ba-4af4-a46f-e927745060fb | Paid (about 15 USD). |
| Cyberpunk Game Kit | Quaternius | https://quaternius.com/packs/cyberpunkgamekit.html | CC0 not stated in the pages seen. |
| KayKit Space Base Bits | Kay Lousberg (KayKit) | https://kaylousberg.itch.io/space-base-bits | Sci-fi theme, off the office theme of the game. |
| Quaternius Modular Sci-Fi MegaKit, Sci-Fi Essentials Kit | Quaternius | https://quaternius.itch.io/modular-sci-fi-megakit | Sci-fi theme, off the office theme. |
| Free Hi-Tech Sci-Fi IT thing, Frosty Cyberpunk Interior Asset Pack | Yughues, rubberduck | https://opengameart.org/content/free-hi-tech-sci-fi-it-thing | Sci-fi or cyberpunk theme, off the office theme. |
| 200 Free Lorestrome Portraits | Hyptosis | https://opengameart.org/comment/91846 | Painted RPG style, off the office theme. |
| Office Details Pack (WFKF) | hankgreenburg | https://hankgreenburg.itch.io/simple-office-details-pack | No license: the author says only to feel free to use it. |
| Lowpoly Modern Office Props Pack | Muzaffer Usta | https://wuwuku.itch.io/lowpoly-modern-office-props-pack | Free to use according to the page, but no CC0 license seen. |
| Low Poly 3D Office Set #2 | VNBP - Leo | https://vnbp.itch.io/low-poly-3d-office-set-2-vnb | CC BY 4.0 (credit required), contents not checked. Possible fallback if more office props are needed. |
