# Task 012 — Split-screen FPS test + performance pass

Status: DOING (FPS readout done; waiting for the user's FPS measurement)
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

Waiting for the user's measurement. Claude can't run the game, so it can't measure FPS or pick a fix without numbers. Nothing has been changed for performance yet. That's deliberate: the task says to change nothing if the game already holds 60 FPS.

Please write these here:

- **PC:** CPU, GPU, RAM, and the Game view or screen resolution.
- **Where measured:** in the Editor, or in a build. The Editor usually runs slower than a build.
- **FPS with 4 views:** tick **Show AI Car Views** on `SpawnManager`, or connect 3 gamepads. Drive one full lap, then note the `10s avg` and `10s min` from the bottom of the screen, or the `BLUR FPS:` lines in the Console.
- **FPS with 1 view** (box unticked), for comparison.

If the 4-view number is below 60, Claude makes a fix from these numbers and you measure again. The likely suspects, cheapest first:

1. Real-time shadows rendered by 4 cameras.
2. Around 290 separate track pieces: the road and barrier segments.
3. URP render scale and anti-aliasing.

## What changed

Files:

- Added `Assets/_Project/Scripts/FpsCounter.cs`:
  - Shows `FPS <now> | 10s avg | 10s min` at the bottom center of the screen. Green means 60 or more, yellow 30 or more, red below 30.
  - Every 10 s it also logs the average, the minimum and the camera count to the Console.
- Changed `Assets/_Project/Scripts/Editor/SetupPrototypeScene.cs`: adds `FpsCounter` to the `SplitScreen` object.

How it was verified: Claude can't run the Unity Editor or compile C# here, so this hasn't been playtested. The code was reviewed by hand.

How to verify:

1. Run **BLUR > Setup Prototype Scene** and save.
2. Tick **Show AI Car Views** on `SpawnManager`, press Play, and drive a full lap.
3. Read the FPS line and fill in "Performance notes" above.
