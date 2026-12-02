# Task 011 — Per-player HUD

Status: TODO
Owner: Claude

## Goal

Each player's quadrant shows that player's own lap time and Nitro state, and nothing else's.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 1 adds 4-player local split-screen. Phase 0 had one HUD (lap times from `LapTimer.cs`, Nitro state from `PowerUpHolder.cs`) for one player. Each of the 4 quadrants now needs its own copy, bound to its own car. Builds on Phase 0 and assumes tasks 002-005 and 007-010 were verified in the Editor.

Design reference: `docs/GAME_DESIGN.md`, Section 5 Phase 1.

## Scope

- A HUD per player, drawn inside that player's split-screen quadrant (for example one Canvas per camera, or one Canvas with 4 anchored panels).
- Each HUD shows: current lap time, last lap time, best lap time (from `LapTimer.cs` for that car), and whether Nitro is held (from `PowerUpHolder.cs` for that car).
- With 1 player, the HUD is full screen, as in Phase 0.

## Out of scope

Menus, race-end screens, standings, new power-ups, performance (task 012), online.

## Acceptance criteria

- Each quadrant shows its own car's lap times and Nitro state.
- No quadrant shows another player's numbers.
- With 1 player, the HUD looks the same as Phase 0.
- Lap times update live while driving.

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene with 4 cars, press Play.
2. Drive slot 1 and check its quadrant updates. Check the other quadrants show their own cars' numbers.

## Blocked

(none)

## What changed

(none yet — Claude fills this in: files touched, how it was verified)
