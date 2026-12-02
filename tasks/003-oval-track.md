# Task 003 — Oval track (built by an Editor setup script)

Status: DONE (code committed; waiting for the user to check it in the Unity Editor)
Owner: Claude

## Goal

A drivable oval track in the Prototype scene, built entirely from Unity primitives by an Editor setup script so the user can rebuild it with one menu click.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 0 is a prototype: one car, one oval track, drive and steer, one Nitro power-up, one AI opponent, a lap timer. No menus, no split-screen, no online yet. No external assets — everything from primitives. The car from task 002 must be able to drive the full loop without falling off or getting stuck.

Design reference: `docs/GAME_DESIGN.md`, Section 7, Phase 0.

## Scope

- New Editor script `Assets/_Project/Scripts/Editor/SetupPrototypeScene.cs` with a menu item (for example `BLUR/Setup Prototype Scene`) that builds the track in the open scene:
  - A flat ground plane large enough for the whole oval.
  - An oval road loop, wide enough for two cars side by side, with a visible surface that reads as road.
  - Low barrier walls around the outer and inner edges of the road, with colliders, so the car stays on the road.
  - A start/finish line marking on the road.
  - The player car from task 002 placed on the road at the start line, facing along the track.
- The script must be safe to run more than once (it removes what it previously built before rebuilding, or refuses to run twice with a clear message).
- The track layout must expose the centerline waypoints (a list of Transforms or Vector3s) for the AI opponent in task 005. A simple approach: the setup script creates an empty GameObject with the waypoints as children in driving order.

## Out of scope

Nitro (task 004), AI opponent and lap timer (task 005), decoration, trees, buildings, skid marks, menus, UI, sound.

## Acceptance criteria

- Running the menu item builds the whole track and places the car at the start line.
- The car can drive the full loop using the task 002 controls without falling off, clipping through a barrier, or getting stuck.
- The road is wide enough for two cars side by side.
- Waypoints exist in the scene in driving order for task 005 to use.

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene.
2. Run the menu item (name it in "What changed" below). The track appears.
3. Press Play, drive one full lap. Check the barriers hold and the road feels wide enough.

## Blocked

(none)

## What changed

Menu item: **BLUR > Setup Prototype Scene**

Files:

- Added `Assets/_Project/Scripts/Editor/SetupPrototypeScene.cs`. It builds everything under one root object, `PrototypeTrack`:
  - `Ground`: a 300x300 m grass plane.
  - `Road`: a visual-only dark strip with no collider. The car drives on the ground collider, so joins between road pieces can't cause bumps.
  - `Barriers/Outer` and `Barriers/Inner`: red and white walls, 1.2 m high, with colliders.
  - `StartFinishLine`: a white line across the road.
  - `Waypoints`: `WP_00` to `WP_31` on the centerline, in driving order. `WP_00` is on the start line.
- The oval: two 120 m straights joined by two half circles with a 45 m centerline radius. The road is 16 m wide; a car is about 2.3 m wide. Cars drive counter-clockwise seen from above.
- The script puts the `PlayerCar` on the inner-lane grid slot 6 m behind the start line, facing along the track, and points the follow camera at it.
- Safe to run again: it first deletes `PrototypeTrack`, `PlayerCar`, and any `Ground` from the task 002 menu. Edit > Undo also works.
- Changed `Assets/_Project/Scripts/Editor/CreatePlayerCar.cs`: split the car builder, camera setup and material helper into reusable public methods so the track (and the AI car later) can use them. The task 002 menu still works.
- New materials are created in `Assets/_Project/Materials/` the first time it runs.

How it was verified: Claude can't run the Unity Editor or compile C# here, so this hasn't been playtested. The oval's maths (positions, driving direction, which side is outward) was checked by hand at each joint.

How to verify:

1. Open the Prototype scene.
2. Run **BLUR > Setup Prototype Scene**, then press Ctrl+S.
3. Press Play and drive a full lap. Check the barriers hold, nothing snags at the joins between wall pieces, and the road feels wide enough.
