# 0001. Unity 6.3 LTS with the Universal Render Pipeline (URP)

- **Date**: 2026-12-14
- **Status**: accepted
- **Deciders**: dev lead, reviewed by the team in the pull request
- **Board task**: T001 (story US01)

## Context

The GDD names Unity as the working hypothesis: a 3D view and 2D interfaces in the same project. The constraints that matter for this choice:

- Eight developers, no artist, four months. The look is deliberately plain: sober, corporate, low poly and flat colours (US81), with a palette that turns red during the crisis.
- The game runs on classroom PCs and must stay at 60 images per second with more than 3,000 simulated hosts (T044, US70).
- A WebGL build is in the "nice to have" column of the GDD (US71, feasibility test T083 in sprint 6).
- The engine version cannot change during the project without a dedicated PR (see AGENTS.md).

## Options considered

**Unity version**

1. **6.3 LTS (6000.3.x)**. Released in December 2025, several months of patches, supported until December 2027, so it covers the whole project. The CI image used by GameCI exists for this line.
2. **6.7 LTS**. Released on 9 December 2026, days before the project started. Newest features, but no patch history and the tools around it (CI images, packages) have had no time to settle.

**Render pipeline**

1. **URP.** Runs on every platform Unity supports, WebGL included. Its source is public and easier to customise than the Built-in pipeline, which suits a stylised look and a palette that switches during the game.
2. **HDRP.** Aimed at high-end desktop and consoles, with no WebGL support. Its realism costs performance we do not have to spend, and the GDD does not ask for it.
3. **Built-in.** Deprecated by Unity: still maintained through the 6.7 LTS lifecycle, but not a base for a new project. Changing pipeline later is long and costly, because shaders and materials differ.

## Decision

- **Unity 6.3 LTS, patch `6000.3.PATCH`**, pinned in `ProjectSettings/ProjectVersion.txt`.
- **URP**, created from the Unity Hub template **Universal 3D**. Not "Universal 3D sample", which brings demo scenes and assets we would have to delete.

Why URP, in one line for each need of this project:

- **PC and WebGL with one pipeline.** HDRP cannot do WebGL, and URP is the only option that is both current and complete.
- **Performance on classroom PCs.** Our target is a lot of simple objects, not realistic lighting.
- **A look we can build ourselves.** Flat colours and low poly are easy in URP, including a global palette change for the crisis.
- **No dead end.** Built-in is deprecated and switching later is expensive.

## Consequences

- Materials and shaders must be URP-compatible (URP Lit, URP Unlit, Shader Graph). This is written in AGENTS.md and CONVENTIONS.md.
- **Asset packs matter.** A pack made for the Built-in pipeline shows pink in URP and must be converted with the Render Pipeline Converter. Check URP support before choosing a pack (T012, T013).
- The template creates a PC and a mobile pipeline asset. We keep the PC one for the game and decide later whether WebGL needs a lighter quality level (T083).
- If the WebGL test shows the 3D view is too heavy, the fallback is a lighter 3D view, as the GDD allows (US71), not a change of pipeline.
- Moving to a newer Unity version is a dedicated PR, announced to the team, with a new decision record. We expect to stay on 6.3 until delivery.

## References

- [Choose a render pipeline](https://docs.unity3d.com/Manual/choose-a-render-pipeline.html), Unity manual (platform support of URP and HDRP).
- [Render pipeline feature comparison](https://docs.unity3d.com/Manual/render-pipelines-feature-comparison.html), Unity manual.
- [Choose a render pipeline, Unity 6.5 edition](https://docs.unity.com/en-us/engine/6000.5/manual/render-pipelines/choose-a-render-pipeline/pipeline), where the deprecation of the Built-in pipeline is stated.
- [Create a new project that uses URP](https://docs.unity3d.com/Manual/urp/creating-a-new-project-with-urp.html), Unity manual (the "Universal 3D" template).
