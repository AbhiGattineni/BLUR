# Task 002 — Car controller (drive and steer)

Status: DONE (code committed; waiting for the user to check it in the Unity Editor)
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

Files added:

- `Assets/_Project/Scripts/CarController.cs`: Rigidbody arcade driving, with no wheel colliders. Tunable public fields: `topSpeed` (30 m/s), `acceleration`, `reverseTopSpeed`, `reverseAcceleration`, `brakeForce`, `coastDrag`, `steering` (deg/s), `highSpeedSteering` (how much steering is left at top speed), `minSpeedToSteer`, `grip`. Input is legacy Input Manager `Vertical`/`Horizontal` (WASD + arrows). Collider is frictionless; grip is done in code by bleeding off sideways velocity. X/Z rotation is frozen, so the car can't flip.
- `Assets/_Project/Scripts/FollowCamera.cs`: smoothed chase camera that sits behind and above the car and looks at a point ahead of it.
- `Assets/_Project/Scripts/Editor/CreatePlayerCar.cs`: menu item **BLUR > Create Player Car (Task 002)**. It builds, in the open scene: a 200x200 m `Ground` plane (only if none exists), the orange primitive `PlayerCar` (body, cabin, 4 cylinder wheels), and a `FollowCamera` on the Main Camera with the car as its target. Materials are saved to `Assets/_Project/Materials/`. You can run it again; it replaces the old `PlayerCar`.

Why an Editor script: task 001 (the Unity project and the Prototype scene) isn't in the repo yet, and Claude can't open Unity to edit the scene. One menu click builds the same setup and can be re-run. Task 003 uses the same approach.

How it was verified: Claude couldn't open the Unity Editor or compile C# in this environment, so nothing has been playtested. The code was reviewed by hand against the Unity 6 APIs (`Rigidbody.linearVelocity`/`linearDamping`, `PhysicsMaterial`).

How to verify (user, in the Unity Editor, after task 001):

1. Pull this commit into the project folder.
2. Unity 6 projects often default to the new Input System only. Go to Edit > Project Settings > Player > Other Settings > **Active Input Handling** and set it to **Both**. Unity restarts. Without this the car won't respond, and the Console says why.
3. Open `Assets/_Project/Scenes/Prototype.unity`.
4. Menu **BLUR > Create Player Car (Task 002)**, then save the scene (Ctrl+S).
5. Press Play. Drive with WASD or the arrow keys: accelerate, steer, brake with S/Down until stopped, keep holding to reverse.
6. To tune, select `PlayerCar` and change the `CarController` fields (and `FollowCamera` on Main Camera) during Play. Note good values and anything that feels wrong in task 006.
