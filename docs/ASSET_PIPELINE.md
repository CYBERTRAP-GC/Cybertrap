# Asset pipeline

How an asset gets from its source file to the screen, and what it must respect on the way. Board: T015 (US82).

**Status: draft.** Every number below is a starting value. They are confirmed (or corrected) by taking one test asset through the whole pipeline (hypothesis H14 of the [mockups](mockups/index.html), board 07), then adjusted with the [art charter](ART_CHARTER.md) (T042).

Licenses and sources are not covered here: see [ASSET_REGISTRY.md](ASSET_REGISTRY.md). Nothing enters the repository without a registry line.

## 1. Principles

- **One path for everybody.** 3D, 2D, UI and sound follow the same six steps (section 2).
- **Flat colors and low poly.** The look is built from one palette texture and a few materials, not from one texture per object (ADR 0001).
- **A budget is a rule, not a wish.** An asset that goes over its budget is fixed or the budget is changed here, in a PR. Nobody ignores it silently.
- **Content is data.** The pipeline produces assets. What a host or a room *means* in the game lives in the data files, not in the asset.

## 2. The six steps

| # | Step | What happens |
|---|---|---|
| 1 | Model | Blender for 3D, a vector tool for icons. One piece per file, see section 4. Sources go in `Art/Source/` (section 3). |
| 2 | Export | FBX for 3D, SVG for icons (PNG only where a shader reads them), WAV for sound. Axes and scale applied before export. |
| 3 | Import | A model preset forces the import settings (section 6). Nobody sets them by hand. |
| 4 | Palette and material | One palette material for the whole kit. A state (healthy, infected, isolated) is a value set per instance, not one material per state. |
| 5 | Assemble | Prefabs and scenes, see the [architecture page](https://cybertrap-gc.github.io/Cybertrap/architecture/). Out of scope here. |
| 6 | Validate | Budget check (section 7) and registry line (see above). No license written, no merge. |

## 3. Folders and Git

| What | Where | Git |
|---|---|---|
| Sources (`.blend`, vector files, audio projects) | `Art/Source/<type>/` at the repository root, **outside** `Assets/` | LFS for `.blend` and audio |
| Exports made by the team | `Assets/_Art/<type>/` | LFS (`.fbx`, `.png`, `.wav`, `.ogg`, `.ttf`, `.otf`) |
| Third-party packs | `Assets/ThirdParty/<pack name>/` | LFS, unmodified |

`<type>` is one of `3D`, `2D` (illustrations, portraits, backgrounds), `Icons` or `Sound`. Third-party packs are filed **by pack**, not by type, so that one registry link covers one folder. Fonts are third-party only and follow the same rule.

- Sources stay outside `Assets/` so Unity does not try to import a `.blend` (it would need Blender on every machine, CI included).
- Keep a source only for what the team made or modified. Do not keep raw pack archives or unused files of a pack: the registry link is enough to get them back.
- Do not commit work files (`*.blend1`, renders, test exports).
- `.gitattributes` already routes these extensions to Git LFS. SVG is text and stays in plain Git.
- Never edit a third-party file in place. Copy it to `Assets/_Art/`, change the copy, and register both.
- `.meta` files are always committed with their asset (CONVENTIONS).

## 4. 3D models

| Rule | Value |
|---|---|
| Format | FBX, one file per piece (a desk, a chair, a server rack). No scene in an FBX. |
| Unit and scale | 1 Blender unit = 1 meter. Scale applied (1, 1, 1) before export. |
| Axes | Rotation and scale applied before export, so the model imports with no extra rotation. |
| Pivot | Center of the base, on the floor, so that a piece placed at a grid position stands on it. |
| Faces | Triangulated, normals outward, no loose geometry, no hidden faces. |
| UV | Every face maps onto the palette texture. No second UV set. |
| Content of the file | Mesh only. No camera, light, animation (except for pieces that need one) or collider. |

Triangle budgets, per prefab (all visible meshes of the piece):

| Piece | Budget | Note |
|---|---|---|
| Workstation | 1,400 | desk, chair, case, keyboard and screens merged |
| Employee | 700 | one base mesh, four color variants through the palette |
| Server rack | 300 | |
| Visible floor (one screen) | 100,000 | floor, walls, workstations, employees, outline included |

Other pieces are given a budget when they are first modeled, written in the registry line. The employee and server rack budgets are those of mockup board 07; the two others were raised after the first measurement (section 7).

## 5. Icons, fonts and sound

Sources vary a lot from one pack to another (SVG, PNG, OGG, MP3, FLAC, WAV). The rule is the same for all: the file in the repository follows the table below, whatever the pack ships.

### Icons

| Rule | Value |
|---|---|
| Source | SVG, one file per icon |
| Exported | Interface: the SVG itself, with white strokes, imported as a UI Toolkit vector image with *Preserve Viewport* on. 3D view: white on transparent PNG. **The color comes from the theme**, never from the file, so one icon serves every state and the crisis palette. |
| Set | [Lucide](https://github.com/lucide-icons/lucide) (validated). A symbol it lacks is drawn in its style. |
| Style | One style per layer of the interface. Do not mix a filled set and an outline set in the same screen. A symbol missing from the chosen set is drawn in its style or taken from a set that matches. |
| Shape | A state is told by its **shape** as well as its color, for color-blind players (healthy, suspect, infected, encrypted, isolated each have their own icon). |
| Atlas | Not needed for vector images. The PNG icons of the 3D view go in one atlas (section 6). |

About 40 icons are expected: host states, severities, roles, screens, actions, network equipment.

### Fonts

| Rule | Value |
|---|---|
| Format | TTF or OTF, static weights only for the weights the theme uses. |
| Characters | Full French accents, `₿` for the ransom, and tabular (fixed-width) digits where counters are shown. Check in the engine before choosing a font. |
| License | Most open fonts are under the SIL Open Font License: ship the `OFL.txt` with the font, and never sell the font alone. |
| Chosen | IBM Plex Sans (reading) and IBM Plex Mono (data, logo, clock, logs), validated. Fonts are set once in the theme, not screen by screen. |

### Sound

| Type | Format in the repository | Length | Notes |
|---|---|---|---|
| Interface and alert effects | WAV, 44.1 kHz, 16 bit, mono | under 5 s | trimmed, no clipping |
| Equipment sounds (keyboard, phone, printer) | WAV, 44.1 kHz, 16 bit, mono | under 10 s | |
| Ambience and room tone | OGG Vorbis | a loop of 30 to 60 s | cut so that it loops without a click |
| Music | OGG Vorbis, stereo | a loop of 1 to 3 min | |

- **Do not convert a long file to WAV.** A 10-minute WAV is about 50 MB in mono and 100 MB in stereo, which fills the Git LFS quota. Keep the source OGG, or cut a loop.
- **Same loudness for everyone.** Sources come from many authors at very different levels. Normalize each file (peak at -1 dBFS) and let the mixer groups (interface, effects, ambience, music) do the balance, not the file.
- **Licenses that ask for a credit** (CC BY and similar) are allowed, but the credit text is written in the registry line on the day the file is added, so that the credits screen (T177) can be built from the registry.
- **Licenses with restrictions** ("sampling", non-commercial, no derivatives) are refused, even for a prototype.

UI colors, sizes and spacing do not live in an asset: they come from the theme (`Assets/_Project/UI/Theme/`, CONVENTIONS).

## 6. Naming and Unity import

### Naming

English, `PascalCase` words separated by underscores, no spaces, no accents. A variant is a suffix (`_A`, `_B`).

| Prefix | Type | Example |
|---|---|---|
| `SM_` | static mesh (FBX) | `SM_Desk_A` |
| `T_` | texture | `T_Palette` |
| `M_` | material | `M_Palette` |
| `PF_` | prefab | `PF_Workstation_A` |
| `UI_` | icon or UI sprite | `UI_Padlock` |
| `SFX_` | sound effect | `SFX_Alert` |
| `AMB_` | ambience loop | `AMB_Office_Night` |
| `MUS_` | music | `MUS_Crisis_Pulse` |

Folder names are `PascalCase` too. A file is named after what it is, not after where it is used.

### Unity import

Enforced by presets. A model that needs another value is an exception written in its registry line.

| Asset | Settings |
|---|---|
| Model | Import materials off, import cameras and lights off, no collider, **Read/Write off**, mesh compression off, normals from the file, scale factor 1, Optimize Mesh on |
| Palette texture | 64 × 16 px, no mipmaps, point filtering, sRGB on, uncompressed |
| Icon atlas | Max 2048 × 2048, sRGB on, mipmaps off, normal quality compression |
| Short sound effect | Decompress On Load, mono |
| Ambience loop | Streaming, Vorbis, mono or stereo as the file |
| Music | Streaming, Vorbis, stereo |

Models of the 3D kit (`Assets/_Art/3D/Kit/`) also get their outline directions baked into the tangents at import (`OutlinePostprocessor`). A vertex with a red color of 0 is left without outline: thin parts and architecture use it.

A preset is applied by default through the Preset Manager (`ProjectSettings/`, changed in a dedicated PR requested by the lead).

## 7. Performance budget

### Reference machine

The budget is measured on **an ordinary company PC**: not recent, not an office relic.

- 4-core CPU of 2018 to 2020 class (Core i5 8th to 10th gen, Ryzen 5 3000 class)
- 8 GB of RAM
- Integrated graphics (Intel UHD or Iris Xe class), no dedicated GPU
- 1920 × 1080, Windows 10 or 11

Target: **60 frames per second** in the 3D view with the simulation running, and never below 30.
This is a working hypothesis of the project, not a figure from the GDD. It is confirmed by the first measurement and adjusted here if it is wrong.

### Budgets

| Measure | Limit | Where |
|---|---|---|
| Triangles in view | 100,000 | Stats window |
| Draw calls per floor | 250 | Frame Debugger |
| Textures | 1 palette + 1 icon atlas, no texture per object | review |
| Frame time | 16.6 ms (60 fps) on the reference machine | Profiler |

The triangle and draw call limits were raised after the first measurement, on a test assembly of the floors that is not in the
repository yet. The Paris floor, the heaviest, draws about 75,000 triangles with the outline and 163 draw calls with
the GPU Resident Drawer, far under the frame time limit, with screen space ambient occlusion off. To be confirmed on
the reference machine.

### How it is followed

1. **In every PR that adds or changes a 3D asset:** a screenshot of the Stats window for the scene, and the triangle count of the new prefab, in the PR description.
2. **At each end of sprint:** one measurement of the main floor on the reference machine (or the closest one available), added to the table below.
3. **When a limit is exceeded:** the owner of the asset fixes it, or changes the limit here in a PR that explains why.

| Date | Scene | Triangles | Draw calls | Frame time | Machine | Who |
|---|---|---|---|---|---|---|
| 2026-12-27 | Paris floor, static, development build | 75,100 | 163 | 1.5 ms | Core Ultra 7 155H, Intel Arc (not the reference machine) | lead |

### Not built yet

- An import script that checks the triangle count of a model against its budget and fails the import.
- The model preset itself.

Neither is part of T015. They need a board task.

## 8. Open points

| Point | Why it is open | Decided in |
|---|---|---|
| Real budgets | Raised after a first measurement, not yet measured on the reference machine | first run on that machine |
| Palette that changes during the crisis | Per-instance values or one material per state, to check with URP | T064 |
| WebGL | A lighter 3D view may need lower budgets | T083 |
