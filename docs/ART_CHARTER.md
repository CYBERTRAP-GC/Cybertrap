# Art charter

What the game looks like, and the rules an asset follows to belong to it. Board: T042 (US81). Formats and budgets: [ASSET_PIPELINE.md](ASSET_PIPELINE.md). Quantities and load: [ASSET_INVENTORY.md](ASSET_INVENTORY.md).

**Status: proposed (2026-12-28), to be presented to the team.** The theme (`Assets/_Project/UI/Theme/UITheme.asset`) is the source of every color and visual value: the tables below describe it, they do not replace it.

## 1. Intent

The GDD asks for a clean, sober, corporate style whose palette turns to red when the crisis is declared.

- **Low poly and flat colors.** No texture per object, no realistic material.
- **Readable first.** The state of a host is read at a glance, from the isometric view.
- **One look for the 3D and the interface.** Both take their colors from the theme, and both turn with the crisis.

## 2. Tracks tested

Three renders were compared on the same test floor ([ADR 0009](decisions/0009-3d-render-style-outline.md), mockup board 06).

| Track | Render | Result |
|---|---|---|
| A | flat colors only | rejected: objects float and merge with each other |
| B | flat colors and an outline | **retained**, on furniture and equipment only |
| C | flat colors and a contact shadow | fallback if the outline costs too much |

On the first real models, B got two limits:

- **No outline on the architecture.** Walls and floors are modules placed end to end, and an outline draws a break every 2 m.
- **No outline on the characters.** It made them busier without making them easier to read.

Thin parts (legs, keyboard, drawer fronts) have no outline either: they would turn into dark blots.

## 3. Color

Rules:

- No color is typed in a screen, a shader or a material by hand. A material that needs a theme value copies it from the theme.
- The palette texture of the 3D kit (`T_Palette.png`) is generated from the theme, never painted.
- A state is never told by color alone (section 7).

### Interface

| Role | Day | Crisis |
|---|---|---|
| Night (background) | `#0C1218` | `#160D10` |
| Slate | `#131B24` | `#211419` |
| Surface | `#1B2733` | `#2D1B21` |
| Rule | `#2A3846` | `#4A2A33` |
| Text | `#E4EAF0` | `#E4EAF0` |
| Accent text | `#4C9BE8` | `#FF6B78` |
| Accent fill | `#4C9BE8` | `#C8283A` |

### 3D kit

| Tone | Color | Tone | Color |
|---|---|---|---|
| Floor | `#D5DDE5` | Equipment | `#3A4756` |
| Floor, alternate | `#CBD4DD` | Equipment platform | `#445261` |
| Wall | `#D7DEE6` | Plant | `#3F7E5C` |
| Glass | `#CFE3F4` | Plant pot | `#8A6B52` |
| Desk top | `#ECF1F4` | Counter | `#94A3B3` |
| Skin | `#E7C3A0` | Clothing | `#5B7FA6` |
| Floor of a zone | `#B4C0CD` | | |

## 4. 3D

- Isometric, orthographic view. 1 unit is 1 meter.
- Low poly with simple bevels on the furniture: one level of detail for the whole kit.
- One palette material for the kit, plus glass, screens and outline (`Assets/_Art/3D/Kit/Materials/`).
- Outline: inverted hull, 1.6 px wide at 1080p whatever the zoom, night color of the theme, with a crisis variant.
- Meeting room partitions are full height, in clear glass (15 % opacity), so that what stands behind stays visible.
- In the test renders, a soft contact shadow anchors the furniture. It is not part of the kit yet: it comes with the assembly of the floors.

## 5. Crisis shift

The decor keeps its own colors: **the light changes**. One value, from 0 (day) to 1 (crisis), drives the sun, the flat ambient light, the outline, the background and the labels drawn over the floor, over a duration set in the theme.

Host screens, floor tiles and pictograms are unlit: **a state color is the same by day and in crisis.**

## 6. Interface

- Dark, sober, close to an administration workstation.
- Fonts: IBM Plex Sans for reading, IBM Plex Mono for data, logo, clock and logs.
- Icons: [Lucide](https://lucide.dev), line style, stored in white and tinted by the theme.
- Components: the interface kit (`Assets/_Project/UI/Kit/`). A screen is built from it rather than from new styles.

## 7. Host states

| State | Color | Pictogram (Lucide) |
|---|---|---|
| Healthy | `#8FB7D9` | `check` |
| Suspect | `#F0BE5A` | `circle-question-mark` |
| Infected | `#F2733A` | `bug` |
| Encrypted | `#A3172B` | `lock` |
| Isolated | `#8E7CE0` | `ban` |

On the 3D floors, a desk takes the color of its state on its screens and on a floor tile, with the pictogram above it. **A healthy desk shows no pictogram**: the floor stays quiet, and a badge means something happened.

## 8. Rendering

- GPU Resident Drawer: on, on the PC pipeline asset.
- Screen space ambient occlusion: off in `PC_Renderer`, it is not part of this look. It shades flat colors, and on a test floor it took the GPU time on integrated graphics from 1.0 to 2.3 ms and the triangle count from 75,000 to 121,000.

## 9. Open points

- Presentation to the team.
- Measure of the frame time on the reference machine.
- Per site variants (light, tints, props) of Paris, London, Stockholm and Istanbul.
- Color blindness: states rely on the pictograms; the palette has not been checked with a simulator.
- The title screen and the light or dark crisis cell.
