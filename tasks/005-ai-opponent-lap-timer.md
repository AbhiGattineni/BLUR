# Task 005 — AI opponent and lap timer

Status: TODO
Owner: Claude

## Goal

One AI opponent racing the same oval, and a lap timer so the player can see lap times.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 0 is a prototype: one car, one oval track, drive and steer, one Nitro power-up, one AI opponent, a lap timer. No menus, no split-screen, no online yet. The track's centerline waypoints from task 003 are in the scene in driving order — use them. Laps per race: 3 is the suggestion in the design doc, but Phase 0 just needs lap timing, not a race-end rule.

Design reference: `docs/GAME_DESIGN.md`, Section 7, Phase 0 and Race structure.

## Scope

- New script `Assets/_Project/Scripts/AIOpponent.cs` (or similar): the AI car follows the track waypoints at a target speed, steers toward the next waypoint, and keeps a steady pace. It uses the same car setup as the player (same controller or a simplified version of it). No rubber-banding, no power-up use.
- A second car in the scene for the AI, a different color from the player's car so they are easy to tell apart.
- New script `Assets/_Project/Scripts/LapTimer.cs` (or similar): detects laps for the player using checkpoints (for example four checkpoints around the track plus the start line, in order). A lap only counts when the checkpoints are passed in order — driving backwards across the line must not count.
- A minimal HUD: current lap time, last lap time, and best lap time. Use Unity's built-in UI text. No menus.

## Out of scope

More AI opponents, AI difficulty levels, race-end or win rules, series scoring, damage or health, other power-ups, sound, split-screen, online.

## Acceptance criteria

- The AI car drives the full loop on its own without hitting barriers, getting stuck, or leaving the road.
- The AI laps at a steady pace, roughly comparable to a casual player.
- The HUD shows current, last, and best lap times for the player.
- A lap counts only when the checkpoints are passed in order. Crossing the line backwards does not count.

## How to verify (user, in the Unity Editor)

1. Open the Prototype scene, press Play.
2. Watch the AI car complete a lap without incident.
3. Drive a lap yourself and check the times update. Try crossing the line backwards and confirm no lap is counted.

## Blocked

(none)

## What changed

(none yet — Claude fills this in: files touched, how it was verified)
