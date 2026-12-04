# Task 018 — 8-car racing grid & combat-capable AI opponents

Status: DONE (code committed; waiting for Unity Editor verification)
Owner: Claude

## Goal

Scale the race grid to 8 cars (up to 4 local human players + AI bots filling all remaining slots) and upgrade the AI to navigate all 3 tracks cleanly and use all 6 combat power-ups tactically.

## Context

Design doc Section 7 ("Race structure"): "4 players plus 4 AI bots to fill an 8-car grid, like Blur." Phase 2 also adds technical curved tracks (Harbor Circuit, Neon Canyon) and 6 power-ups, so AI bots need corner speed modulation, stuck recovery, and combat logic.

## Acceptance criteria

- `SpawnManager.CarCount` is `8` (`MaxHumanPlayers = 4`): slots 1–4 are human when controllers are connected (else AI), and slots 5–8 are always AI bots.
- `SpawnManager` distributes the 6 fictional `CarSpec` assets across the 8-car grid with varied AI speeds (`22.5..27.1 m/s`), while still capping split-screen views at 4 (`SplitScreenManager.MaxPlayers`).
- `AIOpponent` modulates speed based on upcoming track bends so bots negotiate chicanes and S-curves cleanly without getting trapped on walls.
- `AIOpponent` recovers automatically onto the nearest waypoint if stalled for 2.5 s.
- `AIOpponent` picks up and tactically fires all 6 power-ups (Nitro on straights, Repair below 65% HP, Shield under threat/low HP, Shock near rivals, Shunt when locked on, Mine when pursued).

## How to verify

1. Run **BLUR > Setup Prototype Scene** (or open Harbor Circuit / Neon Canyon) and press Play.
2. Confirm 8 cars spawn on the 4x2 start grid with distinct silhouettes and colors.
3. Race alongside the AI pack and observe bots cornering smoothly, picking up power-ups, firing Shunts/Shocks/Shields/Mines/Nitro, and recovering cleanly if wedged.

## Blocked

(none)

## What changed

Files:

- Changed `Assets/_Project/Scripts/SpawnManager.cs`: expanded grid to 8 cars (`MaxHumanPlayers = 4`), added `HumanCars`, `OnCarsSpawned`, skill speed spread, and distinct duplicate colors.
- Changed `Assets/_Project/Scripts/AIOpponent.cs`: added look-ahead corner braking, stalled-car waypoint recovery, and tactical AI logic for all 6 power-ups.
