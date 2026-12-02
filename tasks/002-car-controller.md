# Task 002 — Car controller (drive and steer)

Status: TODO
Owner: Claude

## Goal

A drivable arcade car in the Prototype scene: accelerate, steer, brake, and reverse. It must feel fun before anything else is built.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 0 is a prototype: one car, one oval track, drive and steer, one Nitro power-up, one AI opponent, a lap timer. No menus, no split-screen, no online yet. Controls: gamepads are primary for couch play, keyboard is the fallback for testing. For this task, keyboard only (WASD or arrow keys). Phase 1 moves to gamepad input; do not add the Input System package here — use Unity's built-in legacy Input Manager so there is no package setup.

Design reference: `docs/GAME_DESIGN.md`, Section 7, Phase 0 and Controls.

## Scope

- New script `Assets/_Project/Scripts/CarController.cs`: Rigidbody-based arcade driving. No wheel colliders — keep it simple.
  - Acceleration and top speed, steering that scales down at high speed, brake, and reverse.
  - Mild drag and grip so the car does not slide forever or spin out at low speed.
  - Tunable values exposed as public fields (top speed, acceleration, steering, brake force).
- A placeholder car in the Prototype scene, built from primitives only (a box body, a cabin box, four cylinder wheels or a simple box — no external models). Distinct color so it is easy to see.
- A follow camera that trails behind the car and looks ahead of it. No split-screen.

## Out of scope

Track (task 003), Nitro (task 004), AI opponent and lap timer (task 005), menus, UI, sound, gamepad input.

## Acceptance criteria

- Pressing Play in the Prototype scene shows the car on a flat ground plane.
- W or Up accelerates, S or Down brakes and reverses, A/D or Left/Right steers.
- The car reaches a top speed that feels fast but controllable, stops when braking, and can reverse.
- The camera follows smoothly and the car never leaves the camera's view while driving straight.

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene, press Play.
2. Drive with WASD or arrow keys. Check acceleration, steering, braking, and reversing.
3. Note anything that feels wrong (too slidey, too slow, steering too sharp) in task 006.

## Blocked

(none)

## What changed

(none yet — Claude fills this in: files touched, how it was verified)
