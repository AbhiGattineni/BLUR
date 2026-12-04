# Task 017 — 3 distinct playable tracks (`TrackBuilder` + themed environments)

Status: DONE (code committed; waiting for Unity Editor verification)
Owner: Claude

## Goal

Provide 3 distinct fictional track environments built with smooth closed loops, combined static meshes (for 60 FPS split-screen), themed lighting/barriers/landmarks, 8-car start grids, 48 AI waypoints, 6 checkpoints, and rows of all 6 power-up pickups.

## Context

Design doc scope lock (`docs/GAME_DESIGN.md` Sections 5 & 7): 3 distinct track environments.

## Acceptance criteria

- `TrackBuilder` defines 3 distinct tracks:
  1. **Sunbelt Oval** (`Track_SunbeltOval.unity`): high-speed desert stadium oval, warm desert ground & lighting, terracotta/white barriers.
  2. **Harbor Circuit** (`Track_HarborCircuit.unity`): technical coastal circuit with a north chicane and sweeping dockside turns, water-blue backdrop, cobalt/white barriers.
  3. **Neon Canyon** (`Track_NeonCanyon.unity`): twilight canyon street circuit with fast S-curves, dark slate road, neon magenta & electric cyan barriers.
- Editor menus allow building any track into the active scene (**BLUR > Build Track > ...**) or generating all 3 `.unity` scenes at once (**BLUR > Build All 3 Track Scenes**) and registering them in Build Settings.
- **BLUR > Setup Prototype Scene** continues to work cleanly by building Sunbelt Oval in the open scene.
- Every track combines its road, barriers, start arch, and landmarks into persistent static mesh assets under `Assets/_Project/Meshes/` via `MeshCombineUtility`.
- Every track attaches `TrackInfo` with `displayName` and `nextSceneName` so races can display the track name and cycle tracks.

## How to verify

1. In Unity, run **BLUR > Build All 3 Track Scenes**.
2. Open each generated scene under `Assets/_Project/Scenes/` (`Track_SunbeltOval`, `Track_HarborCircuit`, `Track_NeonCanyon`) and confirm distinct layouts, colors, lighting, start arches, power-up rows, and 8 start grid slots.
3. Press Play in each scene and confirm smooth driving around the loop with no barrier overlap or missing colliders.

## Blocked

(none)

## What changed

Files:

- Added `Assets/_Project/Scripts/TrackInfo.cs`: stores track ID, display name, description, and next scene name on each track root.
- Added `Assets/_Project/Scripts/Editor/TrackBuilder.cs`: Catmull-Rom arc-length loop generator, combined-mesh builder, 3 distinct track presets, and **BLUR > Build All 3 Track Scenes** menu.
- Changed `Assets/_Project/Scripts/Editor/SetupPrototypeScene.cs`: delegates **BLUR > Setup Prototype Scene** to `TrackBuilder` (Sunbelt Oval).
