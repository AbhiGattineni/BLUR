# Task 013 — Phase 1 playtest pass

Status: TODO
Owner: User + Claude

## Goal

Play Phase 1 with 4 players (or 1 player plus AI-filled slots), decide whether split-screen racing is fun, and write down what needs fixing before Phase 2.

## Context

BLUR is an arcade combat racing game, Unity 6 LTS, C#, PC first. Phase 1 adds 4-player local split-screen with gamepads, the vehicle template, per-player HUD, and a 60 FPS target. The design doc says AI cannot judge whether the game is fun. This task is the human judgment step for Phase 1.

Design reference: `docs/GAME_DESIGN.md`, Section 7 Playtesting and Performance target.

## Scope

- The user playtests in the Unity Editor: race several laps with 4 cars on screen, using a gamepad if one is available, and the keyboard otherwise.
- The user writes the findings in this file under "Playtest notes": what felt good, what felt wrong, and what must change. Be specific (for example "player 3's quadrant is too small to read the lap time" rather than "HUD is bad").
- Claude turns the notes into a short fix list. Small fixes (numbers, tuning values) can be done as part of this task. Anything bigger becomes a new task file, written by Muse.

## Out of scope

Phase 2 work (more power-ups, damage, more tracks, more AI bots). No new features in this task.

## Acceptance criteria

- The user has played at least three full laps with 4 cars on screen.
- Playtest notes are written in this file.
- The fix list exists, and either the small fixes are done or the bigger ones are new task files.

## How to verify

The notes and the fix list are in this file, and the user has answered: is 4-player split-screen fun enough to build on? Yes or no, with a reason.

## Blocked

(none)

## Playtest notes

(none yet)

## Fix list

(none yet)

## What changed

(none yet)
