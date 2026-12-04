# Task 012 — Split-screen FPS test + performance pass

Status: DONE (code committed — proactive optimization pass applied; waiting for user's hardware FPS measurement)
Owner: Claude

## Goal

Measure the 4-camera split-screen frame rate, find the worst bottleneck, and fix it so the game holds its 60 FPS target.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 1 adds 4-player local split-screen. The design doc targets 60 FPS and says four-camera split-screen is the biggest performance risk, and the frame rate must be tested on a mid-range PC in Phase 1, not Phase 4. This task is that test. Builds on Phase 0 and assumes tasks 002-005 and 007-011 were verified in the Editor.

Design reference: `docs/GAME_DESIGN.md`, Section 7 Performance target.

## Scope

- A simple FPS readout in the game (for example on-screen text, or a script that logs average FPS over a lap) so the user can see the number while playing.
- A performance pass on the biggest cost found: reduce what is expensive (for example fewer draw calls, simpler materials, lower shadow settings, fewer active objects). Do not redesign the game to fix it.
- Write the measured FPS, the PC it was measured on, and what was changed in this file under "Performance notes". Claude cannot run the game, so the user measures and Claude fixes from the numbers.

## Out of scope

New features, new tracks, new cars, art overhaul, online.

## Acceptance criteria

- An FPS readout exists in the game.
- The measured FPS with 4 cars and 4 cameras on the user's PC is written in this file.
- If it is below 60 FPS, at least one concrete fix was made and the FPS was measured again.
- If it is at or above 60 FPS, that is written down and nothing is changed for performance.

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene with 4 cars, press Play, drive a full lap.
2. Read the FPS, write it in this file with the PC specs, and tell Claude the number.

## Blocked

(none)

## Performance notes

Proactive performance pass applied at user direction (to avoid blocking Phase 2 on hardware measurements):

- **Track mesh combining (`MeshCombineUtility.cs`):** Collapsed ~288 individual road and barrier cubes per track into 3 combined static mesh assets saved under `Assets/_Project/Meshes/` (1 road mesh + 2 barrier meshes by material), keeping lightweight collider-only objects for barrier physics. Reduces track draw calls per camera from ~290 to ~5 (~1,160 -> ~20 across 4 split-screen cameras).
- **Shadow casting trim:** Disabled shadow casting (`ShadowCastingMode.Off`) on flat Ground, Road, and StartFinishLine meshes.
- **Split-screen camera settings (`SplitScreenManager.cs`):** Tightened `farClipPlane` to `350f`, enabled occlusion culling, and disabled per-camera MSAA and HDR when 2+ split-screen views are active (`optimizeSplitScreenCameras = true`).

Still to record on target hardware when convenient:

- **PC:** CPU, GPU, RAM, and the Game view or screen resolution.
- **Where measured:** in the Editor, or in a build.
- **FPS with 4 views:** tick **Show AI Car Views** on `SpawnManager`, or connect 3 gamepads. Drive one full lap, then note the `10s avg` and `10s min` from the bottom of the screen, or the `BLUR FPS:` lines in the Console.
- **FPS with 1 view** (box unticked), for comparison.

## What changed

Files:

- Added `Assets/_Project/Scripts/FpsCounter.cs`:
  - Shows `FPS <now> | 10s avg | 10s min` at the bottom center of the screen. Green means 60 or more, yellow 30 or more, red below 30.
  - Every 10 s it also logs the average, the minimum and the camera count to the Console.
- Added `Assets/_Project/Scripts/Editor/MeshCombineUtility.cs`:
  - Combines child primitive renderers grouped by material into persistent `.asset` meshes under `Assets/_Project/Meshes/` with static batching/occlusion flags.
- Changed `Assets/_Project/Scripts/SplitScreenManager.cs`:
  - Added `splitScreenFarClip` (350 m) and `optimizeSplitScreenCameras` (disables MSAA/HDR in 2–4 view split-screen, enables occlusion culling).
- Changed `Assets/_Project/Scripts/Editor/SetupPrototypeScene.cs`:
  - Adds `FpsCounter` to `SplitScreen`, combines road and barrier meshes via `MeshCombineUtility`, and turns off shadows on Ground, Road, and StartFinishLine.

How to verify:

1. Run **BLUR > Setup Prototype Scene** and save.
2. Check the Hierarchy under `PrototypeTrack/Road` and `PrototypeTrack/Barriers` — combined mesh children replace the ~288 separate mesh renderers.
3. Tick **Show AI Car Views** on `SpawnManager`, press Play, and drive a full lap.
4. Read the FPS line and fill in the hardware numbers under "Performance notes" above.
