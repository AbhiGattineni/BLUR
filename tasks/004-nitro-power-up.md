# Task 004 — Nitro power-up

Status: TODO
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

(none yet — Claude fills this in: files touched, how it was verified)
