# Task 007 — Input System + controls mapping

Status: TODO
Owner: Claude

## Goal

Replace the Phase 0 keyboard-only legacy input with Unity's Input System, mapped for gamepads (primary) and keyboard (fallback), ready for 4 players.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 1 adds 4-player local split-screen. The design doc says gamepads are primary for couch play and keyboard is the fallback for testing, one button fires the held power-up, one button brakes and reverses, and the mapping must be set before building input. Phase 0 (task 002) used the legacy Input Manager (`Vertical`/`Horizontal`); that must be rewired, not left alongside. Builds on Phase 0 and assumes tasks 002-005 were verified in the Editor.

Design reference: `docs/GAME_DESIGN.md`, Section 5 Phase 1 and Section 7 Controls.

## Scope

- Install the Unity Input System package (via `Packages/manifest.json`, no other new packages).
- Create an input actions asset (for example `Assets/_Project/Input/PlayerInputActions.inputactions`) with one action map for driving: Accelerate, Steer, BrakeReverse, FirePowerUp.
- Bindings: gamepad (left stick or d-pad to steer, right trigger to accelerate, left trigger or one button to brake/reverse, one button to fire) and keyboard (WASD or arrows to drive, Space to fire). Write the exact mapping in this file under "Controls mapping" when done.
- Rewire `CarController.cs` (and `PowerUpHolder.cs`) to read from the new input actions instead of the legacy Input Manager. The car must still drive exactly as in Phase 0 when using the keyboard.
- Set Active Input Handling to Both in Project Settings so the change does not break the Editor, and note the setting in this file.

## Out of scope

Split-screen cameras (task 009), spawning 4 cars (task 010), per-player HUD (task 011), new power-ups, online.

## Acceptance criteria

- The Input System package is installed and the actions asset exists.
- Keyboard drives the car exactly as before (WASD/arrows, Space fires Nitro).
- A connected gamepad drives the car: stick steers, trigger accelerates, brake/reverse and fire buttons work.
- The controls mapping is written in this file.
- No legacy Input Manager reads remain in the driving code.

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene, press Play.
2. Drive with the keyboard, then with a gamepad if one is connected.
3. Check every binding in the mapping, including brake/reverse and Space/button fire.

## Blocked

(none)

## Controls mapping

(none yet — Claude fills this in)

## What changed

(none yet — Claude fills this in: files touched, how it was verified)
