# Task 009 — 4-player split-screen rendering

Status: DONE (code committed; waiting for the user to check it in the Unity Editor)
Owner: Claude

## Goal

Four cameras rendering at once in a 2x2 grid, one per player, so 4 people can race on one screen.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 1 adds 4-player local split-screen. The design doc calls for 2-player and 4-player horizontal/grid split-screen on a single TV or monitor using multiple gamepads. This task is the 4-player grid. 2-player horizontal split comes later if the playtest asks for it. Builds on Phase 0 and assumes tasks 002-005 were verified in the Editor.

Design reference: `docs/GAME_DESIGN.md`, Section 2 Local Couch Multiplayer and Section 5 Phase 1.

## Scope

- A split-screen manager (for example `Assets/_Project/Scripts/SplitScreenManager.cs`) that creates and lays out 4 cameras in a 2x2 grid, each following one car (reuse `FollowCamera.cs`).
- Each camera renders only its own quadrant. No camera may show another player's view.
- The layout must work at the target 60 FPS with 4 cameras (task 012 measures and fixes performance; this task just builds the layout).
- Keep the single-player view working: with 1 player, that player gets the full screen.

## Out of scope

Spawning and grid placement (task 010), per-player HUD (task 011), performance fixes (task 012), 2-player horizontal split, online.

## Acceptance criteria

- With 4 cars in the scene, the screen shows 4 quadrants, each following a different car.
- No quadrant shows another player's camera view.
- With 1 car, the view is full screen.
- The game still runs (frame rate is measured in task 012, not here).

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene with 4 cars, press Play.
2. Check each quadrant follows the right car and nothing overlaps or renders twice.

## Blocked

(none)

## What changed

Files:

- Added `Assets/_Project/Scripts/SplitScreenManager.cs`:
  - Creates one camera (`PlayerCamera_1` to `_4`) per target car, each with a `FollowCamera`.
  - With 1 car, its camera is full screen. With 2 to 4 cars, the screen is a 2x2 grid: P1 top-left, P2 top-right, P3 bottom-left, P4 bottom-right.
  - Each camera's viewport is limited to its own quadrant, so no view overlaps another.
  - The scene's Main Camera becomes a backdrop that renders no objects and only clears the screen to black, so unused quadrants are black rather than garbage.
  - Each car's Nitro FOV kick is sent to that player's own camera.
- Changed `Assets/_Project/Scripts/PowerUpHolder.cs`: added `SetCamera(FollowCamera)`. If no split-screen manager sets one, it falls back to the Main Camera as before.
- Changed `Assets/_Project/Scripts/Editor/SetupPrototypeScene.cs`:
  - Builds a `SplitScreen` object targeting `PlayerCar`, so a single player sees one full-screen view.
  - Removes the old `FollowCamera` from the Main Camera.
  - A re-run replaces `SplitScreen`.
- Changed `Assets/_Project/Scripts/Editor/CarPrefabBuilder.cs`: removed the now-unused single-camera setup.
- Task 010 has `SpawnManager` fill the target list with the 4 grid cars.

How it was verified: Claude can't run the Unity Editor or compile C# here, so this hasn't been playtested, and the frame rate is measured in task 012. The viewport maths was checked by hand for 1 to 4 players.

How to verify (before task 010; after it, use task 010's steps instead):

1. Run **BLUR > Setup Prototype Scene**, save, and press Play. You should see one full-screen view following the orange car.
2. Stop. Select `SplitScreen` and add `AICar` to **Targets** so the list has 2 entries. Press Play. The top-left quadrant follows the orange car, the top-right follows the blue car, and the bottom half is black.
3. Check nothing renders twice or overlaps.
