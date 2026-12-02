# Task 008 — Arcade vehicle template

Status: TODO
Owner: Claude

## Goal

Turn the Phase 0 player car into a reusable vehicle template (prefab) so 4 cars can spawn from it, each with its own color and input.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 1 adds 4-player local split-screen. Phase 0 built one car by an Editor script (`BLUR > Create Player Car`). That setup must become a prefab that can be spawned 4 times with different colors and different inputs. Builds on Phase 0 and assumes tasks 002-005 were verified in the Editor.

Design reference: `docs/GAME_DESIGN.md`, Section 5 Phase 1 (Arcade Vehicle Template) and Section 5 MVP Content Target (4 to 6 fictional arcade cars).

## Scope

- Create a car prefab (for example `Assets/_Project/Prefabs/Car.prefab`) from the Phase 0 car setup: body, cabin, 4 wheels, Rigidbody, `CarController.cs`, `PowerUpHolder.cs`, collider, and a FollowCamera target hookup.
- The prefab takes a color and an input slot (player 1-4) as setup, so each spawned car can look different and listen to a different controller.
- Keep the driving feel identical to Phase 0: same tunable fields on `CarController.cs`, same top speed and steering.
- Update the Editor setup script so it spawns from the prefab instead of building the car from primitives each time. The old primitive-building code can go.
- No new car models. Primitives only, distinct colors per car.

## Out of scope

Split-screen cameras (task 009), spawning and grid placement (task 010), new tracks, new power-ups, AI changes, online.

## Acceptance criteria

- A car prefab exists and can be spawned more than once in the same scene.
- Two spawned cars can have different colors and different input slots.
- Each spawned car drives with the same feel as the Phase 0 car.
- The Editor setup script uses the prefab.

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene, run the setup menu item.
2. Spawn two cars from the prefab, give them different colors.
3. Press Play and drive one; check the other stays put and the feel matches Phase 0.

## Blocked

(none)

## What changed

(none yet — Claude fills this in: files touched, how it was verified)
