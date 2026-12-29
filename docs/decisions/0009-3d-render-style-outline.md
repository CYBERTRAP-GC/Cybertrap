# 0009. Render style of the 3D floors: flat colors with an outline

- **Date**: 2026-12-21
- **Status**: proposed. Written in the [art charter](../ART_CHARTER.md) (T042); still to be confirmed by a GPU measure on the target PC.
- **Deciders**: dev lead
- **Board task**: T029 (feeds T042, T043, T064)

## Context

The mockups (board 06) propose three ways to render the floors in flat colors, from the same palette: A without any effect, B with an outline around each volume, C with a soft shadow under each object. The GDD asks for a readable, simple look. The preference of the mockups is B, with a one-day GPU spike and C as the fallback (hypotheses H9 and H14).

T029 was done as a reduced test: one test floor (20 workstations, 24 employees, 3 racks, isometric camera) in the three tracks, built from the validated palette with generated blockout meshes. The scenes are rebuilt by the menu `Cybertrap > Art > Build style test floors (A, B, C)` (module `Assets/_Project/Sandbox/StyleTest`).

## Options considered

1. **A, flat colors only.** No cost. Objects float on the floor and a monitor merges with its desk.
2. **B, flat colors and an inverted hull outline.** Every volume is separated from the next: the best readability. One more draw per object (121 more on the test floor). A version with a width fixed on screen and smoothed normals in the models is about 2 days of work.
3. **C, flat colors and a contact shadow quad.** About half a day. Objects are anchored, but volumes stay less distinct from each other.

Measure in the Editor (camera rendered 150 to 200 times in a render target): A 4.05 ms, B 4.11 ms, C 4.10 ms at 4K, same at 1080p. The time does not depend on the resolution, so it is dominated by the CPU of the Editor and says nothing about the GPU.

## Decision

Take **B** as the render style, and **C** as the fallback if the GPU measure on the target PC is bad or if the outline costs too much in the model pipeline.

## Update, 2026-12-28

- The real outline is built: width fixed on screen, smoothed directions baked into the tangents at import.
- B is kept on furniture and equipment. The architecture and the characters have no outline.
- Measured in a development build on a test floor (not the reference machine): the outline and the contact shadows together cost about 0.1 ms of GPU time on integrated graphics. With the GPU Resident Drawer, now on, the floor takes 163 draw calls instead of about 870.
- FBX pieces of the kit went through the pipeline (H14). The model import preset is still missing.
- In crisis, the 3D shifts through the light and the outline color; the palette texture does not change.

## Consequences

- To do before T042 is closed: a player build with a GPU timing, on the weakest PC of the classroom.
- The spike shader (`OutlineHull.shader`) works on boxes only and has a width in meters. The real one needs a width fixed on screen and smoothed normals baked into each model. The model rules (T043) must say so.
- The color of the outline and its crisis variant (T064) go in the material, so the palette change in crisis needs no other asset.
- **H14 stays open**: one real asset (Blender, FBX, import preset) has not been through the pipeline. It needs Blender and a model import preset, which is a `ProjectSettings/` change in a dedicated PR.
- The light tones of the 3D kit (floor, desks, walls) were read by eye on mockup board 15 and are in the theme (`KitTones`). T042 must confirm them. `ASSET_NEEDS.md` says the 3D palette has the same values as the interface palette: this is wrong for these tones.
- The crisis row of `T_Palette.png` is not used by the test floors. It can go if the crisis shift of the 3D goes only through the light.
- The `Sandbox` folder is removed once T042 is closed. The scenes can be rebuilt from this commit.
