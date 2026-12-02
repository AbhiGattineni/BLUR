# Task 005 — AI opponent and lap timer

Status: DONE (code committed; waiting for the user to check it in the Unity Editor)
Owner: Claude

## Goal

One AI opponent racing the same oval, and a lap timer so the player can see lap times.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 0 is a prototype: one car, one oval track, drive and steer, one Nitro power-up, one AI opponent, a lap timer. No menus, no split-screen, no online yet. The track's centerline waypoints from task 003 are in the scene in driving order — use them. Laps per race: 3 is the suggestion in the design doc, but Phase 0 just needs lap timing, not a race-end rule.

Design reference: `docs/GAME_DESIGN.md`, Section 7, Phase 0 and Race structure.

## Scope

- New script `Assets/_Project/Scripts/AIOpponent.cs` (or similar): the AI car follows the track waypoints at a target speed, steers toward the next waypoint, and keeps a steady pace. It uses the same car setup as the player (same controller or a simplified version of it). No rubber-banding, no power-up use.
- A second car in the scene for the AI, a different color from the player's car so they are easy to tell apart.
- New script `Assets/_Project/Scripts/LapTimer.cs` (or similar): detects laps for the player using checkpoints (for example four checkpoints around the track plus the start line, in order). A lap only counts when the checkpoints are passed in order — driving backwards across the line must not count.
- A minimal HUD: current lap time, last lap time, and best lap time. Use Unity's built-in UI text. No menus.

## Out of scope

More AI opponents, AI difficulty levels, race-end or win rules, series scoring, damage or health, other power-ups, sound, split-screen, online.

## Acceptance criteria

- The AI car drives the full loop on its own without hitting barriers, getting stuck, or leaving the road.
- The AI laps at a steady pace, roughly comparable to a casual player.
- The HUD shows current, last, and best lap times for the player.
- A lap counts only when the checkpoints are passed in order. Crossing the line backwards does not count.

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene, press Play.
2. Watch the AI car complete a lap without incident.
3. Drive a lap yourself and check the times update. Try crossing the line backwards and confirm no lap is counted.

## Blocked

(none)

## What changed

Files:

- Added `Assets/_Project/Scripts/AIOpponent.cs`: drives the car through the same `CarController` as the player.
  - Steers toward the next waypoint and moves on to the next one when within 10 m or once it's behind the car.
  - Holds a steady `targetSpeed` of 22 m/s: full throttle below it, coasting above it. The player's top speed is 30 m/s.
  - No rubber-banding and no power-ups.
- Added `Assets/_Project/Scripts/Checkpoint.cs`: a trigger with an `index` (0 = start/finish line).
- Added `Assets/_Project/Scripts/LapTimer.cs`, on the player car:
  - The first crossing of the start line starts the clock. A lap counts only after checkpoints 1, 2, 3 and 4 are hit in order and then the start line again.
  - Out-of-order hits are ignored, so driving backwards never counts.
  - HUD in the top-right corner: LAP (current), LAST and BEST times, drawn with built-in IMGUI (`OnGUI`).
- Changed `Assets/_Project/Scripts/CarController.cs`: added `useExternalInput` and `SetInput(throttle, steer)` so the AI can drive. Keyboard input is unchanged for the player.
- Changed `Assets/_Project/Scripts/Editor/SetupPrototypeScene.cs`:
  - Adds `PrototypeTrack/Checkpoints` with `Checkpoint_0` (on the start line) to `Checkpoint_4`: invisible triggers spread evenly around the loop.
  - Adds `LapTimer` to `PlayerCar`.
  - Builds a blue `AICar` in the outer grid slot, with `AIOpponent.waypoints` set to the track's `Waypoints`.
  - A re-run also replaces `AICar`.

How it was verified: Claude can't run the Unity Editor or compile C# here, so this hasn't been playtested. The AI's corner speed was checked against the car's steering limits: it needs about 28 deg/s in the 45 m corners and the car can turn about 66 deg/s at that speed. Cutting corners between waypoints moves it less than 1 m off the centerline on a 16 m road.

How to verify:

1. Open the Prototype scene, run **BLUR > Setup Prototype Scene** again, then press Ctrl+S.
2. Press Play. The blue AI car should drive off on its own and lap steadily, about 24 s per lap, without touching the barriers.
3. Drive a lap yourself. LAP starts counting when you cross the start line. After a full lap, LAST and BEST fill in.
4. Turn around and cross the start line backwards. No lap should be counted.
5. To change the AI's pace, select `AICar` and change `AIOpponent > Target Speed`.
