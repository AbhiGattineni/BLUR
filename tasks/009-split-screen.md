# Task 009 — 4-player split-screen rendering

Status: TODO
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

(none yet — Claude fills this in: files touched, how it was verified)
