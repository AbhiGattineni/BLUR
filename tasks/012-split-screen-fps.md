# Task 012 — Split-screen FPS test + performance pass

Status: TODO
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

(none yet)

## What changed

(none yet — Claude fills this in: files touched, how it was verified)
