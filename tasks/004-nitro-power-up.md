# Task 004 — Nitro power-up

Status: DONE (code committed; waiting for the user to check it in the Unity Editor)
Owner: Claude

## Goal

One working power-up: Nitro. The player picks it up on the track, holds it, and fires it for a speed boost.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 0 is a prototype: one car, one oval track, drive and steer, one Nitro power-up, one AI opponent, a lap timer. No menus, no split-screen, no online yet. Nitro is the only power-up in Phase 0; the other five (Shunt, Shield, Shock, Repair, Mine) come in Phase 2. Controls: one button fires the held power-up.

Design reference: `docs/GAME_DESIGN.md`, Section 2 power-up table (Nitro: instant speed boost for overtaking or escaping attacks) and Section 7, Phase 0.

## Scope

- New script `Assets/_Project/Scripts/NitroPickup.cs` (or similar): a pickup placed on the track. Driving through it gives the player one Nitro. The pickup respawns after a few seconds.
- New script or extension to the car (for example `Assets/_Project/Scripts/PowerUpHolder.cs`): holds one power-up at a time, fires it on one button (Space by default, keyboard fallback).
- Nitro effect: a temporary speed boost (about 3 seconds), with a clear feel — a field-of-view kick on the follow camera and a simple visual cue (for example a color flash or a trail). No particles package needed; keep it to built-ins.
- A minimal HUD: one line of on-screen text showing whether Nitro is held ("NITRO READY" or empty). Use Unity's built-in UI text. No menus.

## Out of scope

The other five power-ups, AI use of Nitro, damage or health, sound, split-screen, online.

## Acceptance criteria

- A Nitro pickup is visible on the track. Driving through it gives the player one Nitro.
- The HUD shows the held Nitro.
- Pressing Space fires it: the car speeds up clearly for about 3 seconds, with a visible cue.
- The pickup respawns after a few seconds.
- The player cannot hold more than one Nitro at a time.

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene, press Play.
2. Drive through the pickup, check the HUD says Nitro is ready.
3. Press Space on a straight and feel the boost. Check the pickup comes back.

## Blocked

(none)

## What changed

Files:

- Added `Assets/_Project/Scripts/NitroPickup.cs`: a trigger on the track. Driving through it gives the car one Nitro, but only if it isn't already holding one; otherwise the pickup stays put. It hides, then comes back after `respawnTime` (5 s). The cyan cube spins.
- Added `Assets/_Project/Scripts/PowerUpHolder.cs`, on the player car:
  - Holds one power-up and fires it with `fireKey` (Space).
  - Nitro lasts `nitroDuration` (3 s). It raises top speed to `nitroTopSpeedMultiplier` x normal (1.5x, so 45 m/s) and pushes the car forward at `nitroAcceleration` (40 m/s per second).
  - While boosting, the camera field of view widens by `nitroFovKick` (15 degrees) and the car body flashes cyan.
  - HUD: "NITRO READY" in the top-left corner while Nitro is held. It's drawn with Unity's built-in IMGUI (`OnGUI`), so no Canvas, package or font setup is needed.
- Changed `Assets/_Project/Scripts/CarController.cs`: added `StartBoost`/`StopBoost`. After a boost, the car eases back down to normal top speed instead of snapping. Holding S during a boost cancels the push.
- Changed `Assets/_Project/Scripts/FollowCamera.cs`: added a smoothed FOV kick (`SetFovKick`).
- Changed `Assets/_Project/Scripts/Editor/SetupPrototypeScene.cs`:
  - Places one `NitroPickup` across the road on the front straight, 35 m after the start line. Its trigger is 10 m wide, so it catches the car in either lane.
  - Adds `PowerUpHolder` to `PlayerCar`.

How it was verified: Claude can't run the Unity Editor or compile C# here, so this hasn't been playtested. The code was reviewed by hand.

How to verify:

1. Open the Prototype scene, run **BLUR > Setup Prototype Scene** again so the pickup is added, then press Ctrl+S.
2. Press Play and drive straight ahead through the spinning cyan cube. The HUD should say NITRO READY and the cube should vanish.
3. Press Space. The car should surge for about 3 s, with a wider view and a flashing body.
4. The cube should be back about 5 s after you took it. Driving through it while already holding Nitro does nothing.
