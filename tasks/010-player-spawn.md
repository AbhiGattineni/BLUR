# Task 010 — Player assignment + spawn

Status: TODO
Owner: Claude

## Goal

Four cars on the starting grid, each bound to one player slot. Human players drive their own cars; slots without a controller are filled by the AI.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 1 adds 4-player local split-screen. The design doc suggests 4 players plus 4 AI bots for an 8-car grid later; Phase 1 is 4 cars total. Player 1 is the keyboard (fallback); gamepads take the other slots in the order they connect. Builds on Phase 0 and assumes tasks 002-005 and 007-009 were verified in the Editor.

Design reference: `docs/GAME_DESIGN.md`, Section 5 Phase 1 and Section 7 Race structure.

## Scope

- A spawn manager (for example `Assets/_Project/Scripts/SpawnManager.cs`) that places 4 cars from the task 008 prefab on the starting grid, in order, facing along the track.
- Player assignment: slot 1 keyboard, slots 2-4 gamepads in connection order. Each car listens only to its own slot's input (from task 007).
- Slots with no controller are driven by the AI from task 005 (`AIOpponent.cs`), so a single player can still race 3 AI cars.
- The split-screen manager (task 009) gets one car per camera from this assignment.

## Out of scope

8-car grid, new tracks, new power-ups, per-player HUD (task 011), performance (task 012), online.

## Acceptance criteria

- Four cars spawn on the grid, in order, facing the right way.
- Keyboard drives slot 1 only. A connected gamepad drives its own slot only.
- Slots without a controller drive themselves with the AI and complete laps.
- Each split-screen camera follows the car of its slot.

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene, press Play with only the keyboard.
2. Drive slot 1 and watch the other 3 cars race on their own.
3. If a gamepad is available, connect it and check it drives its own slot.

## Blocked

(none)

## What changed

(none yet — Claude fills this in: files touched, how it was verified)
